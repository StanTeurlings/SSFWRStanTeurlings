using Microsoft.EntityFrameworkCore;
using SSFWRStanTeurlings.domain;

namespace SSFWRStanTeurlings.infrastructure.Data
{
    public class SSFWRStanTeurlingsDbContext : DbContext
    {
        public SSFWRStanTeurlingsDbContext(DbContextOptions<SSFWRStanTeurlingsDbContext> contextOptions) : base(contextOptions)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Canteen> Canteens { get; set; }
        public DbSet<CanteenWorker> CanteenWorkers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<MealPackage> MealPackages { get; set; }
        public DbSet<MealPackageProduct> MealPackageProducts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MealPackage>()
            .HasMany(mp => mp.MealPackageProducts)
            .WithOne(mpp => mpp.MealPackage)
            .HasForeignKey(mpp => mpp.MealPackageId);

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>().HasData(
                new Student
                {
                    StudentNumber = 2213315,
                    Name = "Stan Teurlings",
                    BirthDate = new DateOnly(2006, 8, 15),
                    Email = "sfj.teurlings@student.avans.nl",
                    CityOfStudy = "Breda",
                    TelephoneNumber = "0683948957"
                },
                new Student
                {
                    StudentNumber = 2222222,
                    Name = "John Damison",
                    BirthDate = new DateOnly(2004, 12, 4),
                    Email = "jgh.daminson@student.avans.nl",
                    CityOfStudy = "Den Bosch",
                    TelephoneNumber = "0612345678"
                },
                new Student
                {
                    StudentNumber = 1111111,
                    Name = "Bram Bekelhof",
                    BirthDate = new DateOnly(2008, 7, 21),
                    Email = "bjj.bekelhof@student.avans.nl",
                    CityOfStudy = "Breda",
                    TelephoneNumber = "0623456789"
                });

            var canteen1Id = Guid.Parse("f50bce12-3d1e-4f8c-92cc-8302b26b7d4b");
            var canteen2Id = Guid.Parse("abe4f7d5-d7f3-4b6c-82f7-5f88c4bbd5e0");
            var canteen3Id = Guid.Parse("ec19fd66-2342-43fb-bf96-39ab4d7d7928");
            var canteen4Id = Guid.Parse("1b09b662-d6f4-4b4a-b25b-d55f946a8f47");

            modelBuilder.Entity<Canteen>().HasData(
                new Canteen
                {
                    CanteenId = canteen1Id,
                    City = "Breda",
                    Location = "LD",
                    HotMealAvailable = true
                },
                new Canteen
                {
                    CanteenId = canteen2Id,
                    City = "Breda",
                    Location = "Openx",
                    HotMealAvailable = false
                },
                new Canteen
                {
                    CanteenId = canteen3Id,
                    City = "Breda",
                    Location = "5th Floor",
                    HotMealAvailable = true
                },
                new Canteen
                {
                    CanteenId = canteen4Id,
                    City = "Den Bosch",
                    Location = "Hoofdkatine",
                    HotMealAvailable = true
                });

            modelBuilder.Entity<CanteenWorker>().HasData(
                new CanteenWorker
                {
                    WorkerNumber = 1111111,
                    Name = "Stan Teurlings",
                    CanteenId = canteen1Id
                },
                new CanteenWorker
                {
                    WorkerNumber = 2222222,
                    Name = "John Doe",
                    CanteenId = canteen2Id
                },
                new CanteenWorker
                {
                    WorkerNumber = 3333333,
                    Name = "Alice Johnson",
                    CanteenId = canteen3Id
                });

            var mealPackage1Id = Guid.Parse("d89e7f8d-2369-4a9f-9124-7bff69492373");
            var mealPackage2Id = Guid.Parse("ea9f5f7a-d439-42a5-9751-e8c53560d37a");

            modelBuilder.Entity<MealPackage>().HasData(
                new MealPackage
                {
                    MealPackageId = mealPackage1Id,
                    Name = "Vegan Diner",
                    CanteenId = canteen1Id,
                    CollectedDateTime = null,
                    CollectionDateTime = DateTime.Now.AddHours(5),
                    ContainsAlcohol = false,
                    Price = 3.99,
                    MealType = MealType.WarmeMaaltijd,
                    StudentNumber = 2213315
                },
                new MealPackage
                {
                    MealPackageId = mealPackage2Id,
                    Name = "Broodassortiment",
                    CanteenId = canteen4Id,
                    CollectedDateTime = null,
                    CollectionDateTime = DateTime.Now.AddHours(8),
                    ContainsAlcohol = false,
                    Price = 1.99,
                    MealType = MealType.Brood,
                    StudentNumber = 2222222
                }
            );

            var product1Id = Guid.Parse("c7e39e7c-10ab-4b36-b7e2-dc5e2aef8c9a");
            var product2Id = Guid.Parse("6c429f90-80c6-4bfc-9b3e-89f23a9053bc");

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    ProductId = product1Id,
                    Name = "Tofu",
                    ContainsAlcohol = false,
                    Image = "/images/Tofu.png"
                },
                new Product
                {
                    ProductId = product2Id,
                    Name = "Brood",
                    ContainsAlcohol = false,
                    Image = "/images/Bread.png"
                }
            );

            modelBuilder.Entity<MealPackageProduct>().HasData(
                new MealPackageProduct
                {
                    Id = 1,
                    MealPackageId = mealPackage1Id,
                    ProductId = product1Id
                },
                new MealPackageProduct
                {
                    Id = 2,
                    MealPackageId = mealPackage1Id,
                    ProductId = product2Id
                },
                new MealPackageProduct
                {
                    Id = 3,
                    MealPackageId = mealPackage2Id,
                    ProductId = product2Id
                }
            );
        }
    }
}