namespace Backtrack.Tests.UniObuda.Alga;

using System;
using System.Collections.Generic;
using System.Linq;
using Backtrack.UniObuda.Alga;

public class BacktrackSolverTest
{
    [TestCase(true)]
    [TestCase(false)]
    public void SolveRefMatchesSolve(bool constantFitness)
    {
        var solver = new BacktrackSolver<int>(new[] { new[] { -3, -1 }, new[] { -1, -2, 0 } },
            (_, candidate) => candidate != 0,
            (level, candidate, history) => level == 0 || candidate != history[0],
            result => constantFitness ? 1 : result.Sum());

        Assert.That(solver.SolveRef(), Is.EqualTo(solver.Solve()));
    }

    [Test]
    public void SolveRefThrowsWhenHistoryRulesRejectEveryAssignment()
    {
        var solver = new BacktrackSolver<int>(new[] { new[] { 1 }, new[] { 1 } },
            (_, _) => true,
            (level, candidate, history) => level == 0 || candidate != history[0],
            result => result.Sum());

        Assert.Throws<InvalidOperationException>(() => solver.SolveRef());
    }

    [Test]
    public void SolveRefHandlesEmptyProblemsAndEmptyCandidateLists()
    {
        var emptyProblem = new BacktrackSolver<int>(Array.Empty<int[]>(),
            (_, _) => true, (_, _, _) => true, result => result.Sum());
        var emptyCandidates = new BacktrackSolver<int>(new[] { Array.Empty<int>() },
            (_, _) => true, (_, _, _) => true, result => result.Sum());

        Assert.That(emptyProblem.SolveRef(), Is.Empty);
        Assert.Throws<InvalidOperationException>(() => emptyCandidates.SolveRef());
    }

    [Test]
    public void TaskDistributionFindsAValidAssignment()
    {
        string[][] candidates =
        {
            new[] { "Klaudia", "Miklos" },
            new[] { "Miklos", "Zsolt" },
            new[] { "Andras" },
            new[] { "Zsolt", "Pal", "Andras" },
            new[] { "Geza", "Andras" },
            new[] { "Miklos", "Geza" }
        };

        var distribution = new TaskDistributionProblem();
        for (int i = 0; i < candidates.Length; i++)
        {
            distribution.AddTask($"Task {i}", candidates[i].Select(name => new Employee(name, 1000)).ToArray());
        }
        TaskDistributionSolution result = distribution.Solve();

        string[] expected = { "Klaudia", "Zsolt", "Andras", "Pal", "Geza", "Miklos" };
        Assert.That(result.Cost, Is.EqualTo(6000));
        for (int i = 0; i < expected.Length; i++)
        {
            Assert.That(result.ToString(), Does.Contain($"Task {i}: {expected[i]} (1000)"));
        }
    }

    [Test]
    public void ConstantFitnessKeepsTheFirstCompleteSolution()
    {
        var solver = new BacktrackSolver<string>(new[] { new[] { "first", "last" } },
            (_, _) => true, (_, _, _) => true,
            result => result[0].Length > 0 ? 1 : 0);

        Assert.That(solver.Solve(), Is.EqualTo(new[] { "first" }));
    }

    [TestCase(new[] { 1, 3, 2 }, 3)]
    [TestCase(new[] { -3, -1, -2 }, -1)]
    public void FindsTheHighestFitness(int[] candidates, int expected)
    {
        var solver = new BacktrackSolver<int>(new[] { candidates },
            (_, _) => true, (_, _, _) => true, result => result[0]);

        Assert.That(solver.Solve(), Is.EqualTo(new[] { expected }));
    }

    [Test]
    public void PreservesTheBestSolutionAcrossRecursiveBranches()
    {
        var solver = new BacktrackSolver<int>(new[] { new[] { 1, 3 }, new[] { 5, 2 } },
            (_, _) => true, (_, _, _) => true, result => result.Sum());

        Assert.That(solver.Solve(), Is.EqualTo(new[] { 3, 5 }));
    }

    [Test]
    public void RejectsInvalidCandidates()
    {
        var solver = new BacktrackSolver<int>(new[] { new[] { 1, 2, 3 } },
            (_, candidate) => candidate != 3, (_, _, _) => true, result => result[0]);

        Assert.That(solver.Solve(), Is.EqualTo(new[] { 2 }));
    }

    [Test]
    public void ImpossibleDistributionThrows()
    {
        var distribution = new TaskDistributionProblem();
        var andras = new Employee("Andras", 1300);
        distribution.AddTask("First", andras);
        distribution.AddTask("Second", andras);

        Assert.Throws<InvalidOperationException>(() => distribution.Solve());
    }

    [Test]
    public void EmptyCandidateListThrows()
    {
        var distribution = new TaskDistributionProblem();
        distribution.AddTask("Empty");

        Assert.Throws<InvalidOperationException>(() => distribution.Solve());
    }

    [Test]
    public void RepeatedSolvesReturnIndependentSolutions()
    {
        var solver = new BacktrackSolver<int>(new[] { new[] { 1, 2 } },
            (_, _) => true, (_, _, _) => true, result => result[0]);

        int[] first = solver.Solve();
        first[0] = 99;
        Assert.That(solver.Solve(), Is.EqualTo(new[] { 2 }));
    }

