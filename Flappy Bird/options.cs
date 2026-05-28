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
    public partial class options : Form
    {
        public options()
        {
            InitializeComponent();
        }

        private void buttonSound_Click(object sender, EventArgs e)
        {

        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            
            buttonSound.Image = Properties.Resources.sound_on;
            Form2.wplayer.settings.volume = trackBar1.Value;
            if (trackBar1.Value == 0)
            {
                buttonSound.Image = Properties.Resources.sound_off;
            }
            buttonSound.Image = Properties.Resources.sound_on;
            Form1.wplayer.settings.volume = trackBar1.Value;
            if (trackBar1.Value == 0)
            {
                buttonSound.Image = Properties.Resources.sound_off;
            }
            buttonSound.Image = Properties.Resources.sound_on;
            MainMenu.wplayer.settings.volume = trackBar1.Value;
            if (trackBar1.Value == 0)
            {
                buttonSound.Image = Properties.Resources.sound_off;
            }
            HardGame.wplayer.settings.volume = trackBar1.Value;
            if (trackBar1.Value == 0)
            {
                buttonSound.Image = Properties.Resources.sound_off;
            }
        }
    }
}
