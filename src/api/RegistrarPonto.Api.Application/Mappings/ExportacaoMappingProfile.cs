using AutoMapper;
using RegistrarPonto.Api.Application.DTOs.Exportacao;
using RegistrarPonto.Api.Application.Helpers;
using RegistrarPonto.Api.Application.Models.Exportacao;

namespace RegistrarPonto.Api.Application.Mappings;

/// <summary>
/// Perfis AutoMapper da camada Application.
/// </summary>
public sealed class ExportacaoMappingProfile : Profile
{
    public ExportacaoMappingProfile()
    {
        CreateMap<MarcacaoAfdConsulta, AfdRegistroLinhaDto>()
            .ForMember(
                dest => dest.PisTrabalhador,
                opt => opt.MapFrom(src =>
                    AfdIdentificacaoNormalizer.NormalizarPisTrabalhador(src.PisPasep)))
            .ForMember(
                dest => dest.IdentificacaoEmpregador,
                opt => opt.MapFrom(src =>
                    AfdIdentificacaoNormalizer.NormalizarCnpjEmpregador(src.CnpjEmpregador)))
            .ForMember(dest => dest.TipoMarcacao, opt => opt.MapFrom(src => src.Tipo));
    }
}
