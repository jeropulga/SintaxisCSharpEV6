public interface ILibroRepository
{
    int Crear(Libro libro);
    IReadOnlyList<Libro> ObtenerTodos();
    Libro? ObtenerPorId(int id);
    Libro? ObtenerPorISBN(string isbn);
    bool Actualizar(Libro libro);
    bool Eliminar(int id);
    long Contar();
}
