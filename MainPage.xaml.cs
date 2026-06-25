namespace MobileApp_MAUI;

public partial class MainPage : ContentPage
{
    private bool _showPassword = false;

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnTogglePassword(object sender, EventArgs e)
    {
        _showPassword = !_showPassword;
        PasswordEntry.IsPassword = !_showPassword;
        EyeIcon.Text = _showPassword ? "🙈" : "👁️";
    }

    private void OnForgotPassword(object sender, EventArgs e)
    {
        DisplayAlert("Forgot Password", "Please contact helpdesk@1s4h.co.uk", "OK");
    }

    private void OnLoginClicked(object sender, EventArgs e)
    {
        // Login logic will be added later
    }
}
