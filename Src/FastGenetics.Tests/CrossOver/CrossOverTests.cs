using Genbox.FastGenetics.Abstracts;
using Genbox.FastGenetics.CrossOver;
using Genbox.FastGenetics.Engine;
using Genbox.FastGenetics.Genes;
using Genbox.FastGenetics.Tests.Code;

namespace Genbox.FastGenetics.Tests.CrossOver;

public sealed class CrossOverTests
{
    [Fact]
    public void Process_WithCycleCrossover_MatchesJMetalCycles()
    {
        foreach (Permutation item in Vectors.Load<Permutation[]>("permutations"))
        {
            int[] a = item.A;
            int[] b = item.B;
            int[][] exchanged = item.Cycle;
            int[] expected = a.ToArray();
            bool[] seen = new bool[a.Length];
            bool swap = false;

            // jMetal keeps one cycle and exchanges the rest. FastGenetics alternates over all cycles, starting with the first.
            for (int start = 0; start < a.Length; start++)
            {
                if (seen[start])
                    continue;

                for (int i = 0; i < a.Length; i++)
                {
                    // A position outside of the cycle takes the value of the second parent.
                    if (seen[i] || (a[i] != b[i] && exchanged[start][i] != a[i]) || (a[i] == b[i] && i != start))
                        continue;

                    seen[i] = true;
                    expected[i] = swap ? b[i] : a[i];
                }

                swap = !swap;
            }

            StaticArray<Entity> children = Cross(new CycleCrossOver(), Genome(a), Genome(b), new ScriptedRandom([], []));
            Assert.Equal(expected, Values(children[0]));
            Assert.Equal(a.Zip(b, expected).Select(x => (x.First + x.Second) - x.Third), Values(children[1]));
        }
    }

    // A solver found these inputs, which lie at the limits of the documented ranges.
    [Theory]
    [InlineData("arithmetic", 0.0, 1.76905804917364, 0.238777808767416)]
    [InlineData("blend", -3.2485655517641205e-114, -0.0, 1.0)]
    [InlineData("simulatedbinary", -16.0, -0.0625, -0.0)]
    public void Process_WithExtremeParentsAndDraw_KeepsChildrenInOperatorRange(string name, double x, double y, double draw)
    {
        ICrossOver op = name switch
        {
            "arithmetic" => new ArithmeticCrossOver(),
            "blend" => new BlendCrossOver(0.0078124999999999644),
            _ => new SimulatedBinaryCrossOver()
        };

        StaticArray<Entity> children = Cross(op, new Entity([new DoubleGene("x", x, -20, 20)]), new Entity([new DoubleGene("x", y, -20, 20)]), new DelegatedRandom(static () => 0, () => draw));
        double a = ((DoubleGene)children[0].Genes[0]).Value;
        double b = ((DoubleGene)children[1].Genes[0]).Value;

        if (name == "blend")
        {
            // The supplied draw is exactly one, outside the RNG contract.
            Assert.InRange(a, y, (y - x) * 0.008);
            return;
        }

        Assert.InRange(a, x, y);
        Assert.InRange(b, x, y);
        Assert.InRange(a + b, Math.BitDecrement(x + y), Math.BitIncrement(x + y));
        if (name == "simulatedbinary")
            Assert.Equal(a, b);
    }

    [Fact]
    public void Process_WithFixedDraws_BlendsRealGenes()
    {
        // Parents 2 and 6: a fraction of 0.25 meets at 3 and 5. Blending maps it to 0.25 - 0.5 * 0.5 = 0.
        Check(new ArithmeticCrossOver(), [0.25, 0.75], [3, 0.5], [5, -0.5]);
        Check(new BlendCrossOver(), [0.25, 1 - 0.25, 0.5, 0.75], [2, 0], [6, 1]);
        Check(new BlendCrossOver(0), [0.25, 0.75, 0.5, 0.5], [3, 0], [5, 0]);

        static void Check(ICrossOver crossover, double[] draws, double[] first, double[] second)
        {
            ScriptedRandom random = new ScriptedRandom(draws, []);
            StaticArray<Entity> children = crossover.Cross(Reals(2, -1, 3), Reals(6, 1, 3), new EvolutionContext(random));
            Assert.Equal([.. first, 3], children[0].Genes.Select(g => ((DoubleGene)g).Value));
            Assert.Equal([.. second, 3], children[1].Genes.Select(g => ((DoubleGene)g).Value));

            // Equal genes take no draw.
            Assert.True(random.Exhausted);
        }

        static Entity Reals(params double[] values) => new Entity(values.Select(IGene (x) => new DoubleGene("x", x, -100, 100)).ToArray());
    }

