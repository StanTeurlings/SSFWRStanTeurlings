using Microsoft.EntityFrameworkCore;
using SSFWRStanTeurlings.infrastructure.Data;
using SSFWRStanTeurlings.domain;

namespace SSFWRStanTeurlings.Repositories
{
    public class MealPackageRepository : IMealPackageRepository
    {
        private readonly SSFWRStanTeurlingsDbContext _context;

        public MealPackageRepository(SSFWRStanTeurlingsDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<List<MealPackage>> GetAllMealPackagesAsync()
        {
            try
            {
                return await _context.MealPackages
                    .AsNoTracking()
                    .Include(mp => mp.Canteen)
                    .Include(mp => mp.MealPackageProducts)
                        .ThenInclude(mpp => mpp.Product)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while retrieving meal packages.", ex);
            }
        }

        public async Task<MealPackage> GetMealPackageByIdAsync(Guid id)
        {
            try
            {
                return await _context.MealPackages
                    .AsNoTracking()
                    .Include(mp => mp.Canteen)
                    .Include(mp => mp.MealPackageProducts)
                        .ThenInclude(mpp => mpp.Product)
                    .FirstOrDefaultAsync(mp => mp.MealPackageId == id);
            }
            catch (Exception ex)
            {
                throw new Exception($"An error occurred while retrieving the meal package with ID {id}.", ex);
            }
        }
    }
}
