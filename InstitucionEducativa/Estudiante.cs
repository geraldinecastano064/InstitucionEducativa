using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InstitucionEducativa
{
    public class Estudiante : Persona
    {
        public string Curso;

        public Estudiante(string nombre, string apellido, int identificacion, string estadoCivil, string curso)
            : base(nombre, apellido, identificacion, estadoCivil)
        {
            Curso = curso;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine("Curso: " + Curso);
        }

        public void MatricularEnNuevoCurso(string nuevoCurso)
        {
            Curso = nuevoCurso;
            Console.WriteLine("El estudiante fue matriculado en el nuevo curso correctamente.");
        }
    }
}
