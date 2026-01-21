using System;
using System.Collections.Generic;
using System.Text;

namespace Juego_en_Consola
{
    public class tabla
    {
        public int Alto { get; set; }
        public int Ancho { get; set; }
        public Enemigo Enemigo { get; set; }

        //CONSTRUCTOR
        public tabla(int alto, int ancho, Enemigo enemigo)
        {
            Alto = alto;
            Ancho = ancho;
            Enemigo = enemigo;
        }

        // METODO PARA DIBUJAR LA TABLA
        public void dibujarTabla(Enemigo enemigo, int PejeX, int PejeY)
        {
            for (int i = 1; i <= Alto; i++)
            {
                for (int j = 1; j <= Ancho; j++)
                {
                    
                    if (i == 1 || i == Alto)
                    {
                        Console.Write(((j == Ancho) ? "-\n" : "-"));
                    }
                    else if (j == 1 || j == Ancho)
                    {
                        Console.Write(((j == Ancho) ? "|\n" : "|"));
                    }

                    else if (i == enemigo.EjeY && j == enemigo.EjeX)
                    {
                        Console.Write("X");
                    }
                    else if (i == PejeY && j == PejeX)
                    {
                        Console.Write("O");
                    }
                    else
                    {
                        Console.Write(" ");
                    }
                }
            }
        }
    }
}
