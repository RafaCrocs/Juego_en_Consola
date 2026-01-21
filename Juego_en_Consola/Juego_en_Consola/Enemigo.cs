using System;
using System.Collections.Generic;
using System.Text;

namespace Juego_en_Consola
{
    public class Enemigo
    {
        public int EjeX { get; set; }
        public int EjeY { get; set; }


        public Enemigo(int ejeX, int ejeY)
        {
            EjeX = ejeX;
            EjeY = ejeY;
        }
    }

}
