namespace Generic.Tests.UniObuda.Alga;

using Generic.UniObuda.Alga;

public class ProgramTest
{
    [Test]
    public void Test1()
    {
        Assert.That(Calculator.Add(1, 2), Is.EqualTo(3));
    }
}
