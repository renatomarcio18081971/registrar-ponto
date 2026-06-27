using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Testemenu.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
    [ObservableProperty]
    private string _titulo = "Testemenu";

    [ObservableProperty]
    private string _mensagem = "Toque no menu para navegar.";

    [RelayCommand]
    private void AbrirMenu()
    {
        if (Shell.Current is not null)
        {
            Shell.Current.FlyoutIsPresented = true;
        }
    }
}
