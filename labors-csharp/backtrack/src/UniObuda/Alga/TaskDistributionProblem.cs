namespace Backtrack.UniObuda.Alga;

using System;
using System.Collections.Generic;

public class TaskDistributionProblem
{

    private List<TaskPlan> tasks;

    private uint Levels => (uint)this.tasks.Count;

    private Employee[][] Possibilities
    {
        get
        {
            Employee[][] result = new Employee[this.Levels][];
            for (int i = 0; i < this.Levels; i++)
            {
                TaskPlan task = this.tasks[i];
                result[i] = task.Applicants.ToArray();
            }
            return result;
        }
    }

    public TaskDistributionProblem()
    {
        this.tasks = new List<TaskPlan>();
    }

    public void AddTask(string task, params Employee[] applicants)
    {
        TaskPlan plan = new TaskPlan(task);
        foreach (Employee applicant in applicants)
        {
            plan.AddApplicant(applicant);
        }
        this.tasks.Add(plan);
    }

    private bool IsValidSolution(uint level, Employee solution)
    {
        return true;
    }

    private bool IsValidSolutionWithHistory(uint level, Employee solution, Employee[] partialSolutions)
    {
        bool result = true;
        for (int i = 0; i < level; i++)
        {
            if (partialSolutions[i].Equals(solution))
            {
                result = false;
                break;
            }
        }
        return result;
    }

    private int Fitness(Employee[] solutions)
    {
        int result = 0;
        for (int i = 0; i < solutions.Length; i++)
        {
            result += solutions[i].Salary;
        }
        return -result;
    }

    public TaskDistributionSolution Solve(Action<TaskDistributionSolution>? onSolution = null)
    {
        BacktrackSolver<Employee> solver = new BacktrackSolver<Employee>(this.Possibilities, this.IsValidSolution, this.IsValidSolutionWithHistory, this.Fitness);
        
        Employee[] solution = solver.Solve(
            ( Employee[] partialSolution) => 
            {
                onSolution?.Invoke(this.GetAssignmentsFromSolution(partialSolution));
            }
        )
        ?? throw new InvalidOperationException("No valid solution exists.");

        return this.GetAssignmentsFromSolution(solution);
    }

    private TaskDistributionSolution GetAssignmentsFromSolution(Employee[] solution)
    {
        TaskDistributionSolution result = new TaskDistributionSolution();
        for (int i = 0; i < solution.Length; i++)
        {
            result.AddAssignment(this.tasks[i].Task, solution[i]);
        }
        return result;
    }

    public override string ToString()
    {
        string result = "";
        foreach (TaskPlan task in this.tasks)
        {
            result += $"{task}\n";
        }
        return result;
    }

}
