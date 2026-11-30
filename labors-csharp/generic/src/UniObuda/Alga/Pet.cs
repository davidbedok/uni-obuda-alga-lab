namespace Generic.UniObuda.Alga;

public class Pet : IHasName
{
    
    private readonly string name;

    public string Name
    {
        get { return name; }
    }

    public Pet(string name)
    {
        this.name = name;
    }

}