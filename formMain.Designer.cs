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
            this.rbOn = new System.Windows.Forms.RadioButton();
            this.rbOff = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // BtnSleep
            // 
            this.BtnSleep.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.BtnSleep.Location = new System.Drawing.Point(93, 429);
            this.BtnSleep.Name = "BtnSleep";
            this.BtnSleep.Size = new System.Drawing.Size(75, 23);
            this.BtnSleep.TabIndex = 1;
            this.BtnSleep.Text = "Sleep";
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
            this.textLog.Size = new System.Drawing.Size(579, 410);
            this.textLog.TabIndex = 1;
            this.textLog.TabStop = false;
            // 
            // textSeconds
            // 
            this.textSeconds.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.textSeconds.Location = new System.Drawing.Point(514, 429);
            this.textSeconds.Name = "textSeconds";
            this.textSeconds.ReadOnly = true;
            this.textSeconds.Size = new System.Drawing.Size(25, 20);
            this.textSeconds.TabIndex = 2;
            this.textSeconds.TabStop = false;
            // 
            // textMins
            // 
            this.textMins.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.textMins.Location = new System.Drawing.Point(545, 429);
            this.textMins.Name = "textMins";
            this.textMins.ReadOnly = true;
            this.textMins.Size = new System.Drawing.Size(25, 20);
            this.textMins.TabIndex = 3;
            this.textMins.TabStop = false;
            // 
            // BtnCheck
            // 
            this.BtnCheck.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.BtnCheck.Location = new System.Drawing.Point(12, 429);
            this.BtnCheck.Name = "BtnCheck";
            this.BtnCheck.Size = new System.Drawing.Size(75, 23);
            this.BtnCheck.TabIndex = 0;
            this.BtnCheck.Text = "Check";
            this.BtnCheck.UseVisualStyleBackColor = true;
            this.BtnCheck.Click += new System.EventHandler(this.BtnCheck_Click);
            // 
            // labelIdle
            // 
            this.labelIdle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelIdle.AutoSize = true;
            this.labelIdle.Location = new System.Drawing.Point(392, 433);
            this.labelIdle.Name = "labelIdle";
            this.labelIdle.Size = new System.Drawing.Size(114, 13);
            this.labelIdle.TabIndex = 5;
            this.labelIdle.Text = "Idle seconds / minutes";
            this.labelIdle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "zuul Sleep";
            this.notifyIcon1.Visible = true;
            this.notifyIcon1.Click += new System.EventHandler(this.notifyIcon1_Click);
            // 
            // rbOn
            // 
            this.rbOn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.rbOn.AutoSize = true;
            this.rbOn.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.rbOn.Location = new System.Drawing.Point(184, 432);
            this.rbOn.Name = "rbOn";
            this.rbOn.Size = new System.Drawing.Size(39, 17);
            this.rbOn.TabIndex = 6;
            this.rbOn.TabStop = true;
            this.rbOn.Text = "On";
            this.rbOn.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.rbOn.UseVisualStyleBackColor = true;
            // 
            // rbOff
            // 
            this.rbOff.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.rbOff.AutoSize = true;
            this.rbOff.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.rbOff.Location = new System.Drawing.Point(229, 432);
            this.rbOff.Name = "rbOff";
            this.rbOff.Size = new System.Drawing.Size(39, 17);
            this.rbOff.TabIndex = 7;
            this.rbOff.TabStop = true;
            this.rbOff.Text = "Off";
            this.rbOff.UseVisualStyleBackColor = true;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 461);
            this.Controls.Add(this.rbOff);
            this.Controls.Add(this.rbOn);
            this.Controls.Add(this.labelIdle);
            this.Controls.Add(this.BtnCheck);
            this.Controls.Add(this.textMins);
            this.Controls.Add(this.textSeconds);
            this.Controls.Add(this.textLog);
            this.Controls.Add(this.BtnSleep);
            this.MinimumSize = new System.Drawing.Size(500, 300);
            this.Name = "FormMain";
            this.Opacity = 0D;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "zuul Sleep";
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
    }
}

