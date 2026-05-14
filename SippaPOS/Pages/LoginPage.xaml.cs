namespace SippaPOS.Pages;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}
    private async void OnLoginClicked(object sender, EventArgs e)
    {
        if (usernameEntry.Text == "admin" && passwordEntry.Text == "1234")
        {
            await Shell.Current.GoToAsync("//DashboardPage");
        }
        else
        {
            await DisplayAlert("Error", "Invalid login", "OK");
        }
    }
}