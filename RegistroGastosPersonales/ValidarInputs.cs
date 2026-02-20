using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace CapaPresentacion
{
    public static class ValidarInputs
    {

        /// Método para validar un número decimal positivo
        public static decimal ValidarDecimal(string mensaje)
        {
            decimal valor;
            Console.WriteLine(mensaje);
            while (!decimal.TryParse(Console.ReadLine(), out valor) || valor < 0)
            {
                Console.WriteLine("Valor no válido. Por favor, introduzca un número decimal positivo.");
            }
            return valor;
        }

        /// Método para validar una fecha en formato "dd/MM/yyyy"
        public static DateTime ValidarFecha(string mensaje)
        {
            DateTime fecha;
            Console.WriteLine(mensaje);
            while (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", null, DateTimeStyles.None, out fecha))
            {
                Console.WriteLine("Fecha no válida. Por favor, introduzca una fecha en formato válido (por ejemplo, 01/01/2024).");
            }
            return fecha;
        }

        /// Método para validar una opción dentro de un rango específico
        public static int ValidarOpcion(string mensaje, int min, int max)
        {
            int opcion;
            Console.WriteLine(mensaje);
            while (!int.TryParse(Console.ReadLine(), out opcion) || opcion < min || opcion > max)
            {
                Console.WriteLine($"Opción no válida. Por favor, introduzca una opción entre {min} y {max}.");
            }
            return opcion;
        }

        /// Método para validar una cadena de texto no vacía
        public static string ValidarString(string mensaje)
        {
            string input;
            Console.WriteLine(mensaje);
            while (string.IsNullOrWhiteSpace(input = Console.ReadLine()))
            {
                Console.WriteLine("Entrada no válida. Por favor, introduzca un valor no vacío.");
            }
            return input;
        }

        /// Método para validar un número entero positivo
        public static int ValidarEntero(string mensaje)
        {
            int valor;
            Console.WriteLine(mensaje);
            while (!int.TryParse(Console.ReadLine(), out valor) || valor < 0)
            {
                Console.WriteLine("Valor no válido. Por favor, introduzca un número entero positivo.");
            }
            return valor;

        }
    }
}
