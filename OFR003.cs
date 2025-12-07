public class OFR003 : IOfferRule
{
    public string OfferCode => "OFR003";
    public double GetDiscountPercentage(Package package)
    {
        if (package.Weight >= 10 && package.Weight <= 150 && package.Distance >= 50 && package.Distance <= 250)
            return 0.05;
        return 0;
    }
}