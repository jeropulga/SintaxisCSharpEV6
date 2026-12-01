public interface IPrestamoRepository
{
    int Registrar(Prestamo prestamo);
    IReadOnlyList<Prestamo> ObtenerTodos();
    Prestamo? ObtenerPorId(int id);
    bool Eliminar(int id);
    bool RegistrarDevolucion(int id, DateTime fecha);
    long ContarActivos();
}
