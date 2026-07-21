using RegistrarPonto.Application.Abstractions;
using RegistrarPonto.Application.Repositories;
using RegistrarPonto.Application.Services;

namespace RegistrarPonto.Infrastructure.Api;

/// <summary>
/// Ativa/renova o empregado na API quando o app opera em modo online.
/// </summary>
public sealed class EmpregadoApiSincronizacaoService(
    IEmpregadoRepository empregadoRepository,
    IAutenticacaoService autenticacaoService,
    IConectividadeService conectividadeService) : IEmpregadoApiSincronizacaoService
{
    public async Task GarantirEmpregadoNaApiAsync(CancellationToken cancellationToken = default)
    {
        if (!conectividadeService.PossuiInternet())
        {
            return;
        }

        var empregados = (await empregadoRepository.ListarTodosAsync()).ToList();
        if (empregados.Count == 0)
        {
            return;
        }

        var empregado = empregados[0];
        if (empregado.ModoOfflineExclusivo)
        {
            return;
        }

        await autenticacaoService.GarantirTokenAsync(empregado, cancellationToken);
    }
}
