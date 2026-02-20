using CapaNegocio;
using CapaPresentacion;

namespace CapaPresentacion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CategoriaService categoriaService = new CategoriaService();
            GastosService gastosService = new GastosService();
            // Cargar datos al iniciar la aplicación
            categoriaService.CargarDatos();
            gastosService.CargarDatos();
            int opcion;
            bool salir = false;
            // Menu principal
            while (!salir)
            {
                Console.Clear();
                opcion = ValidarInputs.ValidarOpcion("""
                    Introduzca una opción:
                    1- Categorías
                    2- Gastos
                    3- Resumenes
                    4- Salir y guardar
                    """, 1, 4);

                switch (opcion)
                {
                    case 1:
                        Console.Clear();
                        MenuCategorias.ManejarMenuCategorias(categoriaService);
                        break;
                    case 2:
                        Console.Clear();
                        MenuGastos.ManejarMenuGastos(gastosService, categoriaService);
                        break;
                    case 3:
                        Console.Clear();
                        MenuResumenes.ManejarMenuResumenes(gastosService,categoriaService);
                        break;
                    case 4:
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Introduzca una opcion valida");
                        break;
                }
            }
            // Guardar datos al salir de la aplicación
            categoriaService.GuardarDatos();
            gastosService.GuardarDatos();
        }
    }
}
