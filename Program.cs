using System;
using System.Collections.Generic;
using System.Linq;
class Program
{
    static void Main()
    {
   
        Console.Write("Enter base delivery cost: ");
        if (!double.TryParse(Console.ReadLine(), out double baseCost))
        {
            Console.WriteLine("Invalid input for base cost.");
            return;
        }

     
        Console.Write("Enter number of packages: ");
        if (!int.TryParse(Console.ReadLine(), out int packageCount) || packageCount <= 0)
        {
            Console.WriteLine("Invalid input for package count.");
            return;
        }

        
        List<Package> packages = new List<Package>();
        for (int i = 0; i < packageCount; i++)
        {
            Console.WriteLine($"Enter details for package {i + 1} (PackageId Weight Distance OfferCode):");
            string[] pkgTokens = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (pkgTokens.Length != 4)
            {
                Console.WriteLine("Invalid input: must have 4 values per package.");
                return;
            }

            string pkgId = pkgTokens[0];

            if (!double.TryParse(pkgTokens[1], out double weight))
            {
                Console.WriteLine($"Invalid weight for package {pkgId}.");
                return;
            }

            if (!double.TryParse(pkgTokens[2], out double distance))
            {
                Console.WriteLine($"Invalid distance for package {pkgId}.");
                return;
            }

            string offerCode = pkgTokens[3].ToUpper() == "NA" ? "" : pkgTokens[3].ToUpper();

            packages.Add(new Package
            {
                PackageId = pkgId,
                Weight = weight,
                Distance = distance,
                OfferCode = offerCode
            });
        }

        Console.WriteLine("Enter vehicle info (VehicleCount MaxSpeed MaxLoad):");
        string[] vehicleTokens = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (vehicleTokens.Length != 3 ||
            !int.TryParse(vehicleTokens[0], out int vehicleCount) ||
            !double.TryParse(vehicleTokens[1], out double maxSpeed) ||
            !double.TryParse(vehicleTokens[2], out double maxLoad))
        {
            Console.WriteLine("Invalid input for vehicle info.");
            return;
        }

        List<Vehicle> vehicles = new List<Vehicle>();
        for (int i = 0; i < vehicleCount; i++)
            vehicles.Add(new Vehicle { Id = i + 1, Speed = maxSpeed, MaxCapacity = maxLoad });

   
        var costCalculator = new CostCalculatorService();
        foreach (var pkg in packages)
            costCalculator.CalculateCost(baseCost, pkg);

        var scheduler = new DeliveryScheduler(vehicles);
        scheduler.SchedulePackages(packages);

   
        foreach (var pkg in packages)
            Console.WriteLine($"{pkg.PackageId} {pkg.Discount:0} {pkg.TotalCost:0} {pkg.EstimatedDeliveryTime:0.##}");
    }
}

