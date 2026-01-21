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

                //Clase enemigo
                Enemigo enemigo = new Enemigo(2, 2);


                //CREAR OBJETO TABLA
                tabla tabla = new tabla(alto, ancho, enemigo);
                //POSICION INICIAL DEL JUGADOR
                int PejeX = 2;
                int PejeY = 2;
                int puntuacion = 0;
                //DIBUJAR TABLA EN POSICIONES ALEATORIAS
                while (true)
                {

                    enemigo.EjeX = random.Next(2, tabla.Ancho - 1);
                    enemigo.EjeY = random.Next(2, tabla.Alto - 1);
                    while (true)
                    {

                        Console.WriteLine("Score: " + puntuacion);
                        tabla.dibujarTabla(enemigo, PejeX, PejeY);
                        Console.WriteLine("Usa las teclas W A S D para moverte");
                        ConsoleKeyInfo tecla = Console.ReadKey(true);
                        if ((tecla.Key == ConsoleKey.W))
                        {
                            PejeY--;
                            if (PejeY < 2)
                            {
                                PejeY++;
                            }
                        }
                        else if (tecla.Key == ConsoleKey.S)
                        {
                            PejeY++;
                            if (PejeY > tabla.Alto - 1)
                            {
                                PejeY--;
                            }
                        }
                        else if (tecla.Key == ConsoleKey.A)
                        {
                            PejeX--;
                            if (PejeX < 2)
                            {
                                PejeX++;
                            }
                        }
                        else if (tecla.Key == ConsoleKey.D)
                        {
                            PejeX++;
                            if (PejeX > tabla.Ancho - 1)
                            {
                                PejeX--;
                            }
                        }
                        if (enemigo.EjeX == PejeX && enemigo.EjeY == PejeY)
                        {
                            puntuacion++;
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
