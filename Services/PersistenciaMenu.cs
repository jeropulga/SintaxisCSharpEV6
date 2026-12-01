using Microsoft.Data.Sqlite;

public sealed class PersistenciaMenu(LibroService libros,UsuarioService usuarios,PrestamoService prestamos)
{
    public void Ejecutar()
    {
        bool salir=false;
        while(!salir)
        {
            Console.WriteLine("\n=== EV10 Sistema de Biblioteca persistente ===\n1. Registrar libro\n2. Listar / buscar / ordenar libros\n3. Actualizar libro\n4. Eliminar libro\n5. Registrar usuario\n6. Listar / buscar usuarios\n7. Actualizar usuario\n8. Eliminar usuario\n9. Registrar préstamo\n10. Registrar devolución\n11. Listar préstamos\n12. Estadísticas\n0. Volver al menú anterior");
            int op=LeerInt("Opción: ");
            try
            {
                switch(op)
                {
                    case 1: CrearLibro();break;
                    case 2: MostrarLibros();break;
                    case 3: EditarLibro();break;
                    case 4: Console.WriteLine(libros.EliminarLibro(LeerInt("ID del libro: "))?"Libro eliminado.":"No existe ese libro.");break;
                    case 5: CrearUsuario();break;
                    case 6: MostrarUsuarios();break;
                    case 7: EditarUsuario();break;
                    case 8: Console.WriteLine(usuarios.EliminarUsuario(LeerInt("ID del usuario: "))?"Usuario eliminado.":"No existe ese usuario.");break;
                    case 9: Console.WriteLine($"Préstamo #{prestamos.RegistrarPrestamo(LeerInt("ID del libro: "),LeerInt("ID del usuario: "),LeerInt("Días de préstamo: "))} registrado.");break;
                    case 10: Console.WriteLine(prestamos.RegistrarDevolucion(LeerInt("ID del préstamo: "))?"Devolución registrada.":"No se encontró el préstamo.");break;
                    case 11: MostrarPrestamos();break;
                    case 12: MostrarEstadisticas();break;
                    case 0: salir=true;break;
                    default:Console.WriteLine("Opción no válida.");break;
                }
            }
            catch(ReglaNegocioException ex){Console.WriteLine($"Regla de negocio: {ex.Message}");}
            catch(SqliteException ex) when(ex.SqliteErrorCode==19){Console.WriteLine("No se pudo guardar: hay un dato duplicado o relacionado que incumple una regla.");}
            catch(SqliteException ex){Console.WriteLine($"Error de base de datos: {ex.Message}");}
            catch(Exception ex){Console.WriteLine($"No se pudo completar la operación: {ex.Message}");}
        }
    }
    private void CrearLibro(){var b=new Libro(0,LeerTexto("ISBN: "),LeerTexto("Título: "),LeerTexto("Autor: "),LeerInt("Año: "),LeerTexto("Categoría: "));Console.WriteLine($"Libro creado con ID {libros.AgregarLibro(b)}.");}
    private void MostrarLibros(){Console.Write("Buscar por título, autor, ISBN o categoría (Enter para listar ordenados): ");var s=Console.ReadLine()??"";var rows=string.IsNullOrWhiteSpace(s)?libros.OrdenarPorTitulo():libros.Buscar(s);foreach(var b in rows)Console.WriteLine($"ID {b.Id} | {b.ISBN} | {b.Titulo} | {b.Autor} | {b.Anio} | {b.Categoria} | {(b.Disponible?"Disponible":"Prestado")}");if(rows.Count==0)Console.WriteLine("No hay resultados.");}
    private void EditarLibro(){var b=libros.BuscarPorId(LeerInt("ID del libro: "));if(b is null){Console.WriteLine("No existe ese libro.");return;}b.Titulo=LeerTexto($"Título [{b.Titulo}]: ",b.Titulo);b.Autor=LeerTexto($"Autor [{b.Autor}]: ",b.Autor);b.Anio=LeerInt($"Año [{b.Anio}]: ",b.Anio);b.Categoria=LeerTexto($"Categoría [{b.Categoria}]: ",b.Categoria);Console.WriteLine(libros.ActualizarLibro(b)?"Libro actualizado.":"No se pudo actualizar.");}
    private void CrearUsuario(){var u=new Usuario(0,LeerTexto("Documento: "),LeerTexto("Nombre: "),LeerTexto("Contacto: "));Console.WriteLine($"Usuario creado con ID {usuarios.AgregarUsuario(u)}.");}
    private void MostrarUsuarios(){Console.Write("Buscar por documento/nombre (Enter para listar ordenados): ");var s=Console.ReadLine()??"";var rows=string.IsNullOrWhiteSpace(s)?usuarios.OrdenarPorNombre():usuarios.Buscar(s);foreach(var u in rows)Console.WriteLine($"ID {u.Id} | {u.Documento} | {u.Nombre} | {u.Contacto} | {(u.Activo?"Activo":"Inactivo")}");if(rows.Count==0)Console.WriteLine("No hay resultados.");}
    private void EditarUsuario(){var u=usuarios.BuscarPorId(LeerInt("ID del usuario: "));if(u is null){Console.WriteLine("No existe ese usuario.");return;}u.Nombre=LeerTexto($"Nombre [{u.Nombre}]: ",u.Nombre);u.Contacto=LeerTexto($"Contacto [{u.Contacto}]: ",u.Contacto);Console.Write("¿Está activo? (S/N): ");u.Activo=string.Equals(Console.ReadLine()?.Trim(),"S",StringComparison.OrdinalIgnoreCase);Console.WriteLine(usuarios.ActualizarUsuario(u)?"Usuario actualizado.":"No se pudo actualizar.");}
    private void MostrarPrestamos(){var rows=prestamos.OrdenarPorFechaLimite();foreach(var p in rows)Console.WriteLine($"#{p.Id} | Libro: {p.Libro.Titulo} | Usuario: {p.Usuario.Nombre} | Estado: {EstadoVisible(p)} | Inicio: {p.FechaPrestamo:yyyy-MM-dd} | Vence: {p.FechaVencimiento:yyyy-MM-dd} | Devuelto: {p.FechaDevolucion?.ToString("yyyy-MM-dd")??"Pendiente"}");if(rows.Count==0)Console.WriteLine("No hay préstamos registrados.");}
    private void MostrarEstadisticas(){Console.WriteLine($"Libros totales (ExecuteScalar): {libros.TotalLibros()}");Console.WriteLine($"Libros disponibles: {libros.TotalDisponibles()}");Console.WriteLine($"Usuarios activos (ExecuteScalar): {usuarios.TotalActivos()}");Console.WriteLine($"Préstamos activos (ExecuteScalar): {prestamos.TotalActivos()}");Console.WriteLine($"Préstamos vencidos: {prestamos.TotalVencidos()}");Console.WriteLine($"Préstamos devueltos: {prestamos.TotalDevueltos()}");Console.WriteLine($"Promedio días de préstamo: {prestamos.PromedioDiasPrestamo():F1}");}
    private static EstadoPrestamo EstadoVisible(Prestamo p)=>p.FechaDevolucion.HasValue||p.Estado==EstadoPrestamo.Devuelto?EstadoPrestamo.Devuelto:p.EstaVencido()?EstadoPrestamo.Vencido:EstadoPrestamo.Activo;
    private static string LeerTexto(string prompt,string? actual=null){Console.Write(prompt);var x=Console.ReadLine();return string.IsNullOrWhiteSpace(x)&&actual is not null?actual:x??"";}
    private static int LeerInt(string prompt,int? actual=null){while(true){Console.Write(prompt);var x=Console.ReadLine();if(string.IsNullOrWhiteSpace(x)&&actual.HasValue)return actual.Value;if(int.TryParse(x,out int n))return n;Console.WriteLine("Ingresa un número entero.");}}
}
