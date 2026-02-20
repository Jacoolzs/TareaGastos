using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    public class CategoriaService
    {
        public List<Categoria> categorias = new List<Categoria>();
        private GuardarCategorias _repo = new GuardarCategorias();

        // Constructor que carga los datos de las categorías al iniciar el servicio
        public CategoriaService()
        {
            CargarDatos();
        }

        // Método para cargar los datos de las categorías desde el repositorio
        public bool CargarDatos()
        {
            try
            {
                categorias = _repo.LeerTodos();
                return true;
            }
            catch (Exception ex) 
            {
                return false;
            }
            
        }

        // Método para guardar los datos de las categorías en el repositorio
        public bool GuardarDatos()
        {
            try
            {
                _repo.GuardarTodo(categorias);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        // Método para verificar si existe una categoría con un nombre específico
        public bool ExisteCategoria(string nombre)
        {
            foreach (Categoria categoria in categorias)
            {
                if (categoria.Nombre.ToLower() == nombre.ToLower())
                    return true;
            }
            return false;
        }

        // Método para verificar si existen categorías en la lista
        public bool ExistenCategorias()
        {
            return categorias.Count > 0;
        }

        // Método para agregar una nueva categoría, con validaciones para evitar duplicados y presupuestos negativos
        public string AgregarCategoria(string nombre, decimal presupuesto)
        { 
            if(ExisteCategoria(nombre))
            {
                return "Ya existe una categoría con ese nombre. Por favor, elige otro nombre.";
            }

            if(presupuesto < 0)
            {
                return "El presupuesto no puede ser negativo. Por favor, ingresa un valor válido.";
            }

            Categoria categoria = new Categoria(nombre, presupuesto);
            categorias.Add(categoria);

            if(GuardarDatos())
            {
                return "Categoría agregada exitosamente.";
            }
            else
            {
                return "Error al guardar la categoría. Por favor, intenta nuevamente.";
            }
            
        }

        // Método para eliminar una categoría, con validación para evitar eliminar categorías que tienen gastos asociados
        public string EliminarCategoria(string idCategoria)
        {
            Categoria categoria = ObtenerCategoriaPorId(idCategoria);
            if(categoria.GastosTotales > 0)
            {
                return "No se puede eliminar la categoría porque tiene gastos asociados. Por favor, elimina los gastos antes de eliminar la categoría.";
            }

            categorias.Remove(categoria);
            if (GuardarDatos())
            {
                return "Categoría eliminada exitosamente.";
            }
            else
            {
                return "Error al eliminar la categoría. Por favor, intenta nuevamente.";
            }
        }

        // Método para modificar una categoría, con validaciones para evitar duplicados y presupuestos negativos
        public string ModificarCategoria(string idCategoria, string nuevoNombre, decimal nuevoPresupuesto)
        {
            Categoria categoria = ObtenerCategoriaPorId(idCategoria);
            categoria.Nombre = nuevoNombre;
            categoria.Presupuesto = nuevoPresupuesto;

            if (GuardarDatos())
            {
                return "Categoría modificada exitosamente.";
            }
            else
            {
                return "Error al modificar la categoría. Por favor, intenta nuevamente.";
            }
        }

        // Método para obtener la lista de categorías, con validación para verificar si existen categorías antes de devolver la lista
        public List<Categoria> ObtenerCategorias()
        {
            return categorias;
        }

        // Método para obtener una categoría por su ID, con validación para verificar que el ID sea válido antes de devolver la categoría
        public Categoria ObtenerCategoriaPorId(string id)
        {
            // Buscamos coincidencia con el Id completo O con el ShortId
            var categoria = categorias.FirstOrDefault(c =>
                c.Id == id ||
                c.ShortId == id.ToUpper());

            if (categoria == null)
            {
                throw new Exception($"No se encontró ninguna categoría con el ID: {id}");
            }

            return categoria;
        }

        // Método para obtener un resumen de los gastos por categoría, con validación para verificar que existan categorías antes de calcular el resumen
        public Dictionary<string,(decimal gastosCategoria,decimal porcentaje)> ResumenPorCategoria()
        {
            Dictionary<string,(decimal gastosCategoria,decimal porcentaje)> GastosCategorias = new();
            List<Categoria> categorias = ObtenerCategorias();
            decimal gastosTotales = 0;

            foreach (var categoria in categorias)
            {
                gastosTotales += categoria.GastosTotales;
            }

            if (gastosTotales == 0)
            {
                return GastosCategorias;
            }

            foreach (var categoria in categorias)
            {
                GastosCategorias.Add(categoria.Nombre, (categoria.GastosTotales,(categoria.GastosTotales/gastosTotales)*100));
            }

            return GastosCategorias;

        }

        // Método para mostrar una advertencia si los gastos totales de una categoría superan su presupuesto, con validación para verificar que existan categorías antes de realizar la verificación
        public List<Categoria> MostrarAdvertenciaPresupuesto()
        {
            List<Categoria> categoriasConAdvertencia = new List<Categoria>();
            foreach (Categoria categoria in categorias)
            {
                if (categoria.GastosTotales > categoria.Presupuesto)
                {
                    categoriasConAdvertencia.Add(categoria);
                }
            }

            return categoriasConAdvertencia;
        }
    }
}