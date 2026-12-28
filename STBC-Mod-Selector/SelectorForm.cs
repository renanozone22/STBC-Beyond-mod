using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace StbcModSelector
{
    /// <summary>A janela: um botão por mod, "não perguntar de novo" e "só trocar".</summary>
    internal sealed class SelectorForm : Form
    {
        private static readonly Color Back = Color.FromArgb(14, 18, 24);
        private static readonly Color Panel = Color.FromArgb(26, 33, 44);
        private static readonly Color PanelHover = Color.FromArgb(38, 50, 66);
        private static readonly Color Accent = Color.FromArgb(90, 170, 255);
        private static readonly Color TextMain = Color.FromArgb(230, 236, 245);
        private static readonly Color TextDim = Color.FromArgb(140, 152, 170);

        public Profile Choice { get; private set; }
        public bool DontAsk { get { return dontAsk.Checked; } }
        public bool OnlySwitch { get { return onlySwitch.Checked; } }

        private readonly CheckBox dontAsk;
        private readonly CheckBox onlySwitch;

        public SelectorForm(Installation install, Profile last, bool dontAskNow, bool fromSteam)
        {
            Text = "STBC Mod Selector";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Back;
            ForeColor = TextMain;
            Font = new Font("Segoe UI", 10f);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96f, 96f);
            ClientSize = new Size(480, 430);
            KeyPreview = true;
            TopMost = true;
            try { Icon = Icon.ExtractAssociatedIcon(Path.Combine(install.GameDir, "stbc.exe")); } catch { }

            var title = new Label
            {
                Text = "Star Trek: Bridge Crew",
                Font = new Font("Segoe UI Semibold", 15f),
                ForeColor = TextMain,
                AutoSize = true,
                Location = new Point(24, 18),
            };
            var subtitle = new Label
            {
                Text = "Choose how to play this time",
                ForeColor = TextDim,
                AutoSize = true,
                Location = new Point(26, 52),
            };
            Controls.Add(title);
            Controls.Add(subtitle);

            int y = 88;
            Button focus = null;
            focus = AddChoice(install, Profile.Beyond, "STBC - Beyond", "Simulations, fleet battles, Kelvin bridge", last, ref y) ?? focus;
            focus = AddChoice(install, Profile.Revival, "Bridge Crew Revival", "Online multiplayer over Steam", last, ref y) ?? focus;
            focus = AddChoice(install, Profile.Vanilla, "Vanilla", "The original game, no mods", last, ref y) ?? focus;

            dontAsk = new CheckBox
            {
                Text = "Don't ask again (hold Shift at start to see this again)",
                ForeColor = TextDim,
                AutoSize = true,
                Checked = dontAskNow,
                Location = new Point(24, y + 6),
            };
            onlySwitch = new CheckBox
            {
                Text = "Only switch, don't start the game",
                ForeColor = TextDim,
                AutoSize = true,
                Location = new Point(24, y + 34),
            };
            Controls.Add(dontAsk);
            Controls.Add(onlySwitch);

            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) { DialogResult = DialogResult.Cancel; Close(); }
            };
            if (focus != null) Shown += (s, e) => { Activate(); focus.Focus(); };
        }

        /// <summary>Um botão grande com o nome e uma linha de descrição. Devolve o botão se for a última escolha.</summary>
        private Button AddChoice(Installation install, Profile p, string name, string description, Profile last, ref int y)
        {
            bool installed = install.IsInstalled(p);
            var b = new Button
            {
                Text = name + Environment.NewLine + (installed ? description : "Not installed in this game folder"),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Panel,
                ForeColor = installed ? TextMain : TextDim,
                Enabled = installed,
                Size = new Size(432, 72),
                Location = new Point(24, y),
                Cursor = installed ? Cursors.Hand : Cursors.Default,
                UseVisualStyleBackColor = false,
            };
            b.FlatAppearance.BorderSize = p == last && installed ? 2 : 1;
            b.FlatAppearance.BorderColor = p == last && installed ? Accent : Color.FromArgb(52, 64, 80);
            b.FlatAppearance.MouseOverBackColor = PanelHover;
            b.Click += (s, e) => { Choice = p; DialogResult = DialogResult.OK; Close(); };
            Controls.Add(b);
            y += 84;
            return p == last && installed ? b : null;
        }
    }
}
