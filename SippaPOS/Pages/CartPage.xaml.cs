using SippaPOS.Models;
using SippaPOS.Services;

namespace SippaPOS.Pages;

public partial class CartPage : ContentPage
{
	public CartPage()
	{
		InitializeComponent();
	}
    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadCart();
    }

    void LoadCart()
    {
        cartList.ItemsSource = null;
        cartList.ItemsSource = DataService.Cart;

        totalLabel.Text = $"Total: ₱{DataService.GetTotal()}";
    }

    private void RemoveItem(object sender, EventArgs e)
    {
        var button = sender as Button;
        var item = button.BindingContext as CartItem;

        DataService.Cart.Remove(item);
        LoadCart();
    }

    private async void Checkout(object sender, EventArgs e)
    {
        if (DataService.Cart.Count == 0)
        {
            await DisplayAlert("Error", "Cart is empty", "OK");
            return;
        }

        DataService.Orders.Add(new Order
        {
            Items = new List<CartItem>(DataService.Cart),
            Total = DataService.GetTotal(),
            Date = DateTime.Now
        });

        DataService.Cart.Clear();
        LoadCart();

        await DisplayAlert("Success", "Order placed!", "OK");
    }
}