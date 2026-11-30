namespace Common.UniObuda.Alga.DataStructures;

public interface IStack<T>
{
    bool Empty { get; }
    void Push(T value);
    T Pop();
    T Peek();
}
