# Replace a set of characters from a string

This is a benchmark test using the different replace methods for a string.

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10075)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 3.42GHz), 1 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.404
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a

Job=ShortRun  IterationCount=3  LaunchCount=1
WarmupCount=3

```
| Method               | value                | Mean         | Error        | StdDev    | StdErr    | Min          | Max          | Op/s         | Gen0   | Allocated |
|--------------------- |--------------------- |-------------:|-------------:|----------:|----------:|-------------:|-------------:|-------------:|-------:|----------:|
| ReplaceString        | Rando(...)tween [39] |     68.57 ns |     4.942 ns |  0.271 ns |  0.156 ns |     68.27 ns |     68.78 ns | 14,582,614.2 | 0.0229 |      96 B |
| ReplaceRegexBuilder  | Rando(...)tween [39] |    104.11 ns |    77.816 ns |  4.265 ns |  2.463 ns |    101.43 ns |    109.03 ns |  9,605,265.2 |      - |         - |
| ReplaceStringBuilder | Rando(...)tween [39] |    118.17 ns |    30.732 ns |  1.685 ns |  0.973 ns |    116.35 ns |    119.68 ns |  8,462,730.2 | 0.0591 |     248 B |
| ReplaceRegexBuilder  | ****(...)**** [500]  |    138.37 ns |    42.555 ns |  2.333 ns |  1.347 ns |    135.81 ns |    140.38 ns |  7,227,168.3 |      - |         - |
| ReplaceRegexBuilder  | ****(...)**** [1000] |    178.26 ns |    83.550 ns |  4.580 ns |  2.644 ns |    173.23 ns |    182.18 ns |  5,609,756.9 |      - |         - |
| ReplaceString        | ****(...)**** [500]  |  5,545.59 ns | 1,191.734 ns | 65.323 ns | 37.714 ns |  5,489.67 ns |  5,617.39 ns |    180,323.3 |      - |      24 B |
| ReplaceStringBuilder | ****(...)**** [500]  |  6,563.58 ns |   282.132 ns | 15.465 ns |  8.929 ns |  6,547.20 ns |  6,577.93 ns |    152,355.8 | 0.2518 |    1072 B |
| ReplaceString        | ****(...)**** [1000] | 10,976.90 ns | 1,534.572 ns | 84.115 ns | 48.564 ns | 10,905.71 ns | 11,069.71 ns |     91,100.4 |      - |      24 B |
| ReplaceStringBuilder | ****(...)**** [1000] | 12,966.38 ns |   887.394 ns | 48.641 ns | 28.083 ns | 12,920.68 ns | 13,017.51 ns |     77,122.6 | 0.4883 |    2072 B |
