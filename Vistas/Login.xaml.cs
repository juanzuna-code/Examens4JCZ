using Microsoft.Win32;

namespace Examens4JCZ.Vistas;

public partial class Login : ContentPage
{
    private readonly string[,] _usuario = new string[3,2]
        {
            { "estudiante2025", "moviles" },
            { "uisrael", "2025" },
            { "sistemas", "2025_1" }
    };
    
    public Login()
	{
		InitializeComponent();
	}

     private async void btnIniciar_Clicked(object sender, EventArgs e)
    {
        string usuario = txtUsaurio.Text?.Trim() ?? string.Empty;
        string clave = txtContrasena.Text ?? string.Empty;
       
        bool valido = false;

        for (int i = 0; i < 3; i++)
            if (_usuario[i, 0] == usuario && _usuario[i, 1] == clave)
            { valido = true; break; }

        if (valido)
            await Navigation.PushAsync(new Registro(usuario));
        else
            await DisplayAlertAsync("Error", "Usuario o contraseña incorrectos.", "Aceptar");
    }

   
    private async void btnAcerca_Clicked(object sender, EventArgs e)
    {
        string mensaje = "Aplicación de ejemplo para el examen de Moviles 4JCZ.\n\n" +
                         "Desarrollado por: Juan Carlos Zurita\n" +
                         "Versión: 1.0.0\n" +
                         "Fecha: 2026-06-15";
        await DisplayAlertAsync("Acerca de", mensaje, "Aceptar");
    }
}