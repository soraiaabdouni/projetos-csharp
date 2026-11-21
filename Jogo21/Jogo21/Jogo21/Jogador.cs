using System.Collections.Generic;
using System.Linq;

namespace Jogo21
{
    public class Jogador
    {
        private readonly List<Carta> cartas;

        public Jogador(string nome)
        {
            Nome = nome;
            cartas = new List<Carta>();
        }

        public string Nome { get; private set; }

        public IList<Carta> Cartas
        {
            get { return cartas.AsReadOnly(); }
        }

        public int Pontuacao
        {
            get
            {
                int total = cartas.Sum(carta => carta.ValorBase);
                int quantidadeDeAses = cartas.Count(carta => carta.EhAs);

                while (total > 21 && quantidadeDeAses > 0)
                {
                    total -= 10;
                    quantidadeDeAses--;
                }

                return total;
            }
        }

        public bool Estourou
        {
            get { return Pontuacao > 21; }
        }

        public void ReceberCarta(Carta carta)
        {
            cartas.Add(carta);
        }

        public void LimparMao()
        {
            cartas.Clear();
        }

        public string ExibirCartas()
        {
            return string.Join("   ", cartas.Select(carta => carta.ToString()));
        }
    }
}
