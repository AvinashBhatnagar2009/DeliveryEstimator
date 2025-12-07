public class CostCalculatorService
{
    private readonly OfferEngine _offerEngine = new OfferEngine();

    public void CalculateCost(double baseCost, Package pkg)
    {
        double initialCost = baseCost + (pkg.Weight * 10) + (pkg.Distance * 5);
        double discountPercent = _offerEngine.GetDiscount(pkg);
        pkg.Discount = initialCost * discountPercent;
        pkg.TotalCost = initialCost - pkg.Discount;
    }
}
