namespace Functional.UniObuda.Alga.Classic;

using System;
using Functional.UniObuda.Alga;

public sealed class BlackMarketCalculator : IDiscountCalculator
{
    private readonly Random random = new Random();

    public decimal Calculate(Product product)
    {
        return product.Total * (decimal)random.NextDouble();
    }
}
