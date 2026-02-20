using CapaNegocio;

namespace CapaPresentacion
{
    public static class MenuGastos
    {

        // Maneja las opciones del menú de gastos
        public static void ManejarMenuGastos(GastosService gastosService, CategoriaService categoriaService)
        {
            int seleccion = MostrarMenuGastos();
            switch (seleccion)
            {
                case 1:
                    Console.Clear();
                    AgregarGastos(gastosService, categoriaService);

                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    break;
                case 2:
                    Console.Clear();
                    EliminarGastos(gastosService,categoriaService);

                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    break;
                case 3:
                    Console.Clear();
                    ModificarGastos(gastosService, categoriaService);

                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    break;
                case 4:
                    Console.Clear();
                    MostrarGastos(gastosService, categoriaService);

                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    break;
                case 5:
                    Console.Clear();
                    MostrarGastosPorCategoria(gastosService, categoriaService);

                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    break;
                case 6:
                    Console.Clear();
                    MostrarGastosPorFechas(gastosService, categoriaService);

                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    break;
                case 7:
                    Console.Clear();
                    break;
                default:
                    Console.WriteLine("Introduzca una opcion valida");
                    break;
            }
        }

        // Muestra el menú de gastos y valida la opción seleccionada por el usuario
        public static int MostrarMenuGastos()
        {
            int opcion;

            opcion = ValidarInputs.ValidarOpcion("""
                Introduzca una opción:
                1- Agregar gasto
                2- Eliminar gasto
                3- Modificar gasto
                4- Mostrar gastos
                5- Mostrar gastos por categoria
                6- Mostrar gastos por rango de fechas
                7- Volver al menú principal
                """, 1, 7);

            return opcion;
        }

        // Muestra la lista de gastos registrados, si no hay gastos muestra un mensaje indicando que no existen
        public static void MostrarGastos(GastosService gastosService, CategoriaService categoriaService)
        {
            try
            {
                if (!gastosService.ExistenGastos())
                {
                    Console.WriteLine("No existen gastos. Por favor cree algunas primero.");
                    return;
                }
                var gastos = gastosService.ObtenerGastos();
                foreach (var gasto in gastos)
                {
                    Console.WriteLine($"Monto: {gasto.Monto}, Fecha: {gasto.Fecha.ToShortDateString()}, Concepto: {gasto.Concepto}, Categoría: {categoriaService.ObtenerCategoriaPorId(gasto.IdCategoria).Nombre}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al mostrar los gastos: {ex.Message}");
            }

        }

        // Permite al usuario agregar un nuevo gasto, solicitando el monto, fecha, concepto y categoría del gasto. Si no existen categorías, muestra un mensaje indicando que se deben agregar categorías primero.
        public static void AgregarGastos(GastosService gastosService, CategoriaService categoriaService)
        {
            try
            {
                string mensaje;
                if (!categoriaService.ExistenCategorias())
                {
                    Console.WriteLine("No existen categorias, por favor primero agregar una!");
                    return;
                }
                var categorias = categoriaService.ObtenerCategorias();
                decimal monto;
                string categoriaId;
                DateTime fecha;
                string concepto;
                int contador = 1;

                monto = ValidarInputs.ValidarDecimal("Introduzca el monto del gasto");

                fecha = ValidarInputs.ValidarFecha("Introduzca la fecha del gasto (formato: dd/MM/yyyy)");

                concepto = ValidarInputs.ValidarString("Introduzca el concepto del gasto");

                Console.WriteLine("CATEGORIAS");

                foreach (var categoria in categorias)
                {
                    Console.WriteLine($"ID: {categoria.ShortId}, Nombre: {categoria.Nombre}");
                    contador++;
                }
                categoriaId = ValidarInputs.ValidarString("Introduzca la categoria");


                Console.WriteLine(mensaje = gastosService.AgregarGasto(monto, fecha, concepto, categoriaId, categoriaService));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al agregar el gasto: {ex.Message}");
            }
        }

        // Permite al usuario modificar un gasto existente, solicitando el ID del gasto a modificar y los nuevos datos (monto, fecha, concepto y categoría). Si no existen gastos, muestra un mensaje indicando que se deben agregar gastos primero.
        public static void ModificarGastos(GastosService gastosService, CategoriaService categoriaService)
        {
            try
            {
                if (!gastosService.ExistenGastos())
                {
                    Console.WriteLine("No existen gastos. Por favor cree algunos primero.");
                    return;
                }
                decimal nuevoMonto;
                DateTime nuevaFecha;
                string nuevoConcepto;
                string idNuevaCategoria;

                var categorias = categoriaService.ObtenerCategorias();

                int contador = 1;
                int contadorCategoria = 1;

                foreach (var gasto in gastosService.ObtenerGastos())
                {
                    Console.WriteLine($"Id: {gasto.ShortId}, Monto: {gasto.Monto}, Fecha: {gasto.Fecha.ToShortDateString()}, Concepto: {gasto.Concepto}, Categoría: {categoriaService.ObtenerCategoriaPorId(gasto.IdCategoria).Nombre}");
                    contador++;
                }

                string gastoId = ValidarInputs.ValidarString("Introduzca el ID del gasto que desea modificar");

                nuevoMonto = ValidarInputs.ValidarDecimal("Introduzca el nuevo monto del gasto");

                nuevaFecha = ValidarInputs.ValidarFecha("Introduzca la nueva fecha del gasto (formato: dd/MM/yyyy)");

                nuevoConcepto = ValidarInputs.ValidarString("Introduzca el nuevo concepto del gasto");

                Console.WriteLine("CATEGORIAS");

                foreach (var categoria in categorias)
                {
                    Console.WriteLine($"ID: {categoria.ShortId}, Nombre: {categoria.Nombre}");
                    contadorCategoria++;
                }

                idNuevaCategoria = ValidarInputs.ValidarString("Introduzca la nueva categoria");

                Console.WriteLine(gastosService.ModificarGasto(gastoId, nuevoMonto, nuevaFecha, nuevoConcepto, idNuevaCategoria,categoriaService));
            }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al modificar el gasto: {ex.Message}");
                }
            }

