using System;
using System.Drawing;
using System.Windows.Forms;

namespace lancador
{
    public partial class Form1 : Form
    {
        double t = 0;
        double g = 9.8;

        int x0 = 0;
        int y0 = 0;

        double vx = 0;
        double vy0 = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void buttonLancar_Click(object sender, EventArgs e)
        {
            x0 = pictureBox1.Location.X;
            y0 = pictureBox1.Location.Y;

            vx = Convert.ToDouble(comboBoxHorizontal.Text);
            vy0 = Convert.ToDouble(comboBoxVertical.Text);

            t = 0;

            timerMovimento.Start();
        }

        private void timerMovimento_Tick(object sender, EventArgs e)
        {
            t += 0.2;

            int x = x0 + (int)(vx * t);

            int y = y0 - (int)(vy0 * t - (g * t * t) / 2.0);

            pictureBox1.Location = new Point(x, y);

            if (pictureBox1.Bottom >= ClientSize.Height)
            {
                pictureBox1.Top = ClientSize.Height - pictureBox1.Height;

                timerMovimento.Stop();
            }
        }

        private void pictureBoxBola_Click(object sender, EventArgs e)
        {
        }
    }
}