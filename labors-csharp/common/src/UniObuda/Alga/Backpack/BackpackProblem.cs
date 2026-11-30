namespace Common.UniObuda.Alga.Backpack;

using System;
using System.Numerics;

public class BackpackProblem
{

    private int numberOfItems;

    private int maximumWeight;

    private int[] weights;

    private float[] fitnesses;

    public int NumberOfItems
    {
        get => numberOfItems;
    }

    public int MaximumWeight
    {
        get => maximumWeight;
    }

    public int[] Weights
    {
        get => weights;
    }

    public float[] Fitnesses
    {
        get => fitnesses;
    }

    public BackpackProblem(int numberOfItems, int maximumWeight)
    {
        this.numberOfItems = numberOfItems;
        this.maximumWeight = maximumWeight;
        this.weights = new int[numberOfItems];
        this.fitnesses = new float[numberOfItems];
    }

    public BackpackProblem(int numberOfItems, int maximumWeight, int[] weights, float[] fitnesses)
    {
        this.numberOfItems = numberOfItems;
        this.maximumWeight = maximumWeight;
        this.weights = weights;
        this.fitnesses = fitnesses;
    }

    public int TotalWeight( bool[] items )
    {
        return SumOf(items, this.WeightReader);
    }

    private int WeightReader(uint index)
    {
        return index < this.weights.Length ? this.weights[index] : 0;
    }

    public float TotalFitness(bool[] items)
    {
        return SumOf(items, index => index < this.fitnesses.Length ? this.fitnesses[index] : 0);
    }

    private static T SumOf<T>(bool[] items, Func<uint, T> reader) where T : INumber<T>, new()
    {
        T sum = new T();
        for (uint i = 0; i < items.Length; i++)
        {
            if (items[i])
            {
                sum += reader(i);
            }
        }
        return sum;
    }

    public bool IsValid(bool[] items)
    {
        return this.TotalWeight(items) <= this.maximumWeight;
    }

}