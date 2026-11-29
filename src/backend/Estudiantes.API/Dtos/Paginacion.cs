namespace Estudiantes.API.Dtos;

/// <summary>
/// Filtros del listado. Se reciben por query string: ?busqueda=&amp;pagina=&amp;tamanoPagina=
/// </summary>
public class ParametrosListado
{
    public const int TamanoMaximo = 50;

    /// <summary>Texto con el que empieza el código, los nombres o los apellidos.</summary>
    public string? Busqueda { get; set; }

    public int Pagina { get; set; } = 1;

    public int TamanoPagina { get; set; } = 10;
}

public record ResultadoPaginado<T>(
    IReadOnlyList<T> Elementos,
    int Pagina,
    int TamanoPagina,
    int TotalRegistros)
{
    public int TotalPaginas => TamanoPagina == 0 ? 0 : (int)Math.Ceiling(TotalRegistros / (double)TamanoPagina);
}
