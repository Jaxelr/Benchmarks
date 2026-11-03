# Tuple creation overhead

Im benchmarking was the overhead of creating a Tuple using the class vs struct approach.

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9818)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 3.42GHz), 1 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.403
  [Host]   : .NET 10.0.14 (10.0.14, 10.0.1426.52326), Arm64 RyuJIT armv8.0-a
  ShortRun : .NET 10.0.14 (10.0.14, 10.0.1426.52326), Arm64 RyuJIT armv8.0-a

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method     | item1 | item2                | Mean      | Error     | StdDev    | StdErr    | Min       | Max       | Op/s              | Ratio | Gen0   | Allocated | Alloc Ratio |
|----------- |------ |--------------------- |----------:|----------:|----------:|----------:|----------:|----------:|------------------:|------:|-------:|----------:|------------:|
| ValueTuple | 4     | Random Text          | 0.0016 ns | 0.0506 ns | 0.0028 ns | 0.0016 ns | 0.0000 ns | 0.0048 ns | 624,268,502,325.6 |  0.01 |      - |         - |          NA |
| TupleSruct | 4     | Random Text          | 0.1300 ns | 0.2388 ns | 0.0131 ns | 0.0076 ns | 0.1167 ns | 0.1429 ns |   7,694,544,092.6 |  1.01 |      - |         - |          NA |
| TupleClass | 4     | Random Text          | 3.8846 ns | 0.9057 ns | 0.0496 ns | 0.0287 ns | 3.8470 ns | 3.9409 ns |     257,425,076.6 | 30.10 | 0.0077 |      32 B |          NA |
|            |       |                      |           |           |           |           |           |           |                   |       |        |           |             |
| TupleSruct | 101   | XXXXXXXXXXXXXXXXXXXX | 0.0000 ns | 0.0000 ns | 0.0000 ns | 0.0000 ns | 0.0000 ns | 0.0000 ns |          Infinity |     ? |      - |         - |           ? |
| ValueTuple | 101   | XXXXXXXXXXXXXXXXXXXX | 0.0075 ns | 0.2357 ns | 0.0129 ns | 0.0075 ns | 0.0000 ns | 0.0224 ns | 134,083,644,355.6 |     ? |      - |         - |           ? |
| TupleClass | 101   | XXXXXXXXXXXXXXXXXXXX | 4.3852 ns | 9.5647 ns | 0.5243 ns | 0.3027 ns | 4.0241 ns | 4.9865 ns |     228,042,294.0 |     ? | 0.0077 |      32 B |           ? |
