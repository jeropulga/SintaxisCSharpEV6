using Microsoft.Data.Sqlite;

public sealed class UsuarioRepository(Database database) : IUsuarioRepository
{
    private readonly Database _db=database;
    public int Crear(Usuario u)
    {
        using var c=_db.GetConnection(); using var q=c.CreateCommand(); q.CommandText="INSERT INTO usuarios(documento,nombre,contacto,activo) VALUES($doc,$nombre,$contacto,$activo) RETURNING id;";
        q.Parameters.AddWithValue("$doc",u.Documento.Trim()); q.Parameters.AddWithValue("$nombre",u.Nombre.Trim()); q.Parameters.AddWithValue("$contacto",u.Contacto.Trim()); q.Parameters.AddWithValue("$activo",u.Activo?1:0); return Convert.ToInt32(q.ExecuteScalar());
    }
    public IReadOnlyList<Usuario> ObtenerTodos()
    {
        using var c=_db.GetConnection(); using var q=c.CreateCommand(); q.CommandText="SELECT id,documento,nombre,contacto,activo FROM usuarios ORDER BY id;";
        using var r=q.ExecuteReader(); var rows=new List<Usuario>(); while(r.Read()) rows.Add(Mapear(r)); return rows;
    }
    public Usuario? ObtenerPorId(int id)
    {
        using var c=_db.GetConnection(); using var q=c.CreateCommand(); q.CommandText="SELECT id,documento,nombre,contacto,activo FROM usuarios WHERE id=$id;";q.Parameters.AddWithValue("$id",id);using var r=q.ExecuteReader();return r.Read()?Mapear(r):null;
    }
    public Usuario? ObtenerPorDocumento(string doc)
    {
        using var c=_db.GetConnection(); using var q=c.CreateCommand(); q.CommandText="SELECT id,documento,nombre,contacto,activo FROM usuarios WHERE documento=$doc COLLATE NOCASE;";q.Parameters.AddWithValue("$doc",doc);using var r=q.ExecuteReader();return r.Read()?Mapear(r):null;
    }
    public bool Actualizar(Usuario u)
    {
        using var c=_db.GetConnection(); using var q=c.CreateCommand(); q.CommandText="UPDATE usuarios SET documento=$doc,nombre=$nombre,contacto=$contacto,activo=$activo WHERE id=$id;";
        q.Parameters.AddWithValue("$id",u.Id);q.Parameters.AddWithValue("$doc",u.Documento.Trim());q.Parameters.AddWithValue("$nombre",u.Nombre.Trim());q.Parameters.AddWithValue("$contacto",u.Contacto.Trim());q.Parameters.AddWithValue("$activo",u.Activo?1:0);return q.ExecuteNonQuery()>0;
    }
    public bool Eliminar(int id){using var c=_db.GetConnection();using var q=c.CreateCommand();q.CommandText="DELETE FROM usuarios WHERE id=$id;";q.Parameters.AddWithValue("$id",id);return q.ExecuteNonQuery()>0;}
    public long ContarActivos(){using var c=_db.GetConnection();using var q=c.CreateCommand();q.CommandText="SELECT COUNT(*) FROM usuarios WHERE activo=1;";return (long)q.ExecuteScalar()!;}
    private static Usuario Mapear(SqliteDataReader r)=>new(r.GetInt32(0),r.GetString(1),r.GetString(2),r.GetString(3),r.GetInt64(4)==1);
}
