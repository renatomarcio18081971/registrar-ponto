using RegistrarPonto.Application.Exceptions;
using RegistrarPonto.Application.Validation;

namespace RegistrarPonto.App.Tests.Validation;

public sealed class PerfilSalvamentoDisponibilidadeTests
{
    [Fact]
    public void MensagemIndisponivel_deve_conter_texto_solicitado()
    {
        Assert.Equal(
            "Você está sem internet ou o serviço está fora do ar, aguarde um tempo e tente novamente",
            PerfilSalvamentoDisponibilidade.MensagemIndisponivel);
    }

    [Fact]
    public void ParaSalvarPerfil_deve_usar_mensagem_padrao()
    {
        var ex = SemConexaoException.ParaSalvarPerfil();

        Assert.Equal(PerfilSalvamentoDisponibilidade.MensagemIndisponivel, ex.Message);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(502, true)]
    [InlineData(503, true)]
    [InlineData(504, true)]
    [InlineData(500, true)]
    [InlineData(400, false)]
    [InlineData(401, false)]
    [InlineData(404, false)]
    public void IndicaServicoForaDoAr_deve_identificar_indisponibilidade(int statusCode, bool esperado)
    {
        var ex = new ApiIntegrationException("erro", statusCode);

        Assert.Equal(esperado, PerfilSalvamentoDisponibilidade.IndicaServicoForaDoAr(ex));
    }
}
