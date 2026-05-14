namespace SippaPOS.Pages;

public partial class DashboardPage : ContentPage
{
	public DashboardPage()
	{
		InitializeComponent();
	}
    async void GoMenu(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//MenuPage");
    }

    async void GoCart(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//CartPage");
    }

    async void GoOrders(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//OrderHistoryPage");
    }
}