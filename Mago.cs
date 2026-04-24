using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeCombate
{
    public class Mago : Personaje 
    {
        public Mago (string nombre, int salud )
            : base ( nombre, salud )
        {

        }
        public override void Atacar(Personaje objectivo)
        {
            int daño = 25;
            Console.WriteLine(Nombre + "Ataca con echizos");
            objectivo.RecibirDaño(daño);

        }
        public override void Defender()
        {
            Console.WriteLine(Nombre + " se defiende con barrera magica");
        }
    }
}
