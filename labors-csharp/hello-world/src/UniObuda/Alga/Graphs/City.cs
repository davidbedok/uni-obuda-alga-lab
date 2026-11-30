namespace HelloWorld.UniObuda.Alga.Graphs;

public class City
{

    private readonly string name;
    private readonly int population;

    private readonly bool hasAntidote;

    public string Name { 
        get { return this.name; }
    }

    public int Population { 
        get { return this.population; }
    }

    public bool HasAntidote { 
        get { return this.hasAntidote; }
    }

    public City(string name, int population, bool hasAntidote)
    {
        this.name = name;
        this.population = population;
        this.hasAntidote = hasAntidote;
    }

    public override string ToString()
    {
        return $"{Name} (Population: {Population}, Has Antidote: {HasAntidote})";
    }

}