using Distancia_Litros_Precio.ViewModels;
namespace Distancia_Litros_Precio.Views;

public partial class RendimientoPage : ContentPage
{
	public RendimientoPage()
	{
		InitializeComponent();
        BindingContext = new RendimientoViewModel();
    }
}