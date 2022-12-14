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
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.TrayMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuToggle = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSleep = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSep = new System.Windows.Forms.ToolStripSeparator();
            this.menuClose = new System.Windows.Forms.ToolStripMenuItem();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.BtnClose = new System.Windows.Forms.Button();
            this.BtnHide = new System.Windows.Forms.Button();
            this.rbOff = new System.Windows.Forms.RadioButton();
            this.rbOn = new System.Windows.Forms.RadioButton();
            this.labelIdle = new System.Windows.Forms.Label();
            this.BtnCheck = new System.Windows.Forms.Button();
            this.textMins = new System.Windows.Forms.TextBox();
            this.textSeconds = new System.Windows.Forms.TextBox();
            this.BtnSleep = new System.Windows.Forms.Button();
            this.textLog = new System.Windows.Forms.TextBox();
            this.TrayMenu.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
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
            // panel1
            // 
            this.panel1.Controls.Add(this.BtnClose);
            this.panel1.Controls.Add(this.BtnHide);
            this.panel1.Controls.Add(this.rbOff);
            this.panel1.Controls.Add(this.rbOn);
            this.panel1.Controls.Add(this.labelIdle);
            this.panel1.Controls.Add(this.BtnCheck);
            this.panel1.Controls.Add(this.textMins);
            this.panel1.Controls.Add(this.textSeconds);
            this.panel1.Controls.Add(this.BtnSleep);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(649, 40);
            this.panel1.TabIndex = 9;
            // 
            // BtnClose
            // 
            this.BtnClose.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.BtnClose.Location = new System.Drawing.Point(88, 9);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Size = new System.Drawing.Size(75, 23);
            this.BtnClose.TabIndex = 7;
            this.BtnClose.Text = "Close";
            this.toolTip1.SetToolTip(this.BtnClose, "Click to close zuulSleep.");
            this.BtnClose.UseVisualStyleBackColor = true;
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // BtnHide
            // 
            this.BtnHide.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.BtnHide.Location = new System.Drawing.Point(10, 9);
            this.BtnHide.Name = "BtnHide";
            this.BtnHide.Size = new System.Drawing.Size(75, 23);
            this.BtnHide.TabIndex = 6;
            this.BtnHide.Text = "Hide";
            this.toolTip1.SetToolTip(this.BtnHide, "Click to hide zuulSleep.");
            this.BtnHide.UseVisualStyleBackColor = true;
            this.BtnHide.Click += new System.EventHandler(this.BtnHide_Click);
            // 
            // rbOff
            // 
            this.rbOff.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rbOff.AutoSize = true;
            this.rbOff.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.rbOff.Location = new System.Drawing.Point(372, 12);
            this.rbOff.Name = "rbOff";
            this.rbOff.Size = new System.Drawing.Size(39, 17);
            this.rbOff.TabIndex = 13;
            this.rbOff.TabStop = true;
            this.rbOff.Text = "Off";
            this.toolTip1.SetToolTip(this.rbOff, "Click to disable idle timer.");
            this.rbOff.UseVisualStyleBackColor = true;
            // 
            // rbOn
            // 
            this.rbOn.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rbOn.AutoSize = true;
            this.rbOn.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.rbOn.Location = new System.Drawing.Point(327, 12);
            this.rbOn.Name = "rbOn";
            this.rbOn.Size = new System.Drawing.Size(39, 17);
            this.rbOn.TabIndex = 12;
            this.rbOn.TabStop = true;
            this.rbOn.Text = "On";
            this.rbOn.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.toolTip1.SetToolTip(this.rbOn, "Click to enable idle timer.");
            this.rbOn.UseVisualStyleBackColor = true;
            // 
            // labelIdle
            // 
            this.labelIdle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.labelIdle.AutoSize = true;
            this.labelIdle.Location = new System.Drawing.Point(461, 13);
            this.labelIdle.Name = "labelIdle";
            this.labelIdle.Size = new System.Drawing.Size(114, 13);
            this.labelIdle.TabIndex = 14;
            this.labelIdle.Text = "Idle seconds / minutes";
            this.labelIdle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // BtnCheck
            // 
            this.BtnCheck.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.BtnCheck.Location = new System.Drawing.Point(166, 9);
            this.BtnCheck.Name = "BtnCheck";
            this.BtnCheck.Size = new System.Drawing.Size(75, 23);
            this.BtnCheck.TabIndex = 8;
            this.BtnCheck.Text = "Check";
            this.toolTip1.SetToolTip(this.BtnCheck, "Click to issue powercfg /requests command.");
            this.BtnCheck.UseVisualStyleBackColor = true;
            this.BtnCheck.Click += new System.EventHandler(this.BtnCheck_Click);
            // 
            // textMins
            // 
            this.textMins.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textMins.Location = new System.Drawing.Point(614, 9);
            this.textMins.Name = "textMins";
            this.textMins.ReadOnly = true;
            this.textMins.Size = new System.Drawing.Size(25, 20);
            this.textMins.TabIndex = 10;
            this.textMins.TabStop = false;
            // 
            // textSeconds
            // 
            this.textSeconds.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textSeconds.Location = new System.Drawing.Point(583, 9);
            this.textSeconds.Name = "textSeconds";
            this.textSeconds.ReadOnly = true;
            this.textSeconds.Size = new System.Drawing.Size(25, 20);
            this.textSeconds.TabIndex = 9;
            this.textSeconds.TabStop = false;
            // 
            // BtnSleep
            // 
            this.BtnSleep.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.BtnSleep.Location = new System.Drawing.Point(244, 9);
            this.BtnSleep.Name = "BtnSleep";
            this.BtnSleep.Size = new System.Drawing.Size(75, 23);
            this.BtnSleep.TabIndex = 11;
            this.BtnSleep.Text = "Sleep";
            this.toolTip1.SetToolTip(this.BtnSleep, "Click to sleep now.");
            this.BtnSleep.UseVisualStyleBackColor = true;
            this.BtnSleep.Click += new System.EventHandler(this.BtnSleep_Click);
            // 
            // textLog
            // 
            this.textLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textLog.Location = new System.Drawing.Point(0, 40);
            this.textLog.Multiline = true;
            this.textLog.Name = "textLog";
            this.textLog.ReadOnly = true;
            this.textLog.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textLog.Size = new System.Drawing.Size(649, 421);
            this.textLog.TabIndex = 10;
            this.textLog.TabStop = false;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(649, 461);
            this.ControlBox = false;
            this.Controls.Add(this.textLog);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(500, 300);
            this.Name = "FormMain";
            this.Opacity = 0D;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "zuul Sleep";
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.Shown += new System.EventHandler(this.FormMain_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormMain_KeyDown);
            this.Resize += new System.EventHandler(this.FormMain_Resize);
            this.TrayMenu.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.ContextMenuStrip TrayMenu;
        private System.Windows.Forms.ToolStripMenuItem menuToggle;
        private System.Windows.Forms.ToolStripSeparator menuSep;
        private System.Windows.Forms.ToolStripMenuItem menuClose;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ToolStripMenuItem menuSleep;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button BtnClose;
        private System.Windows.Forms.Button BtnHide;
        private System.Windows.Forms.RadioButton rbOff;
        private System.Windows.Forms.RadioButton rbOn;
        private System.Windows.Forms.Label labelIdle;
        private System.Windows.Forms.Button BtnCheck;
        private System.Windows.Forms.TextBox textMins;
        private System.Windows.Forms.TextBox textSeconds;
        private System.Windows.Forms.Button BtnSleep;
        private System.Windows.Forms.TextBox textLog;
    }
}

