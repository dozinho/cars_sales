using cars_sales.Models;
using cars_sales.Services;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace cars_sales.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CarDetailsPage : ContentPage
    {
        private Car _car;

        // Default ctor (helps XAML preview / Shell route creation)
        public CarDetailsPage()
        {
            InitializeComponent();
            // Show a neutral badge until a car is assigned
            SetRoleBadge();
        }

        // Main ctor used by navigation from the list
        public CarDetailsPage(Car selectedCar) : this()
        {
            _car = selectedCar;
            BindingContext = selectedCar;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            SetRoleBadge();
        }

        private void SetRoleBadge()
        {
            // Find the badge from XAML by name
            var badge = this.FindByName<Label>("RoleBadge");
            if (badge == null) return;

            if (UserService.IsAdmin)
            {
                badge.Text = "Administrator Mode";
                badge.TextColor = Color.FromHex("#2196F3");
            }
            else
            {
                badge.Text = "User Mode";
                badge.TextColor = Color.FromHex("#9C27B0");
            }
        }
        private async void OnCallSellerClicked(object sender, EventArgs e)
        {
            var car = BindingContext as cars_sales.Models.Car;
            if (string.IsNullOrWhiteSpace(car?.SellerPhone))
            {
                await DisplayAlert("Missing number", "This listing has no seller phone.", "OK");
                return;
            }

            try
            {
                // Opens the dialer with the number (no CALL_PHONE permission needed)
                PhoneDialer.Open(car.SellerPhone);
            }
            catch (FeatureNotSupportedException)
            {
                await DisplayAlert("Not supported", "Phone dialing is not supported on this device.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Call failed", ex.Message, "OK");
            }
        }

        private async void OnMessageSellerClicked(object sender, EventArgs e)
        {
            var car = BindingContext as cars_sales.Models.Car;
            if (string.IsNullOrWhiteSpace(car?.SellerPhone))
            {
                await DisplayAlert("Missing number", "This listing has no seller phone.", "OK");
                return;
            }

            try
            {
                var sms = new SmsMessage
                {
                    Body = $"Hi, I'm interested in your {car?.Year} {car?.Make} {car?.Model}. Is it still available?",
                    Recipients = new List<string> { car.SellerPhone }
                };

                await Sms.ComposeAsync(sms); // opens the Messages app with prefilled text
            }
            catch (FeatureNotSupportedException)
            {
                await DisplayAlert("Not supported", "SMS is not supported on this device.", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Message failed", ex.Message, "OK");
            }
        }
    }
}
