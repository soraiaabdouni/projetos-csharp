namespace Jogo21
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblBanca;
        private System.Windows.Forms.Label lblJogador;
        private System.Windows.Forms.Label lblCartasBanca;
        private System.Windows.Forms.Label lblCartasJogador;
        private System.Windows.Forms.Label lblPontuacaoBanca;
        private System.Windows.Forms.Label lblPontuacaoJogador;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnPedirCarta;
        private System.Windows.Forms.Button btnParar;
        private System.Windows.Forms.Button btnReiniciar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblBanca = new System.Windows.Forms.Label();
            this.lblJogador = new System.Windows.Forms.Label();
            this.lblCartasBanca = new System.Windows.Forms.Label();
            this.lblCartasJogador = new System.Windows.Forms.Label();
            this.lblPontuacaoBanca = new System.Windows.Forms.Label();
            this.lblPontuacaoJogador = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnPedirCarta = new System.Windows.Forms.Button();
            this.btnParar = new System.Windows.Forms.Button();
            this.btnReiniciar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(275, 25);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "Jogo de 21";
            this.lblBanca.AutoSize = true;
            this.lblBanca.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblBanca.Location = new System.Drawing.Point(80, 95);
            this.lblBanca.Name = "lblBanca";
            this.lblBanca.Text = "Banca";
            this.lblJogador.AutoSize = true;
            this.lblJogador.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblJogador.Location = new System.Drawing.Point(80, 230);
            this.lblJogador.Name = "lblJogador";
            this.lblJogador.Text = "Jogador";
            this.lblCartasBanca.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.lblCartasBanca.Location = new System.Drawing.Point(80, 130);
            this.lblCartasBanca.Name = "lblCartasBanca";
            this.lblCartasBanca.Size = new System.Drawing.Size(680, 45);
            this.lblCartasJogador.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.lblCartasJogador.Location = new System.Drawing.Point(80, 265);
            this.lblCartasJogador.Name = "lblCartasJogador";
            this.lblCartasJogador.Size = new System.Drawing.Size(680, 45);
            this.lblPontuacaoBanca.AutoSize = true;
            this.lblPontuacaoBanca.Location = new System.Drawing.Point(80, 180);
            this.lblPontuacaoBanca.Name = "lblPontuacaoBanca";
            this.lblPontuacaoJogador.AutoSize = true;
            this.lblPontuacaoJogador.Location = new System.Drawing.Point(80, 315);
            this.lblPontuacaoJogador.Name = "lblPontuacaoJogador";
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblStatus.Location = new System.Drawing.Point(80, 365);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(680, 30);
            this.btnPedirCarta.Location = new System.Drawing.Point(80, 415);
            this.btnPedirCarta.Name = "btnPedirCarta";
            this.btnPedirCarta.Size = new System.Drawing.Size(145, 42);
            this.btnPedirCarta.TabIndex = 0;
            this.btnPedirCarta.Text = "Pedir Carta";
            this.btnPedirCarta.UseVisualStyleBackColor = true;
            this.btnPedirCarta.Click += new System.EventHandler(this.btnPedirCarta_Click);
            this.btnParar.Location = new System.Drawing.Point(240, 415);
            this.btnParar.Name = "btnParar";
            this.btnParar.Size = new System.Drawing.Size(145, 42);
            this.btnParar.TabIndex = 1;
            this.btnParar.Text = "Parar";
            this.btnParar.UseVisualStyleBackColor = true;
            this.btnParar.Click += new System.EventHandler(this.btnParar_Click);
            this.btnReiniciar.Location = new System.Drawing.Point(400, 415);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new System.Drawing.Size(145, 42);
            this.btnReiniciar.TabIndex = 2;
            this.btnReiniciar.Text = "Reiniciar Jogo";
            this.btnReiniciar.UseVisualStyleBackColor = true;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(840, 500);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblBanca);
            this.Controls.Add(this.lblJogador);
            this.Controls.Add(this.lblCartasBanca);
            this.Controls.Add(this.lblCartasJogador);
            this.Controls.Add(this.lblPontuacaoBanca);
            this.Controls.Add(this.lblPontuacaoJogador);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnPedirCarta);
            this.Controls.Add(this.btnParar);
            this.Controls.Add(this.btnReiniciar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Jogo de 21 - Blackjack";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

