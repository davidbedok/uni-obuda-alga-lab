namespace Backtrack.UniObuda.Alga;

using Common.UniObuda.Alga;
using System;

public class Program
{

    public static void Main(string[] args)
    {
        AppDecorator.Header("Backtrack - Task Distribution");

        TaskDistributionProblem taskDistribution = new TaskDistributionProblem();

        Employee miklos = new Employee("Miklos", 1000);
        Employee klaudia = new Employee("Klaudia", 1200);
        Employee zsolt = new Employee("Zsolt", 1100);
        Employee andras = new Employee("Andras", 1300);
        Employee pal = new Employee("Pal", 1400);
        Employee geza = new Employee("Geza", 1500);

        // Geza, Pal, Andras, Zsolt -- 5300
        // Klaudia, Miklos, Andras, Zsolt -- 4600
        taskDistribution.AddTask("Planning", geza, klaudia, miklos);
        taskDistribution.AddTask("Direction", pal, zsolt, miklos);
        taskDistribution.AddTask("Procurement", andras, klaudia);
        taskDistribution.AddTask("Inspection", geza, pal, zsolt);

        Console.WriteLine("Tasks and applicants:");
        Console.WriteLine(taskDistribution);

        TaskDistributionSolution solution = taskDistribution.Solve();
        Console.WriteLine("Optimal solution (minimum total salary):");
        Console.WriteLine(solution);
    }

}
