using AxWMPLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using Flappy_Bird.Properties;
using System.Timers;

namespace Flappy_Bird
{
    public partial class Form1 : Form
    {
        int pipeSpeed = 8, gravity = 12, score = 0;
        int m, s;
        int x = 0, y = 0, z = 0, w = 0;  
        bool gameOver = false;
        private Image[] birdImages = { Properties.Resources.flappyBird, Properties.Resources.flappyBird23 };
        Random random = new Random();
        private List<PictureBox> pipes = new List<PictureBox>();
        public static WMPLib.WindowsMediaPlayer wplayer = new WMPLib.WindowsMediaPlayer();

        public System.Timers.Timer Timer { get; private set; }

        public Form1()
        {
            InitializeComponent();
            restartGame();
            wplayer.URL = (@"C:\Users\mostafa.sous\Desktop\Flappy Bird\Flappy Bird\Resources\a-hero-of-the-80s-126684.wav");
            wplayer.settings.playCount = 999;
            axWindowsMediaPlayer1.Hide();

        }
        private void ResetTimer()
        {
            x = 0;
            y = 0; 
            z = 0;
            w = 0;
            labelSec1.Text = "0";
            labelSec2.Text = "0";   
            labelMin.Text = "0";
            labelMin2.Text = "0";
        }


        private void gameTimerEvent(object sender, EventArgs e)
        {
           
            pipeBottom.Left -= pipeSpeed;
            pipeTop.Left -= pipeSpeed;
            //clouds1.Left -= pipeSpeed;
            //clouds2.Left -= pipeSpeed;  
            scoreText.Text = "Score: " + score;
            flappyBird.Top += gravity;
            playAgain.Enabled = false;
            playAgain.Visible = false;
            menuButton.Enabled = false;
            menuButton.Visible = false;

            if (pipeBottom.Left < -150)
            {
                pipeBottom.Left = 850;
            }
            if (pipeTop.Left < -180)
            {
                pipeTop.Left = 900;
                score++;
                if (pipeSpeed < 25)
                    pipeSpeed += 2;
                if (pipeSpeed > 25 && pipeSpeed < 40)
                    pipeSpeed++;
            }

            if (flappyBird.Bounds.IntersectsWith(pipeBottom.Bounds) ||
               flappyBird.Bounds.IntersectsWith(pipeTop.Bounds) ||
               flappyBird.Bounds.IntersectsWith(ground.Bounds) || flappyBird.Top < -25
               )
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
                gravity = -23 ;
                flappyBird.Image = birdImages[1];
            }
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            TimerLogic();   
        }

        private void pipeTop_Click(object sender, EventArgs e)
        {

        }

        private void keyisUP(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = 10;
                flappyBird.Image = birdImages[0];
            }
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
                y= 0;
                z++;
                zz = z.ToString();
                labelMin.Text = zz;
                if(z > 9) 
                {
                    labelMin.Text="0";  
                    labelSec1.Text = "0";
                    labelSec2.Text = "0";
                    z = 0;
                    w++;
                    ww = w.ToString();
                    labelMin2.Text = ww;
                }
            }
        }
        

       /* private void Form1_Load(object sender, EventArgs e)
        {
            Timer = new System.Timers.Timer();  
            Timer.Interval = 1000;
            Timer.Elapsed += Timer_Elapsed;
            Timer.Start(); 

        }*/
        /*private void Timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            Invoke(new Action(() =>
            {
                s++;
                if (s == 60) 
                {
                    m++;
                    s = 0;
                }
                label1.Text = "Timer:" + m + ":" + s;
            }));
        }*/

        private void endGame()
        {
            game.Stop(); 
            labelelimination.Text += " Game Over";
            gameOver = true;
            playAgain.Enabled = true;
            playAgain.Visible = true;
            menuButton.Enabled = true;
            menuButton.Visible = true;
            wplayer.controls.pause();
            timer1.Stop();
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
            pipeTop.Left = 900;
            pipeBottom.Left = 900;
            labelelimination.Text = "";
            wplayer.controls.play();
            game.Start();
            ResetTimer();
            timer1.Start();
        }
        
    }
}
