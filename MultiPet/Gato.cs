using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiPet
{
    public class Gato : Mascota 
    {
        public override void RealizarExamen()
        {
            Console.WriteLine($"[Felino] Revisando reflejos y pelaje a {Nombre}");
        }
    }
}

