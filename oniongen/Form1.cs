using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace oniongen
{
    public partial class Form1 : Form
    {
        private static readonly string Base32Chars = "abcdefghijklmnopqrstuvwxyz234567";
        private static readonly Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            themesconfig.LoadConfig();
            themesconfig.ApplyTheme(this, themesconfig.CurrentTheme);
        }

        private void genbutton_Click(object sender, EventArgs e)
        {
            try
            {
                int count = int.Parse(howmany.Text);
                if (count <= 0 || count > 10000)
                    return;

                domainslistbox.Items.Clear();
                bool useRandom = unname.Checked;
                string customName = namedomain.Text.ToLower().Trim();
                bool i2pMode = checkBox1.Checked;

                for (int i = 0; i < count; i++)
                {
                    string address;
                    if (i2pMode)
                    {
                        address = useRandom
                            ? GenerateRandomString(52) + ".b32.i2p"
                            : GenerateNamedI2PAddress(customName) + ".b32.i2p";
                    }
                    else
                    {
                        address = useRandom
                            ? GenerateRandomString(55) + "d.onion"
                            : GenerateNamedAddress(customName) + ".onion";
                    }
                    domainslistbox.Items.Add(address);
                }
            }
            catch { }
        }

        private string GenerateNamedI2PAddress(string name)
        {
            string cleanName = new string(name.Where(c => Base32Chars.Contains(c)).ToArray());
            if (string.IsNullOrEmpty(cleanName))
                cleanName = "test";
            if (cleanName.Length > 52)
                cleanName = cleanName.Substring(0, 52);
            int remaining = 52 - cleanName.Length;
            return cleanName + GenerateRandomString(remaining);
        }

        private string GenerateRandomString(int length)
        {
            char[] buffer = new char[length];
            for (int i = 0; i < length; i++)
            {
                buffer[i] = Base32Chars[rnd.Next(Base32Chars.Length)];
            }
            return new string(buffer);
        }

        private string GenerateNamedAddress(string name)
        {
            string cleanName = new string(name.Where(c => Base32Chars.Contains(c)).ToArray());

            if (string.IsNullOrEmpty(cleanName))
                cleanName = "test";

            if (cleanName.Length > 55)
                cleanName = cleanName.Substring(0, 55);

            int remaining = 55 - cleanName.Length;
            return cleanName + GenerateRandomString(remaining) + "d";
        }

        private void copybtn_Click(object sender, EventArgs e)
        {
            if (domainslistbox.Items.Count > 0)
            {
                StringBuilder sb = new StringBuilder();
                foreach (var item in domainslistbox.Items)
                {
                    sb.AppendLine(item.ToString());
                }
                Clipboard.SetText(sb.ToString());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            About secondForm = new About();
            secondForm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            settings configForm = new settings();
            configForm.ShowDialog();
        }
    }
}