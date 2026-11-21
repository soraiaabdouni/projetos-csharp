namespace Jogo21
{
    public enum ResultadoJogo
    {
        EmAndamento,
        JogadorVenceu,
        BancaVenceu
    }

    public class Jogo
    {
        private Baralho baralho;

        public Jogo()
        {
            Jogador = new Jogador("Jogador");
            Banca = new Banca();
            Iniciar();
        }

        public Jogador Jogador { get; private set; }
        public Banca Banca { get; private set; }
        public ResultadoJogo Resultado { get; private set; }
        public bool JogadorParou { get; private set; }
        public bool Encerrado
        {
            get { return Resultado != ResultadoJogo.EmAndamento; }
        }

        public void Iniciar()
        {
            baralho = new Baralho();
            Jogador.LimparMao();
            Banca.LimparMao();
            JogadorParou = false;
            Resultado = ResultadoJogo.EmAndamento;

            Jogador.ReceberCarta(baralho.Comprar());
            Banca.ReceberCarta(baralho.Comprar());
            Jogador.ReceberCarta(baralho.Comprar());
            Banca.ReceberCarta(baralho.Comprar());

            if (Jogador.Pontuacao == 21)
                Parar();
        }

        public void PedirCarta()
        {
            if (Encerrado || JogadorParou)
                return;

            Jogador.ReceberCarta(baralho.Comprar());
            if (Jogador.Estourou)
            {
                Resultado = ResultadoJogo.BancaVenceu;
                JogadorParou = true;
            }
        }

        public void Parar()
        {
            if (Encerrado)
                return;

            JogadorParou = true;
            JogadaDaBanca();
            DefinirResultado();
        }

        private void JogadaDaBanca()
        {
            while (Banca.DeveComprar(Jogador.Pontuacao))
                Banca.ReceberCarta(baralho.Comprar());
        }

        private void DefinirResultado()
        {
            if (Jogador.Estourou)
            {
                Resultado = ResultadoJogo.BancaVenceu;
            }
            else if (Banca.Estourou || Jogador.Pontuacao > Banca.Pontuacao)
            {
                Resultado = ResultadoJogo.JogadorVenceu;
            }
            else
            {
                Resultado = ResultadoJogo.BancaVenceu;
            }
        }
    }
}
