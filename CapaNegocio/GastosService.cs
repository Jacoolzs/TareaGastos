using CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    public class GastosService
    {
        public List<Gastos> gastos = new List<Gastos>();
        private GuardarGastos _repo = new GuardarGastos();
        // Constructor que carga los datos de los gastos al iniciar el servicio
        public GastosService() 
        {
            CargarDatos();
        }

        // Método para cargar los datos de los gastos desde el repositorio
        public bool CargarDatos()
        {
            try
            {
                gastos = _repo.LeerTodos();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            
        }

        // Método para guardar los datos de los gastos en el repositorio
        public bool GuardarDatos()
        {
            try
            {
                _repo.GuardarTodo(gastos);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            
        }

        // Método para verificar si existen gastos en la lista
        public bool ExistenGastos()
        {
            return gastos.Count > 0;
        }

        // Método para agregar un nuevo gasto a la lista
        public string AgregarGasto(decimal monto, DateTime fecha, string concepto, string idCategoria, CategoriaService categoriaService)
        {
            if (monto <= 0)
            {
                return "El monto del gasto debe ser mayor a cero.";
            }
            Categoria categoria = categoriaService.ObtenerCategoriaPorId(idCategoria);
            Gastos gasto = new Gastos(monto, fecha, concepto,categoria.Id);
            gastos.Add(gasto);
            categoria.GastosTotales += gasto.Monto;
            if(GuardarDatos()&&categoriaService.GuardarDatos())
            {
                return "Gasto agregado exitosamente.";
            }
            else
            {
                return "Error al agregar el gasto. Inténtalo nuevamente.";
            }
        }

        // Método para eliminar un gasto de la lista por su ID
        public string EliminarGasto(string idGasto, CategoriaService categoriaService)
        {
            Gastos gasto = ObtenerGastoPorId(idGasto.ToUpper());
            Categoria categoria = categoriaService.ObtenerCategoriaPorId(gasto.IdCategoria);

            gastos.Remove(gasto);
            categoria.GastosTotales -= gasto.Monto;
            if (GuardarDatos() && categoriaService.GuardarDatos())
            {
                return "Gasto eliminado exitosamente.";
            }
            else
            {
                return "Error al eliminar el gasto. Inténtalo nuevamente.";
            }

        }

        // Método para modificar un gasto existente en la lista por su ID
        public string ModificarGasto(string idGasto, decimal nuevoMonto, DateTime nuevaFecha, string nuevoConcepto, string idNuevaCategoria, CategoriaService categoriaService)
        {
            Categoria nuevaCategoria = categoriaService.ObtenerCategoriaPorId(idNuevaCategoria);
            Gastos gasto = ObtenerGastoPorId(idGasto.ToUpper());
            Categoria categoria = categoriaService.ObtenerCategoriaPorId(gasto.IdCategoria);

            categoria.GastosTotales -= gasto.Monto;
            gasto.Monto = nuevoMonto;
            gasto.Fecha = nuevaFecha;
            gasto.Concepto = nuevoConcepto;
            gasto.IdCategoria = idNuevaCategoria;
            categoria = nuevaCategoria;
            categoria.GastosTotales += gasto.Monto;

            if (GuardarDatos() && categoriaService.GuardarDatos())
            {
                return "Gasto modificado exitosamente.";
            }
            else
            {
                return "Error al modificar el gasto. Inténtalo nuevamente.";
            }
        }

        // Método para obtener la lista completa de gastos
        public List<Gastos> ObtenerGastos()
        {
            return gastos;
        }

        //  Método para obtener un gasto específico por su ID
        public Gastos ObtenerGastoPorId(string id)
        {
            var gastos = ObtenerGastos();
            var gasto = gastos.FirstOrDefault(g => 
            g.ShortId == id.ToUpper() ||
            g.Id == id.ToUpper());

            if (gasto == null)
            {
                throw new Exception("ID de gasto no válido.");
            }

            return gasto;
        }

        // Método para buscar gastos por categoría
        public List<Gastos> BuscarGastosPorCategoria(string idCategoria, CategoriaService categoriaService)
        {
            Categoria categoria = categoriaService.ObtenerCategoriaPorId(idCategoria);
            List<Gastos> gastos = ObtenerGastos();
            List<Gastos> gastosCategoria = new() ;

             foreach (Gastos gasto in gastos)
            {
                if (gasto.IdCategoria == categoria.Id)
                    gastosCategoria.Add(gasto);
            }

            return gastosCategoria;
        }

        // Método para buscar gastos por un rango de fechas
        public List<Gastos> BuscarGastosPorFechas(DateTime fechaInicial, DateTime fechaFinal)
        {
            List<Gastos> gastosFecha = new List<Gastos>();
            foreach (Gastos gasto in gastos)
            {
                if (gasto.Fecha.Date >= fechaInicial.Date && gasto.Fecha.Date <= fechaFinal.Date)
                    gastosFecha.Add(gasto);
            }
            return gastosFecha;
        }

        // Método para mostrar el total de gastos registrados
        public decimal MostrarTotalGastos()
        {
            List<Gastos> gastos = ObtenerGastos();
            decimal total = 0;

            foreach (Gastos gasto in gastos)
            {
                total += gasto.Monto;
            }
            return total;
        }
        public Dictionary<string,decimal> MostrarTotalPorMesAño()
        {
            Dictionary<string, decimal> totalPorMesAño = new();
            List<Gastos> gastos = ObtenerGastos();

            foreach (var gasto in gastos)
            {
                string llave = $"{gasto.Fecha.Year}-{gasto.Fecha.Month}";

                if (totalPorMesAño.ContainsKey(llave))
                    totalPorMesAño[llave] += gasto.Monto;
                else
                    totalPorMesAño[llave] = gasto.Monto;
            }

            return totalPorMesAño;
        }

        // Método para exportar un resumen mensual de gastos a un archivo JSON
        public string ExportarResumenMensual(int año, int mes, CategoriaService categoriaService)
        {
            var gastosDelMes = gastos.Where(g => g.Fecha.Year == año && g.Fecha.Month == mes).ToList();

            if (gastosDelMes.Count == 0)
            {
                return $"No hay gastos registrados en {año}/{mes} para exportar.";
            }

            if (año < 1 || mes < 1 || mes > 12)
            {
                return "Año o mes no válidos. Asegúrate de ingresar un año positivo y un mes entre 1 y 12.";
            }

            var resumen = new
            {
                Periodo = $"{año}-{mes:D2}",
                TotalGastado = gastosDelMes.Sum(g => g.Monto),
                CantidadTransacciones = gastosDelMes.Count,
                DetalleGastos = gastosDelMes.Select(g => new {
                    g.Fecha,
                    g.Monto,
                    g.Concepto,
                    Categoria = categoriaService.ObtenerCategoriaPorId(g.IdCategoria)?.Nombre ?? "Categoría desconocida"
                })
            };

            string nombreArchivo = $"resumen_{año}_{mes:D2}.json";
            _repo.ExportarAJson(nombreArchivo, resumen);

            return $"Resumen exportado exitosamente como: {nombreArchivo}";
        }
    }
}
