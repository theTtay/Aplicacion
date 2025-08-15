namespace Aplicacion;

public partial class Pagina5 : ContentPage
{
	public Pagina5()
	{
		InitializeComponent();
	}

    private void ImageButton_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new Pagina52("individual"));
    }

    private void ImageButton_Clicked_1(object sender, EventArgs e)
    {
        Navigation.PushAsync(new Pagina52("grupal"));

    }
}