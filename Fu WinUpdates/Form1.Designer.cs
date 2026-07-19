namespace Fu_WinUpdates
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            dreamForm1 = new ReaLTaiizor.Forms.DreamForm();
            spaceClose1 = new ReaLTaiizor.Controls.SpaceClose();
            foreverButton2 = new ReaLTaiizor.Controls.ForeverButton();
            foreverButton1 = new ReaLTaiizor.Controls.ForeverButton();
            foreverLabel1 = new ReaLTaiizor.Controls.ForeverLabel();
            foreverToggle1 = new ReaLTaiizor.Controls.ForeverToggle();
            dreamForm1.SuspendLayout();
            SuspendLayout();
            // 
            // dreamForm1
            // 
            dreamForm1.ColorA = Color.FromArgb(40, 218, 255);
            dreamForm1.ColorB = Color.FromArgb(63, 63, 63);
            dreamForm1.ColorC = Color.FromArgb(41, 41, 41);
            dreamForm1.ColorD = Color.FromArgb(27, 27, 27);
            dreamForm1.ColorE = Color.FromArgb(0, 0, 0, 0);
            dreamForm1.ColorF = Color.FromArgb(25, 255, 255, 255);
            dreamForm1.Controls.Add(spaceClose1);
            dreamForm1.Controls.Add(foreverButton2);
            dreamForm1.Controls.Add(foreverButton1);
            dreamForm1.Controls.Add(foreverLabel1);
            dreamForm1.Controls.Add(foreverToggle1);
            dreamForm1.Dock = DockStyle.Fill;
            dreamForm1.Location = new Point(0, 0);
            dreamForm1.Name = "dreamForm1";
            dreamForm1.Size = new Size(200, 100);
            dreamForm1.TabIndex = 0;
            dreamForm1.TabStop = false;
            dreamForm1.Text = "F*CK WinUpdates";
            dreamForm1.TitleAlign = HorizontalAlignment.Center;
            dreamForm1.TitleHeight = 25;
            // 
            // spaceClose1
            // 
            spaceClose1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            spaceClose1.Customization = "DQ/S/xhh8/8yMjL/Kioq/x5/9/8ND9L//v7+/yMjI/8qKir/";
            spaceClose1.DefaultAnchor = true;
            spaceClose1.DefaultLocation = true;
            spaceClose1.Font = new Font("Verdana", 8F);
            spaceClose1.Image = null;
            spaceClose1.Location = new Point(174, 3);
            spaceClose1.Name = "spaceClose1";
            spaceClose1.NoRounding = true;
            spaceClose1.Size = new Size(23, 21);
            spaceClose1.TabIndex = 8;
            spaceClose1.Text = "x";
            spaceClose1.Transparent = false;
            // 
            // foreverButton2
            // 
            foreverButton2.BackColor = Color.Transparent;
            foreverButton2.BaseColor = Color.FromArgb(35, 168, 109);
            foreverButton2.Font = new Font("Segoe UI", 12F);
            foreverButton2.Location = new Point(162, 33);
            foreverButton2.Name = "foreverButton2";
            foreverButton2.Rounded = true;
            foreverButton2.Size = new Size(28, 33);
            foreverButton2.TabIndex = 7;
            foreverButton2.Text = "?";
            foreverButton2.TextColor = Color.FromArgb(243, 243, 243);
            foreverButton2.Click += foreverButton2_Click;
            // 
            // foreverButton1
            // 
            foreverButton1.BackColor = Color.Transparent;
            foreverButton1.BaseColor = Color.FromArgb(255, 128, 128);
            foreverButton1.Enabled = false;
            foreverButton1.Font = new Font("Segoe UI", 12F);
            foreverButton1.Location = new Point(94, 33);
            foreverButton1.Name = "foreverButton1";
            foreverButton1.Rounded = true;
            foreverButton1.Size = new Size(62, 33);
            foreverButton1.TabIndex = 6;
            foreverButton1.Text = "Reboot";
            foreverButton1.TextColor = Color.FromArgb(243, 243, 243);
            foreverButton1.Click += foreverButton1_Click;
            // 
            // foreverLabel1
            // 
            foreverLabel1.AutoSize = true;
            foreverLabel1.BackColor = Color.Transparent;
            foreverLabel1.Font = new Font("Segoe UI", 8F);
            foreverLabel1.ForeColor = Color.LightGray;
            foreverLabel1.Location = new Point(12, 78);
            foreverLabel1.Name = "foreverLabel1";
            foreverLabel1.Size = new Size(178, 13);
            foreverLabel1.TabIndex = 5;
            foreverLabel1.Text = "Exclude Drivers from WinUpdates";
            // 
            // foreverToggle1
            // 
            foreverToggle1.BackColor = Color.Transparent;
            foreverToggle1.BaseColor = Color.FromArgb(35, 168, 109);
            foreverToggle1.BaseColorRed = Color.FromArgb(220, 85, 96);
            foreverToggle1.BGColor = Color.FromArgb(84, 85, 86);
            foreverToggle1.Checked = false;
            foreverToggle1.Font = new Font("Segoe UI", 10F);
            foreverToggle1.Location = new Point(12, 33);
            foreverToggle1.Name = "foreverToggle1";
            foreverToggle1.Options = ReaLTaiizor.Controls.ForeverToggle._Options.Style1;
            foreverToggle1.Size = new Size(76, 33);
            foreverToggle1.TabIndex = 4;
            foreverToggle1.Text = "foreverToggle1";
            foreverToggle1.TextColor = Color.FromArgb(243, 243, 243);
            foreverToggle1.ToggleColor = Color.FromArgb(45, 47, 49);
            foreverToggle1.CheckedChanged += foreverToggle1_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(200, 100);
            ControlBox = false;
            Controls.Add(dreamForm1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(2560, 1392);
            MinimizeBox = false;
            MinimumSize = new Size(126, 50);
            Name = "Form1";
            ShowIcon = false;
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Exclude Drivers from WinUpdates";
            TransparencyKey = Color.Fuchsia;
            FormClosed += spaceClose1_Click;
            dreamForm1.ResumeLayout(false);
            dreamForm1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Forms.DreamForm dreamForm1;
        private ReaLTaiizor.Controls.ForeverToggle foreverToggle1;
        private ReaLTaiizor.Controls.ForeverLabel foreverLabel1;
        private ReaLTaiizor.Controls.ForeverButton foreverButton1;
        private ReaLTaiizor.Controls.ForeverButton foreverButton2;
        private ReaLTaiizor.Controls.SpaceClose spaceClose1;
    }
}
