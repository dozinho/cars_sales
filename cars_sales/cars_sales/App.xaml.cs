using System;
using System.Threading.Tasks;
using Xamarin.Forms;
using cars_sales.Views;
using cars_sales.Services;
using MySqlConnector; // <-- needed for the startup ping

namespace cars_sales
{
    public partial class App : Application
    {
        public static ICarRepository CarsRepo { get; private set; }

        public App()
        {
            InitializeComponent();

            // Use MySQL directly
            CarsRepo = new MySqlCarRepository(DbConfig.MySqlConn);
            System.Diagnostics.Debug.WriteLine("[App] CarsRepo=" + CarsRepo.GetType().FullName);

            // Set root page
            MainPage = new NavigationPage(new LoginPage());

            // Kick off DB diagnostics (async)
            _ = InitializeDatabaseAsync();
        }

        private async Task InitializeDatabaseAsync()
        {
            try
            {
                // Use sync I/O to avoid Mono/ValueTask bugs on Android
                using (var conn = new MySqlConnector.MySqlConnection(cars_sales.Services.DbConfig.MySqlConn))
                {
                    conn.Open(); // sync
                    using (var cmd = new MySqlConnector.MySqlCommand("SELECT 1", conn))
                    {
                        var one = cmd.ExecuteScalar(); // sync
                        System.Diagnostics.Debug.WriteLine("[App] SELECT 1 -> " + one);
                    }
                }

                // Also call repo count (we'll change repo to sync below)
                var count = await CarsRepo.GetTotalCarsCountAsync();
                System.Diagnostics.Debug.WriteLine($"[App] MySQL reachable. Cars count: {count}");

                //if (MainPage != null)
                    //await MainPage.DisplayAlert("DB Check", $"Connected. Cars: {count}", "OK");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[App] Database init failed: {ex}");
                if (MainPage != null)
                    await MainPage.DisplayAlert("Database Error", ex.ToString(), "OK");
            }
        }


        protected override void OnStart() { }
        protected override void OnSleep() { }
        protected override void OnResume() { }
    }
}
