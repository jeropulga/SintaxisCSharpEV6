using Microsoft.Data.Sqlite;

public class ReglaNegocioException(string message) : Exception(message);
public sealed class LibroNoDisponibleException(string message) : ReglaNegocioException(message);
