using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Juego_en_Consola
{
    public class tabla
    {
        public Manzana Enemigo { get; set; }
        public Jugador Jugador { get; set; }

        public int[,] Matriz { get; }

        //CONSTRUCTOR
        public tabla( Manzana enemigo, Jugador jugador)
        {
            Enemigo = enemigo;
            Jugador = jugador;
            Matriz = new int[12, 12];


        }

        // METODO PARA DIBUJAR LA TABLA
        public void dibujarTabla(Jugador jugador, Manzana enemigo)
        {
            
            for(int i = 0; i <= Matriz.GetLength(0); i++)
            {
                for(int j = 0; j <= Matriz.GetLength(1); j++)
                {

                    if (i == 0 || i == Matriz.GetLength(0))
                    {
                        Console.Write(((j == Matriz.GetLength(1)) ? "-\n" : "-"));
                    }

                    else if (j == 0 || j == Matriz.GetLength(1))
                    {
                        Console.Write(((j == Matriz.GetLength(1)) ? "|\n" : "|"));
                    }

                    else if(i == jugador.EjeY && j == jugador.EjeX)
                    {
                        Console.Write(Matriz[1,1]);
                    }
                    else if(i == enemigo.EjeY && j == enemigo.EjeX)
                    {
                        Console.Write("X");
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
