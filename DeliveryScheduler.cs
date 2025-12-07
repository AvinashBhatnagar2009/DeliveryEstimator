public class DeliveryScheduler
{
    private List<Vehicle> _vehicles;

    public DeliveryScheduler(List<Vehicle> vehicles)
    {
        _vehicles = vehicles;
    }

    public void SchedulePackages(List<Package> packages)
    {
        var pending = packages.ToList();

        while (pending.Any())
        {
            var vehicle = _vehicles.OrderBy(v => v.NextAvailableTime).First();

            double usedWeight = 0;
            List<Package> tripPkgs = new List<Package>();

            foreach (var p in pending.OrderByDescending(p => p.Weight))
            {
                if (usedWeight + p.Weight <= vehicle.MaxCapacity)
                {
                    usedWeight += p.Weight;
                    tripPkgs.Add(p);
                }
            }

            foreach (var p in tripPkgs)
                pending.Remove(p);

            double maxDistance = tripPkgs.Max(p => p.Distance);
            double deliveryTime = maxDistance / vehicle.Speed;

            double startTime = vehicle.NextAvailableTime;
            double endTime = startTime + deliveryTime;

            foreach (var pkg in tripPkgs)
                pkg.EstimatedDeliveryTime = endTime;

            
            vehicle.NextAvailableTime += 2 * deliveryTime;
        }
    
    }

    private List<Package> GetBestPackageCombination(List<Package> pending, double maxCapacity)
    {
        List<Package> bestCombo = new List<Package>();
        double bestWeight = 0;

        int n = pending.Count;
       
        for (int i = 1; i < (1 << n); i++)
        {
            List<Package> combo = new List<Package>();
            double totalWeight = 0;
            for (int j = 0; j < n; j++)
            {
                if ((i & (1 << j)) != 0)
                {
                    totalWeight += pending[j].Weight;
                    combo.Add(pending[j]);
                }
            }
            if (totalWeight <= maxCapacity && totalWeight > bestWeight)
            {
                bestWeight = totalWeight;
                bestCombo = combo;
            }
        }
        return bestCombo;
    }
}
