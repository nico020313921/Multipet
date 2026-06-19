using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MultiPet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Mascota> pacientes = new List<Mascota>();

            pacientes.Add(new Perro { Nombre = "Rex", EsEntrenado = true });
            pacientes.Add(new Gato { Nombre = "Luna" });

            Console.WriteLine("--- Turnos del Día ---");

            foreach (var paciente in pacientes)
            {
                paciente.RealizarExamen();
            }

            Console.ReadLine();
        }
    }
}