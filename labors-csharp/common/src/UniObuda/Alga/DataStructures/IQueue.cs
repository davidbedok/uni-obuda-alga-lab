namespace Common.UniObuda.Alga.DataStructures;

public interface IQueue<T>
{
        bool Empty { get; }
        void Put(T value);
        T Get();
        T First();
}