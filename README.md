# Sistema de Biblioteca EV08 y EV10

Proyecto de consola en C# que conserva la base de EV7/EV8 y amplía el Sistema de Biblioteca con persistencia SQLite para EV10.

## Abrir y ejecutar en Visual Studio Code

1. Abre la carpeta `SintaxisCSharpEV6` en Visual Studio Code.
2. Abre la terminal integrada y ejecuta `dotnet restore`.
3. Ejecuta `dotnet run`.
4. La opción **6** conserva la demostración EV08 con `List<T>`; la opción **8** abre el sistema EV10 conectado a SQLite.

Requiere el SDK de .NET 10. La aplicación crea la base en `%LOCALAPPDATA%\SistemaBibliotecaEV10\biblioteca.db`.

## Qué demuestra EV08

- Array de tamaño fijo frente a `List<T>` dinámica.
- Búsquedas de libro, usuario y préstamo.
- Ordenamientos por título, nombre y fecha límite.
- KPIs de disponibilidad, actividad, estados de préstamos y promedio de días.
- Registro de devolución y liberación del libro.

La salida histórica de EV08 está en `evidencias/ev08-ejecucion.txt`.

## EV10 Persistencia SQLite

- Esquema SQLite con tablas `libros`, `usuarios` y `prestamos`, claves foráneas y restricciones.
- Repositorios basados en interfaces y consultas parametrizadas.
- Servicios conectados a los repositorios por constructor.
- Búsquedas, ordenamientos, estadísticas, actualización y eliminación.
- Préstamos y devoluciones atómicos mediante transacciones.
- Datos persistentes al cerrar y volver a ejecutar.

Consulta [EV10.md](EV10.md) para detalles, pasos de prueba y Git Flow.

## Video de evidencia

La guía solicita un video de YouTube que demuestre las funciones y la persistencia después de reiniciar la aplicación. Grábalo y comparte el enlace en el LMS.