        // Permite al usuario eliminar un gasto existente, solicitando el ID del gasto a eliminar. Si no existen gastos, muestra un mensaje indicando que se deben agregar gastos primero.
        public static void EliminarGastos(GastosService gastosService, CategoriaService categoriaService)
        {
            try
            {
                if (!gastosService.ExistenGastos())
                {
                    Console.WriteLine("No existen gastos. Por favor cree algunos primero.");
                    return;
                }
                int contador = 1;
                foreach (var gasto in gastosService.ObtenerGastos())
                {
                    Console.WriteLine($"Id: {gasto.ShortId}, Monto: {gasto.Monto}, Fecha: {gasto.Fecha.ToShortDateString()}, Concepto: {gasto.Concepto}, Categoría: {categoriaService.ObtenerCategoriaPorId(gasto.IdCategoria).Nombre}");
                    contador++;
                }

                string gastoId = ValidarInputs.ValidarString("Introduzca el ID del gasto que desea eliminar");

                Console.WriteLine(gastosService.EliminarGasto(gastoId, categoriaService));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar el gasto: {ex.Message}");
            }
        }

        // Permite al usuario mostrar los gastos registrados por categoría, solicitando el ID de la categoría. Si no existen gastos, muestra un mensaje indicando que se deben agregar gastos primero.
        public static void MostrarGastosPorCategoria(GastosService gastosService, CategoriaService categoriaService)
        {
            try
            {
                if (!gastosService.ExistenGastos())
                {
                    Console.WriteLine("No existen gastos. Por favor cree algunos primero.");
                    return;
                }
                var categorias = categoriaService.ObtenerCategorias();
                foreach (var categoria in categorias)
                {
                    Console.WriteLine($"ID: {categoria.ShortId}, Nombre: {categoria.Nombre}");
                }
                string categoriaId = ValidarInputs.ValidarString("Introduzca el ID de la categoría para mostrar sus gastos");
                var gastosPorCategoria = gastosService.BuscarGastosPorCategoria(categoriaId,categoriaService);
                if (gastosPorCategoria.Count > 0)
                {
                    foreach (var gasto in gastosPorCategoria)
                    {
                        Console.WriteLine($"Monto: {gasto.Monto} - Fecha: {gasto.Fecha.ToShortDateString()} - Concepto: {gasto.Concepto} - Categoría: {categoriaService.ObtenerCategoriaPorId(gasto.IdCategoria).Nombre}\n");
                    }
                }
                else
                {
                    Console.WriteLine("No hay gastos registrados para esta categoría.");
                }
            }
            catch
            (Exception ex)
            {
                Console.WriteLine($"Error al mostrar los gastos por categoría: {ex.Message}");
            }
        }

        // Permite al usuario mostrar los gastos registrados por un rango de fechas, solicitando la fecha de inicio y la fecha de fin. Si no existen gastos, muestra un mensaje indicando que se deben agregar gastos primero.
        public static void MostrarGastosPorFechas(GastosService gastosService, CategoriaService categoriaService)
        {
            try
            {
                if (!gastosService.ExistenGastos())
                {
                    Console.WriteLine("No existen gastos. Por favor cree algunos primero.");
                    return;
                }
                DateTime fechaInicio = ValidarInputs.ValidarFecha("Introduzca la fecha de inicio (formato: dd/MM/yyyy)");
                DateTime fechaFin = ValidarInputs.ValidarFecha("Introduzca la fecha de fin (formato: dd/MM/yyyy)");
                var gastosPorFechas = gastosService.BuscarGastosPorFechas(fechaInicio, fechaFin);
                if (gastosPorFechas.Count > 0)
                {
                    foreach (var gasto in gastosPorFechas)
                    {
                        Console.WriteLine($"Monto: {gasto.Monto} - Fecha: {gasto.Fecha.ToShortDateString()} - Concepto: {gasto.Concepto} - Categoría: {categoriaService.ObtenerCategoriaPorId(gasto.IdCategoria).Nombre}\n");
                    }
                }
                else
                {
                    Console.WriteLine("No hay gastos registrados en este rango de fechas.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al mostrar los gastos por fechas: {ex.Message}");

            }
        }
    }
}
