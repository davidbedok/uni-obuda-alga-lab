namespace Common.UniObuda.Alga.Tasks;

using Common.UniObuda.Alga;

public class TestTask : IExecutable
{

    public string Identifier { get; set; }
    public bool Executed { get; set; }

    public TestTask(string identifier)
    {
        Identifier = identifier;
        Executed = false;
    }

    public void Execute()
    {
        Executed = true;
    }
}