using Genbox.FastGenetics.Engine;

namespace Genbox.FastGenetics.Internals.Run;

internal sealed class FitnessCache(int limit, int capacity)
{
    private readonly int[] _indices = new int[capacity];
    private readonly Queue<Entity> _order = new Queue<Entity>();
    private readonly Dictionary<Entity, int> _pending = new Dictionary<Entity, int>(GenomeComparer.Instance);
    private readonly Dictionary<Entity, (double Fitness, int Tag)> _scores = new Dictionary<Entity, (double Fitness, int Tag)>(GenomeComparer.Instance);
    private readonly Entity[] _work = new Entity[capacity];

    internal (Entity[] Work, int Count, int Scored) Prepare(StaticArray<Entity> population, long remaining, CancellationToken token)
    {
        _pending.Clear();
        int scored = 0;

        for (; scored < population.Count; scored++)
        {
            token.ThrowIfCancellationRequested();
            ref Entity candidate = ref population[scored];

            if (_scores.TryGetValue(candidate, out (double Fitness, int Tag) saved))
            {
                (candidate.Fitness, candidate.Tag) = saved;
                _indices[scored] = -1;
                continue;
            }

            if (!_pending.TryGetValue(candidate, out int index))
            {
                index = _pending.Count;
                if (index >= remaining)
                    break;

                _pending.Add(candidate, index);
                _work[index] = candidate;
            }

            _indices[scored] = index;
        }

        return (_work, _pending.Count, scored);
    }

    internal void Finish(StaticArray<Entity> population, int count, int scored)
    {
        for (int i = 0; i < scored; i++)
        {
            int index = _indices[i];
            if (index >= 0)
                (population[i].Fitness, population[i].Tag) = (_work[index].Fitness, _work[index].Tag);
        }

        for (int i = 0; i < count; i++)
        {
            Entity slot = default;

            if (_order.Count == limit)
            {
                slot = _order.Dequeue();
                _scores.Remove(slot);
            }

            // Population slots are reused, so cached keys need their own genes.
            Entity key = Entity.CopyGenes(slot, _work[i].Genes);
            _scores.Add(key, (_work[i].Fitness, _work[i].Tag));
            _order.Enqueue(key);
        }
    }
}