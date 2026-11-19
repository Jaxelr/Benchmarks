# For loops

Benchmark for custom loops [as described on this article](https://habr.com/en/post/575916/).

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 3.42GHz), 1 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.404
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                        | Increment | Iterations | Mean       | Error       | StdDev     | StdErr     | Min        | Max        | Op/s      | Ratio | Allocated | Alloc Ratio |
|------------------------------ |---------- |----------- |-----------:|------------:|-----------:|-----------:|-----------:|-----------:|----------:|------:|----------:|------------:|
| ForWithCustomIncrement        | 1         | 10000      |   3.063 μs |   1.5457 μs |  0.0847 μs |  0.0489 μs |   3.007 μs |   3.161 μs | 326,435.1 |  0.99 |         - |          NA |
| ForWithIncrementBy1           | 1         | 10000      |   3.082 μs |   1.8574 μs |  0.1018 μs |  0.0588 μs |   2.992 μs |   3.193 μs | 324,444.3 |  1.00 |         - |          NA |
| ForeachWithEnumerableRange    | 1         | 10000      |  21.426 μs |   5.5646 μs |  0.3050 μs |  0.1761 μs |  21.241 μs |  21.778 μs |  46,672.9 |  6.96 |      40 B |          NA |
| ForeachWithYieldReturn        | 1         | 10000      |  22.525 μs |   0.7512 μs |  0.0412 μs |  0.0238 μs |  22.478 μs |  22.553 μs |  44,395.4 |  7.31 |      56 B |          NA |
| ForeachWithRangeEnumerator    | 1         | 10000      |  26.781 μs |  13.6883 μs |  0.7503 μs |  0.4332 μs |  26.085 μs |  27.575 μs |  37,340.4 |  8.70 |         - |          NA |
| ForeachWithRangeEnumeratorRaw | 1         | 10000      |  28.613 μs |  12.6596 μs |  0.6939 μs |  0.4006 μs |  28.082 μs |  29.398 μs |  34,948.7 |  9.29 |         - |          NA |
|                               |           |            |            |             |            |            |            |            |           |       |           |             |
| ForWithIncrementBy1           | 1         | 100000     |  32.462 μs |  32.7336 μs |  1.7942 μs |  1.0359 μs |  31.079 μs |  34.489 μs |  30,805.7 |  1.00 |         - |          NA |
| ForWithCustomIncrement        | 1         | 100000     |  32.664 μs |  10.2504 μs |  0.5619 μs |  0.3244 μs |  32.158 μs |  33.268 μs |  30,614.7 |  1.01 |         - |          NA |
| ForeachWithYieldReturn        | 1         | 100000     | 236.645 μs |  48.7941 μs |  2.6746 μs |  1.5442 μs | 233.559 μs | 238.280 μs |   4,225.7 |  7.30 |      56 B |          NA |
| ForeachWithEnumerableRange    | 1         | 100000     | 246.238 μs |  59.2556 μs |  3.2480 μs |  1.8752 μs | 242.489 μs | 248.188 μs |   4,061.1 |  7.60 |      40 B |          NA |
| ForeachWithRangeEnumeratorRaw | 1         | 100000     | 248.087 μs |  26.3455 μs |  1.4441 μs |  0.8337 μs | 246.957 μs | 249.714 μs |   4,030.8 |  7.66 |         - |          NA |
| ForeachWithRangeEnumerator    | 1         | 100000     | 272.364 μs | 451.3781 μs | 24.7416 μs | 14.2845 μs | 246.991 μs | 296.422 μs |   3,671.6 |  8.41 |         - |          NA |
