namespace Common.UniObuda.Alga.Storages;

using System.Collections;
using System.Collections.Generic;
using Common.UniObuda.Alga.Exceptions;

public class TaskStorage<T> : IEnumerable<T> where T : IExecutable
{
    
    protected readonly T[] items;
    private int count;

    public int Count
    {
        get { return count; }
    }

    public TaskStorage(int capacity)
    {
        this.items = new T[capacity];
        this.count = 0;
    }

    public void Add(T item)
    {
        if (count >= items.Length)
        {
            throw new StorageFullException();
        }
        items[count] = item;
        count++;
    }

    public virtual void ExecuteAll()
    {
        for (int i = 0; i < count; i++)
        {
            items[i].Execute();
        }
    }

    public virtual IEnumerator<T> GetEnumerator()
    {
        return new TaskStorageEnumerator<T>(items, count);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
