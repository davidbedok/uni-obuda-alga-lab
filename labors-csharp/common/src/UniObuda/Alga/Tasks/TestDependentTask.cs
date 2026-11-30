namespace Common.UniObuda.Alga.Tasks;

using Common.UniObuda.Alga;

public class TestDependentTask : TestTask, IDependent
{ 
    public bool Executable { get; set; }

    public virtual bool DependencyCompleted => Executable;

    public TestDependentTask(string identifier) : base(identifier)
    {
        
    }
}