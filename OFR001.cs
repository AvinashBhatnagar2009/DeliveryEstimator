public class OFR001 : IOfferRule
{
    public string OfferCode => "OFR001";
    public double GetDiscountPercentage(Package package)
    {
        if (package.Weight >= 70 && package.Weight <= 200 && package.Distance >= 0 && package.Distance <= 200)
            return 0.10;
        return 0;
    }
}