using Microsoft.EntityFrameworkCore;
using Semana4_mvc.Data;
using Semana4_mvc.Models;

namespace Semana4_mvc.Services
{
    public class CategoryService : ICategoryService
    {
        Data.MyDbContext _context;

        public CategoryService(Data.MyDbContext context)
        {
            _context = context;
        }

        public List<Category> GetCategories()
        {
            var categories = _context.Categories.ToList();

            Console.WriteLine($"categories {categories.Count()}");

            return categories;
        }
    }
}
