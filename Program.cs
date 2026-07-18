using System;

namespace ParqueDiversiones
{
    class Program
    {
        static void Main(string[] args)
        {
            Atraccion atraccion = new Atraccion();

            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("=======================================");
                Console.WriteLine(" PARQUE DE DIVERSIONES");
                Console.WriteLine(" Sistema de Cola de Espera");
                Console.WriteLine("=======================================");
                Console.WriteLine("1. Registrar visitante");
                Console.WriteLine("2. Permitir ingreso a la atracción");
                Console.WriteLine("3. Mostrar cola");
                Console.WriteLine("4. Mostrar siguiente visitante");
                Console.WriteLine("5. Cantidad de personas");
                Console.WriteLine("6. Salir");
                Console.Write("\nSeleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = 0;
                }

                Console.Clear();

                switch (opcion)
                {
                    case 1:

                        Console.Write("Ingrese el nombre del visitante: ");
                        string nombre = Console.ReadLine();

                        atraccion.RegistrarPersona(nombre);

                        break;

                    case 2:

                        atraccion.AtenderPersona();

                        break;

                    case 3:

                        atraccion.MostrarCola();

                        break;

                    case 4:

                        atraccion.MostrarPrimero();

                        break;

                    case 5:

                        atraccion.MostrarCantidad();

                        break;

                    case 6:

                        Console.WriteLine("Gracias por utilizar el sistema.");

                        break;

                    default:

                        Console.WriteLine("Opción incorrecta.");

                        break;
                }

                if (opcion != 6)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 6);
        }
    }
}
