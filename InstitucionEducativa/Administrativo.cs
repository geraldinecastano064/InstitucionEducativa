using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstitucionEducativa
{
    public class Administrativo : Empleado
    {
        public string Dependencia;

        public Administrativo(string nombre, string apellido, int identificacion, string estadoCivil, int anioIncorporacion, string dependencia)
            : base(nombre, apellido, identificacion, estadoCivil, anioIncorporacion)
        {
            Dependencia = dependencia;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine("Dependencia: " + Dependencia);
        }

        public void CambiarDependencia(string nuevaDependencia)
        {
            Dependencia = nuevaDependencia;
            Console.WriteLine("Dependencia actualizada correctamente.");
        }
    }
}
