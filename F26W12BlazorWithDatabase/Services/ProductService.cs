using F26W12BlazorWithDatabase.Data;
using F26W12BlazorWithDatabase.Models;
using Microsoft.EntityFrameworkCore;

namespace F26W12BlazorWithDatabase.Services
{
    public class ProductService
    {
        private AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetProductsAsync()
        {
            return await _context.Products.ToListAsync();
        }
    }
}
