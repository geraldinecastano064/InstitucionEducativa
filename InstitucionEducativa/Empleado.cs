using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstitucionEducativa
{
    public abstract class Empleado : Persona
    {
        public int AnioIncorporacion;

        public Empleado(string nombre, string apellido, int identificacion, string estadoCivil, int anioIncorporacion)
            : base(nombre, apellido, identificacion, estadoCivil)
        {
            AnioIncorporacion = anioIncorporacion;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine("Año de Incorporación: " + AnioIncorporacion);
        }
    }
}
