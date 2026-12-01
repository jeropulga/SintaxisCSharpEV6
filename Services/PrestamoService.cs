public sealed class PrestamoService(IPrestamoRepository repositorio,ILibroRepository libros,IUsuarioRepository usuarios)
{
    private readonly IPrestamoRepository _repo=repositorio;private readonly ILibroRepository _libros=libros;private readonly IUsuarioRepository _usuarios=usuarios;
    public int RegistrarPrestamo(int libroId,int usuarioId,int dias=14)
    {
        if(dias<1||dias>90)throw new ReglaNegocioException("El plazo debe estar entre 1 y 90 días.");
        var libro=_libros.ObtenerPorId(libroId)??throw new ReglaNegocioException("No existe el libro indicado.");
        if(!libro.Disponible)throw new LibroNoDisponibleException("El libro no está disponible.");
        var usuario=_usuarios.ObtenerPorId(usuarioId)??throw new ReglaNegocioException("No existe el usuario indicado.");
        if(!usuario.Activo)throw new ReglaNegocioException("El usuario está inactivo y no puede solicitar préstamos.");
        var inicio=DateTime.Now;return _repo.Registrar(new Prestamo(0,libro,usuario,inicio,inicio.AddDays(dias)));
    }
    public int AgregarPrestamo(Prestamo prestamo){ArgumentNullException.ThrowIfNull(prestamo);return RegistrarPrestamo(prestamo.Libro.Id,prestamo.Usuario.Id,Math.Max(1,(prestamo.FechaVencimiento.Date-prestamo.FechaPrestamo.Date).Days));}
    public bool RegistrarDevolucion(int id,DateTime? fecha=null)=>_repo.RegistrarDevolucion(id,fecha??DateTime.Now);
    public bool EliminarPrestamo(int id)=>_repo.Eliminar(id);
    public List<Prestamo> ObtenerTodos()=>_repo.ObtenerTodos().ToList();
    public Prestamo? BuscarPorId(int id)=>_repo.ObtenerPorId(id);
    public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado)=>ObtenerTodos().Where(p=>EstadoActual(p)==estado).ToList();
    public List<Prestamo> OrdenarPorFechaLimite()=>ObtenerTodos().OrderBy(p=>p.FechaVencimiento).ToList();
    public long TotalPrestamos()=>ObtenerTodos().LongCount();
    public long TotalActivos()=>_repo.ContarActivos();
    public long TotalVencidos()=>ObtenerTodos().LongCount(p=>EstadoActual(p)==EstadoPrestamo.Vencido);
    public long TotalDevueltos()=>ObtenerTodos().LongCount(p=>EstadoActual(p)==EstadoPrestamo.Devuelto);
    public double PromedioDiasPrestamo()=>ObtenerTodos() is {Count:>0} all?all.Average(p=>p.DiasTranscurridos()):0;
    public double PromedioDiasPrestamosDevueltos(){var done=BuscarPorEstado(EstadoPrestamo.Devuelto);return done.Count==0?0:done.Average(p=>p.DiasTranscurridos());}
    private static EstadoPrestamo EstadoActual(Prestamo p)=>p.FechaDevolucion.HasValue||p.Estado==EstadoPrestamo.Devuelto?EstadoPrestamo.Devuelto:p.EstaVencido()||p.Estado==EstadoPrestamo.Vencido?EstadoPrestamo.Vencido:EstadoPrestamo.Activo;
}
