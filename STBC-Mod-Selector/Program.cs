using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace StbcModSelector
{
    /// <summary>
    /// Seletor de mod do Star Trek Bridge Crew: STBC - Beyond, Bridge Crew Revival ou o jogo sem mod.
    ///
    /// Uso:
    ///   opção de inicialização da Steam:  "&lt;pasta do jogo&gt;\STBC Mod Selector.exe" %command%
    ///   ou direto (atalho):               STBC Mod Selector.exe      (Steam: abre por steam://rungameid/527100;
    ///                                     fora da Steam, como Ubisoft Connect ou Oculus: abre o stbc.exe direto)
    /// Opções (antes do %command%):
    ///   --ms-profile=beyond|revival|vanilla   troca sem mostrar a janela
    ///   --ms-no-launch                        só troca, não abre o jogo
    ///   --ms-menu                             mostra a janela mesmo com "Don't ask again"
    ///   --ms-direct                           abre o stbc.exe direto, mesmo numa instalação da Steam
    ///   --ms-gamedir=PASTA                    pasta do jogo (padrão: a pasta do próprio .exe)
    /// </summary>
    internal static class Program
    {
        private const string SteamAppId = "527100";
        private static string logFile;

        [DllImport("user32.dll")] private static extern bool SetProcessDPIAware();

        [STAThread]
        private static int Main(string[] args)
        {
            try { SetProcessDPIAware(); } catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string gameDir = Path.GetDirectoryName(Application.ExecutablePath);
            string forced = null;
            bool noLaunch = false, forceMenu = false, direct = false;
            var command = new List<string>();
            foreach (string a in args)
            {
                if (command.Count == 0 && a.StartsWith("--ms-", StringComparison.OrdinalIgnoreCase))
                {
                    string low = a.ToLowerInvariant();
                    if (low.StartsWith("--ms-profile=")) forced = low.Substring("--ms-profile=".Length);
                    else if (low == "--ms-no-launch") noLaunch = true;
                    else if (low == "--ms-menu") forceMenu = true;
                    else if (low == "--ms-direct") direct = true;
                    else if (low.StartsWith("--ms-gamedir=")) gameDir = a.Substring("--ms-gamedir=".Length).Trim('"');
                    continue;
                }
                command.Add(a);
            }

            if (!File.Exists(Path.Combine(gameDir, "stbc.exe")))
            {
                Error("Put this program in the Star Trek Bridge Crew folder, next to stbc.exe.");
                return 1;
            }

            Directory.CreateDirectory(Path.Combine(gameDir, "ModSelector"));
            logFile = Path.Combine(gameDir, @"ModSelector\selector.log");
            TrimLog();
            Log("---- " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " args: " + string.Join(" ", args));

            var settings = new Settings(Path.Combine(gameDir, @"ModSelector\settings.ini"));
            var install = new Installation(gameDir, Log);

            // Aberto pela Steam logo depois de a própria janela pedir o jogo por steam://: a escolha já foi aplicada.
            if (command.Count > 0 && settings.SkipUntil > DateTime.UtcNow && forced == null && !forceMenu)
            {
                settings.SkipUntil = DateTime.MinValue;
                settings.Save();
                Log("Aberto pela Steam logo depois da janela: segue sem perguntar.");
                return Launch(command, gameDir);
            }

            Profile profile;
            bool launch = !noLaunch;
            if (forced != null)
            {
                Profile? p = Parse(forced);
                if (!p.HasValue) { Error("Unknown profile: " + forced + " (use beyond, revival or vanilla)."); return 1; }
                profile = p.Value;
            }
            else if (!settings.Ask && !forceMenu && (Control.ModifierKeys & Keys.Shift) == 0 && install.IsInstalled(settings.Last))
            {
                profile = settings.Last;
                Log("Sem perguntar: " + Installation.Key(profile));
            }
            else
            {
                using (var form = new SelectorForm(install, settings.Last, !settings.Ask, command.Count > 0 && !noLaunch))
                {
                    if (form.ShowDialog() != DialogResult.OK) { Log("Janela fechada: nada mudou, o jogo não abre."); return 0; }
                    profile = form.Choice;
                    settings.Ask = !form.DontAsk;
                    if (form.OnlySwitch) launch = false;
                }
            }

            if (Process.GetProcessesByName("stbc").Length > 0)
            {
                Error("Star Trek Bridge Crew is running. Quit the game first.");
                return 1;
            }

            try
            {
                install.Apply(profile);
            }
            catch (Exception e)
            {
                Log("ERRO: " + e);
                Error(e is SelectorException ? e.Message : "Couldn't switch the mod: " + e.Message);
                return 1;
            }

            settings.Last = profile;
            settings.Save();

            if (!launch) return 0;
            if (command.Count > 0) return Launch(command, gameDir);

            // Fora da Steam (Ubisoft Connect, Oculus): abre o stbc.exe direto, e o próprio jogo chama o launcher dele.
            if (direct || !IsSteamInstall(gameDir))
            {
                Log("Instalação fora da Steam (ou --ms-direct): abrindo o stbc.exe direto.");
                return Launch(new List<string> { Path.Combine(gameDir, "stbc.exe") }, gameDir);
            }

            settings.SkipUntil = DateTime.UtcNow.AddSeconds(90);
            settings.Save();
            Log("Abrindo pela Steam: steam://rungameid/" + SteamAppId);
            Process.Start("steam://rungameid/" + SteamAppId);
            return 0;
        }

        /// <summary>Roda o comando da Steam (%command%) e fica vivo enquanto o jogo roda, para a Steam ver o jogo aberto.</summary>
        private static int Launch(List<string> command, string gameDir)
        {
            var psi = new ProcessStartInfo(command[0], string.Join(" ", command.Skip(1).Select(Quote).ToArray()))
            {
                UseShellExecute = false,
                WorkingDirectory = gameDir,
            };
            Log("Abrindo: " + command[0] + " " + psi.Arguments);
            using (var game = Process.Start(psi))
            {
                game.WaitForExit();
            }
            // O stbc.exe se reabre pelo launcher da Ubisoft: espera também o jogo reaberto.
            Thread.Sleep(5000);
            while (Process.GetProcessesByName("stbc").Length > 0) Thread.Sleep(3000);
            Log("Jogo fechado.");
            return 0;
        }

        /// <summary>Pasta dentro de uma biblioteca da Steam: ...\steamapps\common\&lt;jogo&gt;, com o appmanifest_527100.acf em steamapps.</summary>
        private static bool IsSteamInstall(string gameDir)
        {
            try
            {
                DirectoryInfo common = Directory.GetParent(Path.GetFullPath(gameDir).TrimEnd('\\'));
                if (common == null || !common.Name.Equals("common", StringComparison.OrdinalIgnoreCase)) return false;
                DirectoryInfo steamapps = common.Parent;
                return steamapps != null && File.Exists(Path.Combine(steamapps.FullName, "appmanifest_" + SteamAppId + ".acf"));
            }
            catch { return false; }
        }

        private static string Quote(string a)
        {
            if (a.Length > 0 && a.IndexOfAny(new[] { ' ', '\t', '"' }) < 0) return a;
            return "\"" + a.Replace("\"", "\\\"") + "\"";
        }

        internal static Profile? Parse(string s)
        {
            switch ((s ?? "").Trim().ToLowerInvariant())
            {
                case "beyond": return Profile.Beyond;
                case "revival": return Profile.Revival;
                case "vanilla": return Profile.Vanilla;
                default: return null;
            }
        }

        private static void Error(string message)
        {
            Log("Aviso ao jogador: " + message);
            MessageBox.Show(message, "STBC Mod Selector", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        internal static void Log(string line)
        {
            if (logFile == null) return;
            try { File.AppendAllText(logFile, line + Environment.NewLine, Encoding.UTF8); } catch { }
        }

        private static void TrimLog()
        {
            try
            {
                if (File.Exists(logFile) && new FileInfo(logFile).Length > 256 * 1024)
                {
                    var lines = File.ReadAllLines(logFile);
                    File.WriteAllLines(logFile, lines.Skip(lines.Length / 2).ToArray(), Encoding.UTF8);
                }
            }
            catch { }
        }
    }

    /// <summary>ModSelector\settings.ini: última escolha, se pergunta, e a janela de 90 s depois de abrir pela Steam.</summary>
    internal sealed class Settings
    {
        private readonly string file;
        public Profile Last = Profile.Beyond;
        public bool Ask = true;
        public DateTime SkipUntil = DateTime.MinValue;

        public Settings(string file)
        {
            this.file = file;
            if (!File.Exists(file)) return;
            foreach (string line in File.ReadAllLines(file))
            {
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                string k = line.Substring(0, eq).Trim().ToLowerInvariant(), v = line.Substring(eq + 1).Trim();
                if (k == "last") Last = Program.Parse(v) ?? Profile.Beyond;
                else if (k == "ask") Ask = !v.Equals("false", StringComparison.OrdinalIgnoreCase);
                else if (k == "skipuntil")
                {
                    long ticks;
                    if (long.TryParse(v, out ticks)) SkipUntil = new DateTime(ticks, DateTimeKind.Utc);
                }
            }
        }

        public void Save()
        {
            File.WriteAllLines(file, new[]
            {
                "last = " + Installation.Key(Last),
                "ask = " + (Ask ? "true" : "false"),
                "skipuntil = " + SkipUntil.Ticks,
            });
        }
    }
}
