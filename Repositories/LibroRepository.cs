using Microsoft.Data.Sqlite;

public sealed class LibroRepository(Database database) : ILibroRepository
{
    private readonly Database _db = database;
    public int Crear(Libro l)
    {
        using var c=_db.GetConnection(); using var q=c.CreateCommand();
        q.CommandText="INSERT INTO libros(isbn,titulo,autor,anio,categoria,disponible) VALUES($isbn,$titulo,$autor,$anio,$categoria,$disponible) RETURNING id;";
        q.Parameters.AddWithValue("$isbn",l.ISBN.Trim()); q.Parameters.AddWithValue("$titulo",l.Titulo.Trim()); q.Parameters.AddWithValue("$autor",l.Autor.Trim());
        q.Parameters.AddWithValue("$anio",l.Anio); q.Parameters.AddWithValue("$categoria",l.Categoria.Trim()); q.Parameters.AddWithValue("$disponible",l.Disponible?1:0);
        return Convert.ToInt32(q.ExecuteScalar());
    }
    public IReadOnlyList<Libro> ObtenerTodos()
    {
        using var c=_db.GetConnection(); using var q=c.CreateCommand(); q.CommandText="SELECT id,isbn,titulo,autor,anio,categoria,disponible FROM libros ORDER BY id;";
        using var r=q.ExecuteReader(); var rows=new List<Libro>(); while(r.Read()) rows.Add(Mapear(r)); return rows;
    }
    public Libro? ObtenerPorId(int id)
    {
        using var c=_db.GetConnection(); using var q=c.CreateCommand(); q.CommandText="SELECT id,isbn,titulo,autor,anio,categoria,disponible FROM libros WHERE id=$id;"; q.Parameters.AddWithValue("$id",id);
        using var r=q.ExecuteReader(); return r.Read()?Mapear(r):null;
    }
    public Libro? ObtenerPorISBN(string isbn)
    {
        using var c=_db.GetConnection(); using var q=c.CreateCommand(); q.CommandText="SELECT id,isbn,titulo,autor,anio,categoria,disponible FROM libros WHERE isbn=$isbn COLLATE NOCASE;"; q.Parameters.AddWithValue("$isbn",isbn);
        using var r=q.ExecuteReader(); return r.Read()?Mapear(r):null;
    }
    public bool Actualizar(Libro l)
    {
        using var c=_db.GetConnection(); using var q=c.CreateCommand();
        q.CommandText="UPDATE libros SET isbn=$isbn,titulo=$titulo,autor=$autor,anio=$anio,categoria=$categoria,disponible=$disponible WHERE id=$id;";
        q.Parameters.AddWithValue("$id",l.Id); q.Parameters.AddWithValue("$isbn",l.ISBN.Trim()); q.Parameters.AddWithValue("$titulo",l.Titulo.Trim());
        q.Parameters.AddWithValue("$autor",l.Autor.Trim()); q.Parameters.AddWithValue("$anio",l.Anio); q.Parameters.AddWithValue("$categoria",l.Categoria.Trim()); q.Parameters.AddWithValue("$disponible",l.Disponible?1:0);
        return q.ExecuteNonQuery()>0;
    }
    public bool Eliminar(int id)
    {
        using var c=_db.GetConnection(); using var q=c.CreateCommand(); q.CommandText="DELETE FROM libros WHERE id=$id;"; q.Parameters.AddWithValue("$id",id); return q.ExecuteNonQuery()>0;
    }
    public long Contar()
    {
        using var c=_db.GetConnection(); using var q=c.CreateCommand(); q.CommandText="SELECT COUNT(*) FROM libros;"; return (long)q.ExecuteScalar()!;
    }
    private static Libro Mapear(SqliteDataReader r)=>new(r.GetInt32(0),r.GetString(1),r.GetString(2),r.GetString(3),r.GetInt32(4),r.GetString(5),r.GetInt64(6)==1);
}
