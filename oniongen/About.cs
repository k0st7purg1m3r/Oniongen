using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace oniongen
{
    public partial class About : Form
    {
        public About()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            themesconfig.LoadConfig();
            themesconfig.ApplyTheme(this, themesconfig.CurrentTheme);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://www.torproject.org",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
            }
        }
    }
}