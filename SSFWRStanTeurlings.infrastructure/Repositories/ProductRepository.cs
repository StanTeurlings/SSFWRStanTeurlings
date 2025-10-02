using Microsoft.EntityFrameworkCore;
using SSFWRStanTeurlings.domain;
using SSFWRStanTeurlings.infrastructure.Data;

namespace SSFWRStanTeurlings.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly SSFWRStanTeurlingsDbContext _context;

        public ProductRepository(SSFWRStanTeurlingsDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _context.Products
                .Select(p => new Product
                {
                    Name = p.Name,
                    Image = p.Image
                })
                .ToListAsync();
        }
    }
}