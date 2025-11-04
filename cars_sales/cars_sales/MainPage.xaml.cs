using cars_sales.ViewModels;
using cars_sales.Services;
using cars_sales.Models;
using cars_sales.Views;
using System;
using Xamarin.Forms;
using System.Linq;

namespace cars_sales
{
    public partial class MainPage : ContentPage
    {
        private MainPageViewModel ViewModel;

        public MainPage()
        {
            InitializeComponent();

            ViewModel = new MainPageViewModel();
            BindingContext = ViewModel;

            // reflect role state
            ViewModel.RefreshRoleBindings();
            EnsureAdminUI();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await ViewModel.LoadCarsAsync();
        }

        private void EnsureAdminUI()
        {
            // Example: hide "Add Car" for non-admin
            var addItem = this.FindByName<ToolbarItem>("AddCarToolbarItem");
            if (addItem != null) addItem.IsEnabled = UserService.IsAdmin;
        }
        //private async void OnCarTapped(object sender, EventArgs e) { }
        private async void OnCarSelected(object sender, SelectionChangedEventArgs e)
        {
            var car = e.CurrentSelection?.FirstOrDefault() as Car;
            if (car == null) return;

            try
            {
                await Navigation.PushAsync(new cars_sales.Views.CarDetailsPage(car));
                System.Diagnostics.Debug.WriteLine("[Nav] Pushed CarDetailsPage OK");
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[Nav] PushAsync failed: " + ex);
                await DisplayAlert("Navigation error", ex.ToString(), "OK");
            }
            finally
            {
                ((CollectionView)sender).SelectedItem = null; // allow reselect later
            }
        }
        private async void OnAddCarClicked(object sender, EventArgs e)
        {
            if (!UserService.IsAdmin)
            {
                await DisplayAlert("Access Denied", "Only administrators can add cars.", "OK");
                return;
            }

            var page = new AddNewCarPage();
            page.CarAdded += async (s, newCar) =>
            {
                await ViewModel.AddCarAsync(newCar);
                await ViewModel.LoadCarsAsync();
            };
            await Navigation.PushAsync(page);
        }

        private async void OnEditCarClicked(object sender, EventArgs e)
        {
            if (!UserService.IsAdmin) { await DisplayAlert("Access Denied", "Only administrators can edit cars.", "OK"); return; }
            if ((sender as Button)?.CommandParameter is Car carToEdit)
            {
                var page = new EditCarPage(carToEdit);
                page.CarUpdated += async (s, updated) =>
                {
                    await ViewModel.UpdateCarAsync(carToEdit, updated);
                    await ViewModel.LoadCarsAsync();
                };
                await Navigation.PushAsync(page);
            }
        }

        private async void OnDeleteCarClicked(object sender, EventArgs e)
        {
            if (!UserService.IsAdmin) { await DisplayAlert("Access Denied", "Only administrators can delete cars.", "OK"); return; }
            if ((sender as Button)?.CommandParameter is Car carToDelete)
            {
                var ok = await DisplayAlert("Delete Car",
                    $"Are you sure you want to delete {carToDelete.Make} {carToDelete.Model}?",
                    "Delete", "Cancel");
                if (ok)
                {
                    await ViewModel.DeleteCarAsync(carToDelete);
                    await ViewModel.LoadCarsAsync();
                }
            }
        }
        private async void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            var vm = BindingContext as ViewModels.MainPageViewModel;
            if (vm == null) return;

            string searchText = e.NewTextValue?.Trim() ?? string.Empty;
            await vm.SearchAsync(searchText);
        }


        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            var confirm = await DisplayAlert("Logout", "Do you want to sign out?", "Yes", "No");
            if (!confirm) return;
            UserService.Logout();
            Application.Current.MainPage = new NavigationPage(new LoginPage());
        }
    }
}
