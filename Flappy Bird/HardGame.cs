using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flappy_Bird
{
    public partial class HardGame : Form
    {
        bool gameOver = false;
        int pipeSpeed = 6; 
        int gravity = 5; 
        int score = 0;
        int x = 0, y = 0, z = 0, w = 0;
        string scoreFilePath = "C:\\Users\\mostafa.sous\\Desktop\\Flappy Bird\\Flappy Bird\\Score.txt";
        public static WMPLib.WindowsMediaPlayer wplayer = new WMPLib.WindowsMediaPlayer();
        private Image[] birdImages = { Properties.Resources.RedFluppyBirdd, Properties.Resources.RotatedRedFlappyBird };
        public HardGame()
        {
            InitializeComponent();
            HighScore.Text = "High Score: " + ReadScoreFromFile();
            wplayer.URL = (@"C:\Users\mostafa.sous\Desktop\Flappy Bird\Flappy Bird\Resources\on-the-road-to-the-eighties_59sec-177566.wav");
            wplayer.settings.playCount = 999;
            axWindowsMediaPlayer1.Hide();
        }

        private void ResetTimer()
        {
            x = 0; y = 0; z = 0; w = 0;
        }


        private void gameTimer1_Tick(object sender, EventArgs e)
        {
            RedFlappyBird.Top += gravity; 
            ButtomPipe1.Left -= pipeSpeed;
            ButtomPipe2.Left -= pipeSpeed;
            TopPipe1.Left -= pipeSpeed; 
            TopPipe2.Left -= pipeSpeed;
            scoreText1.Text = "Score: " + score;
            retryButton.Enabled = false;
            retryButton.Visible = false;
            menuButton.Enabled = false;
            menuButton.Visible = false;


            if ((ButtomPipe1.Left < -150) || (ButtomPipe2.Left < -150))
            {
                ButtomPipe1.Left = 800;
                ButtomPipe2.Left = 800;
               
            }
            if ((TopPipe1.Left < -180) || (TopPipe2.Left < -180))
            {
                TopPipe1.Left = 950;
                TopPipe2.Left = 950;
                score += 1;
            }

            if (RedFlappyBird.Bounds.IntersectsWith(ButtomPipe1.Bounds) || RedFlappyBird.Bounds.IntersectsWith(ButtomPipe2.Bounds) ||
                RedFlappyBird.Bounds.IntersectsWith(TopPipe1.Bounds) ||
                RedFlappyBird.Bounds.IntersectsWith(TopPipe2.Bounds) || RedFlappyBird.Top < -5
                || RedFlappyBird.Bottom > this.ClientSize.Height)
            {
                endGame();
            }
            if (score > 5)
            {
                pipeSpeed = 8;
            }
            coin3.Left -= pipeSpeed;
            coin4.Left -= pipeSpeed;
            if (coin3.Left < -180)
            {
                coin3.Left = 700;
                coin3.Show();
            }
            if (coin4.Left < -180)
            {
                coin4.Left = 1500;
                coin4.Show();
            }
            if (RedFlappyBird.Bounds.IntersectsWith(coin3.Bounds))
            {
                coin3.Hide();
                score+=1;
            }
            if (RedFlappyBird.Bounds.IntersectsWith(coin4.Bounds))
            {
                coin4.Hide();
                score+=1;
            }

        }

        

        private void hardgameisdown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                RedFlappyBird.Image = birdImages[1];
                gravity = -10;
            }
            else if (e.KeyCode == Keys.R && gameOver) 
            {
                RestartGame();
            }
        }

        private void hardgameisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                RedFlappyBird.Image = birdImages[0];
                gravity = 10;
            }
        }
        
        private void updateScore(string scoreFilePath)
        {
            if (System.IO.File.Exists(scoreFilePath))
            {
                using (StreamWriter mfile = new StreamWriter(scoreFilePath, false))
                {
                    mfile.WriteLine(score);
                }
            }
            else
            {
                using (StreamWriter mfile = new StreamWriter(System.IO.File.Create(scoreFilePath)))
                {
                    mfile.WriteLine(score);
                }
            }
        }
        private int ReadScoreFromFile()
        {
            if (System.IO.File.Exists(scoreFilePath))
            {
                using (StreamReader reader = new StreamReader(scoreFilePath))
                {
                    return int.Parse(reader.ReadLine());
                }
            }
            return 0;
        }
        private void WriteScoreToFile(string scoreFilePath, int score)
        {
            using (StreamWriter writer = new StreamWriter(scoreFilePath, false))
            {
                writer.WriteLine(score);
            }
        }
        private void endGame()
        {
            gameTimer1.Stop();
            timer1.Stop();
            gameOver = true; 
            scoreText1.Text += " Game over!!! Press R to restart"; 
            wplayer.controls.pause();
            retryButton.Enabled = true;
            retryButton.Visible = true;
            menuButton.Enabled = true;
            menuButton.Visible = true;

            int highScore = ReadScoreFromFile();

            if (score > highScore)
            {
                updateScore(scoreFilePath);
            }
            HighScore.Text = "High Score: " + highScore;
            
        }

        private void MenuButton(object sender, EventArgs e)
        {
            MainMenu menu = new MainMenu();
            menu.Show();
            this.Hide();
        }

        private void restartButton(object sender, EventArgs e)
        {
            RestartGame();  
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
                labelSec2.Text = "0";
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

        private void RestartGame()
        {
            pipeSpeed = 6;
            gravity = 5;
            score = 0;
            gameOver = false;
            retryButton.Enabled = false;
            retryButton.Visible = false;
            menuButton.Enabled = false;
            menuButton.Visible = false;

            ButtomPipe1.Left = 800;
            TopPipe1.Left = 950;
            ButtomPipe2.Left = 800;
            TopPipe2.Left = 950;
            coin3.Left = 850;
            coin4.Left = 900;

            RedFlappyBird.Top = 20;

            wplayer.controls.play();

            scoreText1.Text = "Score: " + score;


            gameTimer1.Start();
            ResetTimer();
            timer1.Start();

        }
    }
}

