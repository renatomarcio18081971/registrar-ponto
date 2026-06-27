namespace RegistrarPonto.Application.Abstractions;

public interface IAppDatabaseInitializer
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
}
