namespace caldasS2.VIews;

public partial class vRegistro : ContentPage
{
    public vRegistro()
    {
        InitializeComponent();
    }

    private async void btnImprimir_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text))
        {
            await DisplayAlert("Campo requerido", "Por favor ingresa tu nombre.", "Cerrar");
            txtNombre.Focus();
            return;
        }

        if (pkCarrera.SelectedIndex == -1)
        {
            await DisplayAlert("Campo requerido", "Por favor selecciona una carrera.", "Cerrar");
            return;
        }

        string nombre = txtNombre.Text.Trim();
        string carrera = pkCarrera.Items[pkCarrera.SelectedIndex];
        DateTime dt = dpNacimiento.Date ?? DateTime.Today;
        string fecha = $"{dt.Day:D2}/{dt.Month:D2}/{dt.Year}";

        await DisplayAlert("MENSAJE DE ALERTA",
            "Bienvenido " + nombre +
            "\nTu carrera es " + carrera +
            "\nFecha de nacimiento: " + fecha,
            "Cerrar");
    }
}