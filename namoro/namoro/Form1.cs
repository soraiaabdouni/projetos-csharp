using System;
using System.Drawing;
using System.Windows.Forms;

namespace namoro
{
    public partial class Form1 : Form
    {
        Random aleatorio = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Eu sabia que você diria sim!");
        }

        private void button2_MouseEnter(object sender, EventArgs e)
        {
            int limiteX = ClientSize.Width - button2.Width;
            int limiteY = ClientSize.Height - button2.Height;

            int novaPosicaoX = aleatorio.Next(limiteX);
            int novaPosicaoY = aleatorio.Next(limiteY);

            button2.Location = new Point(novaPosicaoX, novaPosicaoY);
        }
    }
}