using System;
using System.Timers;
namespace SistemaDeCombate
{
    class program
    {
        static void Main (string[] args)
        {
            string nombre1, nombre2; 
            int tipo1, tipo2;

            Console.WriteLine("Ingrese el nombre del personaje ");
            nombre1 = Console.ReadLine().Trim();
            while (string.IsNullOrWhiteSpace(nombre1) || nombre1.Any (char.IsDigit) )
            {
                Console.WriteLine("Error ingrese un nombre valido");
                nombre1 = Console.ReadLine().Trim();
            }

            Console.WriteLine("Tipo (1= guerrero, 2 = mago):");
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out tipo1) && (tipo1 == 1 || tipo1 == 2))
                    break;
                Console.WriteLine("Ingrese 1 0 2 ");
            }

            // personaje 2
            Console.WriteLine("Ingrese el nombre del personaje 2 ");
            nombre2 = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(nombre2) || nombre2.Any(char.IsDigit))
            {
                Console.WriteLine("Error ingrese un nombre valido");
                nombre2 = Console.ReadLine();
            }

            Console.WriteLine("Tipo (1= guerrero, 2 = mago):");
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out tipo2) && (tipo2 == 1 || tipo2 == 2))
                    break;
                Console.WriteLine("Ingrese 1 0 2 ");
            }

            Personaje p1 = (tipo1 == 1)
                ? new Guerrero(nombre1, 100)
                : new Mago(nombre1, 100);

            Personaje p2 = (tipo2 == 1)
                ? new Guerrero(nombre2, 100)
                : new Mago(nombre2, 100);
            // Combate 
            Juego juego = new Juego();
            juego.Combate(p1, p2);

            Console.ReadLine();




        }
    }
}