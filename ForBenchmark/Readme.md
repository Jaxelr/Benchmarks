# For loops

Benchmark for custom loops [as described on this article](https://habr.com/en/post/575916/).

```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10253)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 2.98GHz), 1 CPU, 12 logical and 12 physical cores
Memory: 31.56 GB Total, 16.55 GB Available
.NET SDK 11.0.101
  [Host]   : .NET 11.0.1 (11.0.1, 11.0.126.57004), Arm64 RyuJIT armv8.0-a
  ShortRun : .NET 11.0.1 (11.0.1, 11.0.126.57004), Arm64 RyuJIT armv8.0-a

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method                        | Increment | Iterations | Mean       | Error       | StdDev    | StdErr    | Min        | Max        | Op/s      | Ratio | Allocated | Alloc Ratio |
|------------------------------ |---------- |----------- |-----------:|------------:|----------:|----------:|-----------:|-----------:|----------:|------:|----------:|------------:|
| ForWithIncrementBy1           | 1         | 10000      |   2.784 μs |   0.9321 μs | 0.0511 μs | 0.0295 μs |   2.750 μs |   2.843 μs | 359,162.2 |  1.00 |         - |          NA |
| ForWithCustomIncrement        | 1         | 10000      |   2.954 μs |   0.1085 μs | 0.0059 μs | 0.0034 μs |   2.948 μs |   2.960 μs | 338,550.6 |  1.06 |         - |          NA |
| ForeachWithEnumerableRange    | 1         | 10000      |  19.639 μs |   4.6950 μs | 0.2573 μs | 0.1486 μs |  19.478 μs |  19.936 μs |  50,918.5 |  7.06 |      40 B |          NA |
| ForeachWithYieldReturn        | 1         | 10000      |  20.896 μs |   7.8225 μs | 0.4288 μs | 0.2476 μs |  20.526 μs |  21.366 μs |  47,854.9 |  7.51 |      56 B |          NA |
| ForeachWithRangeEnumerator    | 1         | 10000      |  21.530 μs |   9.6930 μs | 0.5313 μs | 0.3067 μs |  21.155 μs |  22.138 μs |  46,445.9 |  7.73 |         - |          NA |
| ForeachWithRangeEnumeratorRaw | 1         | 10000      |  22.654 μs |  21.0478 μs | 1.1537 μs | 0.6661 μs |  21.489 μs |  23.796 μs |  44,143.1 |  8.14 |         - |          NA |
|                               |           |            |            |             |           |           |            |            |           |       |           |             |
| ForWithIncrementBy1           | 1         | 100000     |  25.814 μs |   4.6270 μs | 0.2536 μs | 0.1464 μs |  25.545 μs |  26.049 μs |  38,738.2 |  1.00 |         - |          NA |
| ForWithCustomIncrement        | 1         | 100000     |  26.447 μs |  13.1521 μs | 0.7209 μs | 0.4162 μs |  25.615 μs |  26.891 μs |  37,812.0 |  1.02 |         - |          NA |
| ForeachWithEnumerableRange    | 1         | 100000     | 190.474 μs |  73.6410 μs | 4.0365 μs | 2.3305 μs | 186.186 μs | 194.200 μs |   5,250.1 |  7.38 |      40 B |          NA |
| ForeachWithRangeEnumerator    | 1         | 100000     | 217.762 μs |  23.6827 μs | 1.2981 μs | 0.7495 μs | 216.340 μs | 218.883 μs |   4,592.2 |  8.44 |         - |          NA |
| ForeachWithYieldReturn        | 1         | 100000     | 225.178 μs | 180.6514 μs | 9.9021 μs | 5.7170 μs | 218.545 μs | 236.560 μs |   4,440.9 |  8.72 |      56 B |          NA |
| ForeachWithRangeEnumeratorRaw | 1         | 100000     | 242.000 μs |   8.3341 μs | 0.4568 μs | 0.2637 μs | 241.736 μs | 242.527 μs |   4,132.2 |  9.38 |         - |          NA |
