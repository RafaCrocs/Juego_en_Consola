using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Juego_en_Consola
{
    public class tabla
    {
        public int Alto { get; set; }
        public int Ancho { get; set; }
        public Enemigo Enemigo { get; set; }
        public Jugador Jugador { get; set; }

        //CONSTRUCTOR
        public tabla(int alto, int ancho, Enemigo enemigo, Jugador jugador)
        {
            Alto = alto;
            Ancho = ancho;
            Enemigo = enemigo;
            Jugador = jugador;

            
        }

        // METODO PARA DIBUJAR LA TABLA
        public void dibujarTabla(Jugador jugador, Enemigo enemigo)
        {
            /*
            Array array1 = Array.CreateInstance(typeof(int), 10, 10);

            int[,] matriz = new int[10, 10];

            Posiciones predeterminadas
            Cada 10 manzanas aumente la velocidad

            */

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
                    else if (i == jugador.EjeY && j == jugador.EjeX)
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
