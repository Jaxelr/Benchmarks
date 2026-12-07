# Sealed class benchmark performance

These benchmarks measure the performance of using sealed class vs open classes. Taken from [this article](https://code-maze.com/improve-performance-sealed-classes-dotnet/)

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10075)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 3.42GHz), 1 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.404
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method            | Mean      | Error     | StdDev    | StdErr    | Min       | Max       | Op/s             | Gen0   | Allocated |
|------------------ |----------:|----------:|----------:|----------:|----------:|----------:|-----------------:|-------:|----------:|
| Sealed_AddToArray | 2.9947 ns | 0.9792 ns | 0.0537 ns | 0.0310 ns | 2.9542 ns | 3.0556 ns |    333,926,086.4 | 0.0057 |      24 B |
| Open_AddToArray   | 4.1001 ns | 0.6800 ns | 0.0373 ns | 0.0215 ns | 4.0681 ns | 4.1410 ns |    243,895,828.4 | 0.0057 |      24 B |
|                   |           |           |           |           |           |           |                  |        |           |
| Sealed_Casting    | 0.0000 ns | 0.0000 ns | 0.0000 ns | 0.0000 ns | 0.0000 ns | 0.0000 ns |         Infinity |      - |         - |
| Open_Casting      | 0.3463 ns | 2.0088 ns | 0.1101 ns | 0.0636 ns | 0.2363 ns | 0.4565 ns |  2,887,858,067.5 |      - |         - |
|                   |           |           |           |           |           |           |                  |        |           |
| Sealed_IntMethod  | 0.0000 ns | 0.0000 ns | 0.0000 ns | 0.0000 ns | 0.0000 ns | 0.0000 ns |         Infinity |      - |         - |
| Open_IntMethod    | 0.0241 ns | 0.4045 ns | 0.0222 ns | 0.0128 ns | 0.0000 ns | 0.0436 ns | 41,472,158,203.7 |      - |         - |
|                   |           |           |           |           |           |           |                  |        |           |
| Sealed_ToString   | 0.5411 ns | 1.8707 ns | 0.1025 ns | 0.0592 ns | 0.4271 ns | 0.6256 ns |  1,847,997,642.8 |      - |         - |
| Open_ToString     | 0.9952 ns | 1.3385 ns | 0.0734 ns | 0.0424 ns | 0.9495 ns | 1.0798 ns |  1,004,870,417.3 |      - |         - |
|                   |           |           |           |           |           |           |                  |        |           |
| Sealed_VoidMethod | 0.0236 ns | 0.2771 ns | 0.0152 ns | 0.0088 ns | 0.0076 ns | 0.0378 ns | 42,416,022,838.0 |      - |         - |
| Open_VoidMethod   | 0.0270 ns | 0.6092 ns | 0.0334 ns | 0.0193 ns | 0.0000 ns | 0.0644 ns | 37,019,112,430.9 |      - |         - |
