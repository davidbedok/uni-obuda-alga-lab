using System;

namespace Backtrack.UniObuda.Alga;

public class Employee
{

    private string name;

    private int salary;

    public string Name { 
        get => this.name; 
    }

    public int Salary { 
        get => this.salary; 
    }

    public Employee(string name, int salary)
    {
        this.name = name;
        this.salary = salary;
    }

    public override int GetHashCode()
    {
        return this.name.GetHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (obj is Employee other)
        {
            return this.name.Equals(other.name);
        }
        return false;
    }

    public override string ToString()
    {
        return $"{this.name} ({this.salary})";
    }
    
}