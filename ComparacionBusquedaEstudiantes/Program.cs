using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComparacionBusquedaEstudiantes
{
    //Clase Estudiante 
    class Estudiante
    {
        //Propiedades
        public int Id { get; set; } //Propiedad para aguardar el ID
        public string Nombre { get; set; }  //Propiedad para guardar el nombre
    }

    class Program
    {
        static Estudiante[] estudiantesArray; //Arreglo donde se almacenarán los estudiantes
        static Dictionary<int, Estudiante> estudiantesDictionary; //Dictionary donde se almacenarán los estudiantes

        static bool datosGenerados = false; //Variable que se encarga de verificar si se crearon los estudiantes

        //Método principal
        static void Main(string[] args)
        {
            int opcion; //Variable para la opción del menú
            do //Ciclo para repetir el menu
            {
                Console.Clear(); //Limpia

                Console.WriteLine("---------- MENÚ PRINCIPAL ----------");
                Console.WriteLine("------------------------------------");

                //Opciones del menú
                Console.WriteLine("1.- Generar Estudiantes");
                Console.WriteLine("2.- Buscar Estudiante");
                Console.WriteLine("3.- Salir");
                Console.WriteLine("------------------------------------");
                Console.Write("Seleccione una opcion: ");
                opcion = Convert.ToInt32(Console.ReadLine()); //Guarda la opcion ingresada

                switch (opcion)
                {
                    //Opción no. 1
                    case 1:
                        GenerarEstudiantes();
                        break;

                    //Opción no. 2
                    case 2:
                        BuscarEstudiante();
                        break;

                    //Opcion no. 3
                    case 3:
                        Console.WriteLine("\nGracias por ingresar :)");
                        break;

                    default:
                        Console.WriteLine("\nOpcion no valida");
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 3); //Repite hasta que opcion sea 3
        }

        //Método que ayuda a generar estudiantes automaticamente
        static void GenerarEstudiantes()
        {
            Console.Clear(); //Limpia

            const int cantidad = 100000; //Cantidad de estudiantes

            estudiantesArray = new Estudiante[cantidad]; //Arreglo con el tamaño indicado 

            estudiantesDictionary = new Dictionary<int, Estudiante>(); //Dictionary 

            //Ciclo para generar estudiantes
            for (int i = 0; i < cantidad; i++)
            {
                //Crear objeto estudiante
                Estudiante estudiante = new Estudiante()
                {
                    Id = i + 1, //ID automatico
                    Nombre = "Estudiante " + (i + 1) //Nombre automatico
                };

                estudiantesArray[i] = estudiante; //Guarda el estudiante en el arreglo
                estudiantesDictionary.Add(estudiante.Id, estudiante); //Guarda el estudiante en el Dictionary
            }

            datosGenerados = true; //Cambia el valor a verdadero

            Console.WriteLine("Se generaron los 100,000 estudiantes correctamente :)");
            Console.ReadKey();
        }

        //Metodo para buscar estudiantes
        static void BuscarEstudiante()
        {
            Console.Clear(); //Limpia 

            //Verifica si ya existen los  estudiantes
            if (!datosGenerados)
            {
                Console.WriteLine("Estudiantes anteriormente NO generados"); 
                Console.WriteLine("Primero debe generar a los estudiantes");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("---------- BÚSQUEDA DE ESTUDIANTE ----------");
            Console.Write("Ingrese el ID del estudiante: "); //Solicitamos el ID
            int idBuscar = Convert.ToInt32(Console.ReadLine()); //Guardamos el ID ingresado anteriormente 

            //Búaqueda en el ARRAY
            Stopwatch swArray = new Stopwatch(); //Objeto Stopwatch
            swArray.Start(); //Ayuda a empezar a tomar el tiempo
            Estudiante encontradoArray = null; //variable para guardar el estudiante encontrado 

            foreach (Estudiante estudiante in estudiantesArray)
            {
                //Ayuda a comparar los ID
                if (estudiante.Id == idBuscar)
                {
                    //Guarda el estudiante encontrado
                    encontradoArray = estudiante;
                    break;
                }
            }
            swArray.Stop(); //Ayuda a detener el tiempo

            //Búsqueda DICTIONARY 

            Stopwatch swDictionary = new Stopwatch(); //Crear Stopwatch

            swDictionary.Start(); //Inicia el tiempo

            Estudiante encontradoDictionary = null; //Variable para guardar resultado

            //Buscar directamente por clave
            estudiantesDictionary.TryGetValue(idBuscar, out encontradoDictionary);

            swDictionary.Stop(); //Detene el tiempo

            //Los resultados
            Console.WriteLine("\n---------- RESULTADOS ----------");

            //Verificar si se encontró
            if (encontradoArray != null)
            {
                Console.WriteLine("\nEstudiante encontrado:");
                //Se muestran los resultados de la busqueda 
                Console.WriteLine("ID: " + encontradoArray.Id);
                Console.WriteLine("Nombre: " + encontradoArray.Nombre);
            }
            else
            {
                Console.WriteLine("\nNo se encontró el estudiante");
            }

            //Se muestra los tiempos
            Console.WriteLine("\n---------- TIEMPOS DE BÚSQUEDA ----------");

            //Tiempo con el Array
            Console.WriteLine("\nBúsqueda con el Array:");
            Console.WriteLine(swArray.ElapsedTicks + " ticks");

            //Tiempo con el Dictionary
            Console.WriteLine("\nBúsqueda con el Dictionary:");
            Console.WriteLine(swDictionary.ElapsedTicks + " ticks");

            Console.ReadKey();
        }
    }
}
