    using CapaNegocio;

namespace CapaPresentacion
{
    public static class MenuCategorias
    {
        // Maneja las opciones del menú de categorías
        public static void ManejarMenuCategorias(CategoriaService categoriaService)
        {
            int seleccion = MostrarMenuCategorias();
            switch (seleccion)
            {
                case 1:
                    Console.Clear();
                    AgregarCategorias(categoriaService);

                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    break;
                case 2:
                    Console.Clear();
                    EliminarCategorias(categoriaService);

                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    break;
                case 3:
                    Console.Clear();
                    ModificarCategorias(categoriaService);

                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    break;
                case 4:
                    Console.Clear();
                    MostrarCategorias(categoriaService);

                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    break;
                case 5:
                    break;
                default:
                    Console.WriteLine("Introduzca una opcion valida");
                    break;
            }
        }

        // Muestra el menú de categorías y valida la opción seleccionada
        public static int MostrarMenuCategorias()
        {
            int opcion;

            opcion = ValidarInputs.ValidarOpcion("""
                Introduzca una opción:
                1- Agregar categoría
                2- Eliminar categoría
                3- Modificar categoría
                4- Mostrar categorías
                5- Volver al menú principal
                """, 1, 5);

            return opcion;
        }

        // Muestra las categorías existentes
        public static void MostrarCategorias(CategoriaService categoriaService)
        {
            try
            {
                if (!categoriaService.ExistenCategorias())
                {
                    Console.WriteLine("No existen categorias. Por favor cree algunas primero.");
                    return;
                }
                var categorias = categoriaService.ObtenerCategorias();
                foreach (var categoria in categorias)
                {
                    Console.WriteLine($"ID: {categoria.ShortId} - Nombre: {categoria.Nombre} - Presupuesto: {categoria.Presupuesto}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            
        }

        // Agrega una nueva categoría
        public static void AgregarCategorias(CategoriaService categoriaService)
        {
            try
            {
                string mensaje;
                string nombre;
                decimal presupuesto;
                nombre = ValidarInputs.ValidarString("Introduzca el nombre de la categoría");
                presupuesto = ValidarInputs.ValidarDecimal("Introduzca el presupuesto de la categoría");
                Console.WriteLine(mensaje = categoriaService.AgregarCategoria(nombre, presupuesto));
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        // Modifica una categoría existente
        public static void ModificarCategorias(CategoriaService categoriaService)
        {
            try
            {
                if (!categoriaService.ExistenCategorias())
                {
                    Console.WriteLine("No existen categorias. Por favor cree algunas primero.");
                    return;
                }
                string nuevoNombre;
                decimal nuevoPresupuesto;
                int contador = 1;
                foreach (var categoria in categoriaService.ObtenerCategorias())
                {
                    Console.WriteLine($"Id: {categoria.ShortId}, Nombre: {categoria.Nombre}, Presupuesto: {categoria.Presupuesto}");
                    contador++;
                }
                string categoriaId = ValidarInputs.ValidarString("Introduzca el ID de la categoría que desea modificar");
                nuevoNombre = ValidarInputs.ValidarString("Introduzca el nuevo nombre de la categoría");
                nuevoPresupuesto = ValidarInputs.ValidarDecimal("Introduzca el nuevo presupuesto de la categoría");
                    categoriaService.ModificarCategoria(categoriaId, nuevoNombre, nuevoPresupuesto); 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        // Elimina una categoría existente
        public static void EliminarCategorias(CategoriaService categoriaService)
        {
            try
            {
                if (!categoriaService.ExistenCategorias())
                {
                    Console.WriteLine("No existen categorias. Por favor cree algunas primero.");
                    return;
                }
                string mensaje;
                int contador = 1;
                foreach (var categoria in categoriaService.ObtenerCategorias())
                {
                    Console.WriteLine($"Id: {categoria.ShortId}, Nombre: {categoria.Nombre}, Presupuesto: {categoria.Presupuesto}");
                    contador++;
                }
                string categoriaId = ValidarInputs.ValidarString("Introduzca el ID de la categoría que desea eliminar");

                    Console.WriteLine(mensaje = categoriaService.EliminarCategoria(categoriaId));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
