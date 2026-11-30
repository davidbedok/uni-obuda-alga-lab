namespace Common.UniObuda.Alga.DataStuctures;

public interface IDictionary<K, V>
{

    void Put(K key, V value);
    V Get(K key);
    void Remove(K key);

}