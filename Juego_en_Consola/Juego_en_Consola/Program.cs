using System.Security.Cryptography.X509Certificates;

namespace Juego_en_Consola
{
    internal class Program
    {
        static void Main(string[] args)
        {

            

            while (true)
            {
                //CREAR OBJETO RANDOM
                Random random = new Random();

                //PEDIR DATOS AL USUARIO
                Console.Write("Alto: ");
                int alto = int.Parse(Console.ReadLine()!);
                Console.Write("Ancho: ");
                int ancho = int.Parse(Console.ReadLine()!);
                Console.Clear();

                //CLASE ENEMIGO Y JUGADOR
                Enemigo enemigo = new Enemigo();
                Jugador jugador = new Jugador();


                //CREAR OBJETO TABLA
                tabla tabla = new tabla(alto, ancho, enemigo, jugador);


                //PUNTUACION INICIAL DEL JUGADOR
                int puntuacion = 0;

                while(true)
                {
                    bool a = true;
                    int UltimoNumeroX = 0;
                    int UltimoNumeroY = 0;


                    //POSICION DEL ENEMIGO SIN REPEIR POSICIONES
                    while (a)
                    {
                        enemigo.EjeX = random.Next(2, tabla.Ancho);
                        enemigo.EjeY = random.Next(2, tabla.Alto);
                        if ((UltimoNumeroX != enemigo.EjeX) && (UltimoNumeroY != enemigo.EjeY))
                        {
                            if ((enemigo.EjeX != jugador.EjeX) || (enemigo.EjeY != jugador.EjeY))
                            {
                                a = false;
                                UltimoNumeroX = enemigo.EjeX;
                                UltimoNumeroY = enemigo.EjeY;
                            }
                        }
                        
                    }


                    while (true)
                    {

                        Console.WriteLine("Score: " + puntuacion);
                        Console.WriteLine("Logintud: " + jugador.Longitud);
                        tabla.dibujarTabla(jugador, enemigo);
                        Console.WriteLine("Usa las teclas W A S D para moverte");
                        ConsoleKeyInfo tecla = Console.ReadKey(true);
                        

                        // Movimientos sin salirse del borde
                        if (tecla.Key == ConsoleKey.W)
                        {

                            jugador.EjeY--;
                            if (jugador.EjeY < 2)
                            {
                                jugador.EjeY++;
                            }

                        }
                        else if (tecla.Key == ConsoleKey.S)
                        {
                            jugador.EjeY++;

                            if (jugador.EjeY > tabla.Alto - 1)
                            {
                                jugador.EjeY--;
                            }


                        }
                        else if (tecla.Key == ConsoleKey.A)
                        {
                            jugador.EjeX--;
                            if (jugador.EjeX < 2)
                            {
                                jugador.EjeX++;
                            }


                        }
                        else if (tecla.Key == ConsoleKey.D)
                        {
                            jugador.EjeX++;
                            if (jugador.EjeX > tabla.Ancho - 1)
                            {
                                jugador.EjeX--;
                            }

                        }
                        if (enemigo.EjeX == jugador.EjeX && enemigo.EjeY == jugador.EjeY)
                        {
                            puntuacion++;
                            jugador.Longitud++;
                            Console.Clear();
                            break;
                        }
                        Console.Clear();

                    }

                }
                
            }
        }
    }
}
