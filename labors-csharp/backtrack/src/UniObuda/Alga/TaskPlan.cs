namespace Backtrack.UniObuda.Alga;

using System.Collections.Generic;

public class TaskPlan
{

    private string task;

    private List<Employee> applicants;

    public string Task => this.task;

    public List<Employee> Applicants => this.applicants;

    public TaskPlan(string task)
    {
        this.task = task;
        this.applicants = new List<Employee>();
    }

    public void AddApplicant(Employee applicant)
    {
        this.applicants.Add(applicant);
    }

    public override string ToString()
    {
        return $"{this.task}: {string.Join(", ", this.applicants)}";
    }

}