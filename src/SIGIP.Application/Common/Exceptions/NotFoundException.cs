namespace SIGIP.Application.Common.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string entidad, object clave)
        : base($"'{entidad}' con identificador '{clave}' no fue encontrado.") { }
}
