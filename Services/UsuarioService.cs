using Microsoft.Data.Sqlite;

public sealed class UsuarioService(IUsuarioRepository repositorio)
{
    private readonly IUsuarioRepository _repo=repositorio;
    public int AgregarUsuario(Usuario usuario){ArgumentNullException.ThrowIfNull(usuario);Validar(usuario);try{return _repo.Crear(usuario);}catch(SqliteException ex) when(ex.SqliteErrorCode==19){throw new ReglaNegocioException("El documento ya está registrado o los datos del usuario no son válidos.");}}
    public bool ActualizarUsuario(Usuario usuario){ArgumentNullException.ThrowIfNull(usuario);Validar(usuario);try{return _repo.Actualizar(usuario);}catch(SqliteException ex) when(ex.SqliteErrorCode==19){throw new ReglaNegocioException("Ese documento ya pertenece a otro usuario.");}}
    public bool EliminarUsuario(int id){try{return _repo.Eliminar(id);}catch(SqliteException ex) when(ex.SqliteErrorCode==19){throw new ReglaNegocioException("No se puede eliminar un usuario con préstamos registrados.");}}
    public List<Usuario> ObtenerTodos()=>_repo.ObtenerTodos().ToList();
    public Usuario? BuscarPorId(int id)=>_repo.ObtenerPorId(id);
    public Usuario? BuscarPorDocumento(string documento)=>_repo.ObtenerPorDocumento(documento);
    public List<Usuario> BuscarPorNombre(string texto)=>ObtenerTodos().Where(u=>u.Nombre.Contains(texto,StringComparison.OrdinalIgnoreCase)).ToList();
    public List<Usuario> Buscar(string texto)=>ObtenerTodos().Where(u=>u.Nombre.Contains(texto,StringComparison.OrdinalIgnoreCase)||u.Documento.Contains(texto,StringComparison.OrdinalIgnoreCase)).ToList();
    public List<Usuario> OrdenarPorNombre()=>ObtenerTodos().OrderBy(u=>u.Nombre,StringComparer.OrdinalIgnoreCase).ToList();
    public long TotalUsuarios()=>ObtenerTodos().LongCount();
    public long TotalActivos()=>_repo.ContarActivos();
    public long TotalInactivos()=>TotalUsuarios()-TotalActivos();
    private static void Validar(Usuario u){if(string.IsNullOrWhiteSpace(u.Documento)||string.IsNullOrWhiteSpace(u.Nombre))throw new ReglaNegocioException("Documento y nombre son obligatorios.");}
}
