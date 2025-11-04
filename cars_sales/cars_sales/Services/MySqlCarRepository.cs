using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using cars_sales.Models;
using MySqlConnector;

namespace cars_sales.Services
{
    public class MySqlCarRepository : ICarRepository
    {
        private readonly string _connStr;
        public MySqlCarRepository(string connStr)
        {
            _connStr = connStr;
            try
            {
                var b = new MySqlConnectionStringBuilder(connStr);
                System.Diagnostics.Debug.WriteLine($"[Repo] Endpoint {b.Server}:{b.Port} db={b.Database} ssl={b.SslMode}");
            }
            catch { }
        }

        private static Car ReadCar(MySqlDataReader r) => new Car
        {
            Id = Convert.ToInt32(r["Id"]),
            Make = r["Make"] as string,
            Model = r["Model"] as string,
            Year = Convert.ToInt32(r["Year"]),
            Price = Convert.ToDecimal(r["Price"]),
            Color = r["Color"] as string,
            ImageName = r["ImageName"] as string,
            Description = r["Description"] as string,
            Mileage = r["Mileage"] as string,
            FuelType = r["FuelType"] as string,
            Transmission = r["Transmission"] as string,
            CreatedBy = r["CreatedBy"] as string,
            IsActive = Convert.ToInt32(r["IsActive"]) == 1,
            // NEW:
            SellerPhone = r["SellerPhone"] as string,
            SellerEmail = r["SellerEmail"] as string
        };

        public Task<IEnumerable<Car>> GetAllAsync()
        {
            var list = new List<Car>();
            using (var conn = new MySqlConnection(_connStr))
            {
                conn.Open(); // SYNC
                using (var cmd = new MySqlCommand(@"
                    SELECT Id, Make, Model, Year, Price, Color, ImageName, Description,
                           Mileage, FuelType, Transmission, CreatedBy, IsActive,
                           SellerPhone, SellerEmail
                    FROM Cars
                    ORDER BY Id DESC;", conn))
                using (var rdr = cmd.ExecuteReader()) // SYNC
                {
                    while (rdr.Read()) list.Add(ReadCar(rdr));
                }
            }
            System.Diagnostics.Debug.WriteLine("[Repo] GetAllAsync -> " + list.Count + " rows");
            return Task.FromResult<IEnumerable<Car>>(list);
        }

        public Task<IEnumerable<Car>> SearchAsync(string term)
        {
            var list = new List<Car>();
            using (var conn = new MySqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(@"
                    SELECT Id, Make, Model, Year, Price, Color, ImageName, Description,
                           Mileage, FuelType, Transmission, CreatedBy, IsActive,
                           SellerPhone, SellerEmail
                    FROM Cars
                    WHERE Make LIKE @q OR Model LIKE @q
                    ORDER BY Id DESC;", conn))
                {
                    cmd.Parameters.AddWithValue("@q", $"%{term}%");
                    using (var rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read()) list.Add(ReadCar(rdr));
                    }
                }
            }
            return Task.FromResult<IEnumerable<Car>>(list);
        }

        public Task<Car> GetByIdAsync(int id)
        {
            Car result = null;
            using (var conn = new MySqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(@"
                    SELECT Id, Make, Model, Year, Price, Color, ImageName, Description,
                           Mileage, FuelType, Transmission, CreatedBy, IsActive,
                           SellerPhone, SellerEmail
                    FROM Cars WHERE Id=@id;", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (rdr.Read()) result = ReadCar(rdr);
                    }
                }
            }
            return Task.FromResult(result);
        }

        public Task<int> InsertAsync(Car c)
        {
            int newId;
            using (var conn = new MySqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(@"
                    INSERT INTO Cars (Make, Model, Year, Price, Color, ImageName, Description,
                                      Mileage, FuelType, Transmission, CreatedBy, IsActive,
                                      SellerPhone, SellerEmail)
                    VALUES (@Make,@Model,@Year,@Price,@Color,@ImageName,@Description,
                            @Mileage,@FuelType,@Transmission,@CreatedBy,@IsActive,
                            @SellerPhone,@SellerEmail);
                    SELECT LAST_INSERT_ID();", conn))
                {
                    AddParams(cmd, c);
                    newId = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            System.Diagnostics.Debug.WriteLine("[Repo] Inserted Id=" + newId);
            return Task.FromResult(newId);
        }

        public Task<int> UpdateAsync(Car c)
        {
            int affected;
            using (var conn = new MySqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(@"
                    UPDATE Cars SET
                        Make=@Make, Model=@Model, Year=@Year, Price=@Price, Color=@Color,
                        ImageName=@ImageName, Description=@Description, Mileage=@Mileage,
                        FuelType=@FuelType, Transmission=@Transmission,
                        CreatedBy=@CreatedBy, IsActive=@IsActive,
                        SellerPhone=@SellerPhone, SellerEmail=@SellerEmail
                    WHERE Id=@Id;", conn))
                {
                    AddParams(cmd, c);
                    cmd.Parameters.AddWithValue("@Id", c.Id);
                    affected = cmd.ExecuteNonQuery();
                }
            }
            System.Diagnostics.Debug.WriteLine("[Repo] Update affected=" + affected);
            return Task.FromResult(affected);
        }

        public Task<int> DeleteAsync(int id)
        {
            int affected;
            using (var conn = new MySqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("DELETE FROM Cars WHERE Id=@Id;", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    affected = cmd.ExecuteNonQuery();
                }
            }
            System.Diagnostics.Debug.WriteLine("[Repo] Delete affected=" + affected);
            return Task.FromResult(affected);
        }

        public Task<int> GetTotalCarsCountAsync()
        {
            int count;
            using (var conn = new MySqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM Cars;", conn))
                {
                    count = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            return Task.FromResult(count);
        }

        public Task<decimal?> GetAveragePriceAsync()
        {
            object val;
            using (var conn = new MySqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT AVG(Price) FROM Cars;", conn))
                {
                    val = cmd.ExecuteScalar();
                }
            }
            return Task.FromResult((val == null || val is DBNull) ? (decimal?)null : Convert.ToDecimal(val));
        }

        public Task<IEnumerable<string>> GetUniqueMakesAsync()
        {
            var list = new List<string>();
            using (var conn = new MySqlConnection(_connStr))
            {
                conn.Open();
                using (var cmd = new MySqlCommand("SELECT DISTINCT Make FROM Cars ORDER BY Make;", conn))
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read()) list.Add(rdr.GetString(0));
                }
            }
            return Task.FromResult<IEnumerable<string>>(list);
        }

        private static void AddParams(MySqlCommand cmd, Car c)
        {
            cmd.Parameters.AddWithValue("@Make", c.Make ?? "");
            cmd.Parameters.AddWithValue("@Model", c.Model ?? "");
            cmd.Parameters.AddWithValue("@Year", c.Year);
            cmd.Parameters.AddWithValue("@Price", c.Price);
            cmd.Parameters.AddWithValue("@Color", (object?)c.Color ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ImageName", (object?)c.ImageName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Description", (object?)c.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Mileage", (object?)c.Mileage ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FuelType", (object?)c.FuelType ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Transmission", (object?)c.Transmission ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CreatedBy", (object?)c.CreatedBy ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IsActive", c.IsActive ? 1 : 0);
            // NEW:
            cmd.Parameters.AddWithValue("@SellerPhone", (object?)c.SellerPhone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SellerEmail", (object?)c.SellerEmail ?? DBNull.Value);
        }
    }
}
