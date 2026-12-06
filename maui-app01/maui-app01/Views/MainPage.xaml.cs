namespace MauiApp.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }


    void OnOrdenarClicked(object sender, EventArgs e)
    {
        lblResumen.Text = $"Nombre: {txtNombre.Text}";
    }

    void OnBorrarClicked(object sender, EventArgs e)
    {
        txtNombre.Text = string.Empty;
        lblResumen.Text = string.Empty;
    }
}
