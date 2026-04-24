using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeCombate
{
    public class Juego
    {
        public void Combate(Personaje p1, Personaje p2)
        {
            Console.WriteLine(" Inicio del combate ");
            p1.Atacar(p2);
            p2.Defender();

            p2.Atacar(p1);
            p1.Defender();

            Console.WriteLine("Fin del combate");


        }
    }
}
