using Microsoft.Maui.Controls;

namespace PMEGPCUSTOMERBank;

public partial class Homedashboard : ContentPage
{
    public List<string> BannerImages { get; set; }

    int currentIndex = 0;

    public Homedashboard()
	{
		InitializeComponent();

        BannerImages = new List<string>
        {
            "dotnet_bot.png",
            "gift_present_5113.png",
            "login.png"
        };


        BindingContext = this;
        // Start Auto Slide
        //Device.StartTimer(TimeSpan.FromSeconds(4), () =>
        //{
        //    if (BannerImages.Count == 0) return true;

        //    currentIndex = (currentIndex + 1) % BannerImages.Count;

        //    MainThread.BeginInvokeOnMainThread(() =>
        //    {
        //        bannerCarousel.Position = currentIndex;
        //    });

        //    return true; // repeat timer
        //});


        // Auto slide
        //Device.StartTimer(TimeSpan.FromSeconds(3), () =>
        //{
        //    if (bannerCarousel.ItemsSource is IList<string> items && items.Count > 0)
        //    {
        //        bannerCarousel.Position = (bannerCarousel.Position + 1) % items.Count;
        //    }
        //    return true;
        //});

        // Start auto slide AFTER page load
        //
        //Loaded += (s, e) => StartAutoSlide();
    }

    private void StartAutoSlide()
    {
        Device.StartTimer(TimeSpan.FromSeconds(3), () =>
        {
            if (bannerCarousel?.ItemsSource is IList<string> items && items.Count > 0)
            {
                var nextIndex = (bannerCarousel.Position + 1) % items.Count;
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    bannerCarousel.Position = nextIndex;
                });
            }
            return true; // keep repeating
        });
    }

    private async void OnNewUnitTapped(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ApplicationForNewUnit());
    }


    private async void OnRegisteredApplicantTapped(object sender, EventArgs e)
    {
        // Example: navigate to another page
        await Navigation.PushAsync(new RegistredApplicantLogin());
    }
    private async void OnRegisteredApplicantTappedd(object sender, EventArgs e)
    {
        // Example: navigate to another page
        await Navigation.PushAsync(new RegisteredApplicant());
    }
}