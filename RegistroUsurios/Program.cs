using RegistroUsurios.Data;
using RegistroUsurios.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroUsurios
{
    internal class Program
    {
        static UsuarioDAL usuarioDAL = new UsuarioDAL();

        static void Main(string[] args)
        {
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("====================================");
                Console.WriteLine("   SISTEMA DE REGISTRO DE USUARIOS  ");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Listar usuarios");
                Console.WriteLine("2. Buscar usuario por ID");
                Console.WriteLine("3. Registrar usuario");
                Console.WriteLine("4. Actualizar usuario");
                Console.WriteLine("5. Eliminar usuario");
                Console.WriteLine("6. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = 0;
                }

                Console.Clear();

                switch (opcion)
                {
                    case 1:
                        ListarUsuarios();
                        break;
                    case 2:
                        BuscarUsuarioPorId();
                        break;
                    case 3:
                        RegistrarUsuario();
                        break;
                    case 4:
                        ActualizarUsuario();
                        break;
                    case 5:
                        EliminarUsuario();
                        break;
                    case 6:
                        Console.WriteLine("Saliendo del sistema...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

                if (opcion != 6)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 6);
        }

        
            // El estudiante debe:
            // 1. Llamar usuarioDAL.ObtenerTodos()
            // 2. Guardar la lista en una variable
            // 3. Validar si la lista está vacía
            // 4. Mostrar cada usuario en pantalla

            static void ListarUsuarios()
            {
                // 1. Llamar usuarioDAL.ObtenerTodos()
                // 2. Guardar la lista en una variable
                var listaUsuarios = usuarioDAL.ObtenerTodos();

                // 3. Validar si la lista está vacía
                if (listaUsuarios == null || !listaUsuarios.Any())
                {
                    Console.WriteLine("No se encontraron usuarios registrados.");
                    return;
                }

                // 4. Mostrar cada usuario en pantalla
                Console.WriteLine("--- Lista de Usuarios ---");
                foreach (var usuario in listaUsuarios)
                {
                    // Ajusta las propiedades (Nombre, Id, etc.) según tu modelo de datos
                    Console.WriteLine($"ID: {usuario.Id} | Nombre: {usuario.Nombres}");
                }
            }



        static void BuscarUsuarioPorId()
        {
            // 1. Pedir el ID
            Console.Write("Ingrese el ID del usuario que desea buscar: ");
            string input = Console.ReadLine();

            // 2. Validar que sea numérico
            if (int.TryParse(input, out int id))
            {
                // 3. Llamar usuarioDAL.ObtenerPorId(id)
                var usuario = usuarioDAL.ObtenerPorId(id);

                // 4. Mostrar el usuario si existe
                if (usuario != null)
                {
                    Console.WriteLine("\n--- Usuario Encontrado ---");
                    // Asegúrate de usar los nombres de propiedades que definiste en tu clase Usuario
                    Console.WriteLine($"ID: {usuario.Id}");
                    Console.WriteLine($"Nombre: {usuario.Nombres}");
                }
                // 5. Mostrar mensaje si no existe
                else
                {
                    Console.WriteLine($"\nNo se encontró ningún usuario con el ID: {id}");
                }
            }
            else
            {
                Console.WriteLine("\nError: Debe ingresar un valor numérico válido.");
            }
        }
        // El estudiante debe:
        // 1. Pedir el ID
        // 2. Validar que sea numérico
        // 3. Llamar usuarioDAL.ObtenerPorId(id)
        // 4. Mostrar el usuario si existe
        // 5. Mostrar mensaje si no existe

        static void RegistrarUsuario()
        {
            // 1. Crear un objeto Usuario
            Usuario nuevoUsuario = new Usuario();

            // 2. Pedir nombres, apellidos, correo y edad
            Console.WriteLine("--- Registro de Nuevo Usuario ---");

            Console.Write("Ingrese Nombres: ");
            nuevoUsuario.Nombres = Console.ReadLine();

            Console.Write("Ingrese Apellidos: ");
            nuevoUsuario.Apellidos = Console.ReadLine();

            Console.Write("Ingrese Correo: ");
            nuevoUsuario.Correo = Console.ReadLine();

            Console.Write("Ingrese Edad: ");
            if (int.TryParse(Console.ReadLine(), out int edad))
            {
                nuevoUsuario.Edad = edad;
            }

            // 3. Asignar Activo = true
            nuevoUsuario.Activo = true;

            // 4. Llamar usuarioDAL.Insertar(nuevoUsuario)
            // Asumimos que Insertar devuelve un booleano (true si tuvo éxito)
            bool exito = usuarioDAL.Insertar(nuevoUsuario);

            // 5. Mostrar mensaje según el resultado
            if (exito)
            {
                Console.WriteLine("\n¡Usuario registrado exitosamente en la base de datos!");
            }
            else
            {
                Console.WriteLine("\nError: No se pudo completar el registro.");
            }
        }

        // El estudiante debe:
        // 1. Crear un objeto Usuario
        // 2. Pedir nombres, apellidos, correo y edad
        // 3. Asignar Activo = true
        // 4. Llamar usuarioDAL.Insertar(usuario)
        // 5. Mostrar mensaje según el resultado



        static void ActualizarUsuario()
        {
            // 1. Pedir ID
            Console.Write("Ingrese el ID del usuario que desea actualizar: ");
            string inputId = Console.ReadLine();

            if (int.TryParse(inputId, out int id))
            {
                // 2. Buscar si el usuario existe con usuarioDAL.ObtenerPorId(id)
                var usuarioExistente = usuarioDAL.ObtenerPorId(id);

                // 3. Si existe, pedir nuevos datos
                if (usuarioExistente != null)
                {
                    Console.WriteLine($"\nEditando al usuario: {usuarioExistente.Nombres}");
                    Console.WriteLine("--- Ingrese los nuevos datos ---");

                    Console.Write("Nuevo Nombre: ");
                    usuarioExistente.Nombres = Console.ReadLine();

                    Console.Write("Nuevos Apellidos: ");
                    usuarioExistente.Apellidos = Console.ReadLine();

                    Console.Write("Nuevo Correo: ");
                    usuarioExistente.Correo = Console.ReadLine();

                    Console.Write("Nueva Edad: ");
                    if (int.TryParse(Console.ReadLine(), out int nuevaEdad))
                    {
                        usuarioExistente.Edad = nuevaEdad;
                    }

                    // 4. Llamar usuarioDAL.Actualizar(usuario)
                    bool exito = usuarioDAL.Actualizar(usuarioExistente);

                    // 5. Mostrar mensaje de éxito o error
                    if (exito)
                    {
                        Console.WriteLine("\n¡Usuario actualizado correctamente!");
                    }
                    else
                    {
                        Console.WriteLine("\nError: No se pudo actualizar el registro en la base de datos.");
                    }
                }
                else
                {
                    Console.WriteLine($"\nNo se encontró ningún usuario con el ID: {id}");
                }
            }
            else
            {
                Console.WriteLine("\nError: El ID debe ser un valor numérico.");
            }
        }
        // El estudiante debe:
        // 1. Pedir ID
        // 2. Buscar si el usuario existe con usuarioDAL.ObtenerPorId(id)
        // 3. Si existe, pedir nuevos datos
        // 4. Llamar usuarioDAL.Actualizar(usuario)
        // 5. Mostrar mensaje de éxito o error



        static void EliminarUsuario()
        {
            // 1. Pedir ID
            Console.Write("Ingrese el ID del usuario que desea eliminar: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int id))
            {
                // 2. Buscar si el usuario existe
                var usuario = usuarioDAL.ObtenerPorId(id);

                if (usuario != null)
                {
                    // 3. Confirmar eliminación
                    Console.WriteLine($"\n¿Está seguro que desea eliminar al usuario: {usuario.Nombres}? (S/N)");
                    string confirmacion = Console.ReadLine();

                    if (confirmacion.ToUpper() == "S")
                    {
                        // 4. Llamar usuarioDAL.Eliminar(id)
                        bool exito = usuarioDAL.Eliminar(id);

                        // 5. Mostrar mensaje según el resultado
                        if (exito)
                        {
                            Console.WriteLine("\n¡Usuario eliminado correctamente!");
                        }
                        else
                        {
                            Console.WriteLine("\nError: No se pudo eliminar el usuario de la base de datos.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("\nOperación cancelada.");
                    }
                }
                else
                {
                    Console.WriteLine($"\nNo se encontró ningún usuario con el ID: {id}");
                }
            }
            else
            {
                Console.WriteLine("\nError: Debe ingresar un ID numérico válido.");
            }
        }
        // El estudiante debe:
        // 1. Pedir ID
        // 2. Buscar si el usuario existe
        // 3. Confirmar eliminación
        // 4. Llamar usuarioDAL.Eliminar(id)
        // 5. Mostrar mensaje según el resultado

    }
}
