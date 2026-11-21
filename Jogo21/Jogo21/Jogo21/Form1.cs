using System;
using System.Drawing;
using System.Windows.Forms;

namespace Jogo21
{
    public partial class Form1 : Form
    {
        private Jogo jogo;

        public Form1()
        {
            InitializeComponent();
            jogo = new Jogo();
            AtualizarTela();
        }

        private void btnPedirCarta_Click(object sender, System.EventArgs e)
        {
            jogo.PedirCarta();
            AtualizarTela();
        }

        private void btnParar_Click(object sender, System.EventArgs e)
        {
            jogo.Parar();
            AtualizarTela();
        }

        private void btnReiniciar_Click(object sender, System.EventArgs e)
        {
            jogo.Iniciar();
            AtualizarTela();
        }

        private void AtualizarTela()
        {
            bool mostrarBanca = jogo.JogadorParou || jogo.Encerrado;
            lblCartasJogador.Text = jogo.Jogador.ExibirCartas();
            lblPontuacaoJogador.Text = "Pontuação: " + jogo.Jogador.Pontuacao;

            if (mostrarBanca)
            {
                lblCartasBanca.Text = jogo.Banca.ExibirCartas();
                lblPontuacaoBanca.Text = "Pontuação: " + jogo.Banca.Pontuacao;
            }
            else
            {
                string cartasVisiveis = jogo.Banca.Cartas.Count > 1
                    ? jogo.Banca.Cartas[1].ToString()
                    : "";
                lblCartasBanca.Text = "??   " + cartasVisiveis;
                lblPontuacaoBanca.Text = "Pontuação: ??";
            }

            if (jogo.Encerrado)
            {
                lblStatus.Text = jogo.Resultado == ResultadoJogo.JogadorVenceu
                    ? "Você venceu"
                    : "A banca venceu";
            }
            else
            {
                lblStatus.Text = "Sua vez: peça uma carta ou pare";
            }

            btnPedirCarta.Enabled = !jogo.Encerrado && !jogo.JogadorParou;
            btnParar.Enabled = !jogo.Encerrado && !jogo.JogadorParou;
        }
    }
}
