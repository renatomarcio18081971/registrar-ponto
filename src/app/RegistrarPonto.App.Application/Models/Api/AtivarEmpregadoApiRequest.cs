namespace RegistrarPonto.Application.Models.Api;

public sealed class AtivarEmpregadoApiRequest
{
    public Guid Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Cpf { get; set; } = string.Empty;

    public string PisPasep { get; set; } = string.Empty;

    public string Cnpj { get; set; } = string.Empty;

    public double Latitude { get; set; }

    public double Longitude { get; set; }

    public int CercaVirtual { get; set; }

    public Guid DeviceId { get; set; }
}

