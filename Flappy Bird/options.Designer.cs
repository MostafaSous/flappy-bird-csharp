namespace Flappy_Bird
{
    partial class options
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(options));
            this.optionMenu = new System.Windows.Forms.Panel();
            this.buttonSound = new System.Windows.Forms.PictureBox();
            this.trackBar1 = new System.Windows.Forms.TrackBar();
            this.optionMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.buttonSound)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).BeginInit();
            this.SuspendLayout();
            // 
            // optionMenu
            // 
            this.optionMenu.BackgroundImage = global::Flappy_Bird.Properties.Resources.option_menu;
            this.optionMenu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.optionMenu.Controls.Add(this.buttonSound);
            this.optionMenu.Controls.Add(this.trackBar1);
            this.optionMenu.Location = new System.Drawing.Point(75, 38);
            this.optionMenu.Name = "optionMenu";
            this.optionMenu.Size = new System.Drawing.Size(333, 331);
            this.optionMenu.TabIndex = 0;
            // 
            // buttonSound
            // 
            this.buttonSound.Image = global::Flappy_Bird.Properties.Resources.sound_on;
            this.buttonSound.Location = new System.Drawing.Point(97, 170);
            this.buttonSound.Name = "buttonSound";
            this.buttonSound.Size = new System.Drawing.Size(133, 97);
            this.buttonSound.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.buttonSound.TabIndex = 1;
            this.buttonSound.TabStop = false;
            this.buttonSound.Click += new System.EventHandler(this.buttonSound_Click);
            // 
            // trackBar1
            // 
            this.trackBar1.Location = new System.Drawing.Point(69, 119);
            this.trackBar1.Maximum = 100;
            this.trackBar1.Name = "trackBar1";
            this.trackBar1.Size = new System.Drawing.Size(198, 45);
            this.trackBar1.TabIndex = 0;
            this.trackBar1.Value = 100;
            this.trackBar1.Scroll += new System.EventHandler(this.trackBar1_Scroll);
            // 
            // options
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(197)))), ((int)(((byte)(207)))));
            this.ClientSize = new System.Drawing.Size(484, 381);
            this.Controls.Add(this.optionMenu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "options";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Options";
            this.optionMenu.ResumeLayout(false);
            this.optionMenu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.buttonSound)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel optionMenu;
        private System.Windows.Forms.PictureBox buttonSound;
        private System.Windows.Forms.TrackBar trackBar1;
    }
}