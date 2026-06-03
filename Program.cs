using System;
using System.Collections.Generic;

namespace GestionVideojuegos
{
    public abstract class Videojuego
    {
        public string Nombre { get; set; }
        public int Publicacion { get; set; }
        public string Estudio { get; set; }

        public Videojuego(string nombre, int publicacion, string estudio)
        {
            Nombre = nombre;
            Publicacion = publicacion;
            Estudio = estudio;
        }

        public abstract void MostrarInformacion();
    }

    public class JuegoShoot : Videojuego
    {
        public int Pegi { get; set; }
        private Random random = new Random();

        public JuegoShoot(string nombre, int publicacion, string estudio, int pegi) 
            : base(nombre, publicacion, estudio)
        {
            Pegi = pegi;
        }

        public int ObtenerHorasCompletado()
        {
            return random.Next(5, 101);
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine($"[Shoot] Nombre: {Nombre} | Año: {Publicacion} | Estudio: {Estudio} | PEGI: {Pegi}+ | Horas estimadas: {ObtenerHorasCompletado()}h");
        }
    }

    public class AventuraGrafica : Videojuego
    {
        public AventuraGrafica(string nombre, int publicacion, string estudio) 
            : base(nombre, publicacion, estudio) { }

        public override void MostrarInformacion()
        {
            Console.WriteLine($"[Aventura Gráfica] Nombre: {Nombre} | Año: {Publicacion} | Estudio: {Estudio}");
        }
    }

    public class Simulacion : Videojuego
    {
        public string Ambito { get; set; }
        private Random random = new Random();

        public Simulacion(string nombre, int publicacion, string estudio, string ambito) 
            : base(nombre, publicacion, estudio)
        {
            Ambito = ambito;
        }

        public int ObtenerTurnosCompletado()
        {
            return random.Next(50, 501);
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine($"[Simulación] Nombre: {Nombre} | Año: {Publicacion} | Estudio: {Estudio} | Ámbito: {Ambito} | Turnos estimados: {ObtenerTurnosCompletado()}");
        }
    }

    class Program
    {
        static List<Videojuego> listaJuegos = new List<Videojuego>();

        static void Main(string[] args)
        {
            int opcion = 0;
            do
            {
                Console.WriteLine("\n--- SISTEMA DE GESTIÓN DE VIDEOJUEGOS ---");
                Console.WriteLine("1. Almacenar videojuego");
                Console.WriteLine("2. Mostrar videojuegos por categoría");
                Console.WriteLine("3. Salir");
                Console.Write("Selecciona una opción: ");
                
                if (int.TryParse(Console.ReadLine(), out opcion))
                {
                    switch (opcion)
                    {
                        case 1:
                            AlmacenarJuego();
                            break;
                        case 2:
                            MostrarPorCategoria();
                            break;
                        case 3:
                            Console.WriteLine("Saliendo del programa...");
                            break;
                        default:
                            Console.WriteLine("Opción no válida.");
                            break;
                    }
                }
            } while (opcion != 3);
        }

        static void AlmacenarJuego()
        {
            Console.WriteLine("\nSelecciona el tipo de juego:");
            Console.WriteLine("1. Juego Shoot");
            Console.WriteLine("2. Aventura Gráfica");
            Console.WriteLine("3. Simulación");
            Console.Write("Opción: ");
            string tipo = Console.ReadLine();

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            Console.Write("Año de publicación: ");
            int publicacion = Convert.ToInt32(Console.ReadLine());
            Console.Write("Estudio de desarrollo: ");
            string estudio = Console.ReadLine();

            switch (tipo)
            {
                case "1":
                    Console.Write("Edad mínima autorizada (PEGI): ");
                    int pegi = Convert.ToInt32(Console.ReadLine());
                    listaJuegos.Add(new JuegoShoot(nombre, publicacion, estudio, pegi));
                    Console.WriteLine("Juego Shoot guardado con éxito.");
                    break;

                case "2":
                    listaJuegos.Add(new AventuraGrafica(nombre, publicacion, estudio));
                    Console.WriteLine("Aventura Gráfica guardada con éxito.");
                    break;

                case "3":
                    Console.Write("Ámbito (ej. ciudades, granjas): ");
                    string ambito = Console.ReadLine();
                    listaJuegos.Add(new Simulacion(nombre, publicacion, estudio, ambito));
                    Console.WriteLine("Juego de Simulación guardado con éxito.");
                    break;

                default:
                    Console.WriteLine("Tipo de juego no válido. No se guardó nada.");
                    break;
            }
        }

        static void MostrarPorCategoria()
        {
            Console.WriteLine("\n¿Qué categoría deseas mostrar?");
            Console.WriteLine("1. Juego Shoot");
            Console.WriteLine("2. Aventura Gráfica");
            Console.WriteLine("3. Simulación");
            Console.Write("Opción: ");
            string cat = Console.ReadLine();

            Console.WriteLine("\n--- LISTADO ---");
            bool encontrado = false;

            foreach (var juego in listaJuegos)
            {
                if (cat == "1" && juego is JuegoShoot)
                {
                    juego.MostrarInformacion();
                    encontrado = true;
                }
                else if (cat == "2" && juego is AventuraGrafica)
                {
                    juego.MostrarInformacion();
                    encontrado = true;
                }
                else if (cat == "3" && juego is Simulacion)
                {
                    juego.MostrarInformacion();
                    encontrado = true;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("No hay juegos registrados en esta categoría.");
            }
        }
    }
}
