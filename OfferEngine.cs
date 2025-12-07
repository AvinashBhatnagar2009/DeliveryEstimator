public class OfferEngine
{
    private readonly List<IOfferRule> _rules = new List<IOfferRule>
        {
            new OFR001(), new OFR002(), new OFR003(), new OFR004(), new OFR005()
        };

    public double GetDiscount(Package package)
    {
        if (string.IsNullOrEmpty(package.OfferCode)) return 0;
        var rule = _rules.FirstOrDefault(r => r.OfferCode.Equals(package.OfferCode, StringComparison.OrdinalIgnoreCase));
        return rule?.GetDiscountPercentage(package) ?? 0;
    }
}