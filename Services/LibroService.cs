using Microsoft.Data.Sqlite;

public sealed class LibroService(ILibroRepository repositorio)
{
    private readonly ILibroRepository _repo=repositorio;
    public int AgregarLibro(Libro libro)
    {
        ArgumentNullException.ThrowIfNull(libro); Validar(libro);
        try{return _repo.Crear(libro);}catch(SqliteException ex) when(ex.SqliteErrorCode==19){throw new ReglaNegocioException("El ISBN ya existe o los datos del libro no son válidos.");}
    }
    public bool ActualizarLibro(Libro libro){ArgumentNullException.ThrowIfNull(libro);Validar(libro);try{return _repo.Actualizar(libro);}catch(SqliteException ex) when(ex.SqliteErrorCode==19){throw new ReglaNegocioException("Ese ISBN ya está asignado a otro libro.");}}
    public bool EliminarLibro(int id){try{return _repo.Eliminar(id);}catch(SqliteException ex) when(ex.SqliteErrorCode==19){throw new ReglaNegocioException("No se puede eliminar un libro que tiene préstamos registrados.");}}
    public List<Libro> ObtenerTodos()=>_repo.ObtenerTodos().ToList();
    public Libro? BuscarPorId(int id)=>_repo.ObtenerPorId(id);
    public Libro? BuscarPorISBN(string isbn)=>_repo.ObtenerPorISBN(isbn);
    public List<Libro> BuscarPorTitulo(string texto)=>ObtenerTodos().Where(l=>l.Titulo.Contains(texto,StringComparison.OrdinalIgnoreCase)).ToList();
    public List<Libro> BuscarPorAutor(string texto)=>ObtenerTodos().Where(l=>l.Autor.Contains(texto,StringComparison.OrdinalIgnoreCase)).ToList();
    public List<Libro> Buscar(string texto)=>ObtenerTodos().Where(l=>l.Titulo.Contains(texto,StringComparison.OrdinalIgnoreCase)||l.Autor.Contains(texto,StringComparison.OrdinalIgnoreCase)||l.ISBN.Contains(texto,StringComparison.OrdinalIgnoreCase)||l.Categoria.Contains(texto,StringComparison.OrdinalIgnoreCase)).ToList();
    public List<Libro> OrdenarPorTitulo()=>ObtenerTodos().OrderBy(l=>l.Titulo,StringComparer.OrdinalIgnoreCase).ToList();
    public long TotalLibros()=>_repo.Contar();
    public long TotalDisponibles()=>ObtenerTodos().LongCount(l=>l.Disponible);
    public long TotalPrestados()=>ObtenerTodos().LongCount(l=>!l.Disponible);
    private static void Validar(Libro l){if(string.IsNullOrWhiteSpace(l.ISBN)||string.IsNullOrWhiteSpace(l.Titulo)||string.IsNullOrWhiteSpace(l.Autor)||string.IsNullOrWhiteSpace(l.Categoria))throw new ReglaNegocioException("ISBN, título, autor y categoría son obligatorios.");if(l.Anio<1||l.Anio>DateTime.Today.Year+1)throw new ReglaNegocioException("El año del libro no es válido.");}
}
