using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeCombate
{
    public class Guerrero : Personaje
    {
        public Guerrero(string nombre, int salud  ) 
            : base(nombre, salud )
        {

        }

        public override void Atacar(Personaje objectivo)
        {
            int daño = 20;
            Console.WriteLine(Nombre + " Ataca con espada ");
            objectivo.RecibirDaño(daño);
                
        }

        public override void Defender()
        {
                Console.WriteLine($"{Nombre} + Se defiende con escudo ");
        }
    }
}
