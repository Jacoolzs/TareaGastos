using CapaNegocio;
using System.Security.Cryptography;

namespace CapaPresentacion
{
    public static class MenuResumenes
    {
        // Maneja las opciones seleccionadas por el usuario en el menú de gastos, llamando a los métodos correspondientes para cada opción. Si el usuario selecciona una opción no válida, muestra un mensaje indicando que se debe introducir una opción válida.
        public static void ManejarMenuResumenes(GastosService gastosService, CategoriaService categoriaService)
        {
            int seleccion = MostrarMenuResumenes();
            switch (seleccion)
            {
                case 1:
                    Console.Clear();
                    ResumenTotalGeneral(gastosService, categoriaService);

                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    break;
                case 2:
                    Console.Clear();
                    ResumenPorCategoria(categoriaService,gastosService);

                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    break;
                case 3:
                    Console.Clear();
                    ResumenPorMesAño(gastosService,categoriaService);

                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    break;
                case 4:
                    Console.Clear();
                    MostrarAdvertencias(categoriaService,gastosService);

                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    break;
                case 5:
                    Console.Clear();
                    GenerarResumenPorFecha(gastosService,categoriaService);

                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    break;
                case 6:
                    break;
                default:
                    Console.WriteLine("Introduzca una opcion valida");
                    break;
            }
        }

        // Muestra el menú de opciones para los resúmenes y valida la opción seleccionada por el usuario, asegurándose de que esté dentro del rango permitido (1-6). Devuelve la opción seleccionada por el usuario.
        public static int MostrarMenuResumenes()
        {
            int opcion;

            opcion = ValidarInputs.ValidarOpcion("""
                Introduzca una opción:
                1- Resumen general
                2- Resumen general por categoría
                3- Resumen general por año/mes
                4- Mostrar advertencias de presupuesto
                5- Generar resumen por fecha
                6- Volver al menú principal
                """, 1, 6);

            return opcion;
        }

        // Genera un resumen general de los gastos totales utilizando el método MostrarTotalGastos() del servicio de gastos. Si no existen gastos, muestra un mensaje indicando que se deben crear algunos primero. De lo contrario, muestra el total de los gastos.
        public static void ResumenTotalGeneral(GastosService gastosService, CategoriaService categoriaService)
        {
            try
            {
                if (!gastosService.ExistenGastos())
                {
                    Console.WriteLine("No existen gastos. Por favor cree algunos primero.");
                    return;
                }
                decimal TotalDeGastos = gastosService.MostrarTotalGastos();
                Console.WriteLine($"El total de los gastos es de {TotalDeGastos}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            
        }

        // Genera un resumen de los gastos totales por categoría utilizando el método ResumenPorCategoria() del servicio de categorías. Si no existen gastos, muestra un mensaje indicando que se deben crear algunos primero. De lo contrario, muestra el nombre de cada categoría, los gastos totales asociados a esa categoría y el porcentaje que representa del total de gastos.
        public static void ResumenPorCategoria(CategoriaService categoriaService, GastosService gastosService)
        {
            try
            {
                if (!gastosService.ExistenGastos())
                {
                    Console.WriteLine("No existen gastos. Por favor cree algunos primero.");
                    return;
                }
                var resumen = categoriaService.ResumenPorCategoria();

                if (resumen.Count > 0)
                {
                    foreach (var item in resumen)
                    {
                        Console.WriteLine($"Nombre de la categoria: {item.Key} - Gastos totales: {Math.Round(item.Value.gastosCategoria)} - Porcentaje del total de gastos {Math.Round(item.Value.porcentaje)}%\n");
                    }
                }
                else
                {
                    Console.WriteLine("No hay gastos registrados!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error {ex.Message}");
            }
            
        }

        // Genera un resumen de los gastos totales por mes y año utilizando el método MostrarTotalPorMesAño() del servicio de gastos. Si no existen gastos, muestra un mensaje indicando que se deben crear algunos primero. De lo contrario, muestra el año/mes y el total de los gastos asociados a ese período.
        public static void ResumenPorMesAño(GastosService gastosService, CategoriaService categoriaService)
        {
            try
            {
                if (!gastosService.ExistenGastos())
                {
                    Console.WriteLine("No existen gastos. Por favor cree algunos primero.");
                    return;
                }
                var resumenMesPorAnio = gastosService.MostrarTotalPorMesAño();

                if (resumenMesPorAnio != null)
                {
                    foreach (var item in resumenMesPorAnio)
                    {
                        Console.WriteLine($"Año/Mes: {item.Key} - Total de gastos: {Math.Round(item.Value)}\n");
                    }
                }
                else
                {
                    Console.WriteLine("No hay gastos registrados!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error {ex.Message}");
            }

        }

        // Muestra advertencias de presupuesto para las categorías utilizando el método MostrarAdvertenciaPresupuesto() del servicio de categorías. Si no existen gastos, muestra un mensaje indicando que se deben crear algunos primero. De lo contrario, muestra el nombre de cada categoría que ha excedido su presupuesto, el presupuesto asignado a esa categoría y el total de gastos asociados a esa categoría.
        public static void MostrarAdvertencias(CategoriaService categoriaService, GastosService gastosService)
        {
            try
            {
                if (!gastosService.ExistenGastos())
                {
                    Console.WriteLine("No existen gastos. Por favor cree algunos primero.");
                    return;
                }
                var advertencias = categoriaService.MostrarAdvertenciaPresupuesto();

                if (advertencias.Count > 0)
                {
                    Console.WriteLine("Advertencias:");
                    foreach (var advertencia in advertencias)
                    {
                        Console.WriteLine($"La categoria {advertencia.Nombre} excedio su presupuesto de {advertencia.Presupuesto} y tiene un total de {advertencia.GastosTotales} gastos.\n");
                    }
                }
                else
                {
                    Console.WriteLine("No hay advertencias.");
                }
            }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
        }

        // Genera un resumen de los gastos para un mes y año específicos utilizando el método ExportarResumenMensual() del servicio de gastos. Solicita al usuario que ingrese el mes y el año para el resumen, validando que el mes esté entre 1 y 12. Si no existen gastos, muestra un mensaje indicando que se deben crear algunos primero. De lo contrario, muestra el resumen mensual generado.
        public static void GenerarResumenPorFecha(GastosService gastosService, CategoriaService categoriaService)
        {
            try
            {
                int mes = ValidarInputs.ValidarOpcion("Ingrese el mes para el resumen (1-12): ", 1, 12);
                int año = ValidarInputs.ValidarEntero("Ingrese el año para el resumen: ");
                if (!gastosService.ExistenGastos())
                {
                    Console.WriteLine("No existen gastos. Por favor cree algunos primero.");
                    return;
                }
                Console.WriteLine(gastosService.ExportarResumenMensual(año, mes, categoriaService));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
