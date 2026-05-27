namespace MauiAppProjetoHotel.Views;

public partial class Sobre : ContentPage
{
    public Sobre()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        // Remove a tela atual e volta para a tela de cálculo do hotel
        await Navigation.PopAsync();
    }
}