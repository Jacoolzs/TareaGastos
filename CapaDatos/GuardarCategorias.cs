using CapaEntidades;

namespace CapaDatos
{
    using System.Text.Json;
    using System.IO;

    public class GuardarCategorias
    {
        private readonly string _rutaArchivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "categorias.json");

        // Guarda la lista completa de categorías en el archivo JSON
        public void GuardarTodo(List<Categoria> listaCompleta)
        {
            var opciones = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(listaCompleta, opciones);
            
            File.WriteAllText(_rutaArchivo, jsonString);
        }

        // Lee todas las categorías desde el archivo JSON y las devuelve como una lista

        public List<Categoria> LeerTodos()
        {
            if (!File.Exists(_rutaArchivo))
                return new List<Categoria>();

            string contenido = File.ReadAllText(_rutaArchivo);

            return JsonSerializer.Deserialize<List<Categoria>>(contenido) ?? new List<Categoria>();
        }
    }
}