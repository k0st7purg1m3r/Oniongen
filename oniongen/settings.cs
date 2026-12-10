using System;
using System.Windows.Forms;

namespace oniongen
{
    public partial class settings : Form
    {
        private bool isInitializing = false;
        private Timer saveTimer;
        private int countdown = 5;

        public settings()
        {
            InitializeComponent();

            saveTimer = new Timer();
            saveTimer.Interval = 1000;
            saveTimer.Tick += new EventHandler(saveTimer_Tick);
        }

        private void settings_Load(object sender, EventArgs e)
        {
            isInitializing = true;

            switch (themesconfig.CurrentTheme)
            {
                case ThemeType.Dark: cmbTheme.SelectedIndex = 1; break;
                case ThemeType.Lime: cmbTheme.SelectedIndex = 2; break;
                case ThemeType.Classic: cmbTheme.SelectedIndex = 3; break;
                case ThemeType.Win32Classic: cmbTheme.SelectedIndex = 4; break;
                default: cmbTheme.SelectedIndex = 0; break;
            }

            themesconfig.ApplyTheme(this, themesconfig.CurrentTheme);

            isInitializing = false;
        }

        private void cmbTheme_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;

            saveTimer.Stop();
            countdown = 5;
            lblLink.Text = "Saving in " + countdown + "...";
            saveTimer.Start();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            saveTimer.Stop();
            ApplySelectedTheme();
            lblLink.Text = "Theme applied!";
        }

        private void saveTimer_Tick(object sender, EventArgs e)
        {
            countdown--;

            if (countdown > 0)
            {
                lblLink.Text = "Saving in " + countdown + "...";
            }
            else
            {
                saveTimer.Stop();
                ApplySelectedTheme();
                lblLink.Text = "Settings saved automatically";
            }
        }

        private void ApplySelectedTheme()
        {
            ThemeType selectedTheme = ThemeType.Light;

            if (cmbTheme.SelectedIndex == 1) selectedTheme = ThemeType.Dark;
            else if (cmbTheme.SelectedIndex == 2) selectedTheme = ThemeType.Lime;
            else if (cmbTheme.SelectedIndex == 3) selectedTheme = ThemeType.Classic;
            else if (cmbTheme.SelectedIndex == 4) selectedTheme = ThemeType.Win32Classic;

            foreach (Form openForm in Application.OpenForms)
            {
                themesconfig.ApplyTheme(openForm, selectedTheme);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            saveTimer.Stop();
            saveTimer.Dispose();
            base.OnFormClosing(e);
        }
    }
}