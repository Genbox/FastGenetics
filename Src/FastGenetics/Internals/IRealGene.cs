namespace Genbox.FastGenetics.Internals;

internal interface IRealGene
{
    double Lower { get; }
    double Upper { get; }
    double RealValue { get; set; }
}