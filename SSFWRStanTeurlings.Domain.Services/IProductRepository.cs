using SSFWRStanTeurlings.domain;

namespace SSFWRStanTeurlings.Repositories
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllProductsAsync();
    }
}
