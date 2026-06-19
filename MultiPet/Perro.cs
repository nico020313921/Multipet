using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiPet
{
    public class Perro : Mascota 
    {
        private bool _EsEntrenado;

        public bool EsEntrenado
        {
            get { return _EsEntrenado; }
            set { _EsEntrenado = value; }
        }

        public override void RealizarExamen()
        {
            Console.WriteLine($"[Canino] Realizando articulaciones y vacunas a {Nombre}");
        }
    }
}
