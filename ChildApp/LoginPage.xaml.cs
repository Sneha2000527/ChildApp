namespace ChildApp;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    [Obsolete]
    private async void OnLoginClicked(object sender, EventArgs e)
    {
        var username = UsernameEntry.Text;
        var password = PasswordEntry.Text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            await DisplayAlert("Error", "Enter username & password", "OK");
            return;
        }

        if (username == "admin" && password == "1234")
        {
            await DisplayAlert("Success", "Login Successful", "OK");

            await Navigation.PushAsync(new MainPage());
        }
        else
        {
            await DisplayAlert("Error", "Invalid login", "OK");
        }
    }
}