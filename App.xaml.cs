namespace MauiAppProjetoHotel;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // Alterado para abrir direto a sua tela do Hotel usando o NavigationPage
        return new Window(new NavigationPage(new Views.ContratacaoHospedagem()));
    }
}