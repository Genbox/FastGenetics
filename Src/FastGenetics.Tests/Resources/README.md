# Test vectors

Expected values from sources outside of this repository. No file here contains output of FastGenetics.

| File                | Kind                                                                                | Used by                                             |
|---------------------|-------------------------------------------------------------------------------------|-----------------------------------------------------|
| `random.json`       | Reference C code. The bounded draws are an independent model.                       | `XoshiroRandomTests`                                |
| `permutations.json` | Output of jMetal                                                                    | `CrossOverTests`                                    |
| `upstream.json`     | Output of pymoo and DEAP                                                            | `CrossOverTests`, `MutationTests`                   |
| `model.json`        | Independent model in exact fractions, written from the papers and the documentation | `CrossOverTests`, `MutationTests`, `SelectionTests` |

`SimulationTests` and the tests of the strategies also hold independent models and hand-computed values in C#. They need no file.

## Sources

| Source                                                                | Revision                                                                   | License       | Supplies                 |
|-----------------------------------------------------------------------|----------------------------------------------------------------------------|---------------|--------------------------|
| [splitmix64.c](https://prng.di.unimi.it/splitmix64.c)                 | SHA-256 `920282fcf60da413d5d823b4049b4962db16816de59d5cc63507d816f2938742` | Public domain | Seeds xoshiro            |
| [xoshiro256plusplus.c](https://prng.di.unimi.it/xoshiro256plusplus.c) | SHA-256 `c60fa97279fea9da87b0ffa047eccb6f85d66102ce559aaed8bb5a7217809919` | Public domain | xoshiro256++             |
| [jMetal](https://github.com/jMetal/jMetal)                            | `b16a6d5a8b6fa8f61a1d4a47d0e4e7f782d2536b`                                 | MIT           | PMX, cycle crossover     |
| [DEAP](https://github.com/DEAP/deap)                                  | `8a96fd3a75026f7b30e835f595a5199c75634ddf`                                 | LGPL-3.0      | Order crossover          |
| [pymoo](https://github.com/anyoptimization/pymoo)                     | `5678a93b7d7c7ac7919b067cd307cecc011f45f7`                                 | Apache-2.0    | SBX, polynomial mutation |

The files hold only numbers that these programs printed. Their code is not included.

## Differences by design

The expected values already account for these differences.

| Component            | Upstream                                               | FastGenetics                                                                      |
|----------------------|--------------------------------------------------------|-----------------------------------------------------------------------------------|
| Cycle crossover      | jMetal keeps one cycle and exchanges the rest          | Alternates over all cycles                                                        |
| PMX, order crossover | jMetal and DEAP copy the segment from the other parent | The first child keeps the segment of the first parent, so the parents are swapped |
