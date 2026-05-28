using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flappy_Bird
{
    public partial class Form2 : Form
    {
        int pipeSpeed = 4, gravity = 10, score = 0;
        int x = 0, y = 0, z = 0, w = 0;
        bool gameOver = false;
        private Image[] birdImages = { Properties.Resources.flappyBird, Properties.Resources.flappyBird23 };
        Random random = new Random();
        private List<PictureBox> pipes = new List<PictureBox>();
        public static WMPLib.WindowsMediaPlayer wplayer = new WMPLib.WindowsMediaPlayer();

        public Form2()
        {
            InitializeComponent();
            restartGame();
            wplayer.URL = (@"C:\Users\mostafa.sous\Desktop\Flappy Bird\Flappy Bird\Resources\a-hero-of-the-80s-126684.wav");
            wplayer.settings.playCount = 999;
            axWindowsMediaPlayer1.Hide();

        }

        private void gameTimerEvent(object sender, EventArgs e)
        {
            pipeBottom1.Left -= pipeSpeed;
            pipeTop1.Left -= pipeSpeed;
            pipeBottom2.Left -= pipeSpeed;
            pipeTop2.Left -= pipeSpeed;
            //clouds1.Left -= pipeSpeed;
            //clouds2.Left -= pipeSpeed;  
            scoreText.Text = "Score: " + score;
            flappyBird.Top += gravity;
            playAgain.Enabled = false;
            playAgain.Visible = false;
            menuButton.Enabled = false;
            menuButton.Visible = false;

            if (score > 8)
            {

                if (pipeBottom2.Left < -150)
                {
                    pipeBottom2.Left = 1000;
                }
                if (pipeTop2.Left < -180)
                {
                    pipeTop2.Left = 900;
                    score++;
                    
                }
            }

            if (pipeBottom1.Left < -150)
            {
                pipeBottom1.Left = 700;
            }
            if (pipeTop1.Left < -180)
            {
                pipeTop1.Left = 800;
                score++;
                if (pipeSpeed < 15)
                    pipeSpeed += 2;
                if (pipeSpeed > 15 && pipeSpeed < 30)
                    pipeSpeed++;
            }

            if (flappyBird.Bounds.IntersectsWith(pipeBottom1.Bounds) ||
               flappyBird.Bounds.IntersectsWith(pipeTop1.Bounds) ||
               flappyBird.Bounds.IntersectsWith(ground.Bounds) || flappyBird.Top < -25|| flappyBird.Bounds.IntersectsWith(pipeBottom2.Bounds) ||
               flappyBird.Bounds.IntersectsWith(pipeTop2.Bounds))
               
            {
                endGame();
            }

            /*if(clouds1.Left < -150 || clouds2.Left < -180)
            {
                clouds1.Left = 145;
                clouds1.Left = 10;

            }*/
        }

        private void keyisDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = -17;
                flappyBird.Image = birdImages[1];
            }

        }

        private void keyisUP(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = 10;
                flappyBird.Image = birdImages[0];
            }
        }

        private void TimerLogic()
        {
            string xx, yy, zz, ww;
            x++;
            xx = x.ToString();
            labelSec1.Text = xx;
            if (x > 9)
            {
                labelSec1.Text = "0";
                x = 0;
                y++;
                yy = y.ToString();
                labelSec2.Text = yy;
            }
            if (y == 5)
            {
                labelSec1.Text = "0";
                labelSec1.Text = "0";
                y = 0;
                z++;
                zz = z.ToString();
                labelMin.Text = zz;
                if (z > 9)
                {
                    labelMin.Text = "0";
                    labelSec1.Text = "0";
                    labelSec2.Text = "0";
                    z = 0;
                    w++;
                    ww = w.ToString();
                    labelMin2.Text = ww;
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            TimerLogic();
        }

        private void ResetTimer()
        {
            x = 0; y = 0; z = 0; w = 0;
        }

        private void playAgainClick(object sender, EventArgs e)
        {
            restartGame();
        }

        private void MenuClick(object sender, EventArgs e)
        {
            MainMenu menu = new MainMenu();
            menu.Show();
            this.Hide();
        }

        

        private void endGame()
        {
            game.Stop();
            timer1.Stop();
            labelelimination.Text += " Game Over";
            gameOver = true;
            playAgain.Enabled = true;
            playAgain.Visible = true;
            menuButton.Enabled = true;
            menuButton.Visible = true;
            wplayer.controls.pause();

        }
        private void restartGame()
        {
            gameOver = false;
            playAgain.Enabled = false;
            playAgain.Visible = false;
            menuButton.Enabled = false;
            menuButton.Visible = false;

            flappyBird.Location = new Point(100, 176);
            score = 0;
            pipeSpeed = 8;
            pipeTop1.Left = 800;
            pipeBottom1.Left = 800;
            pipeTop2.Left = 1000;
            pipeBottom1.Left = 1000;
            labelelimination.Text = "";
            wplayer.controls.play();
            game.Start();
            ResetTimer();
            timer1.Start();

        }
    } 
    
}
