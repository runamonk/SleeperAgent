namespace zuulSleep
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            this.BtnSleep = new System.Windows.Forms.Button();
            this.textLog = new System.Windows.Forms.TextBox();
            this.textSeconds = new System.Windows.Forms.TextBox();
            this.textMins = new System.Windows.Forms.TextBox();
            this.BtnCheck = new System.Windows.Forms.Button();
            this.labelIdle = new System.Windows.Forms.Label();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.TrayMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuToggle = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSleep = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSep = new System.Windows.Forms.ToolStripSeparator();
            this.menuClose = new System.Windows.Forms.ToolStripMenuItem();
            this.rbOn = new System.Windows.Forms.RadioButton();
            this.rbOff = new System.Windows.Forms.RadioButton();
            this.BtnHide = new System.Windows.Forms.Button();
            this.BtnClose = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.TrayMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // BtnSleep
            // 
            this.BtnSleep.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.BtnSleep.Location = new System.Drawing.Point(240, 429);
            this.BtnSleep.Name = "BtnSleep";
            this.BtnSleep.Size = new System.Drawing.Size(75, 23);
            this.BtnSleep.TabIndex = 3;
            this.BtnSleep.Text = "Sleep";
            this.toolTip1.SetToolTip(this.BtnSleep, "Click to sleep now.");
            this.BtnSleep.UseVisualStyleBackColor = true;
            this.BtnSleep.Click += new System.EventHandler(this.BtnSleep_Click);
            // 
            // textLog
            // 
            this.textLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textLog.Location = new System.Drawing.Point(3, 2);
            this.textLog.Multiline = true;
            this.textLog.Name = "textLog";
            this.textLog.ReadOnly = true;
            this.textLog.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textLog.Size = new System.Drawing.Size(644, 410);
            this.textLog.TabIndex = 8;
            this.textLog.TabStop = false;
            // 
            // textSeconds
            // 
            this.textSeconds.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.textSeconds.Location = new System.Drawing.Point(579, 429);
            this.textSeconds.Name = "textSeconds";
            this.textSeconds.ReadOnly = true;
            this.textSeconds.Size = new System.Drawing.Size(25, 20);
            this.textSeconds.TabIndex = 2;
            this.textSeconds.TabStop = false;
            // 
            // textMins
            // 
            this.textMins.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.textMins.Location = new System.Drawing.Point(610, 429);
            this.textMins.Name = "textMins";
            this.textMins.ReadOnly = true;
            this.textMins.Size = new System.Drawing.Size(25, 20);
            this.textMins.TabIndex = 3;
            this.textMins.TabStop = false;
            // 
            // BtnCheck
            // 
            this.BtnCheck.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.BtnCheck.Location = new System.Drawing.Point(162, 429);
            this.BtnCheck.Name = "BtnCheck";
            this.BtnCheck.Size = new System.Drawing.Size(75, 23);
            this.BtnCheck.TabIndex = 2;
            this.BtnCheck.Text = "Check";
            this.toolTip1.SetToolTip(this.BtnCheck, "Click to issue powercfg /requests command.");
            this.BtnCheck.UseVisualStyleBackColor = true;
            this.BtnCheck.Click += new System.EventHandler(this.BtnCheck_Click);
            // 
            // labelIdle
            // 
            this.labelIdle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelIdle.AutoSize = true;
            this.labelIdle.Location = new System.Drawing.Point(457, 433);
            this.labelIdle.Name = "labelIdle";
            this.labelIdle.Size = new System.Drawing.Size(114, 13);
            this.labelIdle.TabIndex = 5;
            this.labelIdle.Text = "Idle seconds / minutes";
            this.labelIdle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.ContextMenuStrip = this.TrayMenu;
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "zuul Sleep";
            this.notifyIcon1.Visible = true;
            this.notifyIcon1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.notifyIcon1_MouseDoubleClick);
            // 
            // TrayMenu
            // 
            this.TrayMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuToggle,
            this.menuSleep,
            this.menuSep,
            this.menuClose});
            this.TrayMenu.Name = "contextMenuStrip1";
            this.TrayMenu.Size = new System.Drawing.Size(151, 76);
            // 
            // menuToggle
            // 
            this.menuToggle.Name = "menuToggle";
            this.menuToggle.Size = new System.Drawing.Size(150, 22);
            this.menuToggle.Text = "Toggle On/Off";
            this.menuToggle.Click += new System.EventHandler(this.menuToggle_Click);
            // 
            // menuSleep
            // 
            this.menuSleep.Name = "menuSleep";
            this.menuSleep.Size = new System.Drawing.Size(150, 22);
            this.menuSleep.Text = "Sleep";
            this.menuSleep.Click += new System.EventHandler(this.menuSleep_Click);
            // 
            // menuSep
            // 
            this.menuSep.Name = "menuSep";
            this.menuSep.Size = new System.Drawing.Size(147, 6);
            // 
            // menuClose
            // 
            this.menuClose.Name = "menuClose";
            this.menuClose.Size = new System.Drawing.Size(150, 22);
            this.menuClose.Text = "Close";
            this.menuClose.Click += new System.EventHandler(this.menuClose_Click);
            // 
            // rbOn
            // 
            this.rbOn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.rbOn.AutoSize = true;
            this.rbOn.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.rbOn.Location = new System.Drawing.Point(323, 432);
            this.rbOn.Name = "rbOn";
            this.rbOn.Size = new System.Drawing.Size(39, 17);
            this.rbOn.TabIndex = 4;
            this.rbOn.TabStop = true;
            this.rbOn.Text = "On";
            this.rbOn.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.toolTip1.SetToolTip(this.rbOn, "Click to enable idle timer.");
            this.rbOn.UseVisualStyleBackColor = true;
            // 
            // rbOff
            // 
            this.rbOff.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.rbOff.AutoSize = true;
            this.rbOff.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.rbOff.Location = new System.Drawing.Point(368, 432);
            this.rbOff.Name = "rbOff";
            this.rbOff.Size = new System.Drawing.Size(39, 17);
            this.rbOff.TabIndex = 5;
            this.rbOff.TabStop = true;
            this.rbOff.Text = "Off";
            this.toolTip1.SetToolTip(this.rbOff, "Click to disable idle timer.");
            this.rbOff.UseVisualStyleBackColor = true;
            // 
            // BtnHide
            // 
            this.BtnHide.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.BtnHide.Location = new System.Drawing.Point(6, 429);
            this.BtnHide.Name = "BtnHide";
            this.BtnHide.Size = new System.Drawing.Size(75, 23);
            this.BtnHide.TabIndex = 0;
            this.BtnHide.Text = "Hide";
            this.toolTip1.SetToolTip(this.BtnHide, "Click to hide zuulSleep.");
            this.BtnHide.UseVisualStyleBackColor = true;
            this.BtnHide.Click += new System.EventHandler(this.BtnHide_Click);
            // 
            // BtnClose
            // 
            this.BtnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.BtnClose.Location = new System.Drawing.Point(84, 429);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Size = new System.Drawing.Size(75, 23);
            this.BtnClose.TabIndex = 1;
            this.BtnClose.Text = "Close";
            this.toolTip1.SetToolTip(this.BtnClose, "Click to close zuulSleep.");
            this.BtnClose.UseVisualStyleBackColor = true;
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(649, 461);
            this.ControlBox = false;
            this.Controls.Add(this.BtnClose);
            this.Controls.Add(this.BtnHide);
            this.Controls.Add(this.rbOff);
            this.Controls.Add(this.rbOn);
            this.Controls.Add(this.labelIdle);
            this.Controls.Add(this.BtnCheck);
            this.Controls.Add(this.textMins);
            this.Controls.Add(this.textSeconds);
            this.Controls.Add(this.textLog);
            this.Controls.Add(this.BtnSleep);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(500, 300);
            this.Name = "FormMain";
            this.Opacity = 0D;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "zuul Sleep";
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormMain_KeyDown);
            this.TrayMenu.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnSleep;
        private System.Windows.Forms.TextBox textLog;
        private System.Windows.Forms.TextBox textSeconds;
        private System.Windows.Forms.TextBox textMins;
        private System.Windows.Forms.Button BtnCheck;
        private System.Windows.Forms.Label labelIdle;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.RadioButton rbOn;
        private System.Windows.Forms.RadioButton rbOff;
        private System.Windows.Forms.Button BtnHide;
        private System.Windows.Forms.Button BtnClose;
        private System.Windows.Forms.ContextMenuStrip TrayMenu;
        private System.Windows.Forms.ToolStripMenuItem menuToggle;
        private System.Windows.Forms.ToolStripSeparator menuSep;
        private System.Windows.Forms.ToolStripMenuItem menuClose;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ToolStripMenuItem menuSleep;
    }
}

