using RegistrarPonto.Application.Validation;

namespace RegistrarPonto.Application.Exceptions;

/// <summary>
/// Exceção lançada quando a marcação ocorre fora da cerca virtual configurada.
/// </summary>
public sealed class CercaVirtualInvalidaException : InvalidOperationException
{
    public CercaVirtualInvalidaException()
        : base(CercaVirtualValidator.MensagemForaDosLimites)
    {
    }
}
