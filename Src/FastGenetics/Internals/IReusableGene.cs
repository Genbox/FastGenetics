using Genbox.FastGenetics.Abstracts;

namespace Genbox.FastGenetics.Internals;

internal interface IReusableGene : IGene
{
    bool TryCopyFrom(IGene source);
}