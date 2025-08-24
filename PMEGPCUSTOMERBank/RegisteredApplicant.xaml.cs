namespace PMEGPCUSTOMERBank;

public partial class RegisteredApplicant : ContentPage
{
	public RegisteredApplicant()
	{
		InitializeComponent();
	}
    // RegisterApplicantDashboard
    private async void OnLoginClicked(object sender, EventArgs e)
    {

        await Navigation.PushAsync(new RegisterApplicantDashboard());


        //TrustMethods.StartStopLoader(1);

        //userId = UserIdEntry.Text?.Trim();
        // password = PasswordEntry.Text?.Trim();
        // captcha = CaptchaEntry.Text?.Trim();
        // captchaInput = CaptchaInput.Text?.Trim();


        //// Basic validation
        //if (string.IsNullOrEmpty(userId))
        //{
        //    await DisplayAlert("Validation Error", "User ID is required", "OK");
        //    TrustMethods.StartStopLoader(0);

        //    return;
        //}

        //if (string.IsNullOrEmpty(password))
        //{
        //    await DisplayAlert("Validation Error", "Password is required", "OK");
        //    TrustMethods.StartStopLoader(0);

        //    return;
        //}

        //if (string.IsNullOrEmpty(captcha))
        //{
        //    await DisplayAlert("Validation Error", "Captcha is required", "OK");
        //    TrustMethods.StartStopLoader(0);

        //    return;
        //}
        //if (string.IsNullOrEmpty(captchaInput))
        //{
        //    await DisplayAlert("Validation Error", "Captcha Iput is required", "OK");
        //    TrustMethods.StartStopLoader(0);

        //    return;
        //}

        //await DisplayAlert("Done","Sucessfully login", "OK");
        //TrustMethods.StartStopLoader(0);

        //return;

        //AppConstants.MOBILE_NUMBER = mobileNumber;
        //AppConstants.Client_ID = clientId;

        // PerformRequestsAsyncpost();
    }

}