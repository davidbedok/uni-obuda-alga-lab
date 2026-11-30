namespace Common.UniObuda.Alga.DataStructures;

using System;
using System.Collections.Generic;

public interface IList<T>: IEnumerable<T>
{
    int Size { get; }

    int Length { get; }

    bool Empty { get; }

    bool Full { get; }

    T Read(int index);
    void Modify(int index, T value);
    void Append(T value);
    void Insert(int index, T value);
    void Delete(T value);
}
