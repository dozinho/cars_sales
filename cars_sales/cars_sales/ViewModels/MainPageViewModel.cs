using cars_sales.Models;
using cars_sales.Services; // for UserService (roles)
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace cars_sales.ViewModels
{
    public class MainPageViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private List<Car> _cars;
        public List<Car> Cars
        {
            get => _cars;
            set { _cars = value; OnPropertyChanged(); }
        }

        private List<Car> _filteredCars;
        public List<Car> FilteredCars
        {
            get => _filteredCars;
            set { _filteredCars = value; OnPropertyChanged(); }
        }

        private string _currentFilter = "All";

        // ---------- Role-based properties ----------
        public bool IsAdmin => UserService.IsAdmin;
        public bool IsUser => UserService.IsUser;
        public string CurrentUserDisplayName => UserService.CurrentUser?.DisplayName ?? "Guest";

        public string RoleDisplayText => IsAdmin ? "👨‍💼 Administrator Mode" : "👤 User Mode";
        public Color RoleColor => IsAdmin ? Color.FromHex("#2196F3") : Color.FromHex("#9C27B0");

        public void RefreshRoleBindings()
        {
            OnPropertyChanged(nameof(IsAdmin));
            OnPropertyChanged(nameof(IsUser));
            OnPropertyChanged(nameof(CurrentUserDisplayName));
            OnPropertyChanged(nameof(RoleDisplayText));
            OnPropertyChanged(nameof(RoleColor));
        }
        // -------------------------------------------

        // Loading state
        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set { _isLoading = value; OnPropertyChanged(); }
        }

        public MainPageViewModel()
        {
            Cars = new List<Car>();
            FilteredCars = new List<Car>();
            _ = LoadCarsAsync();

            RefreshRoleBindings();
        }

        /*public async Task LoadCarsAsync()
        {
            try
            {
                IsLoading = true;

                // Pull all cars from the active repo (MySQL or SQLite depending on App switch)
                var all = await App.CarsRepo.GetAllAsync();
                Cars = all?.ToList() ?? new List<Car>();

                // Apply the currently selected filter on fresh data
                FilteredCars = ApplyFilter(Cars, _currentFilter).ToList();
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading cars: {ex.Message}");
                Cars = new List<Car>();
                FilteredCars = new List<Car>();
            }
            finally
            {
                IsLoading = false;
            }
        } */
        public async Task LoadCarsAsync()
        {
            try
            {
                IsLoading = true;
                var all = await App.CarsRepo.GetAllAsync();
                var count = all?.Count() ?? 0;
                System.Diagnostics.Debug.WriteLine($"[VM] fetched {all?.Count() ?? 0} cars");
                System.Diagnostics.Debug.WriteLine($"[VM] LoadCarsAsync fetched {count} cars");
                Cars = all?.ToList() ?? new List<Car>();

                _currentFilter = "All";
                FilteredCars = ApplyFilter(Cars, _currentFilter).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[VM] LoadCarsAsync ERROR: {ex}");
                await Application.Current.MainPage.DisplayAlert("Load failed", ex.Message, "OK");
                Cars = new List<Car>();
                FilteredCars = new List<Car>();
            }
            finally { IsLoading = false; }
        }


        public async Task SearchAsync(string searchText)
        {
            try
            {
                IsLoading = true;

                IEnumerable<Car> baseList;
                if (string.IsNullOrWhiteSpace(searchText))
                {
                    // Use cached list to avoid an extra DB roundtrip
                    baseList = Cars;
                }
                else
                {
                    // Ask the repo to search at the DB level (faster on large datasets)
                    var found = await App.CarsRepo.SearchAsync(searchText);
                    baseList = found ?? Enumerable.Empty<Car>();
                }

                FilteredCars = ApplyFilter(baseList, _currentFilter).ToList();
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error searching cars: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task FilterAsync(string filter, string searchText)
        {
            try
            {
                IsLoading = true;
                _currentFilter = string.IsNullOrWhiteSpace(filter) ? "All" : filter;

                // Reuse the search pipeline so filter + search combine correctly
                await SearchAsync(searchText);
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error filtering cars: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        // ---------- Admin methods ----------
        public async Task AddCarAsync(Car newCar)
        {
            if (!IsAdmin || newCar == null) return;

            try
            {
                IsLoading = true;
                var newId = await App.CarsRepo.InsertAsync(newCar);
                if (newId > 0) await LoadCarsAsync();
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error adding car: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task DeleteCarAsync(Car carToDelete)
        {
            if (!IsAdmin || carToDelete == null) return;

            try
            {
                IsLoading = true;
                var affected = await App.CarsRepo.DeleteAsync(carToDelete.Id);
                if (affected > 0) await LoadCarsAsync();
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting car: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task UpdateCarAsync(Car originalCar, Car updatedCar)
        {
            if (!IsAdmin || updatedCar == null) return;

            try
            {
                IsLoading = true;
                var affected = await App.CarsRepo.UpdateAsync(updatedCar);
                if (affected > 0) await LoadCarsAsync();
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating car: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }
        // ----------------------------------

        // Legacy synchronous wrappers (keep your UI bindings intact)
        public void Search(string searchText) => _ = SearchAsync(searchText);
        public void Filter(string filter, string searchText) => _ = FilterAsync(filter, searchText);
        public void AddCar(Car newCar) => _ = AddCarAsync(newCar);
        public void DeleteCar(Car carToDelete) => _ = DeleteCarAsync(carToDelete);
        public void UpdateCar(Car originalCar, Car updatedCar) => _ = UpdateCarAsync(originalCar, updatedCar);

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        // ----------------- Local filter logic -----------------
        // Mirror whatever filter labels your UI uses. Adjust as needed.
        private static IEnumerable<Car> ApplyFilter(IEnumerable<Car> source, string filter)
        {
            if (source == null) return Enumerable.Empty<Car>();
            if (string.IsNullOrWhiteSpace(filter) || filter == "All") return source;

            filter = filter.Trim();

            switch (filter)
            {
                case "Under $30k":
                    return source.Where(c => c.Price <= 30000m);

                case "2022+":
                    return source.Where(c => c.Year >= 2022);

                case "Electric":
                    return source.Where(c => (c.FuelType ?? "").ToLower().Contains("electric"));

                case "Hybrid":
                    return source.Where(c => (c.FuelType ?? "").ToLower().Contains("hybrid"));

                case "Automatic":
                    return source.Where(c => (c.Transmission ?? "").ToLower().Contains("auto"));

                case "Manual":
                    return source.Where(c => (c.Transmission ?? "").ToLower().Contains("manual"));

                case "Active Only":
                    return source.Where(c => c.IsActive);

                // Add more case labels to match your app’s filter menu
                default:
                    return source;
            }
        }
        // ------------------------------------------------------
    }
}
