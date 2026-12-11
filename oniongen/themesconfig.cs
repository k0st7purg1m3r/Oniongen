using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using oniongen.Properties;

namespace oniongen
{
    public enum ThemeType
    {
        Light,
        Dark,
        Lime,
        Classic,
        Win32Classic
    }

    public static class themesconfig
    {
        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        private static extern int SetWindowTheme(IntPtr hWnd, string pszSubAppName, string pszSubIdList);

        [DllImport("uxtheme.dll")]
        private static extern void SetThemeAppProperties(int dwFlags);

        private const int STAP_ALLOW_NONCLIENT = 0x00000001;
        private const int STAP_ALLOW_CONTROLS = 0x00000002;
        private const int STAP_ALLOW_WEBCONTENT = 0x00000004;

        private static readonly string ConfigPath = Path.Combine(Application.StartupPath, "config.ini");

        public static ThemeType CurrentTheme = ThemeType.Dark;

        public static Color DarkBackground = Color.FromArgb(32, 32, 32);
        public static Color DarkHeader = Color.FromArgb(28, 28, 28);
        public static Color DarkText = Color.FromArgb(240, 240, 240);
        public static Color DarkSubText = Color.FromArgb(160, 160, 160);
        public static Color DarkAccent = Color.FromArgb(125, 70, 152);
        public static Color DarkInputBackground = Color.FromArgb(64, 68, 75);
        public static Color DarkListBackground = Color.FromArgb(40, 44, 52);

        public static Color LightBackground = Color.White;
        public static Color LightHeader = Color.FromArgb(245, 245, 245);
        public static Color LightText = Color.FromArgb(51, 51, 51);
        public static Color LightSubText = Color.FromArgb(85, 85, 85);
        public static Color LightAccent = Color.FromArgb(125, 70, 152);
        public static Color LightInputBackground = Color.White;
        public static Color LightListBackground = Color.White;

        public static Color LimeBackground = Color.FromArgb(20, 40, 20);
        public static Color LimeHeader = Color.FromArgb(15, 30, 15);
        public static Color LimeText = Color.FromArgb(220, 255, 200);
        public static Color LimeSubText = Color.FromArgb(150, 200, 150);
        public static Color LimeAccent = Color.FromArgb(128, 255, 0);
        public static Color LimeInputBackground = Color.FromArgb(30, 60, 30);
        public static Color LimeListBackground = Color.FromArgb(25, 50, 25);

        public static Color ClassicBackground = Color.FromArgb(192, 192, 192);
        public static Color ClassicHeader = Color.FromArgb(160, 160, 160);
        public static Color ClassicText = Color.Black;
        public static Color ClassicSubText = Color.FromArgb(64, 64, 64);
        public static Color ClassicAccent = Color.FromArgb(0, 84, 227);
        public static Color ClassicInputBackground = Color.White;
        public static Color ClassicListBackground = Color.White;

        public static Color Win32Background = Color.FromArgb(192, 192, 192);
        public static Color Win32Header = Color.FromArgb(128, 128, 128);
        public static Color Win32Text = Color.Black;
        public static Color Win32SubText = Color.FromArgb(64, 64, 64);
        public static Color Win32Accent = Color.FromArgb(192, 192, 192);
        public static Color Win32InputBackground = Color.White;
        public static Color Win32ListBackground = Color.White;

        public static void LoadConfig()
        {
            try
            {
                if (File.Exists(ConfigPath))
                {
                    string themeStr = File.ReadAllText(ConfigPath).Trim();
                    ThemeType parsed;
                    if (Enum.TryParse(themeStr, true, out parsed))
                        CurrentTheme = parsed;
                    else
                        CurrentTheme = ThemeType.Dark;
                }
                else
                {
                    CurrentTheme = ThemeType.Dark;
                    SaveConfig();
                }
            }
            catch
            {
                CurrentTheme = ThemeType.Dark;
            }
        }

        public static void SaveConfig()
        {
            try
            {
                File.WriteAllText(ConfigPath, CurrentTheme.ToString());
            }
            catch { }
        }

        public static void ApplyTheme(Form form, ThemeType theme)
        {
            CurrentTheme = theme;
            SaveConfig();

            if (theme == ThemeType.Win32Classic)
            {
                SetThemeAppProperties(0);
                EnableVisualStylesOff();
            }
            else
            {
                SetThemeAppProperties(STAP_ALLOW_NONCLIENT | STAP_ALLOW_CONTROLS | STAP_ALLOW_WEBCONTENT);
                EnableVisualStylesOn();
            }

            Color bg, header, text, subText, accent, inputBg, listBg;

            switch (theme)
            {
                case ThemeType.Light:
                    bg = LightBackground; header = LightHeader; text = LightText;
                    subText = LightSubText; accent = LightAccent; inputBg = LightInputBackground; listBg = LightListBackground;
                    break;
                case ThemeType.Lime:
                    bg = LimeBackground; header = LimeHeader; text = LimeText;
                    subText = LimeSubText; accent = LimeAccent; inputBg = LimeInputBackground; listBg = LimeListBackground;
                    break;
                case ThemeType.Classic:
                    bg = ClassicBackground; header = ClassicHeader; text = ClassicText;
                    subText = ClassicSubText; accent = ClassicAccent; inputBg = ClassicInputBackground; listBg = ClassicListBackground;
                    break;
                case ThemeType.Win32Classic:
                    bg = Win32Background; header = Win32Header; text = Win32Text;
                    subText = Win32SubText; accent = Win32Accent; inputBg = Win32InputBackground; listBg = Win32ListBackground;
                    break;
                default:
                    bg = DarkBackground; header = DarkHeader; text = DarkText;
                    subText = DarkSubText; accent = DarkAccent; inputBg = DarkInputBackground; listBg = DarkListBackground;
                    break;
            }

            form.BackColor = bg;
            form.ForeColor = text;

            foreach (Control control in form.Controls)
            {
                ApplyControlTheme(control, header, text, subText, accent, inputBg, listBg, theme);
            }

            if (theme == ThemeType.Win32Classic)
            {
                RecreateControls(form);
            }
        }

