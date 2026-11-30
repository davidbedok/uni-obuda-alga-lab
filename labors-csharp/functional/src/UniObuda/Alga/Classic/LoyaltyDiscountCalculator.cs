namespace Functional.UniObuda.Alga.Classic;

using Functional.UniObuda.Alga;

public sealed class LoyaltyDiscountCalculator : IDiscountCalculator
{
    public decimal Calculate(Product product)
    {
        return product.Total * 0.9m;
    }
}
