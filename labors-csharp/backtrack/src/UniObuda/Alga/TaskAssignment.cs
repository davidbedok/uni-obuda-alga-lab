namespace Backtrack.UniObuda.Alga;

public class TaskAssignment
{

    private string task;

    private Employee applicant;

    public string Task { 
        get => this.task; 
    }

    public Employee Applicant { 
        get => this.applicant; 
    }

    public TaskAssignment(string task, Employee applicant)
    {
        this.task = task;
        this.applicant = applicant;
    }

}