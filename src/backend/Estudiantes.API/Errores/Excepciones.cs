namespace Estudiantes.API.Errores;

/// <summary>El recurso solicitado no existe (HTTP 404).</summary>
public class RecursoNoEncontradoException(string mensaje) : Exception(mensaje);

/// <summary>La operación choca con datos que ya existen, p. ej. un código repetido (HTTP 409).</summary>
public class ConflictoException(string mensaje) : Exception(mensaje);
