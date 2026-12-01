public interface IUsuarioRepository
{
    int Crear(Usuario usuario);
    IReadOnlyList<Usuario> ObtenerTodos();
    Usuario? ObtenerPorId(int id);
    Usuario? ObtenerPorDocumento(string documento);
    bool Actualizar(Usuario usuario);
    bool Eliminar(int id);
    long ContarActivos();
}
