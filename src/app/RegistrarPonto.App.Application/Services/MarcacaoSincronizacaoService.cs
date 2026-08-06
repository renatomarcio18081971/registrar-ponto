using System.Net;
using RegistrarPonto.Application.Abstractions;
using RegistrarPonto.Application.Exceptions;
using RegistrarPonto.Application.Repositories;

namespace RegistrarPonto.Application.Services;

/// <summary>
/// Envia marcações pendentes para a API e atualiza o SQLite após confirmação.
/// </summary>
public sealed class MarcacaoSincronizacaoService(
    IMarcacaoRepository marcacaoRepository,
    IEmpregadoRepository empregadoRepository,
    IPontoRegistroService pontoRegistroService,
    IConectividadeService conectividadeService,
    IEmpregadoApiSincronizacaoService empregadoApiSincronizacaoService) : IMarcacaoSincronizacaoService
{
    public async Task<int> SincronizarPendentesAsync(CancellationToken cancellationToken = default)
    {
        if (!conectividadeService.PossuiInternet())
        {
            return 0;
        }

        await empregadoApiSincronizacaoService.GarantirEmpregadoNaApiAsync(cancellationToken);

        var pendentes = await marcacaoRepository.ListarPendentesSincronizacaoAsync(cancellationToken);
        var sincronizadas = 0;

        foreach (var marcacao in pendentes)
        {
            var empregado = await empregadoRepository.ObterPorIdAsync(marcacao.EmpregadoId);
            if (empregado is null || empregado.ModoOfflineExclusivo)
            {
                continue;
            }

            try
            {
                await pontoRegistroService.RegistrarAsync(empregado, marcacao, cancellationToken);
                marcacao.SincronizadaComApi = true;
                await marcacaoRepository.AtualizarAsync(marcacao);
                sincronizadas++;
            }
            catch (ApiIntegrationException)
            {
                continue;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                break;
            }
        }

        return sincronizadas;
    }
}

