# For loops

Benchmark for custom loops [as described on this article](https://habr.com/en/post/575916/).

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9818)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 3.42GHz), 1 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.403
  [Host]   : .NET 10.0.14 (10.0.14, 10.0.1426.52326), Arm64 RyuJIT armv8.0-a
  ShortRun : .NET 10.0.14 (10.0.14, 10.0.1426.52326), Arm64 RyuJIT armv8.0-a

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                        | Increment | Iterations | Mean       | Error       | StdDev     | StdErr    | Min        | Max        | Op/s      | Ratio | Allocated | Alloc Ratio |
|------------------------------ |---------- |----------- |-----------:|------------:|-----------:|----------:|-----------:|-----------:|----------:|------:|----------:|------------:|
| ForWithIncrementBy1           | 1         | 10000      |   2.650 μs |   0.5946 μs |  0.0326 μs | 0.0188 μs |   2.621 μs |   2.685 μs | 377,423.3 |  1.00 |         - |          NA |
| ForWithCustomIncrement        | 1         | 10000      |   3.244 μs |   2.2372 μs |  0.1226 μs | 0.0708 μs |   3.115 μs |   3.359 μs | 308,274.7 |  1.22 |         - |          NA |
| ForeachWithEnumerableRange    | 1         | 10000      |  21.709 μs |   3.6942 μs |  0.2025 μs | 0.1169 μs |  21.476 μs |  21.837 μs |  46,063.9 |  8.19 |      40 B |          NA |
| ForeachWithYieldReturn        | 1         | 10000      |  22.450 μs |   3.4646 μs |  0.1899 μs | 0.1096 μs |  22.265 μs |  22.645 μs |  44,542.8 |  8.47 |      56 B |          NA |
| ForeachWithRangeEnumerator    | 1         | 10000      |  25.080 μs |  15.9404 μs |  0.8737 μs | 0.5045 μs |  24.560 μs |  26.089 μs |  39,872.6 |  9.47 |         - |          NA |
| ForeachWithRangeEnumeratorRaw | 1         | 10000      |  27.338 μs |  35.0113 μs |  1.9191 μs | 1.1080 μs |  26.083 μs |  29.547 μs |  36,579.4 | 10.32 |         - |          NA |
|                               |           |            |            |             |            |           |            |            |           |       |           |             |
| ForWithCustomIncrement        | 1         | 100000     |  29.989 μs |   1.6307 μs |  0.0894 μs | 0.0516 μs |  29.932 μs |  30.092 μs |  33,345.2 |  0.91 |         - |          NA |
| ForWithIncrementBy1           | 1         | 100000     |  33.010 μs |  14.0303 μs |  0.7690 μs | 0.4440 μs |  32.460 μs |  33.889 μs |  30,293.6 |  1.00 |         - |          NA |
| ForeachWithEnumerableRange    | 1         | 100000     | 223.131 μs | 301.8000 μs | 16.5427 μs | 9.5509 μs | 212.023 μs | 242.143 μs |   4,481.7 |  6.76 |      40 B |          NA |
| ForeachWithYieldReturn        | 1         | 100000     | 251.298 μs | 169.2376 μs |  9.2765 μs | 5.3558 μs | 241.943 μs | 260.494 μs |   3,979.3 |  7.62 |      56 B |          NA |
| ForeachWithRangeEnumeratorRaw | 1         | 100000     | 280.315 μs |  91.8091 μs |  5.0324 μs | 2.9054 μs | 274.568 μs | 283.929 μs |   3,567.4 |  8.49 |         - |          NA |
| ForeachWithRangeEnumerator    | 1         | 100000     | 282.539 μs |  69.2557 μs |  3.7961 μs | 2.1917 μs | 279.081 μs | 286.601 μs |   3,539.3 |  8.56 |         - |          NA |
