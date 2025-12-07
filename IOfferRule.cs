public interface IOfferRule
{
    string OfferCode { get; }
    double GetDiscountPercentage(Package package);
}