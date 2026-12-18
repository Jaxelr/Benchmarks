# Round Robin counter benchmarks

This is a benchmark counter for the round robin counts we use to select instance of components

```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10253)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 2.98GHz), 1 CPU, 12 logical and 12 physical cores
Memory: 31.56 GB Total, 4.17 GB Available
.NET SDK 11.0.101
  [Host]  : .NET 11.0.1 (11.0.1, 11.0.126.57004), Arm64 RyuJIT armv8.0-a
  LongRun : .NET 11.0.1 (11.0.1, 11.0.126.57004), Arm64 RyuJIT armv8.0-a

Job=LongRun  IterationCount=100  LaunchCount=3  
WarmupCount=15  

```
| Method               | Mean     | Error     | StdDev    | StdErr    | Min      | Max       | Op/s          | Exceptions | Allocated |
|--------------------- |---------:|----------:|----------:|----------:|---------:|----------:|--------------:|-----------:|----------:|
| Increment            | 2.263 ns | 0.0279 ns | 0.1377 ns | 0.0084 ns | 2.006 ns |  2.657 ns | 441,924,530.7 |          - |         - |
| IncrementInterlocked | 9.584 ns | 0.0806 ns | 0.4086 ns | 0.0242 ns | 8.418 ns | 11.024 ns | 104,340,198.7 |          - |         - |
