namespace Functional.Tests.UniObuda.Alga;

using Functional.UniObuda.Alga;

public class ProgramTest
{
    [Test]
    public void Test1()
    {
        Assert.That(Calculator.Add(1, 2), Is.EqualTo(3));
    }
}