    [Fact]
    public void Process_WithMappedAndOrderCrossover_MatchesJMetalAndDeap()
    {
        foreach (Permutation item in Vectors.Load<Permutation[]>("permutations"))
        {
            int[] cut = item.Cut;

            // jMetal copies the segment from the other parent, so its first child is the second one here.
            StaticArray<Entity> children = Cross(new PartiallyMappedCrossOver(), Genome(item.B), Genome(item.A), new ScriptedRandom([], [cut[0], cut[1] + 1]));
            Assert.Equal(item.Pmx[0], Values(children[0]));
            Assert.Equal(item.Pmx[1], Values(children[1]));
        }

        foreach (Order item in Vectors.Load<Upstream>("upstream").Orders)
        {
            int[] cut = item.Cut;

            // DEAP copies the segment from the other parent as well.
            StaticArray<Entity> children = Cross(new OrderCrossOver(), Genome(item.B), Genome(item.A), new ScriptedRandom([], [cut[0], cut[1] + 1]));
            Assert.Equal(item.Children[0], Values(children[0]));
            Assert.Equal(item.Children[1], Values(children[1]));
        }
    }

    [Theory]
    [InlineData(2, 2)]
    [InlineData(1, 3)]
    public void Process_WithMismatchedPermutations_Throws(int first, int second)
    {
        StaticArray<Entity> parents = new StaticArray<Entity>(2) { Genome([1, 2]), Genome([first, second]) };
        OrderCrossOver crossover = new OrderCrossOver();
        Assert.Throws<ArgumentException>(() => crossover.Cross(parents[0], parents[1], new EvolutionContext(MinRandom.Instance)));
    }

    [Fact]
    public void Process_WithOnePointTwoPointAndUniformCrossover_MatchesModel()
    {
        foreach (Segment item in Vectors.Load<Model>("model").Segments)
        {
            ICrossOver crossover = item.Method switch
            {
                "one" => new OnePointCrossOver(),
                "two" => new TwoPointCrossOver(),
                _ => new UniformCrossOver()
            };

            ScriptedRandom random = new ScriptedRandom([], item.Ints);
            StaticArray<Entity> children = Cross(crossover, Genome(item.A), Genome(item.B), random);
            Assert.Equal(item.Expected[0], Values(children[0]));
            Assert.Equal(item.Expected[1], Values(children[1]));
            Assert.True(random.Exhausted);
        }
    }

    [Fact]
    public void Process_WithSimulatedBinaryCrossover_MatchesPymoo()
    {
        foreach (double[] row in Vectors.Load<Upstream>("upstream").Crossovers)
        {
            StaticArray<Entity> children = Cross(new SimulatedBinaryCrossOver(row[2]), Real(row[0]), Real(row[1]), new ScriptedRandom([row[3]], []));
            double[] actual = children.Select(e => ((DoubleGene)e.Genes[0]).Value).Order().ToArray();
            Assert.Equal(row[4], actual[0], 1e-9);
            Assert.Equal(row[5], actual[1], 1e-9);
        }

        static Entity Real(double x) => new Entity([new DoubleGene("x", x, -1e6, 1e6)]);
    }

    private static Entity Genome(IEnumerable<int> values) => new Entity(values.Select(IGene (x) => new IntGene("x", x)).ToArray());

    private static int[] Values(Entity entity) => entity.Genes.Select(g => ((IntGene)g).Value).ToArray();

    private static StaticArray<Entity> Cross(ICrossOver crossover, Entity a, Entity b, IRandom random) => crossover.Cross(a, b, new EvolutionContext(random));

    private sealed record Model(Segment[] Segments);
    private sealed record Order(int[] A, int[] B, int[] Cut, int[][] Children);
    private sealed record Permutation(int[] A, int[] B, int[] Cut, int[][] Pmx, int[][] Cycle);
    private sealed record Segment(string Method, int[] A, int[] B, int[] Ints, int[][] Expected);
    private sealed record Upstream(double[][] Crossovers, Order[] Orders);
}