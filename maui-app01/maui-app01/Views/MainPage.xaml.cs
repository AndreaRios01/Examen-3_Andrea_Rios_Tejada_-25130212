namespace MauiApp.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }


    void OnMandarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text))
        {
            lblResumen.Text = "Por favor, ingrese un nombre.";
        }
        else
        {
            lblResumen.Text = "Hola soy " + txtNombre.Text;
        }

    }

    void OnBorrarClicked(object sender, EventArgs e)
    {
        txtNombre.Text = string.Empty;
        lblResumen.Text = string.Empty;
    }
}
