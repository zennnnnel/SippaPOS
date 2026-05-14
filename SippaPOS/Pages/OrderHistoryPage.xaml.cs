using SippaPOS.Services;

namespace SippaPOS.Pages;

public partial class OrderHistoryPage : ContentPage
{
	public OrderHistoryPage()
	{
		InitializeComponent();
	}
	protected override void OnAppearing()
	{
		base.OnAppearing();
		LoadOrders();
	}
	void LoadOrders()
	{
		orderList.ItemsSource = null;
		orderList.ItemsSource = DataService.Orders;
	}
}