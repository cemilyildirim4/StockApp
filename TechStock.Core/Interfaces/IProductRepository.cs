using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechStock.Core.Entities;

namespace TechStock.Core.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Product> GetProductByIdAsync(int id);
        Task<int> AddProductAsync(Product entity);
        Task<int> UpdateProductAsync(Product entity);
        Task<int> DeleteProductAsync(int id);   

    }
}
