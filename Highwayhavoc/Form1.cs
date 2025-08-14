using System;
using System.Windows.Forms;

namespace Highwayhavoc
{
    public partial class Highwayhavoc : Form
    {
        int roadspeed;
        int trafficspeed = 8;
        int playerspeed = 8;
        int score;

        Random rand = new Random();

        bool goleft, goright;

        public Highwayhavoc()
        {
            InitializeComponent();
            startbtn.Click += startbtn_Click;
            txttot.Visible = false;
        }

        

        private void keyisdown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                goleft = true;
            }
            if (e.KeyCode == Keys.Right)
            {
                goright = true;
            }
            // Neustart, wenn 'R' gedrückt wird
            if (e.KeyCode == Keys.R)
            {
                Resetgame();
            }
        }

        private void keyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                goleft = false;
            }
            if (e.KeyCode == Keys.Right)
            {
                goright = false;
            }
        }

        private void gameTimerevent(object sender, EventArgs e)
        {
            label1.Text = "Score: " + score;
            score++;

            if (goleft && player.Left > 30)
            {
                player.Left -= playerspeed;
            }

            if (goright && player.Left < 352)
            {
                player.Left += playerspeed;
            }

            roadtrack1.Top += roadspeed;
            roadtrack2.Top += roadspeed;

            if (roadtrack2.Top > 385)
            {
                roadtrack2.Top = -385;
            }

            if (roadtrack1.Top > 385)
            {
                roadtrack1.Top = -385;
            }

            AI1.Top += trafficspeed;
            AI2.Top += trafficspeed;
            AI3.Top += trafficspeed;

            if (AI1.Top > 650)
            {
                ResetAIPosition(AI1, 28, 93);
            }

            if (AI2.Top > 650)
            {
                ResetAIPosition(AI2, 157, 233);
            }

            if (AI3.Top > 650)
            {
                ResetAIPosition(AI3, 289, 358);
            }

            if (player.Bounds.IntersectsWith(AI1.Bounds) || player.Bounds.IntersectsWith(AI2.Bounds) || player.Bounds.IntersectsWith(AI3.Bounds))
            {
                Gameover();

            }
        }

        private void Gameover()
        {
            gametimer.Stop();;
            txttot.Visible = true;
        }

        private void Resetgame()
        {
            this.Focus();
            goleft = false;
            goright = false;
            score = 0;

            roadspeed = 12;
            trafficspeed = 15;

            ResetAIPosition(AI1, 28, 93);
            ResetAIPosition(AI2, 157, 233);
            ResetAIPosition(AI3, 289, 358);
            gametimer.Start();
            txttot.Visible = false;
        }

        private void startbtn_Click(object sender, EventArgs e)
        {
            startbtn.Visible = false;
            textmenu.Visible = false;
            menu.Visible = false;
            totenkopf1.Visible = false;
            totenkopf2.Visible = false;



            Resetgame();
        }

     

        private void ResetAIPosition(PictureBox car, int minX, int maxX)
        {
            
            AI1.Left = rand.Next(27, 93 + 1);
            AI2.Left = rand.Next(157, 233 + 1);
            AI3.Left = rand.Next(289, 358 + 1);
            car.Top = rand.Next(-200, -100);
        }

    }
}
