using System.Collections.Generic;
using System.Threading.Tasks;
using cars_sales.Models;

namespace cars_sales.Services
{
    public class SqliteCarRepository : ICarRepository
    {
        public SqliteCarRepository(string dbPath) { /* keep for future */ }

        public Task<IEnumerable<Car>> GetAllAsync() => Task.FromResult<IEnumerable<Car>>(new List<Car>());
        public Task<IEnumerable<Car>> SearchAsync(string term) => Task.FromResult<IEnumerable<Car>>(new List<Car>());
        public Task<Car> GetByIdAsync(int id) => Task.FromResult<Car>(null);
        public Task<int> InsertAsync(Car car) => Task.FromResult(0);
        public Task<int> UpdateAsync(Car car) => Task.FromResult(0);
        public Task<int> DeleteAsync(int id) => Task.FromResult(0);
        public Task<int> GetTotalCarsCountAsync() => Task.FromResult(0);
        public Task<decimal?> GetAveragePriceAsync() => Task.FromResult<decimal?>(0);
        public Task<IEnumerable<string>> GetUniqueMakesAsync() => Task.FromResult<IEnumerable<string>>(new List<string>());
    }
}
