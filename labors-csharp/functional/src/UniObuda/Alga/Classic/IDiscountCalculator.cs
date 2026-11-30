namespace Functional.UniObuda.Alga.Classic;

using Functional.UniObuda.Alga;

// A három interface a Functional változat három delegált paraméterének felel meg.
public interface IDiscountCalculator
{
    decimal Calculate(Product product);
}
