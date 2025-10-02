using SSFWRStanTeurlings.domain;

namespace SSFWRStanTeurlings.Repositories
{
    public interface IMealPackageRepository
    {
        Task<List<MealPackage>> GetAllMealPackagesAsync();
        Task<MealPackage> GetMealPackageByIdAsync(Guid id);
    }
}
