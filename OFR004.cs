public class OFR004 : IOfferRule
{
    public string OfferCode => "OFR004";
    public double GetDiscountPercentage(Package package)
    {
        if (package.Weight >= 50 && package.Weight <= 200 && package.Distance >= 50 && package.Distance <= 150)
            return 0.12;
        return 0;
    }
}