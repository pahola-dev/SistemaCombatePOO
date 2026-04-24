using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeCombate
{
    public abstract class Personaje : ICombate
    {
        private string nombre;
            private int salud;

        public string Nombre
        {
            get { return nombre; } set 
            {
                if (!string.IsNullOrEmpty(value))
                    nombre = value;
                else Console.WriteLine("El nombre no puede estar vacio");
            }
        }
        public int Salud
        {
            get { return salud; }
            set
            {
                if (value > 0)
                    salud = value;
                else Console.WriteLine("La salud tiene que ser mayor a 0");
            }
        }

        public Personaje (string nombre,  int salud)
        {
            Nombre = nombre;
            Salud = salud;
        }

        public void RecibirDaño ( int daño)
        {
            if (daño > 0)
                salud -= daño;
                    if (salud < 0) salud = 0;
            Console.WriteLine($"{Nombre} recibió {daño} de daño. Salud actual: {Salud}");
        }
        public abstract void Atacar(Personaje objectivo);
        public abstract void Defender();


    }
}
