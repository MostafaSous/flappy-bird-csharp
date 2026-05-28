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
    public partial class MainMenu : Form
    {
        public static WMPLib.WindowsMediaPlayer wplayer = new WMPLib.WindowsMediaPlayer();

        public MainMenu()
        {
            InitializeComponent();
            wplayer.URL = (@"C:\Users\mostafa.sous\Desktop\Flappy Bird\Flappy Bird\Resources\hhhhhhhhhhhhhhhh.wav");
            wplayer.settings.playCount = 999;
            axWindowsMediaPlayer1.Hide();
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 newForm = new Form1();
            newForm.Show();
            this.Hide();
            wplayer.controls.pause();

        }

        private void applicationExit(object sender, EventArgs e)
        {
            Application.Exit();
            wplayer.controls.pause();

        }

        private void optionButton(object sender, EventArgs e)
        {
            options newForm = new options();
            newForm.ShowDialog();
            wplayer.controls.pause();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 newFormm = new Form2();
            newFormm.Show();
            this.Hide();
            wplayer.controls.pause();

        }

        private void pipeMouseHover(object sender, EventArgs e)
        {
            System.Media.SoundPlayer sound = new System.Media.SoundPlayer(@"C:\Users\mostafa.sous\Desktop\Flappy Bird\Flappy Bird\Resources\background sound.wav");    
            sound.Play();
        }

        private void pipeeHover(object sender, EventArgs e)
        {
            System.Media.SoundPlayer sound = new System.Media.SoundPlayer(@"C:\Users\mostafa.sous\Desktop\Flappy Bird\Flappy Bird\Resources\background sound.wav");
            sound.Play();
        }

        private void optionHover(object sender, EventArgs e)
        {
            System.Media.SoundPlayer sound = new System.Media.SoundPlayer(@"C:\Users\mostafa.sous\Desktop\Flappy Bird\Flappy Bird\Resources\background sound.wav");
            sound.Play();
        }

        private void exitHover(object sender, EventArgs e)
        {
            System.Media.SoundPlayer sound = new System.Media.SoundPlayer(@"C:\Users\mostafa.sous\Desktop\Flappy Bird\Flappy Bird\Resources\background sound.wav");
            sound.Play();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            HardGame newFormm = new HardGame();
            newFormm.Show();
            this.Hide();
            wplayer.controls.pause();
        }

        private void hardcoreHover(object sender, EventArgs e)
        {
            System.Media.SoundPlayer sound = new System.Media.SoundPlayer(@"C:\Users\mostafa.sous\Desktop\Flappy Bird\Flappy Bird\Resources\background sound.wav");
               sound .Play();
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {

        }
    }
}
