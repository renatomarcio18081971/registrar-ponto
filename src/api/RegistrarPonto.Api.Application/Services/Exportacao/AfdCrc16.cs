using System.Globalization;
using System.Text;

namespace RegistrarPonto.Api.Application.Services.Exportacao;

/// <summary>
/// CRC-16/CCITT-TRUE (KERMIT) exigido pela Portaria MTP 671/2021 para registros AFD tipos 1 a 5.
/// </summary>
internal static class AfdCrc16
{
    /// <summary>
    /// Polinômio refletido de 0x1021 (CRC-16/CCITT-TRUE — KERMIT).
    /// </summary>
    private const ushort PolynomialReflected = 0x8408;

    public static ushort Calcular(ReadOnlySpan<byte> dados)
    {
        ushort crc = 0;

        foreach (var item in dados)
        {
            crc = (ushort)(crc ^ item);

            for (var bit = 0; bit < 8; bit++)
            {
                if ((crc & 0x0001) != 0)
                {
                    crc = (ushort)((crc >> 1) ^ PolynomialReflected);
                }
                else
                {
                    crc >>= 1;
                }
            }
        }

        return crc;
    }

    public static string AnexarCrc(string registroSemCrc)
    {
        var bytes = Encoding.GetEncoding("ISO-8859-1").GetBytes(registroSemCrc);
        var crc = Calcular(bytes);
        return registroSemCrc + crc.ToString("X4", CultureInfo.InvariantCulture);
    }
}
