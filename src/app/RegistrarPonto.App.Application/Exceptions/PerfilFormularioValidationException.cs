namespace RegistrarPonto.Application.Exceptions;

/// <summary>
/// Exceção lançada quando o formulário de perfil possui dados inválidos ou incompletos.
/// </summary>
public sealed class PerfilFormularioValidationException : InvalidOperationException
{
    public PerfilFormularioValidationException(string message)
        : base(message)
    {
    }
}
