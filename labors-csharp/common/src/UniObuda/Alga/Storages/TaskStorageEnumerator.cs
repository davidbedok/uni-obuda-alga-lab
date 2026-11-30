namespace Common.UniObuda.Alga.Storages;

using System;
using System.Collections;
using System.Collections.Generic;

public class TaskStorageEnumerator<T> : IEnumerator<T> where T : IExecutable
{
    private readonly T[] items;
    private readonly int count;
    private int currentIndex;

    public TaskStorageEnumerator(T[] items, int count)
    {
        this.items = items ?? throw new ArgumentNullException(nameof(items));
        if (count < 0 || count > items.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }
        this.count = count;
        Reset();
    }

    public T Current
    {
        get
        {
            if (currentIndex < 0 || currentIndex >= count)
            {
                throw new InvalidOperationException("The enumerator is not positioned on an item.");
            }
            return items[currentIndex];
        }
    }

    object IEnumerator.Current => Current!;

    public void Dispose()
    {
        // The enumerator does not own unmanaged resources.
    }

    public bool MoveNext()
    {
        if (currentIndex + 1 >= count)
        {
            currentIndex = count;
            return false;
        }
        currentIndex++;
        return true;
    }

    public void Reset()
    {
        currentIndex = -1;
    }
}
