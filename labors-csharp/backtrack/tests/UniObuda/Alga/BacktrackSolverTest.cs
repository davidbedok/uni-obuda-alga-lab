namespace Backtrack.Tests.UniObuda.Alga;

using System;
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
            distribution.AddTask($"Task {i}", candidates[i]);
        }
        string[] result = distribution.Solve().Select(assignment => assignment.Applicant).ToArray();

        Assert.That(result, Is.EqualTo(new[] { "Klaudia", "Zsolt", "Andras", "Pal", "Geza", "Miklos" }));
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
        distribution.AddTask("First", "Andras");
        distribution.AddTask("Second", "Andras");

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
    public void ZeroLevelsReturnsAnEmptySolution()
    {
        var distribution = new TaskDistributionProblem();

        Assert.That(distribution.Solve(), Is.Empty);
    }
}
