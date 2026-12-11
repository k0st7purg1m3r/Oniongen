namespace oniongen
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.logo = new System.Windows.Forms.PictureBox();
            this.domainslistbox = new System.Windows.Forms.ListBox();
            this.genbutton = new System.Windows.Forms.Button();
            this.namedomain = new System.Windows.Forms.TextBox();
            this.unname = new System.Windows.Forms.CheckBox();
            this.copybtn = new System.Windows.Forms.Button();
            this.howmany = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(98)))), ((int)(((byte)(167)))));
            this.pnlHeader.Controls.Add(this.logo);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(747, 47);
            this.pnlHeader.TabIndex = 0;
            // 
            // logo
            // 
            this.logo.BackColor = System.Drawing.Color.Transparent;
            this.logo.Location = new System.Drawing.Point(12, 5);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(96, 39);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.logo.TabIndex = 0;
            this.logo.TabStop = false;
            // 
            // domainslistbox
            // 
            this.domainslistbox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.domainslistbox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.domainslistbox.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.domainslistbox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.domainslistbox.FormattingEnabled = true;
            this.domainslistbox.ItemHeight = 15;
            this.domainslistbox.Location = new System.Drawing.Point(12, 160);
            this.domainslistbox.Name = "domainslistbox";
            this.domainslistbox.Size = new System.Drawing.Size(723, 150);
            this.domainslistbox.TabIndex = 1;
            // 
            // genbutton
            // 
            this.genbutton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(70)))), ((int)(((byte)(152)))));
            this.genbutton.FlatAppearance.BorderSize = 0;
            this.genbutton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.genbutton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.genbutton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.genbutton.Location = new System.Drawing.Point(557, 340);
            this.genbutton.Name = "genbutton";
            this.genbutton.Size = new System.Drawing.Size(178, 40);
            this.genbutton.TabIndex = 2;
            this.genbutton.Text = "Generate";
            this.genbutton.UseVisualStyleBackColor = false;
            this.genbutton.Click += new System.EventHandler(this.genbutton_Click);
            // 
            // namedomain
            // 
            this.namedomain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(68)))), ((int)(((byte)(75)))));
            this.namedomain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.namedomain.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.namedomain.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.namedomain.Location = new System.Drawing.Point(90, 340);
            this.namedomain.Name = "namedomain";
            this.namedomain.Size = new System.Drawing.Size(260, 25);
            this.namedomain.TabIndex = 3;
            this.namedomain.Text = "darkweeb";
            // 
            // unname
            // 
            this.unname.AutoSize = true;
            this.unname.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.unname.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.unname.Location = new System.Drawing.Point(12, 400);
            this.unname.Name = "unname";
            this.unname.Size = new System.Drawing.Size(160, 19);
            this.unname.TabIndex = 4;
            this.unname.Text = "Random (ignoring name)";
            this.unname.UseVisualStyleBackColor = true;
            // 
            // copybtn
            // 
            this.copybtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(70)))), ((int)(((byte)(152)))));
            this.copybtn.FlatAppearance.BorderSize = 0;
            this.copybtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.copybtn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.copybtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.copybtn.Location = new System.Drawing.Point(373, 340);
            this.copybtn.Name = "copybtn";
            this.copybtn.Size = new System.Drawing.Size(178, 40);
            this.copybtn.TabIndex = 5;
            this.copybtn.Text = "Copy Domains";
            this.copybtn.UseVisualStyleBackColor = false;
            this.copybtn.Click += new System.EventHandler(this.copybtn_Click);
            // 
            // howmany
            // 
            this.howmany.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(68)))), ((int)(((byte)(75)))));
            this.howmany.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.howmany.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.howmany.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.howmany.Location = new System.Drawing.Point(90, 370);
            this.howmany.Name = "howmany";
            this.howmany.Size = new System.Drawing.Size(260, 25);
            this.howmany.TabIndex = 6;
            this.howmany.Text = "10";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.label1.Location = new System.Drawing.Point(12, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(723, 100);
            this.label1.TabIndex = 7;
            this.label1.Text = "Made by kosty (DC : RPKOSTY)\r\nUse this program for RP domains and etc.\r\nThis does" +
                "n\'t generate real domains, don\'t be dumb.";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.label2.Location = new System.Drawing.Point(12, 340);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 25);
            this.label2.TabIndex = 8;
            this.label2.Text = "Name";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.label3.Location = new System.Drawing.Point(12, 370);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 25);
            this.label3.TabIndex = 9;
            this.label3.Text = "Amount";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(68)))), ((int)(((byte)(75)))));
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.button1.Location = new System.Drawing.Point(373, 390);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(178, 30);
            this.button1.TabIndex = 11;
            this.button1.Text = "About";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(70)))), ((int)(((byte)(152)))));
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.button2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.button2.Location = new System.Drawing.Point(557, 390);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(178, 30);
            this.button2.TabIndex = 12;
            this.button2.Text = "Configure";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.checkBox1.Location = new System.Drawing.Point(178, 400);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(94, 19);
            this.checkBox1.TabIndex = 13;
            this.checkBox1.Text = "I2P (.b32.i2p)";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(58)))), ((int)(((byte)(65)))));
            this.ClientSize = new System.Drawing.Size(747, 431);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.howmany);
            this.Controls.Add(this.copybtn);
            this.Controls.Add(this.unname);
            this.Controls.Add(this.namedomain);
            this.Controls.Add(this.genbutton);
            this.Controls.Add(this.domainslistbox);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OnionGen";
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox logo;
        private System.Windows.Forms.ListBox domainslistbox;
        private System.Windows.Forms.Button genbutton;
        private System.Windows.Forms.TextBox namedomain;
        private System.Windows.Forms.CheckBox unname;
        private System.Windows.Forms.Button copybtn;
        private System.Windows.Forms.TextBox howmany;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.CheckBox checkBox1;
    }
}