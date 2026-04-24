using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDeCombate
{
    internal interface ICombate
    {
        void Atacar(Personaje objectivo);
        void Defender();
    }
}
