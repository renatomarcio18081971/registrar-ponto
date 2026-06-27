namespace RegistrarPonto.Application.Exceptions;

/// <summary>
/// Lançada quando a operação exige internet e o dispositivo está offline.
/// </summary>
public sealed class SemConexaoException : Exception
{
    public SemConexaoException(string mensagem)
        : base(mensagem)
    {
    }

    public static SemConexaoException ParaSalvarPerfil() =>
        new("Conecte-se à internet e tente novamente para salvar suas informações.");

    public static SemConexaoException ParaExcluirPerfil() =>
        new("Conecte-se à internet e tente novamente para excluir suas informações.");
}
