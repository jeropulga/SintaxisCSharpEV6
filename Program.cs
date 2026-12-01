using System;

internal static class Program
{
    private static PersistenciaMenu _menuPersistencia = null!;

    private static readonly Libro LibroPruebaUno = new(
        1, "9780307474728", "Cien años de soledad", "Gabriel García Márquez", 1967, "Novela");
    private static readonly Libro LibroPruebaDos = new(
        2, "9788497592208", "El principito", "Antoine de Saint-Exupéry", 1943, "Fábula", disponible: false);
    private static readonly Usuario UsuarioPruebaUno = new(
        1, "1001", "Ana Pérez", "ana@correo.com");
    private static readonly Usuario UsuarioPruebaDos = new(
        2, "1002", "Luis Gómez", "luis@correo.com", activo: false);
    private static readonly Prestamo PrestamoPrueba = new(
        1,
        LibroPruebaUno,
        UsuarioPruebaUno,
        DateTime.Today.AddDays(-5),
        DateTime.Today.AddDays(2));

    private static void Main()
    {
        try
        {
            var database = new Database();
            database.Initialize();
            var libroRepository = new LibroRepository(database);
            var usuarioRepository = new UsuarioRepository(database);
            var prestamoRepository = new PrestamoRepository(database);
            var libroService = new LibroService(libroRepository);
            var usuarioService = new UsuarioService(usuarioRepository);
            var prestamoService = new PrestamoService(prestamoRepository, libroRepository, usuarioRepository);
            _menuPersistencia = new PersistenciaMenu(libroService, usuarioService, prestamoService);
            Console.WriteLine($"Base SQLite: {database.DatabasePath}");
            ShowMainMenu();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"No se pudo iniciar el Sistema de Biblioteca: {ex.Message}");
        }
    }

    private static void ShowMainMenu()
    {
        bool salir = false;
        while (!salir)
        {
            Console.WriteLine("\n=== Menú principal ===");
            Console.WriteLine("1. Libros");
            Console.WriteLine("2. Usuarios");
            Console.WriteLine("3. Préstamos");
            Console.WriteLine("4. Búsquedas y reportes");
            Console.WriteLine("5. Guardar / Cargar datos");
            Console.WriteLine("6. Demostración EV08 (servicios en memoria)");
            Console.WriteLine("7. Salir");
            Console.WriteLine("8. EV10 Sistema de Biblioteca con SQLite");

            switch (ReadOption("Seleccione una opción: ", 1, 8))
            {
                case 1: ShowBooksMenu(); break;
                case 2: ShowUsersMenu(); break;
                case 3: ShowLoansMenu(); break;
                case 4: ShowSearchReportsMenu(); break;
                case 5: ShowPersistenceMenu(); break;
                case 6: RunServicesDemo(); break;
                case 7: salir = ConfirmExitAndSave(); break;
                case 8: _menuPersistencia.Ejecutar(); break;
            }
        }
    }

    private static int ReadOption(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int option) && option >= minimum && option <= maximum)
                return option;

            Console.WriteLine("Opción no válida. Intente nuevamente.");
        }
    }

    private static void ShowBooksMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.WriteLine("\n=== Libros ===");
            Console.WriteLine("1. Registrar libro");
            Console.WriteLine("2. Listar libros");
            Console.WriteLine("3. Ver detalle (por ID/ISBN)");
            Console.WriteLine("4. Actualizar libro");
            Console.WriteLine("5. Eliminar libro");
            Console.WriteLine("0. Volver");

            switch (ReadOption("Seleccione una opción: ", 0, 5))
            {
                case 0: volver = true; break;
                case 1: RegisterBook(); break;
                case 2: ListBooksMenu(); break;
                case 3: ViewBookDetail(); break;
                case 4: UpdateBookMenu(); break;
                case 5: DeleteBook(); break;
            }
        }
    }

    private static void ListBooksMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.WriteLine("\n=== Listar libros ===");
            Console.WriteLine("1. Listar todos");
            Console.WriteLine("2. Listar disponibles");
            Console.WriteLine("3. Listar prestados");
            Console.WriteLine("0. Volver");

            switch (ReadOption("Seleccione una opción: ", 0, 3))
            {
                case 0: volver = true; break;
                case 1: ListBooksAll(); break;
                case 2: ListBooksAvailable(); break;
                case 3: ListBooksBorrowed(); break;
            }
        }
    }

    private static void UpdateBookMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.WriteLine("\n=== Actualizar libro ===");
            Console.WriteLine("1. Editar título");
            Console.WriteLine("2. Editar autor");
            Console.WriteLine("3. Editar año / categoría");
            Console.WriteLine("0. Volver");

            switch (ReadOption("Seleccione una opción: ", 0, 3))
            {
                case 0: volver = true; break;
                case 1: EditBookTitle(); break;
                case 2: EditBookAuthor(); break;
                case 3: EditBookYearCategory(); break;
            }
        }
    }

    private static void RegisterBook() => ShowAction("Registrar libro.");
    private static void ListBooksAll()
    {
        ShowAction("Mostrar objetos de prueba de libros.");
        Console.WriteLine("\n--- Libro 1 ---");
        Console.WriteLine(LibroPruebaUno.ResumenCorto());
        Console.WriteLine(LibroPruebaUno.DetalleCompleto());
        Console.WriteLine($"Validación Disponible: {LibroPruebaUno.Disponible}");
        Console.WriteLine("\n--- Libro 2 ---");
        Console.WriteLine(LibroPruebaDos.ResumenCorto());
        Console.WriteLine(LibroPruebaDos.DetalleCompleto());
        Console.WriteLine($"Validación Disponible: {LibroPruebaDos.Disponible}");
    }
    private static void ListBooksAvailable() => ShowAction("Listar libros disponibles.");
    private static void ListBooksBorrowed() => ShowAction("Listar libros prestados.");
    private static void ViewBookDetail() => ShowAction("Ver detalle de libro por ID/ISBN.");
    private static void EditBookTitle() => ShowAction("Editar título del libro.");
    private static void EditBookAuthor() => ShowAction("Editar autor del libro.");
    private static void EditBookYearCategory() => ShowAction("Editar año / categoría del libro.");
    private static void DeleteBook() => ShowAction("Eliminar libro. Validar no permitir si está prestado.");

    private static void ShowUsersMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.WriteLine("\n=== Usuarios ===");
            Console.WriteLine("1. Registrar usuario");
            Console.WriteLine("2. Listar usuarios");
            Console.WriteLine("3. Ver detalle (por ID/documento)");
            Console.WriteLine("4. Actualizar usuario");
            Console.WriteLine("5. Eliminar usuario");
            Console.WriteLine("0. Volver");

            switch (ReadOption("Seleccione una opción: ", 0, 5))
            {
                case 0: volver = true; break;
                case 1: RegisterUser(); break;
                case 2: ListUsers(); break;
                case 3: ViewUserDetail(); break;
                case 4: UpdateUserMenu(); break;
                case 5: DeleteUser(); break;
            }
        }
    }

    private static void UpdateUserMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.WriteLine("\n=== Actualizar usuario ===");
            Console.WriteLine("1. Editar nombre");
            Console.WriteLine("2. Editar contacto");
            Console.WriteLine("3. Activar / desactivar");
            Console.WriteLine("0. Volver");

            switch (ReadOption("Seleccione una opción: ", 0, 3))
            {
                case 0: volver = true; break;
                case 1: EditUserName(); break;
                case 2: EditUserContact(); break;
                case 3: ToggleUserActiveStatus(); break;
            }
        }
    }

    private static void RegisterUser() => ShowAction("Registrar usuario.");
    private static void ListUsers()
    {
        ShowAction("Mostrar objetos de prueba de usuarios.");
        Console.WriteLine("\n--- Usuario 1 ---");
        Console.WriteLine(UsuarioPruebaUno.ResumenCorto());
        Console.WriteLine(UsuarioPruebaUno.DetalleCompleto());
        Console.WriteLine($"Validación Activo: {UsuarioPruebaUno.Activo}");
        Console.WriteLine("\n--- Usuario 2 ---");
        Console.WriteLine(UsuarioPruebaDos.ResumenCorto());
        Console.WriteLine(UsuarioPruebaDos.DetalleCompleto());
        Console.WriteLine($"Validación Activo: {UsuarioPruebaDos.Activo}");
    }
    private static void ViewUserDetail() => ShowAction("Ver detalle de usuario por ID/documento.");
    private static void EditUserName() => ShowAction("Editar nombre del usuario.");
    private static void EditUserContact() => ShowAction("Editar contacto del usuario.");
    private static void ToggleUserActiveStatus() => ShowAction("Activar / desactivar usuario.");
    private static void DeleteUser() => ShowAction("Eliminar usuario. Validar no permitir si tiene préstamos activos.");

    private static void ShowLoansMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.WriteLine("\n=== Préstamos ===");
            Console.WriteLine("1. Crear préstamo");
            Console.WriteLine("2. Listar préstamos");
            Console.WriteLine("3. Ver detalle de préstamo (por ID)");
            Console.WriteLine("4. Registrar devolución");
            Console.WriteLine("5. Eliminar préstamo");
            Console.WriteLine("0. Volver");

            switch (ReadOption("Seleccione una opción: ", 0, 5))
            {
                case 0: volver = true; break;
                case 1: CreateLoan(); break;
                case 2: ListLoansMenu(); break;
                case 3: ViewLoanDetail(); break;
                case 4: RegisterReturn(); break;
                case 5: DeleteLoan(); break;
            }
        }
    }

    private static void ListLoansMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.WriteLine("\n=== Listar préstamos ===");
            Console.WriteLine("1. Todos");
            Console.WriteLine("2. Activos");
            Console.WriteLine("3. Cerrados");
            Console.WriteLine("0. Volver");

            switch (ReadOption("Seleccione una opción: ", 0, 3))
            {
                case 0: volver = true; break;
                case 1: ListLoansAll(); break;
                case 2: ListLoansActive(); break;
                case 3: ListLoansClosed(); break;
            }
        }
    }

    private static void CreateLoan()
    {
        ShowAction("Crear préstamo (simulación).");
        Console.WriteLine("Validaciones sugeridas: usuario activo, libro disponible y datos requeridos.");
    }

    private static void ListLoansAll()
    {
        ShowAction("Mostrar objeto de prueba de préstamo.");
        Console.WriteLine(PrestamoPrueba.ResumenCorto());
        Console.WriteLine(PrestamoPrueba.DetalleCompleto());
        Console.WriteLine($"Validación Estado: {PrestamoPrueba.Estado}");
        Console.WriteLine($"Validación EstaVencido(): {PrestamoPrueba.EstaVencido()}");
        Console.WriteLine($"Validación DiasTranscurridos(): {PrestamoPrueba.DiasTranscurridos()}");
    }
    private static void ListLoansActive() => ShowAction("Listar préstamos activos.");
    private static void ListLoansClosed() => ShowAction("Listar préstamos cerrados.");
    private static void ViewLoanDetail() => ShowAction("Ver detalle del préstamo por ID.");
    private static void RegisterReturn() => ShowAction("Registrar devolución: marcar devuelto y libro disponible.");
    private static void DeleteLoan() => ShowAction("Eliminar préstamo. Aplicar reglas sugeridas para su eliminación.");

    private static void ShowSearchReportsMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.WriteLine("\n=== Búsquedas y reportes ===");
            Console.WriteLine("1. Buscar libro (título/autor/ID/categoría)");
            Console.WriteLine("2. Buscar usuario (nombre/ID)");
            Console.WriteLine("3. Reportes");
            Console.WriteLine("0. Volver");

            switch (ReadOption("Seleccione una opción: ", 0, 3))
            {
                case 0: volver = true; break;
                case 1: SearchBook(); break;
                case 2: SearchUser(); break;
                case 3: ReportsMenu(); break;
            }
        }
    }

    private static void ReportsMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.WriteLine("\n=== Reportes ===");
            Console.WriteLine("1. Por usuario");
            Console.WriteLine("2. Por libro");
            Console.WriteLine("3. Vencidos");
            Console.WriteLine("4. Resumen");
            Console.WriteLine("0. Volver");

            switch (ReadOption("Seleccione una opción: ", 0, 4))
            {
                case 0: volver = true; break;
                case 1: ReportByUser(); break;
                case 2: ReportByBook(); break;
                case 3: ReportOverdue(); break;
                case 4: ReportSummary(); break;
            }
        }
    }

    private static void SearchBook() => ShowAction("Buscar libro por título, autor, ID o categoría.");
    private static void SearchUser() => ShowAction("Buscar usuario por nombre o ID.");
    private static void ReportByUser() => ShowAction("Generar reporte por usuario.");
    private static void ReportByBook() => ShowAction("Generar reporte por libro.");
    private static void ReportOverdue() => ShowAction("Generar reporte de préstamos vencidos.");
    private static void ReportSummary() => ShowAction("Generar resumen de reportes.");

    private static void ShowPersistenceMenu()
    {
        bool volver = false;
        while (!volver)
        {
            Console.WriteLine("\n=== Guardar / Cargar datos ===");
            Console.WriteLine("1. Guardar datos");
            Console.WriteLine("2. Cargar datos");
            Console.WriteLine("3. Reiniciar datos");
            Console.WriteLine("0. Volver");

            switch (ReadOption("Seleccione una opción: ", 0, 3))
            {
                case 0: volver = true; break;
                case 1: SaveData(); break;
                case 2: LoadData(); break;
                case 3: ConfirmResetData(); break;
            }
        }
    }

    private static void RunServicesDemo()
    {
        var libros = new EV08.Legacy.LibroService();
        var usuarios = new EV08.Legacy.UsuarioService();
        var prestamos = new EV08.Legacy.PrestamoService();

        var cienAnios = new Libro(1, "9780307474728", "Cien años de soledad", "Gabriel García Márquez", 1967, "Novela", disponible: false);
        var principito = new Libro(2, "9788497592208", "El principito", "Antoine de Saint-Exupéry", 1943, "Fábula", disponible: false);
        var codigoDaVinci = new Libro(3, "9780307474278", "El código Da Vinci", "Dan Brown", 2003, "Misterio");
        libros.AgregarLibro(cienAnios);
        libros.AgregarLibro(principito);
        libros.AgregarLibro(codigoDaVinci);

        var ana = new Usuario(1, "1001", "Ana Pérez", "ana@correo.com");
        var luis = new Usuario(2, "1002", "Luis Gómez", "luis@correo.com", activo: false);
        var maria = new Usuario(3, "1003", "María Rojas", "maria@correo.com");
        usuarios.AgregarUsuario(ana);
        usuarios.AgregarUsuario(luis);
        usuarios.AgregarUsuario(maria);

        prestamos.AgregarPrestamo(new Prestamo(1, cienAnios, ana, DateTime.Today.AddDays(-5), DateTime.Today.AddDays(5)));
        prestamos.AgregarPrestamo(new Prestamo(2, principito, luis, DateTime.Today.AddDays(-20), DateTime.Today.AddDays(-6)));
        prestamos.AgregarPrestamo(new Prestamo(3, codigoDaVinci, maria, DateTime.Today.AddDays(-10), DateTime.Today.AddDays(-2), DateTime.Today.AddDays(-1)));

        Console.WriteLine("\n=== EV08: gestión con List<T> y Services ===");
        Console.WriteLine("Array frente a List<T>:");
        string[] categoriasArray = { "Novela", "Fábula", "Misterio" };
        var categoriasLista = new List<string> { "Novela", "Fábula" };
        categoriasLista.Add("Misterio");
        Console.WriteLine($"Array (tamaño fijo, {categoriasArray.Length}): {string.Join(", ", categoriasArray)}");
        Console.WriteLine($"List<T> (tamaño dinámico, {categoriasLista.Count}): {string.Join(", ", categoriasLista)}");
        Console.WriteLine("El array tiene tamaño fijo; List<T> permite agregar o quitar elementos durante la ejecución.");

        Console.WriteLine("\nBúsquedas:");
        Console.WriteLine($"Libro por ISBN: {libros.BuscarPorISBN("9780307474728")?.Titulo ?? "sin resultados"}");
        Console.WriteLine($"Usuario por documento: {usuarios.BuscarPorDocumento("1002")?.Nombre ?? "sin resultados"}");
        var prestamoBuscado = prestamos.BuscarPorId(2);
        Console.WriteLine(prestamoBuscado is null
            ? "Préstamo por ID: sin resultados"
            : $"Préstamo por ID: {prestamoBuscado.Id} - {prestamoBuscado.Libro.Titulo} ({(prestamoBuscado.EstaVencido() ? EstadoPrestamo.Vencido : prestamoBuscado.Estado)})");

        Console.WriteLine("\nOrdenamientos:");
        Console.WriteLine("Libros: " + string.Join(" | ", libros.OrdenarPorTitulo().Select(l => l.Titulo)));
        Console.WriteLine("Usuarios: " + string.Join(" | ", usuarios.OrdenarPorNombre().Select(u => u.Nombre)));
        Console.WriteLine("Préstamos por vencimiento: " + string.Join(" | ", prestamos.OrdenarPorFechaLimite().Select(p => $"#{p.Id} ({p.FechaVencimiento:dd/MM/yyyy})")));

        Console.WriteLine("\nKPIs:");
        Console.WriteLine($"Libros: {libros.TotalLibros()} total, {libros.TotalDisponibles()} disponibles, {libros.TotalPrestados()} prestados");
        Console.WriteLine($"Usuarios: {usuarios.TotalUsuarios()} total, {usuarios.TotalActivos()} activos, {usuarios.TotalInactivos()} inactivos");
        Console.WriteLine($"Préstamos: {prestamos.TotalPrestamos()} total, {prestamos.TotalActivos()} activos, {prestamos.TotalVencidos()} vencidos, {prestamos.TotalDevueltos()} devueltos");
        Console.WriteLine($"Promedio de días de préstamo: {prestamos.PromedioDiasPrestamo():F1}");
        Console.WriteLine($"Promedio de días de préstamos devueltos: {prestamos.PromedioDiasPrestamosDevueltos():F1}");
        prestamos.RegistrarDevolucion(1);
        Console.WriteLine($"Devolución registrada para préstamo 1: libro disponible = {cienAnios.Disponible}");
    }

    private static void ConfirmResetData()
    {
        if (ReadYesNo("¿Confirma reiniciar los datos? (S/N): "))
            ResetData();
        else
            Console.WriteLine("Reinicio cancelado.");
    }

    private static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? answer = Console.ReadLine()?.Trim();
            if (string.Equals(answer, "S", StringComparison.OrdinalIgnoreCase)) return true;
            if (string.Equals(answer, "N", StringComparison.OrdinalIgnoreCase)) return false;
            Console.WriteLine("Entrada no válida. Escriba S o N.");
        }
    }

    private static void SaveData() => ShowAction("Guardar datos (simulación por consola).");
    private static void LoadData() => ShowAction("Cargar datos (simulación por consola).");
    private static void ResetData() => ShowAction("Reiniciar datos (simulación por consola).");

    private static bool ConfirmExitAndSave()
    {
        if (ReadYesNo("¿Guardar antes de salir? (S/N): "))
            SaveData();

        Console.WriteLine("Saliendo del programa.");
        return true;
    }

    private static void ShowAction(string message)
    {
        Console.WriteLine($"Acción seleccionada: {message}");
    }
}
