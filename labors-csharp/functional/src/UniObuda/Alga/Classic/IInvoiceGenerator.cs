namespace Functional.UniObuda.Alga.Classic;

using Functional.UniObuda.Alga;

public interface IInvoiceGenerator
{
    string Generate(CheckoutResult result);
}
