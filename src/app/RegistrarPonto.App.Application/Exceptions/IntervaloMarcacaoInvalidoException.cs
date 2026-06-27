namespace RegistrarPonto.Application.Exceptions;

/// <summary>
/// Exceção lançada quando uma nova marcação é tentada antes do intervalo mínimo permitido.
/// </summary>
public sealed class IntervaloMarcacaoInvalidoException : InvalidOperationException
{
    public IntervaloMarcacaoInvalidoException(string message)
        : base(message)
    {
    }
}
