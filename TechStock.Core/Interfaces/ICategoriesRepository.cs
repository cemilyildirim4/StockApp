using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechStock.Core.Entities;

namespace TechStock.Core.Interfaces
{
    public interface ICategoriesRepository
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
        Task<int> AddCategoryAsync(Category entity);
        Task<Category> GetCategoryByIdAsync(int id);
        Task<int> DeleteCategoryAsync(int id);
        Task<int> UpdateCategoryAsync(Category entity);

    }
}
