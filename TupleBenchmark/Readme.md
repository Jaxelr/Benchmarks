# Tuple creation overhead

Im benchmarking was the overhead of creating a Tuple using the class vs struct approach.

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10075)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 3.42GHz), 1 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.404
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a

Job=ShortRun  IterationCount=3  LaunchCount=1
WarmupCount=3

```
| Method     | item1 | item2                | Mean      | Error      | StdDev    | StdErr    | Min       | Max       | Op/s              | Ratio  | Gen0   | Allocated | Alloc Ratio |
|----------- |------ |--------------------- |----------:|-----------:|----------:|----------:|----------:|----------:|------------------:|-------:|-------:|----------:|------------:|
| ValueTuple | 4     | Random Text          | 0.0786 ns |  1.0175 ns | 0.0558 ns | 0.0322 ns | 0.0393 ns | 0.1425 ns |  12,716,173,524.7 |   0.20 |      - |         - |          NA |
| TupleSruct | 4     | Random Text          | 0.6918 ns | 10.7578 ns | 0.5897 ns | 0.3404 ns | 0.2091 ns | 1.3491 ns |   1,445,431,952.4 |   1.72 |      - |         - |          NA |
| TupleClass | 4     | Random Text          | 3.6402 ns |  0.6575 ns | 0.0360 ns | 0.0208 ns | 3.6015 ns | 3.6728 ns |     274,713,014.7 |   9.05 | 0.0076 |      32 B |          NA |
|            |       |                      |           |            |           |           |           |           |                   |        |        |           |             |
| TupleSruct | 101   | XXXXXXXXXXXXXXXXXXXX | 0.0087 ns |  0.0664 ns | 0.0036 ns | 0.0021 ns | 0.0045 ns | 0.0113 ns | 114,964,113,150.2 |   1.18 |      - |         - |          NA |
| ValueTuple | 101   | XXXXXXXXXXXXXXXXXXXX | 0.0104 ns |  0.3300 ns | 0.0181 ns | 0.0104 ns | 0.0000 ns | 0.0313 ns |  95,754,672,120.4 |   1.41 |      - |         - |          NA |
| TupleClass | 101   | XXXXXXXXXXXXXXXXXXXX | 3.8352 ns |  0.8183 ns | 0.0449 ns | 0.0259 ns | 3.7843 ns | 3.8692 ns |     260,745,354.1 | 519.25 | 0.0077 |      32 B |          NA |
