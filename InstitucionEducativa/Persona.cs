using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstitucionEducativa
{
    public class Persona
    {
        public string Nombre;
        public string Apellido;
        public int Identificacion;
        public string EstadoCivil;

        public Persona(string nombre, string apellido, int identificacion, string estadoCivil)
        {
            Nombre = nombre;
            Apellido = apellido;
            Identificacion = identificacion;
            EstadoCivil = estadoCivil;
        }

        public virtual void MostrarInformacion()
        {
            Console.WriteLine("Nombre: " + Nombre + " " + Apellido);
            Console.WriteLine("Identificación: " + Identificacion);
            Console.WriteLine("Estado Civil: " + EstadoCivil);
        }

        public void CambiarEstadoCivil(string nuevoEstado)
        {
            EstadoCivil = nuevoEstado;
            Console.WriteLine("Estado civil actualizado correctamente.");
        }
    }
}
