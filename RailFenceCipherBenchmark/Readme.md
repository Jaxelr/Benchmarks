# Rail Fence Cipher

I benchmark multiple implementations of a Rail Fence Cipher.

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10075)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 3.42GHz), 1 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.404
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a

Job=ShortRun  IterationCount=3  LaunchCount=1
WarmupCount=3

```
| Method              | value                | Mean        | Error        | StdDev      | StdErr      | Min         | Max         | Op/s        | Gen0     | Gen1   | Allocated  |
|-------------------- |--------------------- |------------:|-------------:|------------:|------------:|------------:|------------:|------------:|---------:|-------:|-----------:|
| RailFenceLoopEncode | Rando(...)tween [39] |    452.5 ns |     94.58 ns |     5.18 ns |     2.99 ns |    449.3 ns |    458.4 ns | 2,210,127.6 |   0.7286 |      - |    2.98 KB |
| RailFenceLoopDecode | Rotgt(...)ekntn [39] |  1,719.3 ns |  2,297.15 ns |   125.91 ns |    72.70 ns |  1,627.5 ns |  1,862.8 ns |   581,630.9 |   1.5697 |      - |    6.41 KB |
| RailFenceLinqEncode | Rando(...)tween [39] |  1,773.7 ns |    290.78 ns |    15.94 ns |     9.20 ns |  1,757.6 ns |  1,789.5 ns |   563,793.2 |   1.5774 |      - |    6.45 KB |
| RailFenceLinqDecode | Rotgt(...)ekntn [39] |  2,746.0 ns |  1,293.48 ns |    70.90 ns |    40.93 ns |  2,664.3 ns |  2,791.2 ns |   364,167.4 |   1.9073 |      - |     7.8 KB |
| RailFenceLoopEncode | ****(...)**** [500]  |  4,036.5 ns |    408.58 ns |    22.40 ns |    12.93 ns |  4,018.2 ns |  4,061.5 ns |   247,736.9 |   9.0179 |      - |   36.84 KB |
| RailFenceLoopEncode | ****(...)**** [1000] |  8,793.9 ns |    669.91 ns |    36.72 ns |    21.20 ns |  8,761.0 ns |  8,833.5 ns |   113,715.4 |  22.0032 |      - |   89.89 KB |
| RailFenceLinqEncode | ****(...)**** [500]  |  9,010.4 ns |  5,602.68 ns |   307.10 ns |   177.31 ns |  8,783.5 ns |  9,359.9 ns |   110,982.5 |   5.9967 |      - |   24.49 KB |
| RailFenceLinqEncode | ****(...)**** [1000] | 15,442.1 ns |  2,430.07 ns |   133.20 ns |    76.90 ns | 15,288.5 ns | 15,525.8 ns |    64,758.1 |   9.9487 | 0.0610 |   40.67 KB |
| RailFenceLinqDecode | ****(...)**** [500]  | 20,313.5 ns |  4,507.42 ns |   247.07 ns |   142.64 ns | 20,122.8 ns | 20,592.6 ns |    49,228.2 |   8.3313 |      - |   34.13 KB |
| RailFenceLoopDecode | ****(...)**** [500]  | 30,319.9 ns | 40,424.42 ns | 2,215.80 ns | 1,279.29 ns | 28,699.6 ns | 32,844.9 ns |    32,981.6 |  76.2329 |      - |  311.39 KB |
| RailFenceLinqDecode | ****(...)**** [1000] | 39,743.6 ns |    867.74 ns |    47.56 ns |    27.46 ns | 39,700.5 ns | 39,794.6 ns |    25,161.3 |  14.4653 | 0.0610 |    59.2 KB |
| RailFenceLoopDecode | ****(...)**** [1000] | 74,601.4 ns | 11,088.80 ns |   607.81 ns |   350.92 ns | 74,147.9 ns | 75,292.1 ns |    13,404.6 | 279.9072 |      - | 1143.41 KB |
