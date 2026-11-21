namespace Jogo21
{
    public class Banca : Jogador
    {
        public Banca() : base("Banca")
        {
        }

        public bool DeveComprar(int pontuacaoDoJogador)
        {
            return !Estourou && (Pontuacao < 17 || Pontuacao < pontuacaoDoJogador);
        }
    }
}