        private static void EnableVisualStylesOff()
        {
            try
            {
                Application.VisualStyleState = System.Windows.Forms.VisualStyles.VisualStyleState.NoneEnabled;
            }
            catch { }
        }

        private static void EnableVisualStylesOn()
        {
            try
            {
                Application.VisualStyleState = System.Windows.Forms.VisualStyles.VisualStyleState.ClientAndNonClientAreasEnabled;
            }
            catch { }
        }

        private static void RecreateControls(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                try
                {
                    if (control.Handle != IntPtr.Zero)
                    {
                        SetWindowTheme(control.Handle, "", "");
                    }
                }
                catch { }
                RecreateControls(control);
            }
        }

        private static void UpdateLogo(Control control, ThemeType theme)
        {
            PictureBox pic = control as PictureBox;
            if (pic != null && pic.Name.ToLower().Contains("logo"))
            {
                try
                {
                    if (theme == ThemeType.Dark || theme == ThemeType.Lime)
                        pic.Image = Resources.lightlogo;
                    else
                        pic.Image = Resources.darklogo;
                }
                catch { }
            }
        }

        private static void ApplyControlTheme(Control control, Color header, Color text, Color subText, Color accent, Color inputBg, Color listBg, ThemeType theme)
        {
            UpdateLogo(control, theme);

            Label lbl = control as Label;
            if (lbl != null)
            {
                lbl.ForeColor = lbl.Font.Bold ? text : subText;
                if (theme == ThemeType.Win32Classic)
                {
                    lbl.Font = new Font("MS Sans Serif", 8.25F, lbl.Font.Style);
                    lbl.BackColor = Color.Transparent;
                }
            }

            Button btn = control as Button;
            if (btn != null)
            {
                if (theme == ThemeType.Classic || theme == ThemeType.Win32Classic)
                {
                    btn.BackColor = theme == ThemeType.Win32Classic ? Color.FromArgb(192, 192, 192) : SystemColors.Control;
                    btn.ForeColor = Color.Black;
                    btn.FlatStyle = FlatStyle.Standard;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.UseVisualStyleBackColor = theme != ThemeType.Win32Classic;
                    if (theme == ThemeType.Win32Classic)
                    {
                        btn.Font = new Font("MS Sans Serif", 8.25F, FontStyle.Regular);
                    }
                }
                else
                {
                    btn.BackColor = accent;
                    btn.ForeColor = theme == ThemeType.Lime ? Color.FromArgb(20, 40, 20) : Color.White;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.UseVisualStyleBackColor = false;
                    btn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
            }

            Panel pnl = control as Panel;
            if (pnl != null)
            {
                pnl.BackColor = header;
            }

            LinkLabel link = control as LinkLabel;
            if (link != null)
            {
                link.LinkColor = accent;
                if (theme == ThemeType.Win32Classic)
                    link.Font = new Font("MS Sans Serif", 8.25F, FontStyle.Regular);
            }

            TextBox txt = control as TextBox;
            if (txt != null)
            {
                txt.BackColor = inputBg;
                txt.ForeColor = text;
                txt.BorderStyle = (theme == ThemeType.Classic || theme == ThemeType.Win32Classic) ? BorderStyle.Fixed3D : BorderStyle.FixedSingle;
                if (theme == ThemeType.Win32Classic)
                    txt.Font = new Font("MS Sans Serif", 8.25F, FontStyle.Regular);
            }

            ListBox lst = control as ListBox;
            if (lst != null)
            {
                lst.BackColor = listBg;
                lst.ForeColor = text;
                lst.BorderStyle = (theme == ThemeType.Classic || theme == ThemeType.Win32Classic) ? BorderStyle.Fixed3D : BorderStyle.None;
                if (theme == ThemeType.Win32Classic)
                    lst.Font = new Font("MS Sans Serif", 8.25F, FontStyle.Regular);
            }

            CheckBox chk = control as CheckBox;
            if (chk != null)
            {
                chk.ForeColor = text;
                chk.BackColor = Color.Transparent;
                chk.UseVisualStyleBackColor = false;
                chk.FlatStyle = FlatStyle.Standard;
                if (theme == ThemeType.Win32Classic)
                    chk.Font = new Font("MS Sans Serif", 8.25F, FontStyle.Regular);
            }

            RadioButton rb = control as RadioButton;
            if (rb != null)
            {
                rb.ForeColor = text;
                rb.BackColor = Color.Transparent;
                rb.UseVisualStyleBackColor = false;
                rb.FlatStyle = FlatStyle.Standard;
                if (theme == ThemeType.Win32Classic)
                    rb.Font = new Font("MS Sans Serif", 8.25F, FontStyle.Regular);
            }

            ComboBox cmb = control as ComboBox;
            if (cmb != null)
            {
                cmb.BackColor = inputBg;
                cmb.ForeColor = text;
                cmb.FlatStyle = (theme == ThemeType.Classic || theme == ThemeType.Win32Classic) ? FlatStyle.Standard : FlatStyle.Flat;
                if (theme == ThemeType.Win32Classic)
                    cmb.Font = new Font("MS Sans Serif", 8.25F, FontStyle.Regular);
            }

            foreach (Control child in control.Controls)
            {
                ApplyControlTheme(child, header, text, subText, accent, inputBg, listBg, theme);
            }
        }
    }
}