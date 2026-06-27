using CommunityToolkit.Mvvm.ComponentModel;
using Testemenu.Application.Services;

namespace Testemenu.ViewModels;

public partial class PerfilViewModel : ObservableObject
{
    private readonly IPerfilAppService _perfilAppService;

    [ObservableProperty]
    private string _textoTela = string.Empty;

    public PerfilViewModel(IPerfilAppService perfilAppService)
    {
        _perfilAppService = perfilAppService;
    }

    public async Task CarregarAsync()
    {
        TextoTela = await _perfilAppService.ObterTextoTelaAsync();
    }
}
