namespace SSFWRStanTeurlings.Models
{
    public class MealPackagesViewModel
    {
        public Guid MealPackageId { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public string Canteen { get; set; }
        public DateTime CollectionDateTime { get; set; }
        public bool ContainsAlcohol { get; set; }
        public double Price { get; set; }
        public string MealType { get; set; }
        public List<ProductViewModel> Products { get; set; }
    }
}