using System;
using System.Collections.Generic;

namespace ParqueDiversiones
{
    public class Atraccion
    {
        // Capacidad máxima de la cola
        private const int CAPACIDAD = 30;

        // Cola de espera
        private Queue<Persona> cola;

        public Atraccion()
        {
            cola = new Queue<Persona>();
        }

        // Registrar visitante
        public void RegistrarPersona(string nombre)
        {
            if (cola.Count >= CAPACIDAD)
            {
                Console.WriteLine("\nLa cola está llena (30 personas).");
                return;
            }

            Persona persona = new Persona(nombre);
            cola.Enqueue(persona);

            Console.WriteLine("\nVisitante registrado correctamente.");
        }

        // Permitir subir a la atracción
        public void AtenderPersona()
        {
            if (cola.Count == 0)
            {
                Console.WriteLine("\nNo hay personas esperando.");
                return;
            }

            Persona persona = cola.Dequeue();

            Console.WriteLine($"\n{persona.Nombre} subió a la atracción.");
        }

        // Mostrar toda la cola
        public void MostrarCola()
        {
            if (cola.Count == 0)
            {
                Console.WriteLine("\nNo existen personas esperando.");
                return;
            }

            Console.WriteLine("\n========== COLA DE ESPERA ==========");

            int numero = 1;

            foreach (Persona persona in cola)
            {
                Console.WriteLine($"{numero}. {persona.Nombre}");
                numero++;
            }
        }

        // Mostrar primer visitante
        public void MostrarPrimero()
        {
            if (cola.Count == 0)
            {
                Console.WriteLine("\nLa cola está vacía.");
                return;
            }

            Persona persona = cola.Peek();

            Console.WriteLine($"\nEl siguiente visitante es: {persona.Nombre}");
        }

        // Mostrar cantidad
        public void MostrarCantidad()
        {
            Console.WriteLine($"\nPersonas esperando: {cola.Count}");
        }
    }
}