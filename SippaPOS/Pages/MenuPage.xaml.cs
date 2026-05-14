using SippaPOS.Models;
using SippaPOS.Services;

namespace SippaPOS.Pages;

public partial class MenuPage : ContentPage
{
	public MenuPage()
	{
		InitializeComponent();
        productList.ItemsSource = DataService.Products;
    }

    private async void AddToCart(object sender, EventArgs e)
    {
        var button = sender as Button;
        var product = button.BindingContext as Product;

        DataService.Cart.Add(new CartItem
        {
            Name = product.Name,
            Price = product.Price
        });

        await DisplayAlert("Success", "Added to cart", "OK");
    }
}