namespace PlantillaArquitectura.Backend.Application.Common.Exceptions;

public class ValidationException(Dictionary<string, string[]> errores) : Exception("Error de validacion")
{
    public Dictionary<string, string[]> Errores { get; } = errores;
}

