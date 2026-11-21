using System;

namespace Jogo21
{
    public class Carta
    {
        public string Face { get; private set; }
        public string Naipe { get; private set; }

        public Carta(string face, string naipe)
        {
            Face = face;
            Naipe = naipe;
        }

        public int ValorBase
        {
            get
            {
                if (Face == "A")
                    return 11;

                int valor;
                if (int.TryParse(Face, out valor))
                    return valor;

                return 10;
            }
        }

        public bool EhAs
        {
            get { return Face == "A"; }
        }

        public override string ToString()
        {
            return Face + Naipe;
        }
    }
}
