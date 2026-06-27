using RegistrarPonto.Api.Application.DTOs.Exportacao;

namespace RegistrarPonto.Api.Application.Interfaces;

/// <summary>
/// Contrato de geração de arquivos em formatos específicos (AFD, etc.).
/// </summary>
public interface IFormatoArquivoGerador
{
    string Formato { get; }

    byte[] Gerar(IReadOnlyList<AfdRegistroLinhaDto> registros, AfdCabecalhoParametros cabecalho);
}
