using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace cars_sales.Services
{
    public static class DbConfig
    {
        // For Android emulator → host machine MySQL:
        // Server=10.0.2.2;Port=3306;...
        public const string MySqlConn =

            //"Server=10.0.2.2;Port=3306;Database=car_sales;User ID=cars_app;Password=SuperTempOnly!;SslMode=None;";
            "Server = 10.0.2.2; Port=3306;Database=car_sales;User ID = cars_app; Password=SuperTempOnly!;" +
            "SslMode =None;AllowPublicKeyRetrieval=True;Connection Timeout = 8; Default Command Timeout=15;";


        // If your MySQL server has a valid cert chain, SslMode=Required is enough.
        // For self-signed, see Step 6 (Network Security Config).
    }
}

