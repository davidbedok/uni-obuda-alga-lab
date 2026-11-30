namespace Backtrack.UniObuda.Alga;

using Common.UniObuda.Alga;
using System;
using System.Collections.Generic;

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

        taskDistribution.AddTask("Planning", miklos, klaudia);
        taskDistribution.AddTask("Direction", zsolt, miklos);
        taskDistribution.AddTask("Procurement", andras);
        taskDistribution.AddTask("Inspection", andras, pal, zsolt);
        taskDistribution.AddTask("Approval", andras, geza);
        taskDistribution.AddTask("Evaluation", geza, miklos);

        Console.WriteLine("Tasks and applicants:");
        Console.WriteLine(taskDistribution);

        TaskDistributionSolution solution = taskDistribution.Solve();
        Console.WriteLine("Optimal solution:");
        Console.WriteLine(solution);
    }

}
