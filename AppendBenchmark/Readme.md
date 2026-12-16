# Append an element to an array

I needed to benchmark an addition of an element to an array using multiple scenarios [as described on this article](https://www.techiedelight.com/add-new-elements-array-csharp/).

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10253)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 3.42GHz), 1 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.405
  [Host]   : .NET 10.0.16 (10.0.16, 10.0.1626.57010), Arm64 RyuJIT armv8.0-a
  ShortRun : .NET 10.0.16 (10.0.16, 10.0.1626.57010), Arm64 RyuJIT armv8.0-a

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method       | array        | value | Mean       | Error       | StdDev    | StdErr    | Min        | Max        | Op/s        | Ratio | Gen0    | Gen1   | Allocated | Alloc Ratio |
|------------- |------------- |------ |-----------:|------------:|----------:|----------:|-----------:|-----------:|------------:|------:|--------:|-------:|----------:|------------:|
| AppendCopyTo | Int32[1000]  | 4     |   166.7 ns |   278.01 ns |  15.24 ns |   8.80 ns |   152.3 ns |   182.6 ns | 6,000,267.8 |  0.33 |  0.9632 |      - |   3.94 KB |        1.00 |
| AppendConcat | Int32[1000]  | 4     |   192.4 ns |   291.90 ns |  16.00 ns |   9.24 ns |   175.8 ns |   207.7 ns | 5,196,936.5 |  0.38 |  0.9842 |      - |   4.02 KB |        1.02 |
| Append       | Int32[1000]  | 4     |   503.3 ns |   792.19 ns |  43.42 ns |  25.07 ns |   473.8 ns |   553.2 ns | 1,986,857.4 |  1.00 |  0.9632 |      - |   3.94 KB |        1.00 |
| AppendToList | Int32[1000]  | 4     |   670.3 ns |   224.25 ns |  12.29 ns |   7.10 ns |   660.3 ns |   684.0 ns | 1,491,837.0 |  1.34 |  3.8452 |      - |  15.73 KB |        4.00 |
| AppendConcat | Int32[10000] | 4     | 1,313.0 ns | 1,448.87 ns |  79.42 ns |  45.85 ns | 1,259.6 ns | 1,404.3 ns |   761,599.7 |  2.62 |  9.5234 |      - |  39.18 KB |        9.95 |
| AppendCopyTo | Int32[10000] | 4     | 1,363.7 ns |   361.91 ns |  19.84 ns |  11.45 ns | 1,341.4 ns | 1,379.4 ns |   733,323.6 |  2.72 |  9.5234 |      - |  39.09 KB |        9.93 |
| Append       | Int32[10000] | 4     | 3,551.8 ns |   188.46 ns |  10.33 ns |   5.96 ns | 3,542.4 ns | 3,562.9 ns |   281,547.1 |  7.09 |  9.5215 |      - |  39.09 KB |        9.93 |
| AppendToList | Int32[10000] | 4     | 5,293.8 ns | 1,202.44 ns |  65.91 ns |  38.05 ns | 5,218.3 ns | 5,340.1 ns |   188,900.6 | 10.57 | 37.9715 | 6.3248 | 156.36 KB |       39.71 |
|              |              |       |            |             |           |           |            |            |             |       |         |        |           |             |
| AppendCopyTo | Int32[1000]  | 101   |   174.8 ns |    84.77 ns |   4.65 ns |   2.68 ns |   169.6 ns |   178.5 ns | 5,720,828.5 |  0.35 |  0.9632 |      - |   3.94 KB |        1.00 |
| AppendConcat | Int32[1000]  | 101   |   182.9 ns |   157.39 ns |   8.63 ns |   4.98 ns |   173.6 ns |   190.7 ns | 5,468,934.9 |  0.37 |  0.9842 |      - |   4.02 KB |        1.02 |
| Append       | Int32[1000]  | 101   |   502.3 ns |   634.97 ns |  34.80 ns |  20.09 ns |   462.7 ns |   528.1 ns | 1,991,031.0 |  1.00 |  0.9632 |      - |   3.94 KB |        1.00 |
| AppendToList | Int32[1000]  | 101   |   538.6 ns |   216.90 ns |  11.89 ns |   6.86 ns |   531.6 ns |   552.3 ns | 1,856,652.4 |  1.08 |  3.8452 |      - |  15.73 KB |        4.00 |
| AppendConcat | Int32[10000] | 101   | 1,527.5 ns | 2,933.00 ns | 160.77 ns |  92.82 ns | 1,386.6 ns | 1,702.6 ns |   654,663.2 |  3.05 |  9.5215 |      - |  39.18 KB |        9.95 |
| AppendCopyTo | Int32[10000] | 101   | 1,810.7 ns |   679.23 ns |  37.23 ns |  21.50 ns | 1,770.1 ns | 1,843.3 ns |   552,282.8 |  3.62 |  9.5234 |      - |  39.09 KB |        9.93 |
| Append       | Int32[10000] | 101   | 3,972.4 ns | 4,947.59 ns | 271.19 ns | 156.57 ns | 3,813.1 ns | 4,285.5 ns |   251,736.5 |  7.94 |  9.5215 |      - |  39.09 KB |        9.93 |
| AppendToList | Int32[10000] | 101   | 4,926.4 ns | 1,572.21 ns |  86.18 ns |  49.75 ns | 4,854.2 ns | 5,021.8 ns |   202,988.1 |  9.84 | 37.9715 | 2.5024 | 156.36 KB |       39.71 |
