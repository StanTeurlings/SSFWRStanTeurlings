using Microsoft.AspNetCore.Mvc;
using SSFWRStanTeurlings.Models;
using SSFWRStanTeurlings.Repositories;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SSFWRStanTeurlings.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMealPackageRepository _mealPackageRepository;

        public HomeController(IMealPackageRepository mealPackageRepository)
        {
            _mealPackageRepository = mealPackageRepository;
        }

        public async Task<IActionResult> StudentHomePage()
        {
            var mealPackages = await _mealPackageRepository.GetAllMealPackagesAsync();
            var model = mealPackages.Select(mp => new MealPackagesViewModel
            {
                MealPackageId = mp.MealPackageId,
                Name = mp.Name,
                City = mp.Canteen.City,
                Canteen = mp.Canteen.Location,
                CollectionDateTime = mp.CollectionDateTime,
                ContainsAlcohol = mp.ContainsAlcohol,
                Price = mp.Price,
                MealType = mp.MealType.ToString(),
                Products = mp.MealPackageProducts.Select(p => new ProductViewModel
                {
                    Name = p.Product.Name,
                }).ToList()
            }).ToList();

            return View(model);
        }

        public async Task<IActionResult> KantineHomepage()
        {
            var mealPackages = await _mealPackageRepository.GetAllMealPackagesAsync();
            var model = mealPackages.Select(mp => new MealPackagesViewModel
            {
                MealPackageId = mp.MealPackageId,
                Name = mp.Name,
                City = mp.Canteen.City,
                Canteen = mp.Canteen.Location,
                CollectionDateTime = mp.CollectionDateTime,
                ContainsAlcohol = mp.ContainsAlcohol,
                Price = mp.Price,
                MealType = mp.MealType.ToString(),
                Products = mp.MealPackageProducts.Select(p => new ProductViewModel
                {
                    Name = p.Product.Name,
                }).ToList()
            }).ToList();

            return View(model);
        }

        public async Task<IActionResult> MealPackageDetails(Guid id)
        {
            var mealPackage = await _mealPackageRepository.GetMealPackageByIdAsync(id);

            if (mealPackage == null)
            {
                return NotFound();
            }

            var viewModel = new MealPackagesViewModel
            {
                MealPackageId = mealPackage.MealPackageId,
                Name = mealPackage.Name,
                City = mealPackage.Canteen.City,
                Canteen = mealPackage.Canteen.Location,
                CollectionDateTime = mealPackage.CollectionDateTime,
                ContainsAlcohol = mealPackage.ContainsAlcohol,
                Price = mealPackage.Price,
                MealType = mealPackage.MealType.ToString(),
                Products = mealPackage.MealPackageProducts.Select(p => new ProductViewModel
                {
                    Name = p.Product.Name,
                    Image = p.Product.Image
                }).ToList()
            };

            return View("MealPackageDetails", viewModel);
        }

        public async Task<IActionResult> KantineMealPackageDetails(Guid id)
        {
            var mealPackage = await _mealPackageRepository.GetMealPackageByIdAsync(id);

            if (mealPackage == null)
            {
                return NotFound();
            }

            var viewModel = new MealPackagesViewModel
            {
                MealPackageId = mealPackage.MealPackageId,
                Name = mealPackage.Name,
                City = mealPackage.Canteen.City,
                Canteen = mealPackage.Canteen.Location,
                CollectionDateTime = mealPackage.CollectionDateTime,
                ContainsAlcohol = mealPackage.ContainsAlcohol,
                Price = mealPackage.Price,
                MealType = mealPackage.MealType.ToString(),
                Products = mealPackage.MealPackageProducts.Select(p => new ProductViewModel
                {
                    Name = p.Product.Name,
                    Image = p.Product.Image
                }).ToList()
            };

            return View("KantineMealPackageDetails", viewModel);
        }

        public IActionResult NewMealPackage()
        {
            return View();
        }
    }
}
