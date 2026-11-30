namespace EvolutionaryAlgorithms.Tests.UniObuda.Alga;

using System;
using EvolutionaryAlgorithms.UniObuda.Alga;

public class EquationSolverTest
{
    [Test]
    public void SolveWithoutObserverStopsAtGenerationLimit()
    {
        var options = new EvolutionOptions
        {
            MaxGenerations = 3,
            PopulationSize = 2,
            MinGeneValue = 1,
            MaxGeneValue = 1,
            Tolerance = 0
        };
        var equation = new Equation(new[] { 1.0 });
        int transitions = 0;
        var solver = new EquationSolver(options, generation =>
        {
            transitions++;
            Assert.That(transitions, Is.LessThanOrEqualTo(options.MaxGenerations));
            return generation;
        });

        Individual best = solver.Solve(new Random(42), equation);

        Assert.That(transitions, Is.EqualTo(options.MaxGenerations));
        Assert.That(best.Fitness(equation), Is.EqualTo(1.0));
    }
}
