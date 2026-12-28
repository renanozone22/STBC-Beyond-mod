using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace StbcModSelector
{
    internal enum Profile { Beyond, Revival, Vanilla }

    /// <summary>
    /// A pasta do jogo com uma árvore BepInEx por mod. A ativa se chama sempre "BepInEx";
    /// as outras ficam guardadas como "BepInEx.beyond" e "BepInEx.revival". O Vanilla só
    /// desliga o proxy do Doorstop (winhttp.dll → winhttp.dll.off).
    /// </summary>
    internal sealed class Installation
    {
        private const string MarkerName = "stbc-mod-selector.txt";
        private const string BeyondPreloader = @"BepInEx\core\BepInEx.Preloader.dll";
        private const string RevivalStarter = @"BepInEx\core\StbcRevival.Doorstop.dll";

        public readonly string GameDir;
        private readonly Action<string> log;

        public Installation(string gameDir, Action<string> log)
        {
            GameDir = gameDir;
            this.log = log;
        }

        private string Active { get { return Path.Combine(GameDir, "BepInEx"); } }
        private string Winhttp { get { return Path.Combine(GameDir, "winhttp.dll"); } }
        private string WinhttpOff { get { return Path.Combine(GameDir, "winhttp.dll.off"); } }
        private string WinhttpBackup { get { return Path.Combine(GameDir, @"ModSelector\winhttp.dll"); } }
        private string DoorstopIni { get { return Path.Combine(GameDir, "doorstop_config.ini"); } }

        public static string Key(Profile p) { return p.ToString().ToLowerInvariant(); }

        private string Stored(Profile p) { return Path.Combine(GameDir, "BepInEx." + Key(p)); }

        // ---- O que pertence a cada mod (caminhos relativos à raiz de uma árvore BepInEx) -------------

        private static readonly string[] BeyondDirs = { @"plugins\SpaceSimulation_Mod", @"patchers\SpaceSimulation_Mod" };
        private static readonly string[] BeyondFiles = { "SpaceSimulation_Mod_*.txt" };
        private static readonly string[] BeyondConfigs = { "com.spacesimulation.mod*.cfg" };

        private static readonly string[] RevivalDirs =
        {
            @"plugins\RollPatchData", @"plugins\PhaserData", "native", "vosk", "bridges", "ships", "vr", "galaxies", "crash-reports"
        };
        private static readonly string[] RevivalFiles = { @"plugins\Stbc*.dll", @"plugins\Stbc*.pdb", @"core\StbcRevival.Doorstop.dll" };
        private static readonly string[] RevivalConfigs = { "stbc.revival*" };

        private static bool HasBeyond(string tree) { return Directory.Exists(Path.Combine(tree, @"plugins\SpaceSimulation_Mod")); }
        private static bool HasRevival(string tree) { return File.Exists(Path.Combine(tree, @"plugins\StbcRevival.dll")); }

        private static Profile? ReadMarker(string tree)
        {
            string file = Path.Combine(tree, MarkerName);
            if (!File.Exists(file)) return null;
            string text = File.ReadAllText(file).Trim().ToLowerInvariant();
            if (text == "beyond") return Profile.Beyond;
            if (text == "revival") return Profile.Revival;
            return null;
        }

        private static void WriteMarker(string tree, Profile p)
        {
            File.WriteAllText(Path.Combine(tree, MarkerName), Key(p) + Environment.NewLine);
        }

        /// <summary>De quem é a árvore ativa. Misturada sem marcador: do Revival (o nosso pacote foi copiado por cima dele).</summary>
        private Profile? ActiveOwner()
        {
            if (!Directory.Exists(Active)) return null;
            bool b = HasBeyond(Active), r = HasRevival(Active);
            Profile? marker = ReadMarker(Active);
            if (b && !r) return Profile.Beyond;
            if (r && !b) return Profile.Revival;
            if (b && r) return marker ?? Profile.Revival;
            return marker;
        }

        // ---- Estado, para a janela ---------------------------------------------------------------------

        public bool IsInstalled(Profile p)
        {
            if (p == Profile.Vanilla) return true;
            if (Directory.Exists(Stored(p))) return true;
            if (!Directory.Exists(Active)) return false;
            return p == Profile.Beyond ? HasBeyond(Active) : HasRevival(Active);
        }

        /// <summary>O modo que o jogo abriria agora, sem trocar nada.</summary>
        public string Describe()
        {
            if (!File.Exists(Winhttp)) return "vanilla";
            Profile? owner = ActiveOwner();
            if (Directory.Exists(Active) && HasBeyond(Active) && HasRevival(Active)) return "mixed";
            return owner.HasValue ? Key(owner.Value) : "unknown";
        }

        // ---- Troca -------------------------------------------------------------------------------------

        public void Apply(Profile p)
        {
            log("Aplicando " + Key(p) + " (antes: " + Describe() + ")");
            if (p == Profile.Vanilla)
            {
                WinhttpOff_();
                log("Vanilla: winhttp.dll desligado; nenhuma árvore BepInEx foi mexida.");
                return;
            }

            Split();
            Activate(p);
            WinhttpOn();
            FixDoorstop(p);
            FixEntrypoint(p);
            log("Pronto: " + Key(p) + " ativo.");
        }

        /// <summary>
        /// Separa uma árvore ativa com os dois mods: os arquivos do "intruso" vão para a árvore guardada dele
        /// (criada com uma cópia do core e do BepInEx.cfg, se ainda não existir).
        /// </summary>
        private void Split()
        {
            if (!Directory.Exists(Active) || !(HasBeyond(Active) && HasRevival(Active))) return;

            Profile owner = ActiveOwner() ?? Profile.Revival;
            Profile intruder = owner == Profile.Beyond ? Profile.Revival : Profile.Beyond;
            string dest = Stored(intruder);
            log("Árvore BepInEx com os dois mods: fica com " + Key(owner) + ", os arquivos de " + Key(intruder) + " vão para " + Path.GetFileName(dest));

            if (!Directory.Exists(dest))
            {
                Directory.CreateDirectory(dest);
                CopyDir(Path.Combine(Active, "core"), Path.Combine(dest, "core"),
                        name => !name.Equals("StbcRevival.Doorstop.dll", StringComparison.OrdinalIgnoreCase));
                string cfg = Path.Combine(Active, @"config\BepInEx.cfg");
                if (File.Exists(cfg))
                {
                    Directory.CreateDirectory(Path.Combine(dest, "config"));
                    File.Copy(cfg, Path.Combine(dest, @"config\BepInEx.cfg"));
                }
            }

            bool toBeyond = intruder == Profile.Beyond;
            foreach (string d in toBeyond ? BeyondDirs : RevivalDirs) MoveDir(Active, dest, d);
            foreach (string f in toBeyond ? BeyondFiles : RevivalFiles) MoveFiles(Active, dest, f, true);
            foreach (string c in toBeyond ? BeyondConfigs : RevivalConfigs) MoveFiles(Active, dest, Path.Combine("config", c), false);

            WriteMarker(Active, owner);
            WriteMarker(dest, intruder);
        }

        private void Activate(Profile p)
        {
            Profile? owner = ActiveOwner();
            if (owner == p && Directory.Exists(Active))
            {
                WriteMarker(Active, p);
                return;
            }

            string stored = Stored(p);
            if (!Directory.Exists(stored))
                throw new SelectorException(p == Profile.Beyond
                    ? "STBC - Beyond is not installed in this game folder."
                    : "Bridge Crew Revival is not installed in this game folder.");

            string aside = null;
            if (Directory.Exists(Active))
            {
                aside = owner.HasValue
                    ? Stored(owner.Value)
                    : Path.Combine(GameDir, "BepInEx.unknown-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"));
                if (Directory.Exists(aside))
                    throw new SelectorException("Both BepInEx and " + Path.GetFileName(aside) + " exist; move one of them away by hand.");
                Directory.Move(Active, aside);
                if (owner.HasValue) WriteMarker(aside, owner.Value);
                log("BepInEx → " + Path.GetFileName(aside));
            }

            try
            {
                Directory.Move(stored, Active);
            }
            catch
            {
                if (aside != null && !Directory.Exists(Active)) Directory.Move(aside, Active);
                throw;
            }
            WriteMarker(Active, p);
            log(Path.GetFileName(stored) + " → BepInEx");
        }

        // ---- winhttp.dll (o proxy do Doorstop) ---------------------------------------------------------

        private void BackupWinhttp()
        {
            if (!File.Exists(Winhttp)) return;
            Directory.CreateDirectory(Path.GetDirectoryName(WinhttpBackup));
            if (!File.Exists(WinhttpBackup) || new FileInfo(WinhttpBackup).Length != new FileInfo(Winhttp).Length)
                File.Copy(Winhttp, WinhttpBackup, true);
        }

        private void WinhttpOn()
        {
            if (File.Exists(Winhttp))
            {
                BackupWinhttp();
                if (File.Exists(WinhttpOff)) File.Delete(WinhttpOff);
                return;
            }
            if (File.Exists(WinhttpOff)) { File.Move(WinhttpOff, Winhttp); log("winhttp.dll.off → winhttp.dll"); }
            else if (File.Exists(WinhttpBackup)) { File.Copy(WinhttpBackup, Winhttp); log("winhttp.dll restaurado da cópia do seletor"); }
            else throw new SelectorException("winhttp.dll is missing from the game folder: install the mod again.");
        }

        private void WinhttpOff_()
        {
            if (!File.Exists(Winhttp)) return;
            BackupWinhttp();
            if (File.Exists(WinhttpOff)) File.Delete(WinhttpOff);
            File.Move(Winhttp, WinhttpOff);
            log("winhttp.dll → winhttp.dll.off");
        }

        // ---- doorstop_config.ini e BepInEx.cfg ---------------------------------------------------------

        private void FixDoorstop(Profile p)
        {
            string target = p == Profile.Revival && File.Exists(Path.Combine(GameDir, RevivalStarter)) ? RevivalStarter : BeyondPreloader;
            var values = new Dictionary<string, string> { { "enabled", "true" }, { "target_assembly", target } };
            bool changed = SetIni(DoorstopIni, "General", values, false);
            if (changed) log("doorstop_config.ini: target_assembly = " + target);
        }

        private void FixEntrypoint(Profile p)
        {
            var values = new Dictionary<string, string>
            {
                { "Assembly", "UnityEngine.dll" },
                { "Type", p == Profile.Beyond ? "SceneManager" : "MonoBehaviour" },
                { "Method", p == Profile.Beyond ? "Internal_SceneLoaded" : ".cctor" },
            };
            string cfg = Path.Combine(Active, @"config\BepInEx.cfg");
            Directory.CreateDirectory(Path.GetDirectoryName(cfg));
            bool changed = SetIni(cfg, "Preloader.Entrypoint", values, true);
            if (changed) log("BepInEx.cfg: entrada = " + values["Type"] + "." + values["Method"]);
        }

        /// <summary>Troca (ou acrescenta) só as chaves dadas numa seção, sem mexer no resto. Devolve se mudou algo.</summary>
        private static bool SetIni(string file, string section, Dictionary<string, string> values, bool bom)
        {
            if (File.Exists(file))
            {
                // Mantém a codificação de quem escreveu o arquivo (com ou sem BOM).
                byte[] head = File.ReadAllBytes(file);
                bom = head.Length >= 3 && head[0] == 0xEF && head[1] == 0xBB && head[2] == 0xBF;
            }
            var lines = File.Exists(file) ? File.ReadAllLines(file).ToList() : new List<string>();
            var original = string.Join("\n", lines.ToArray());
            var pending = new Dictionary<string, string>(values, StringComparer.OrdinalIgnoreCase);

            int start = lines.FindIndex(l => l.Trim().Equals("[" + section + "]", StringComparison.OrdinalIgnoreCase));
            if (start < 0)
            {
                if (lines.Count > 0 && lines[lines.Count - 1].Trim().Length > 0) lines.Add("");
                lines.Add("[" + section + "]");
                lines.Add("");
                start = lines.Count - 2;
            }

            int end = start + 1;
            while (end < lines.Count && !lines[end].TrimStart().StartsWith("[")) end++;

            for (int i = start + 1; i < end; i++)
            {
                string t = lines[i].TrimStart();
                if (t.StartsWith("#") || t.StartsWith(";")) continue;
                int eq = t.IndexOf('=');
                if (eq <= 0) continue;
                string key = t.Substring(0, eq).Trim();
                string value;
                if (!pending.TryGetValue(key, out value)) continue;
                lines[i] = key + " = " + value;
                pending.Remove(key);
            }

            int insert = end;
            while (insert > start + 1 && lines[insert - 1].Trim().Length == 0) insert--;
            foreach (var kv in values)
            {
                if (!pending.ContainsKey(kv.Key)) continue;
                lines.Insert(insert++, kv.Key + " = " + kv.Value);
            }

            if (string.Join("\n", lines.ToArray()) == original) return false;
            File.WriteAllLines(file, lines.ToArray(), new UTF8Encoding(bom));
            return true;
        }

        // ---- Arquivos ----------------------------------------------------------------------------------

        private void MoveDir(string fromTree, string toTree, string rel)
        {
            string src = Path.Combine(fromTree, rel);
            if (!Directory.Exists(src)) return;
            string dst = Path.Combine(toTree, rel);
            Directory.CreateDirectory(Path.GetDirectoryName(dst));
            if (Directory.Exists(dst)) Directory.Delete(dst, true); // versão nova, vinda do pacote ou do instalador
            Directory.Move(src, dst);
            log("  " + rel + " movido");
        }

        /// <summary>Arquivos por máscara. overwrite = false (configs): o que já existe no destino fica, e o novo vira .bak.</summary>
        private void MoveFiles(string fromTree, string toTree, string relPattern, bool overwrite)
        {
            string dir = Path.Combine(fromTree, Path.GetDirectoryName(relPattern));
            if (!Directory.Exists(dir)) return;
            string dstDir = Path.Combine(toTree, Path.GetDirectoryName(relPattern));
            foreach (string src in Directory.GetFiles(dir, Path.GetFileName(relPattern)))
            {
                Directory.CreateDirectory(dstDir);
                string dst = Path.Combine(dstDir, Path.GetFileName(src));
                if (File.Exists(dst))
                {
                    if (overwrite) File.Delete(dst);
                    else dst += ".mixed-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".bak";
                }
                File.Move(src, dst);
                log("  " + Path.Combine(Path.GetDirectoryName(relPattern), Path.GetFileName(dst)) + " movido");
            }
        }

        private static void CopyDir(string src, string dst, Func<string, bool> include)
        {
            if (!Directory.Exists(src)) return;
            Directory.CreateDirectory(dst);
            foreach (string f in Directory.GetFiles(src))
                if (include(Path.GetFileName(f))) File.Copy(f, Path.Combine(dst, Path.GetFileName(f)), true);
            foreach (string d in Directory.GetDirectories(src))
                CopyDir(d, Path.Combine(dst, Path.GetFileName(d)), include);
        }
    }

    internal sealed class SelectorException : Exception
    {
        public SelectorException(string message) : base(message) { }
    }
}
