namespace Examens4JCZ.Vistas;

public partial class Resumen : ContentPage
{
	public Resumen(string usuario, string nombre, string apellido, string va, DateTime fecha, string ciudad,
		double montoInicial, double cuota, double pagoTotal)
	{
		InitializeComponent();
		lblUsuarioConectado.Text = $"Usuario conectado: {usuario}";
        lblNombre.Text = nombre;
        lblApellido.Text = apellido;
        lblVA.Text = va;
        lblFecha.Text = fecha.ToString("dd/MM/yyyy");
        lblCiudad.Text = ciudad;
        lblMonto.Text = $"$ {montoInicial:F2}";
        lblCuota.Text = $"$ {cuota:F2}";
        lblTotal.Text = $"$ {pagoTotal:F2}";
    }

    private async void btnCerrarSesion_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}