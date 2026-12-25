#!/usr/bin/env dotnet
// The Builder actions of this repository. Run "dotnet Build.cs -- --help" for the actions and options.
// global.json pins Genbox.Sdk.Build, the SDK that references Builder.
#:sdk Genbox.Sdk.Build

return BuilderHost.Run(args,
[
    new Solution("FastGenetics.slnx",
        Package.Library("Genbox.FastGenetics")),
    new Test("FastGenetics.Tests"),
    new Benchmark("FastGenetics.Benchmarks")
]);
