public class OFR005 : IOfferRule
{
    public string OfferCode => "OFR005";
    public double GetDiscountPercentage(Package package)
    {
        if (package.Weight >= 75 && package.Weight <= 175 && package.Distance >= 75 && package.Distance <= 200)
            return 0.08;
        return 0;
    }
}