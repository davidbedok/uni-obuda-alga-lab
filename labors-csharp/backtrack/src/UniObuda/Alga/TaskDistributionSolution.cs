namespace Backtrack.UniObuda.Alga;

using System.Collections.Generic;
using System.Text;

public class TaskDistributionSolution
{

    private List<TaskAssignment> assignments;

    public int Cost
    {
        get
        {
            int total = 0;
            foreach (var assignment in this.assignments)
            {
                total += assignment.Applicant.Salary;
            }
            return total;
        }
    }

    public TaskDistributionSolution()
    {
        this.assignments = new List<TaskAssignment>();    
    }

    public void AddAssignment(string task, Employee applicant)
    {
        TaskAssignment assignment = new TaskAssignment(task, applicant);
        this.assignments.Add(assignment);
    }
    
    public override string ToString()
    {
        StringBuilder result = new StringBuilder();
        foreach (var assignment in this.assignments)
        {
            result.AppendLine($"{assignment.Task}: {assignment.Applicant}");
        }
        result.AppendLine("--------------------");
        result.AppendLine($"Total cost: {this.Cost}");
        return result.ToString();
    }

}