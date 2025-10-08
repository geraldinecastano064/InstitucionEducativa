using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstitucionEducativa
{
    public class ServiciosVarios : Empleado
    {
        public string Labor;

        public ServiciosVarios(string nombre, string apellido, int identificacion, string estadoCivil, int anioIncorporacion, string labor)
            : base(nombre, apellido, identificacion, estadoCivil, anioIncorporacion)
        {
            Labor = labor;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine("Labor: " + Labor);
        }

        public void CambiarLabor(string nuevaLabor)
        {
            Labor = nuevaLabor;
            Console.WriteLine("Labor actualizada correctamente.");
        }
    }
}
