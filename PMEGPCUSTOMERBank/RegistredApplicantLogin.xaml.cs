using PMEGPCUSTOMERBank.Util;
using System.Text;
using System.Text.Json;

namespace PMEGPCUSTOMERBank;

public partial class RegistredApplicantLogin : ContentPage
{
    private string? captchaInput;
    private string? userId;
    private string? password;
    public string? captcha;

    public RegistredApplicantLogin()
	{
		InitializeComponent();
	}

    private async void OnLoginClicked(object sender, EventArgs e)
    {

        await Navigation.PushAsync(new RegisteredApplicantsDashboard());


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

    //private async Task PerformRequestsAsyncpost()
    //{

    //    string getUrl = TrustUrls.verifyMobileNoUrl();
    //    string jsonString = $"{{\"mobile_number\":\"{mobileNumber}\",\"custid\":\"{clientId}\"}}";
    //    string actionNam = "VERIFY_MOBILE_NUMBER";

    //    string getData = await HttpClientClass.PostRequestAsync(getUrl, jsonString, actionNam);

    //    VerifyMobileModal verifyMobileModal = JsonSerializer.Deserialize<VerifyMobileModal>(getData);

    //    if (verifyMobileModal.ResponseCode != null)
    //    {
    //        if (verifyMobileModal.ResponseCode == 1)
    //        {
    //            GenerateotpForReg();

    //        }
    //        else
    //        {
    //            if (!string.IsNullOrEmpty(verifyMobileModal.ErrorMessage))
    //            {
    //                TrustMethods.StartStopLoader(0);

    //                await DisplayAlert("Error", verifyMobileModal.ErrorMessage, "OK");
    //            }
    //        }
    //    }

    //}


}