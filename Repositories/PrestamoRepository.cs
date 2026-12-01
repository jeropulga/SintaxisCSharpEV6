using Microsoft.Data.Sqlite;
using System.Globalization;

public sealed class PrestamoRepository(Database database) : IPrestamoRepository
{
    private readonly Database _db=database;
    private static string Iso(DateTime d)=>d.ToString("O",CultureInfo.InvariantCulture);
    private const string SelectJoined="SELECT p.id,p.fecha_prestamo,p.fecha_limite,p.fecha_devolucion,p.estado,l.id,l.isbn,l.titulo,l.autor,l.anio,l.categoria,l.disponible,u.id,u.documento,u.nombre,u.contacto,u.activo FROM prestamos p JOIN libros l ON l.id=p.libro_id JOIN usuarios u ON u.id=p.usuario_id ";

    public int Registrar(Prestamo p)
    {
        using var c=_db.GetConnection();using var tx=c.BeginTransaction();
        try
        {
            using(var q=c.CreateCommand())
            {
                q.Transaction=tx;q.CommandText="INSERT INTO prestamos(libro_id,usuario_id,fecha_prestamo,fecha_limite,fecha_devolucion,estado) VALUES($libro,$usuario,$inicio,$limite,NULL,'Activo') RETURNING id;";
                q.Parameters.AddWithValue("$libro",p.Libro.Id);q.Parameters.AddWithValue("$usuario",p.Usuario.Id);q.Parameters.AddWithValue("$inicio",Iso(p.FechaPrestamo));q.Parameters.AddWithValue("$limite",Iso(p.FechaVencimiento));p.Id=Convert.ToInt32(q.ExecuteScalar());
            }
            using(var q=c.CreateCommand())
            {
                q.Transaction=tx;q.CommandText="UPDATE libros SET disponible=0 WHERE id=$id AND disponible=1;";q.Parameters.AddWithValue("$id",p.Libro.Id);
                if(q.ExecuteNonQuery()!=1)throw new LibroNoDisponibleException("El libro no está disponible para préstamo.");
            }
            tx.Commit();return p.Id;
        }
        catch{tx.Rollback();throw;}
    }
    public IReadOnlyList<Prestamo> ObtenerTodos()
    {
        using var c=_db.GetConnection();using var q=c.CreateCommand();q.CommandText=SelectJoined+"ORDER BY p.id;";using var r=q.ExecuteReader();var rows=new List<Prestamo>();while(r.Read())rows.Add(Mapear(r));return rows;
    }
    public Prestamo? ObtenerPorId(int id)
    {
        using var c=_db.GetConnection();using var q=c.CreateCommand();q.CommandText=SelectJoined+"WHERE p.id=$id;";q.Parameters.AddWithValue("$id",id);using var r=q.ExecuteReader();return r.Read()?Mapear(r):null;
    }
    public bool RegistrarDevolucion(int id,DateTime fecha)
    {
        using var c=_db.GetConnection();using var tx=c.BeginTransaction();
        try
        {
            int libroId;
            using(var q=c.CreateCommand())
            {
                q.Transaction=tx;q.CommandText="SELECT libro_id FROM prestamos WHERE id=$id AND estado='Activo';";q.Parameters.AddWithValue("$id",id);var value=q.ExecuteScalar();if(value is null)throw new InvalidOperationException("No existe un préstamo activo con ese ID.");libroId=Convert.ToInt32(value);
            }
            using(var q=c.CreateCommand())
            {
                q.Transaction=tx;q.CommandText="UPDATE prestamos SET estado='Devuelto',fecha_devolucion=$fecha WHERE id=$id AND estado='Activo';";q.Parameters.AddWithValue("$fecha",Iso(fecha));q.Parameters.AddWithValue("$id",id);if(q.ExecuteNonQuery()!=1)throw new InvalidOperationException("No se pudo cerrar el préstamo.");
            }
            using(var q=c.CreateCommand()){q.Transaction=tx;q.CommandText="UPDATE libros SET disponible=1 WHERE id=$id;";q.Parameters.AddWithValue("$id",libroId);q.ExecuteNonQuery();}
            tx.Commit();return true;
        }
        catch{tx.Rollback();throw;}
    }
    public bool Eliminar(int id)
    {
        using var c=_db.GetConnection();using var tx=c.BeginTransaction();
        try
        {
            int? libroId=null;bool activo=false;
            using(var q=c.CreateCommand()){q.Transaction=tx;q.CommandText="SELECT libro_id,estado FROM prestamos WHERE id=$id;";q.Parameters.AddWithValue("$id",id);using var r=q.ExecuteReader();if(!r.Read())return false;libroId=r.GetInt32(0);activo=r.GetString(1)=="Activo";}
            using(var q=c.CreateCommand()){q.Transaction=tx;q.CommandText="DELETE FROM prestamos WHERE id=$id;";q.Parameters.AddWithValue("$id",id);q.ExecuteNonQuery();}
            if(activo&&libroId.HasValue)using(var q=c.CreateCommand()){q.Transaction=tx;q.CommandText="UPDATE libros SET disponible=1 WHERE id=$id;";q.Parameters.AddWithValue("$id",libroId.Value);q.ExecuteNonQuery();}
            tx.Commit();return true;
        }
        catch{tx.Rollback();throw;}
    }
    public long ContarActivos(){using var c=_db.GetConnection();using var q=c.CreateCommand();q.CommandText="SELECT COUNT(*) FROM prestamos WHERE estado='Activo';";return (long)q.ExecuteScalar()!;}
    private static Prestamo Mapear(SqliteDataReader r)
    {
        var book=new Libro(r.GetInt32(5),r.GetString(6),r.GetString(7),r.GetString(8),r.GetInt32(9),r.GetString(10),r.GetInt64(11)==1);
        var user=new Usuario(r.GetInt32(12),r.GetString(13),r.GetString(14),r.GetString(15),r.GetInt64(16)==1);
        var returned=r.IsDBNull(3)?(DateTime?)null:DateTime.Parse(r.GetString(3),CultureInfo.InvariantCulture,DateTimeStyles.RoundtripKind);
        var loan=new Prestamo(r.GetInt32(0),book,user,DateTime.Parse(r.GetString(1),CultureInfo.InvariantCulture,DateTimeStyles.RoundtripKind),DateTime.Parse(r.GetString(2),CultureInfo.InvariantCulture,DateTimeStyles.RoundtripKind),returned);
        loan.Estado=Enum.Parse<EstadoPrestamo>(r.GetString(4));return loan;
    }
}
