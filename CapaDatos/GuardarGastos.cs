using CapaEntidades;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace CapaDatos
{
    public class GuardarGastos
    {
        private readonly string _rutaArchivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "gastos.json");

        // Guarda la lista completa de gastos en el archivo JSON
        public void GuardarTodo(List<Gastos> listaCompleta)
        {
            var opciones = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(listaCompleta, opciones);

            File.WriteAllText(_rutaArchivo, jsonString);
        }

        // Lee todos los gastos desde el archivo JSON y devuelve una lista de objetos Gastos
        public List<Gastos> LeerTodos()
        {
            if (!File.Exists(_rutaArchivo))
                return new List<Gastos>();

            string contenido = File.ReadAllText(_rutaArchivo);

            return JsonSerializer.Deserialize<List<Gastos>>(contenido) ?? new List<Gastos>();
        }

        // Método adicional para exportar cualquier objeto a un archivo JSON con un nombre específico

        public void ExportarAJson(string nombreArchivo, object datos)
        {
            string rutaDinamica = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, nombreArchivo);

            var opciones = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(datos, opciones);

            File.WriteAllText(rutaDinamica, jsonString);
        }
    }
}
