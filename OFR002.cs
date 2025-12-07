public class OFR002 : IOfferRule
{
    public string OfferCode => "OFR002";
    public double GetDiscountPercentage(Package package)
    {
        if (package.Weight >= 100 && package.Weight <= 250 && package.Distance >= 50 && package.Distance <= 150)
            return 0.07;
        return 0;
    }
}