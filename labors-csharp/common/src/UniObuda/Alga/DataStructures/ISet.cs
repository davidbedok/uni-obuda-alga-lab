namespace Common.UniObuda.Alga.DataStructures;

using System;

public interface ISet<T> where T : IComparable<T>
{

    void Put(T value);

    bool Has(T value);

    void Remove(T value);

    void WalkThrough(Action<T> action);

    void WalkThrough(TreeWalkMode mode, Action<T> action);

}