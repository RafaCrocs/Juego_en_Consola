using System;
using System.Collections.Generic;
using System.Text;

namespace Juego_en_Consola
{
    public class Jugador
    {
        public int EjeX { get; set; }
        public int EjeY { get; set; }
        public int Longitud { get; set; }

        public Jugador(int ejeX = 2, int ejeY = 2, int longitud = 1)
        {
            EjeX = ejeX;
            EjeY = ejeY;
            Longitud = longitud;
        }

    }
}
