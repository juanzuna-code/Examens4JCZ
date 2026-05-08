namespace Examens4JCZ.Vistas;

public partial class Registro : ContentPage
{
    private readonly string _usuario;
    private const double CostoUPS = 300.0;
    private double _montoInicial;
    private double _cuotaMensual;
    private double _pagoTotal;
  
    public Registro(string usuario)
    {
        InitializeComponent();
        _usuario = usuario;
        lblUsuarioConectado.Text = $"Usuario conectado: {_usuario}";
    }
   

    private async void btnCalcular_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtMontoInicial.Text))
        {
            await DisplayAlertAsync("Aviso", "Ingrese el monto inicial.", "Aceptar");
            return;
        }
        _montoInicial = CostoUPS * 0.15;              
        double resto = CostoUPS - _montoInicial;      
        double recargo = CostoUPS * 0.05;               
        _cuotaMensual = (resto / 3) + recargo;         
        _pagoTotal = _montoInicial + (_cuotaMensual * 3); 
        txtCuotaMensual.Text = $"$ {_cuotaMensual:F2}";
    }

    private async void btnVerResumen_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNombre.Text))
        { await DisplayAlertAsync("Aviso", "Ingrese el nombre.", "Aceptar"); return; }

        if (string.IsNullOrWhiteSpace(txtApellido.Text))
        { await DisplayAlertAsync("Aviso", "Ingrese el apellido.", "Aceptar"); return; }

        if (pkrVA.SelectedIndex < 0)
        { await DisplayAlertAsync("Aviso", "Seleccione el Voltiamperio VA.", "Aceptar"); return; }

        if (pkrCiudad.SelectedIndex < 0)
        { await DisplayAlertAsync("Aviso", "Seleccione la ciudad.", "Aceptar"); return; }

        if (string.IsNullOrWhiteSpace(txtMontoInicial.Text))
        { await DisplayAlertAsync("Aviso", "Ingrese el monto inicial.", "Aceptar"); return; }

        if (string.IsNullOrWhiteSpace(txtCuotaMensual.Text))
        { await DisplayAlertAsync("Aviso", "Calcule la cuota mensual primero.", "Aceptar"); return; }

        await Navigation.PushAsync(new Resumen(
            usuario: _usuario,
            nombre: txtNombre.Text.Trim(),
            apellido: txtApellido.Text.Trim(),
            va: pkrVA.SelectedItem.ToString()!,
            fecha: dtpFecha.Date ?? DateTime.Now,
            ciudad: pkrCiudad.SelectedItem.ToString()!,
            montoInicial: _montoInicial,
            cuota: _cuotaMensual,
            pagoTotal: _pagoTotal
        ));
    }
}