    [Test]
    public void CallbackReportsEveryValidSolutionWithItsFitnessAndIndependentSnapshot()
    {
        var solver = new BacktrackSolver<int>(new[] { new[] { 2, 1 }, new[] { 3, 2, 0 } },
            (_, candidate) => candidate != 0,
            (level, candidate, history) => level == 0 || candidate != history[0],
            result => result.Sum());
        var found = new List<(int[] Solution, int Fitness)>();

        int[] best = solver.Solve((solution, fitness) => found.Add((solution, fitness)));

        Assert.That(found.Select(item => item.Solution), Is.EqualTo(new[] { new[] { 2, 3 }, new[] { 1, 3 }, new[] { 1, 2 } }));
        Assert.That(found.Select(item => item.Fitness), Is.EqualTo(new[] { 5, 4, 3 }));
        Assert.That(best, Is.EqualTo(new[] { 2, 3 }));
        Assert.That(found[0].Solution, Is.Not.SameAs(best));
    }

    [Test]
    public void ChangingCallbackSnapshotDoesNotChangeTheSearchOrOptimum()
    {
        var solver = new BacktrackSolver<int>(new[] { new[] { 2, 1 }, new[] { 3, 2 } },
            (_, _) => true,
            (level, candidate, history) => level == 0 || candidate != history[0],
            result => result.Sum());
        var fitnesses = new List<int>();

        int[] best = solver.Solve((solution, fitness) =>
        {
            fitnesses.Add(fitness);
            solution[0] = 99;
        });

        Assert.That(fitnesses, Is.EqualTo(new[] { 5, 4, 3 }));
        Assert.That(best, Is.EqualTo(new[] { 2, 3 }));
    }

    [Test]
    public void EmptyProblemReportsOneEmptySolution()
    {
        var solver = new BacktrackSolver<int>(Array.Empty<int[]>(),
            (_, _) => true, (_, _, _) => true, result => result.Sum());
        var found = new List<(int[] Solution, int Fitness)>();

        Assert.That(solver.Solve((solution, fitness) => found.Add((solution, fitness))), Is.Empty);
        Assert.That(found, Has.Count.EqualTo(1));
        Assert.That(found[0].Solution, Is.Empty);
        Assert.That(found[0].Fitness, Is.Zero);
    }

    [Test]
    public void ImpossibleProblemDoesNotInvokeCallback()
    {
        var solver = new BacktrackSolver<int>(new[] { new[] { 1 }, new[] { 1 } },
            (_, _) => true,
            (level, candidate, history) => level == 0 || candidate != history[0],
            result => result.Sum());
        int count = 0;

        Assert.Throws<InvalidOperationException>(() => solver.Solve((_, _) => count++));
        Assert.That(count, Is.Zero);
    }

    [Test]
    public void ZeroLevelsReturnsAnEmptySolution()
    {
        var distribution = new TaskDistributionProblem();

        Assert.That(distribution.Solve().Cost, Is.Zero);
    }

    [TestCase(2000, 1000)]
    [TestCase(1000, 2000)]
    [TestCase(1000, 0)]
    public void TaskDistributionChoosesTheLowestSalary(int firstSalary, int secondSalary)
    {
        var distribution = new TaskDistributionProblem();
        distribution.AddTask("Planning", new Employee("First", firstSalary), new Employee("Second", secondSalary));

        Assert.That(distribution.Solve().Cost, Is.EqualTo(Math.Min(firstSalary, secondSalary)));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void TaskDistributionFindsTheMinimumTotalSalaryRegardlessOfApplicantOrder(bool reverseApplicants)
    {
        var miklos = new Employee("Miklos", 1000);
        var klaudia = new Employee("Klaudia", 1200);
        var zsolt = new Employee("Zsolt", 1100);
        var andras = new Employee("Andras", 1300);
        var pal = new Employee("Pal", 1400);
        var geza = new Employee("Geza", 1500);
        Employee[][] candidates =
        {
            new[] { geza, klaudia, miklos },
            new[] { pal, zsolt, miklos },
            new[] { andras, klaudia },
            new[] { geza, pal, zsolt }
        };
        string[] tasks = { "Planning", "Direction", "Procurement", "Inspection" };
        var distribution = new TaskDistributionProblem();
        for (int i = 0; i < tasks.Length; i++)
        {
            distribution.AddTask(tasks[i], reverseApplicants ? candidates[i].Reverse().ToArray() : candidates[i]);
        }

        var found = new List<(TaskDistributionSolution Solution, int Fitness)>();
        TaskDistributionSolution solution = distribution.Solve((assignment, fitness) => found.Add((assignment, fitness)));

        Assert.That(found, Has.Count.EqualTo(23));
        Assert.That(found.Select(item => item.Solution.ToString()).Distinct().Count(), Is.EqualTo(23));
        Assert.That(found.All(item => item.Fitness == -item.Solution.Cost), Is.True);
        Assert.That(found.Min(item => item.Solution.Cost), Is.EqualTo(4600));
        Assert.That(found.Max(item => item.Fitness), Is.EqualTo(-4600));
        Assert.That(solution.Cost, Is.EqualTo(4600));
        Assert.That(solution.ToString(), Does.Contain("Planning: Klaudia (1200)"));
        Assert.That(solution.ToString(), Does.Contain("Direction: Miklos (1000)"));
        Assert.That(solution.ToString(), Does.Contain("Procurement: Andras (1300)"));
        Assert.That(solution.ToString(), Does.Contain("Inspection: Zsolt (1100)"));
    }
}
