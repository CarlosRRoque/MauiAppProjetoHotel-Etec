namespace MauiAppProjetoHotel.Views;

public partial class ContratacaoHospedagem : ContentPage
{
    public ContratacaoHospedagem()
    {
        InitializeComponent();
    }

    // Ligação do Botão XAML com a abertura da nova tela
    private async void Button_Sobre_Clicked(object sender, EventArgs e)
    {
        // Navega para a tela Sobre
        await Navigation.PushAsync(new Views.Sobre());
    }
}