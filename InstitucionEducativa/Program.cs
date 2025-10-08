// See https://aka.ms/new-console-template for more information
using InstitucionEducativa;
GestorInstitucion.Ejecutar();

namespace InstitucionEducativa
{
    public static class GestorInstitucion
    {
        static List<Persona> personas = new List<Persona>()
        {
            new Estudiante("Laura", "Gómez", 1010, "Soltera", "Matemáticas"),
            new Profesor("Carlos", "Ruiz", 2020, "Casado", 2015, "Ingeniería"),
            new Administrativo("María", "Pérez", 3030, "Casada", 2018, "Recursos Humanos"),
            new ServiciosVarios("Pedro", "López", 4040, "Soltero", 2020, "Aseo")
        };

        public static void Ejecutar()
        {
            int opcion;
            do
            {
                Console.Clear();
                Console.WriteLine("SISTEMA DE GESTIÓN INSTITUCIONAL\n");
                Console.WriteLine("1. Mostrar todas las personas");
                Console.WriteLine("2. Cambiar estado civil");
                Console.WriteLine("3. Matricular estudiante");
                Console.WriteLine("4. Cambiar facultad de profesor");
                Console.WriteLine("5. Cambiar dependencia de administrativo");
                Console.WriteLine("6. Cambiar labor de servicios varios");
                Console.WriteLine("0. Salir\n");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine() ?? "0");


                switch (opcion)
                {
                    case 1:
                        MostrarPersonas();
                        break;
                    case 2:
                        CambiarEstadoCivil();
                        break;
                    case 3:
                        CambiarCursoEstudiante();
                        break;
                    case 4:
                        CambiarFacultadProfesor();
                        break;
                    case 5:
                        CambiarDependenciaAdmin();
                        break;
                    case 6:
                        CambiarLaborServicio();
                        break;
                }


                if (opcion != 0)
                {
                    Console.WriteLine("\nPresione una tecla volver al menú");
                    Console.ReadKey();
                }

            } while (opcion != 0);
        }


        static void MostrarPersonas()
        {
            Console.WriteLine("\nLISTA DE PERSONAS");
            foreach (var persona in personas)
            {
                persona.MostrarInformacion();
                Console.WriteLine("---------------------------------");
            }
        }

        static Persona BuscarPersona()
        {
            Console.Write("\nIngrese el número de identificación: ");
            int id = int.Parse(Console.ReadLine() ?? "0");
            Persona persona = personas.Find(p => p.Identificacion == id);
            if (persona == null)
            {
                Console.WriteLine("No se encontró ninguna persona con esa identificación.");
            }
            return persona;
        }

        static void CambiarEstadoCivil()
        {
            Persona persona = BuscarPersona();
            if (persona != null)
            {
                Console.Write("Ingrese el nuevo estado civil: ");
                string nuevo = Console.ReadLine();
                persona.CambiarEstadoCivil(nuevo);
            }
        }

        static void CambiarCursoEstudiante()
        {
            Persona persona = BuscarPersona();
            if (persona is Estudiante est)
            {
                Console.Write("Ingrese el nuevo curso: ");
                string nuevoCurso = Console.ReadLine();
                est.MatricularEnNuevoCurso(nuevoCurso);
            }
            else
            {
                Console.WriteLine("La persona no es un estudiante.");
            }
        }

        static void CambiarFacultadProfesor()
        {
            Persona persona = BuscarPersona();
            if (persona is Profesor prof)
            {
                Console.Write("Ingrese la nueva facultad: ");
                string nuevaFac = Console.ReadLine();
                prof.CambiarFacultad(nuevaFac);
            }
            else
            {
                Console.WriteLine("La persona no es un profesor.");
            }
        }

        static void CambiarDependenciaAdmin()
        {
            Persona persona = BuscarPersona();
            if (persona is Administrativo admin)
            {
                Console.Write("Ingrese la nueva dependencia: ");
                string nuevaDep = Console.ReadLine();
                admin.CambiarDependencia(nuevaDep);
            }
            else
            {
                Console.WriteLine("La persona no es un administrativo.");
            }
        }

        static void CambiarLaborServicio()
        {
            Persona persona = BuscarPersona();
            if (persona is ServiciosVarios serv)
            {
                Console.Write("Ingrese la nueva labor: ");
                string nuevaLabor = Console.ReadLine();
                serv.CambiarLabor(nuevaLabor);
            }
            else
            {
                Console.WriteLine("La persona no pertenece al personal de servicios varios.");
            }
        }
    }
}
    

   
