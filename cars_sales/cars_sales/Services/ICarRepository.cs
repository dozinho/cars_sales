using System.Collections.Generic;
using System.Threading.Tasks;
using cars_sales.Models;

namespace cars_sales.Services
{
    public interface ICarRepository
    {
        Task<IEnumerable<Car>> GetAllAsync();
        Task<IEnumerable<Car>> SearchAsync(string term);
        Task<Car> GetByIdAsync(int id);
        Task<int> InsertAsync(Car car);
        Task<int> UpdateAsync(Car car);
        Task<int> DeleteAsync(int id);

        Task<int> GetTotalCarsCountAsync();
        Task<decimal?> GetAveragePriceAsync();
        Task<IEnumerable<string>> GetUniqueMakesAsync();
    }
}
