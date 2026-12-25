# FastGenetics

[![NuGet](https://img.shields.io/nuget/v/Genbox.FastGenetics.svg?style=flat-square&label=nuget)](https://www.nuget.org/packages/Genbox.FastGenetics/)
[![License](https://img.shields.io/github/license/Genbox/FastGenetics)](https://github.com/Genbox/FastGenetics/blob/main/LICENSE.txt)

### Description

FastGenetics is a genetic algorithm library for .NET. You describe a solution as a list of genes and score it, and the engine searches for the best one.

### What are genetic algorithms used for?

They search for a good solution when there are too many to try them all, and no formula leads to the best one. You only need a way to score a solution. A genetic algorithm often finds a good solution quickly, but does not guarantee the best one.

| Use                | Solution (genes)              | Score                    |
|--------------------|-------------------------------|--------------------------|
| Route planning     | The order of the stops        | Total distance           |
| Scheduling         | The order of the jobs         | Time until all are done  |
| Tuning parameters  | One number for each parameter | Measured speed or error  |
| Engineering design | Dimensions and materials      | Weight, cost or strength |
| Selecting items    | Yes or no for each item       | Value within a budget    |

If a formula or an exact solver fits your problem, use that instead.

### How do they work?

They imitate natural selection:

1. **Start** with a population of random solutions, and score each one.
2. **Select** parents, where better solutions have a higher chance.
3. **Cross over** the parents, so that children combine genes from both.
4. **Mutate** some genes at random, to try values the parents don't have.
5. **Score** the children, and decide who survives to the next generation (reinsertion).
6. **Repeat** from step 2 until a stopping rule is met (termination).

To use FastGenetics, describe a solution as genes, write a function that scores it, and choose a strategy for each step. All steps have defaults.

### Features

Each step has several strategies. The step names link to the wiki, which has the details.

**[Selection](https://github.com/Genbox/FastGenetics/wiki/Selection)** picks the parents.

| Strategy                      | What it does                                                      |
|-------------------------------|-------------------------------------------------------------------|
| Tournament                    | Draws a few solutions at random and picks the best of them        |
| Rank                          | Gives better ranked solutions a higher chance                     |
| Roulette wheel                | Gives each solution a chance in proportion to how good it is      |
| Stochastic universal sampling | Like roulette wheel, but with less luck involved                  |
| Boltzmann                     | Favors the best solutions by an amount you set with a temperature |
| Elite                         | Picks only the best solutions                                     |

**[Crossover](https://github.com/Genbox/FastGenetics/wiki/Crossover)** combines two parents into two children.

| Strategy         | Genes        | What it does                                                            |
|------------------|--------------|-------------------------------------------------------------------------|
| One-point        | Any          | Swaps everything after a random position                                |
| Two-point        | Any          | Swaps a random range                                                    |
| Uniform          | Any          | Swaps each gene with a 50% chance                                       |
| Arithmetic       | Real numbers | Picks values between the parents                                        |
| Blend            | Real numbers | Picks values between the parents or a bit outside them                  |
| Simulated binary | Real numbers | Picks values that are mostly close to one of the parents                |
| Order            | Ordered      | Keeps a range from one parent, and the order of the rest from the other |
| Partially mapped | Ordered      | Keeps a range from one parent, and most positions from the other        |
| Cycle            | Ordered      | Keeps every gene at the position it has in one of the parents           |

**[Mutation](https://github.com/Genbox/FastGenetics/wiki/Mutation)** changes the children at random.

| Strategy   | Genes        | What it does                                                         |
|------------|--------------|----------------------------------------------------------------------|
| Uniform    | Any          | Gives a gene a new random value                                      |
| Adaptive   | Any          | Like uniform, but changes more genes when the search is stuck        |
| Bit flip   | Yes or no    | Flips the value                                                      |
| Gaussian   | Real numbers | Adds a random number, where numbers close to 0 are more likely       |
| Polynomial | Real numbers | Moves the value within its bounds, where small steps are more likely |
| Swap       | Ordered      | Swaps two genes: `ABCDE` → `ADCBE`                                   |
| Insertion  | Ordered      | Moves one gene to another position: `ABCDE` → `ACDBE`                |
| Inversion  | Ordered      | Reverses a range: `ABCDE` → `AEDCB`                                  |
| Scramble   | Ordered      | Shuffles a range: `ABCDE` → `ADBEC`                                  |
| Composite  | Any          | Picks one of several mutations for each child                        |

**[Reinsertion](https://github.com/Genbox/FastGenetics/wiki/Reinsertion)** decides who is in the next generation.

| Strategy      | What it does                                                |
|---------------|-------------------------------------------------------------|
| Pure          | Keeps only the children                                     |
| Elite         | Keeps the children and the best parents                     |
| Fitness-based | Keeps the best of all parents and children                  |
| Immigrant     | Replaces some children with new random solutions            |
| Restart       | Starts over from the best solution when the search is stuck |

**[Termination](https://github.com/Genbox/FastGenetics/wiki/Termination)** stops the search.

| Strategy    | Stops                                    |
|-------------|------------------------------------------|
| Generations | After a number of generations            |
| Duration    | After some time                          |
| Fitness     | When the score reaches a target          |
| Stagnation  | When the score has stopped improving     |
| Predicate   | When your own condition is met           |
| Any, All    | When any or all of several rules are met |

It also supports [constraints](https://github.com/Genbox/FastGenetics/wiki/Constraints) and [parallel scoring and bounded caching](https://github.com/Genbox/FastGenetics/wiki/Running-a-search#slow-scoring).

### Example

```csharp
using Genbox.FastGenetics.CrossOver;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Genes;
using Genbox.FastGenetics.Misc;
using Genbox.FastGenetics.Mutation;
using Genbox.FastGenetics.Termination;

var options = new EvolutionOptions
{
    Goal = OptimizationGoal.Minimize,
    PopulationSize = 64,
    CrossOver = new SimulatedBinaryCrossOver(),
    Mutation = new PolynomialMutation(0.1),
    Termination = new MaxGenerationsTermination(60),
    MaxEvaluations = 4000
};
var engine = new GeneticEngine<DoubleGene>(options, [new DoubleGene("x", -2, -5, 5), new DoubleGene("y", 3, -5, 5)]);
var result = engine.Optimize(static genes => Math.Pow(genes[0].Value - 1, 2) + Math.Pow(genes[1].Value + 2, 2), new XoshiroRandom(42));
Console.WriteLine($"{result.Statistics.BestFitness} after {result.Statistics.Evaluations} evaluations ({result.TerminationReason})");
```

With default options the engine maximizes with a population of 100, tournament size 2, one-point crossover, uniform mutation at 5%, pure replacement and 100 generations.

### Choosing a representation

| Problem                                           | Starting point                                                                  |
|---------------------------------------------------|---------------------------------------------------------------------------------|
| Mixed or domain-specific genes                    | `GeneticEngine`                                                                 |
| Homogeneous objects with a typed fitness callback | `GeneticEngine<TGene>`                                                          |
| Bounded real or integer variables                 | `DoubleGene` or `IntGene`                                                       |
| Ordered sequences                                 | [Permutation options](https://github.com/Genbox/FastGenetics/wiki/Permutations) |

### Benchmarks

Complete runs of 100 generations:

| Problem                       | Population | Time     | Allocated |
|-------------------------------|------------|----------|-----------|
| OneMax, 16 Boolean genes      | 32         | 1.13 ms  | 58 KB     |
| OneMax, 16 Boolean genes      | 256        | 9.22 ms  | 405 KB    |
| Rastrigin, 2 real genes       | 32         | 0.43 ms  | 22 KB     |
| Rastrigin, 2 real genes       | 256        | 3.83 ms  | 127 KB    |
| Traveling salesman, 12 cities | 32         | 2.00 ms  | 161 KB    |
| Traveling salesman, 12 cities | 256        | 15.96 ms | 1,163 KB  |

### Documentation

- The [wiki](https://github.com/Genbox/FastGenetics/wiki) covers genes, operators, stopping rules and options.
