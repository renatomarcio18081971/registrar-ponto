namespace Testemenu.Core.Entities;

public sealed class Perfil
{
    public const string TextoTelaPadrao = "Tela de Perfil";

    public string TextoTela { get; }

    public Perfil(string textoTela)
    {
        if (string.IsNullOrWhiteSpace(textoTela))
        {
            throw new ArgumentException("Texto da tela é obrigatório.", nameof(textoTela));
        }

        TextoTela = textoTela;
    }
}
