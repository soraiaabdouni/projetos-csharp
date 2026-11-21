using System;
using System.Collections.Generic;

namespace Jogo21
{
    public class Baralho
    {
        private readonly List<Carta> cartas;
        private readonly Random random;

        public Baralho()
        {
            cartas = new List<Carta>();
            random = new Random();
            CriarBaralho();
            Embaralhar();
        }

        public int Quantidade
        {
            get { return cartas.Count; }
        }

        private void CriarBaralho()
        {
            string[] naipes = { "♠", "♥", "♦", "♣" };
            string[] faces = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };

            foreach (string naipe in naipes)
            {
                foreach (string face in faces)
                    cartas.Add(new Carta(face, naipe));
            }
        }

        public void Embaralhar()
        {
            for (int indice = cartas.Count - 1; indice > 0; indice--)
            {
                int troca = random.Next(indice + 1);
                Carta temporaria = cartas[indice];
                cartas[indice] = cartas[troca];
                cartas[troca] = temporaria;
            }
        }

        public Carta Comprar()
        {
            if (cartas.Count == 0)
                throw new InvalidOperationException("O baralho acabou.");

            Carta carta = cartas[0];
            cartas.RemoveAt(0);
            return carta;
        }
    }
}
