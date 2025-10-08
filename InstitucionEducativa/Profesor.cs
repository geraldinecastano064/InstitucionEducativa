using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstitucionEducativa
{
    public class Profesor : Empleado
    {
        public string Facultad;

        public Profesor(string nombre, string apellido, int identificacion, string estadoCivil, int anioIncorporacion, string facultad)
            : base(nombre, apellido, identificacion, estadoCivil, anioIncorporacion)
        {
            Facultad = facultad;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine("Facultad: " + Facultad);
        }

        public void CambiarFacultad(string nuevaFacultad)
        {
            Facultad = nuevaFacultad;
            Console.WriteLine("Facultad actualizada correctamente.");
        }
    }
}
