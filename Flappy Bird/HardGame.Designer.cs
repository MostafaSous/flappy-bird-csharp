namespace Flappy_Bird
{
    partial class HardGame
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HardGame));
            this.scoreText1 = new System.Windows.Forms.Label();
            this.HighScore = new System.Windows.Forms.Label();
            this.gameTimer1 = new System.Windows.Forms.Timer(this.components);
            this.RedFlappyBird = new System.Windows.Forms.PictureBox();
            this.coin4 = new System.Windows.Forms.PictureBox();
            this.coin3 = new System.Windows.Forms.PictureBox();
            this.ButtomPipe2 = new System.Windows.Forms.PictureBox();
            this.ButtomPipe1 = new System.Windows.Forms.PictureBox();
            this.TopPipe2 = new System.Windows.Forms.PictureBox();
            this.TopPipe1 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.axWindowsMediaPlayer1 = new AxWMPLib.AxWindowsMediaPlayer();
            this.menuButton = new System.Windows.Forms.Button();
            this.retryButton = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.labelSec2 = new System.Windows.Forms.Label();
            this.labelMin = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.labelMin2 = new System.Windows.Forms.Label();
            this.labelSec1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.RedFlappyBird)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.coin4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.coin3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ButtomPipe2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ButtomPipe1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TopPipe2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TopPipe1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.axWindowsMediaPlayer1)).BeginInit();
            this.SuspendLayout();
            // 
            // scoreText1
            // 
            this.scoreText1.AutoSize = true;
            this.scoreText1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.scoreText1.Location = new System.Drawing.Point(-5, 1);
            this.scoreText1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.scoreText1.Name = "scoreText1";
            this.scoreText1.Size = new System.Drawing.Size(81, 20);
            this.scoreText1.TabIndex = 13;
            this.scoreText1.Text = "Score : 0";
            // 
            // HighScore
            // 
            this.HighScore.AutoSize = true;
            this.HighScore.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.HighScore.Location = new System.Drawing.Point(5, 310);
            this.HighScore.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.HighScore.Name = "HighScore";
            this.HighScore.Size = new System.Drawing.Size(120, 20);
            this.HighScore.TabIndex = 14;
            this.HighScore.Text = "High score : 0";
            // 
            // gameTimer1
            // 
            this.gameTimer1.Enabled = true;
            this.gameTimer1.Interval = 10;
            this.gameTimer1.Tick += new System.EventHandler(this.gameTimer1_Tick);
            // 
            // RedFlappyBird
            // 
            this.RedFlappyBird.BackgroundImage = global::Flappy_Bird.Properties.Resources.colorviolet;
            this.RedFlappyBird.Image = global::Flappy_Bird.Properties.Resources.RedFluppyBirdd;
            this.RedFlappyBird.Location = new System.Drawing.Point(70, 159);
            this.RedFlappyBird.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.RedFlappyBird.Name = "RedFlappyBird";
            this.RedFlappyBird.Size = new System.Drawing.Size(34, 33);
            this.RedFlappyBird.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.RedFlappyBird.TabIndex = 0;
            this.RedFlappyBird.TabStop = false;
            // 
            // coin4
            // 
            this.coin4.Image = global::Flappy_Bird.Properties.Resources.coinn;
            this.coin4.Location = new System.Drawing.Point(394, 223);
            this.coin4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.coin4.Name = "coin4";
            this.coin4.Size = new System.Drawing.Size(21, 23);
            this.coin4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.coin4.TabIndex = 11;
            this.coin4.TabStop = false;
            // 
            // coin3
            // 
            this.coin3.Image = global::Flappy_Bird.Properties.Resources.coinn;
            this.coin3.Location = new System.Drawing.Point(164, 84);
            this.coin3.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.coin3.Name = "coin3";
            this.coin3.Size = new System.Drawing.Size(21, 23);
            this.coin3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.coin3.TabIndex = 8;
            this.coin3.TabStop = false;
            // 
            // ButtomPipe2
            // 
            this.ButtomPipe2.Image = global::Flappy_Bird.Properties.Resources.RedBottomPippee;
            this.ButtomPipe2.Location = new System.Drawing.Point(424, 279);
            this.ButtomPipe2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.ButtomPipe2.Name = "ButtomPipe2";
            this.ButtomPipe2.Size = new System.Drawing.Size(44, 99);
            this.ButtomPipe2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ButtomPipe2.TabIndex = 12;
            this.ButtomPipe2.TabStop = false;
            // 
            // ButtomPipe1
            // 
            this.ButtomPipe1.Image = global::Flappy_Bird.Properties.Resources.RedBottomPippee;
            this.ButtomPipe1.Location = new System.Drawing.Point(219, 244);
            this.ButtomPipe1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.ButtomPipe1.Name = "ButtomPipe1";
            this.ButtomPipe1.Size = new System.Drawing.Size(44, 134);
            this.ButtomPipe1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ButtomPipe1.TabIndex = 4;
            this.ButtomPipe1.TabStop = false;
            // 
            // TopPipe2
            // 
            this.TopPipe2.Image = global::Flappy_Bird.Properties.Resources.RedTopPipe;
            this.TopPipe2.Location = new System.Drawing.Point(424, -2);
            this.TopPipe2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.TopPipe2.Name = "TopPipe2";
            this.TopPipe2.Size = new System.Drawing.Size(44, 153);
            this.TopPipe2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.TopPipe2.TabIndex = 10;
            this.TopPipe2.TabStop = false;
            // 
            // TopPipe1
            // 
            this.TopPipe1.Image = global::Flappy_Bird.Properties.Resources.RedTopPipe;
            this.TopPipe1.Location = new System.Drawing.Point(219, 1);
            this.TopPipe1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.TopPipe1.Name = "TopPipe1";
            this.TopPipe1.Size = new System.Drawing.Size(44, 123);
            this.TopPipe1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.TopPipe1.TabIndex = 2;
            this.TopPipe1.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(289, 110);
            this.pictureBox4.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(178, 98);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 3;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(9, 56);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(176, 98);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox6
            // 
            this.pictureBox6.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox6.Image")));
            this.pictureBox6.Location = new System.Drawing.Point(2, 266);
            this.pictureBox6.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(487, 113);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox6.TabIndex = 5;
            this.pictureBox6.TabStop = false;
            // 
            // axWindowsMediaPlayer1
            // 
            this.axWindowsMediaPlayer1.Enabled = true;
            this.axWindowsMediaPlayer1.Location = new System.Drawing.Point(454, 35);
            this.axWindowsMediaPlayer1.Margin = new System.Windows.Forms.Padding(4);
            this.axWindowsMediaPlayer1.Name = "axWindowsMediaPlayer1";
            this.axWindowsMediaPlayer1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axWindowsMediaPlayer1.OcxState")));
            this.axWindowsMediaPlayer1.Size = new System.Drawing.Size(75, 23);
            this.axWindowsMediaPlayer1.TabIndex = 15;
            // 
            // menuButton
            // 
            this.menuButton.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuButton.Location = new System.Drawing.Point(414, 322);
            this.menuButton.Margin = new System.Windows.Forms.Padding(1);
            this.menuButton.Name = "menuButton";
            this.menuButton.Size = new System.Drawing.Size(59, 30);
            this.menuButton.TabIndex = 15;
            this.menuButton.Text = "Menu";
            this.menuButton.UseVisualStyleBackColor = true;
            this.menuButton.Click += new System.EventHandler(this.MenuButton);
            // 
            // retryButton
            // 
            this.retryButton.Font = new System.Drawing.Font("Comic Sans MS", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.retryButton.Location = new System.Drawing.Point(414, 290);
            this.retryButton.Margin = new System.Windows.Forms.Padding(1);
            this.retryButton.Name = "retryButton";
            this.retryButton.Size = new System.Drawing.Size(59, 30);
            this.retryButton.TabIndex = 16;
            this.retryButton.Text = "Retry";
            this.retryButton.UseVisualStyleBackColor = true;
            this.retryButton.Click += new System.EventHandler(this.restartButton);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // labelSec2
            // 
            this.labelSec2.AutoSize = true;
            this.labelSec2.Location = new System.Drawing.Point(463, -2);
            this.labelSec2.Name = "labelSec2";
            this.labelSec2.Size = new System.Drawing.Size(13, 13);
            this.labelSec2.TabIndex = 21;
            this.labelSec2.Text = "0";
            // 
            // labelMin
            // 
            this.labelMin.AutoSize = true;
            this.labelMin.Location = new System.Drawing.Point(447, -2);
            this.labelMin.Name = "labelMin";
            this.labelMin.Size = new System.Drawing.Size(13, 13);
            this.labelMin.TabIndex = 20;
            this.labelMin.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(458, -5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(10, 16);
            this.label3.TabIndex = 19;
            this.label3.Text = ":";
            // 
            // labelMin2
            // 
            this.labelMin2.AutoSize = true;
            this.labelMin2.Location = new System.Drawing.Point(438, -2);
            this.labelMin2.Name = "labelMin2";
            this.labelMin2.Size = new System.Drawing.Size(13, 13);
            this.labelMin2.TabIndex = 18;
            this.labelMin2.Text = "0";
            // 
            // labelSec1
            // 
            this.labelSec1.AutoSize = true;
            this.labelSec1.Location = new System.Drawing.Point(473, -2);
            this.labelSec1.Name = "labelSec1";
            this.labelSec1.Size = new System.Drawing.Size(13, 13);
            this.labelSec1.TabIndex = 17;
            this.labelSec1.Text = "0";
            // 
            // HardGame
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(484, 381);
            this.Controls.Add(this.labelSec2);
            this.Controls.Add(this.labelMin);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.labelMin2);
            this.Controls.Add(this.labelSec1);
            this.Controls.Add(this.menuButton);
            this.Controls.Add(this.retryButton);
            this.Controls.Add(this.ButtomPipe2);
            this.Controls.Add(this.TopPipe2);
            this.Controls.Add(this.TopPipe1);
            this.Controls.Add(this.ButtomPipe1);
            this.Controls.Add(this.RedFlappyBird);
            this.Controls.Add(this.coin4);
            this.Controls.Add(this.coin3);
            this.Controls.Add(this.HighScore);
            this.Controls.Add(this.scoreText1);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox6);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.MaximizeBox = false;
            this.Name = "HardGame";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hardcore";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.hardgameisdown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.hardgameisup);
            ((System.ComponentModel.ISupportInitialize)(this.RedFlappyBird)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.coin4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.coin3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ButtomPipe2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ButtomPipe1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TopPipe2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TopPipe1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.axWindowsMediaPlayer1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox RedFlappyBird;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox TopPipe1;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox ButtomPipe1;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.PictureBox coin3;
        private System.Windows.Forms.PictureBox TopPipe2;
        private System.Windows.Forms.PictureBox coin4;
        private System.Windows.Forms.PictureBox ButtomPipe2;
        private System.Windows.Forms.Label scoreText1;
        private System.Windows.Forms.Label HighScore;
        private System.Windows.Forms.Timer gameTimer1;
        private AxWMPLib.AxWindowsMediaPlayer axWindowsMediaPlayer1;
        private System.Windows.Forms.Button menuButton;
        private System.Windows.Forms.Button retryButton;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label labelSec2;
        private System.Windows.Forms.Label labelMin;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label labelMin2;
        private System.Windows.Forms.Label labelSec1;
    }
}