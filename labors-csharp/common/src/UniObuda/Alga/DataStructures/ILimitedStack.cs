namespace Common.UniObuda.Alga.DataStuctures;

public interface ILimitedStack<T>
{
    bool Full { get; }

    int Size { get; }

    int Capacity { get; }

}
