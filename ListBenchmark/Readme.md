# List sample benchmarks

This is a benchmark test using different types of methods for a list of strings.

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 3.42GHz), 1 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.404
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a

Job=ShortRun  IterationCount=3  LaunchCount=1
WarmupCount=3

```
| Method                    | Size  | Mean        | Error        | StdDev      | StdErr      | Min         | Max         | Op/s        | Gen0    | Gen1    | Gen2    | Allocated |
|-------------------------- |------ |------------:|-------------:|------------:|------------:|------------:|------------:|------------:|--------:|--------:|--------:|----------:|
| PreprovisionListLargeItem | 100   |    249.5 ns |    118.38 ns |     6.49 ns |     3.75 ns |    242.4 ns |    255.2 ns | 4,008,468.7 |  0.2046 |       - |       - |     856 B |
| PreprovisionListSmallItem | 100   |    290.9 ns |    298.67 ns |    16.37 ns |     9.45 ns |    273.1 ns |    305.4 ns | 3,437,642.6 |  0.2046 |       - |       - |     856 B |
| AllocateListSmallItem     | 100   |    346.1 ns |     51.18 ns |     2.81 ns |     1.62 ns |    343.5 ns |    349.0 ns | 2,889,542.9 |  0.5240 |       - |       - |    2192 B |
| AllocateListLargeItem     | 100   |    368.5 ns |     92.82 ns |     5.09 ns |     2.94 ns |    364.7 ns |    374.3 ns | 2,713,401.9 |  0.5240 |       - |       - |    2192 B |
| PreprovisionListLargeItem | 10000 | 22,893.6 ns |  7,748.03 ns |   424.70 ns |   245.20 ns | 22,418.5 ns | 23,236.4 ns |    43,680.3 | 18.8599 |       - |       - |   80056 B |
| PreprovisionListSmallItem | 10000 | 23,878.4 ns |  8,923.85 ns |   489.15 ns |   282.41 ns | 23,330.9 ns | 24,272.3 ns |    41,878.8 | 18.8599 |       - |       - |   80056 B |
| AllocateListLargeItem     | 10000 | 68,060.9 ns | 56,657.06 ns | 3,105.56 ns | 1,793.00 ns | 64,489.5 ns | 70,127.0 ns |    14,692.7 | 41.6260 | 41.6260 | 41.6260 |  262470 B |
| AllocateListSmallItem     | 10000 | 82,502.4 ns | 38,395.47 ns | 2,104.59 ns | 1,215.08 ns | 81,092.8 ns | 84,921.6 ns |    12,120.9 | 41.6260 | 41.6260 | 41.6260 |  262470 B |
