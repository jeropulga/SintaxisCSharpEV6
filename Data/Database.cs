using Microsoft.Data.Sqlite;

public sealed class Database
{
    private readonly string _connectionString;
    public string DatabasePath { get; }

    public Database()
    {
        string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SistemaBibliotecaEV10");
        Directory.CreateDirectory(folder);
        DatabasePath = Path.Combine(folder, "biblioteca.db");
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            ForeignKeys = true
        }.ToString();
    }

    public SqliteConnection GetConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        try { connection.Open(); return connection; }
        catch { connection.Dispose(); throw; }
    }

    public void Initialize()
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText =
            "CREATE TABLE IF NOT EXISTS libros (" +
            "id INTEGER PRIMARY KEY, isbn TEXT NOT NULL UNIQUE CHECK(length(trim(isbn))>0), " +
            "titulo TEXT NOT NULL CHECK(length(trim(titulo))>0), autor TEXT NOT NULL CHECK(length(trim(autor))>0), " +
            "anio INTEGER NOT NULL CHECK(anio>0), categoria TEXT NOT NULL CHECK(length(trim(categoria))>0), " +
            "disponible INTEGER NOT NULL DEFAULT 1 CHECK(disponible IN (0,1))) STRICT;" +
            "CREATE TABLE IF NOT EXISTS usuarios (" +
            "id INTEGER PRIMARY KEY, documento TEXT NOT NULL UNIQUE CHECK(length(trim(documento))>0), " +
            "nombre TEXT NOT NULL CHECK(length(trim(nombre))>0), contacto TEXT NOT NULL DEFAULT '', " +
            "activo INTEGER NOT NULL DEFAULT 1 CHECK(activo IN (0,1))) STRICT;" +
            "CREATE TABLE IF NOT EXISTS prestamos (" +
            "id INTEGER PRIMARY KEY, libro_id INTEGER NOT NULL, usuario_id INTEGER NOT NULL, " +
            "fecha_prestamo TEXT NOT NULL, fecha_limite TEXT NOT NULL, fecha_devolucion TEXT NULL, " +
            "estado TEXT NOT NULL CHECK(estado IN ('Activo','Devuelto','Vencido')), " +
            "FOREIGN KEY(libro_id) REFERENCES libros(id) ON DELETE RESTRICT, " +
            "FOREIGN KEY(usuario_id) REFERENCES usuarios(id) ON DELETE RESTRICT, " +
            "CHECK(fecha_devolucion IS NULL OR fecha_devolucion>=fecha_prestamo)) STRICT;" +
            "CREATE INDEX IF NOT EXISTS idx_prestamos_estado ON prestamos(estado);" +
            "CREATE INDEX IF NOT EXISTS idx_prestamos_libro ON prestamos(libro_id);";
        command.ExecuteNonQuery();
    }
}
