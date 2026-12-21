# Csv sample benchmarks

This is a benchmark run displaying how much time it would take to generate a csv using sample list data on multiple sizes.

```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10253)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 2.98GHz), 1 CPU, 12 logical and 12 physical cores
Memory: 31.56 GB Total, 13.58 GB Available
.NET SDK 11.0.101
  [Host]   : .NET 11.0.1 (11.0.1, 11.0.126.57004), Arm64 RyuJIT armv8.0-a
  ShortRun : .NET 11.0.1 (11.0.1, 11.0.126.57004), Arm64 RyuJIT armv8.0-a

Job=ShortRun  InvocationCount=1  IterationCount=3  
LaunchCount=1  UnrollFactor=1  WarmupCount=3  

```
| Method      | examples             | Mean         | Error       | StdDev     | StdErr     | Min          | Max          | Op/s    | Gen0        | Gen1      | Gen2      | Allocated  |
|------------ |--------------------- |-------------:|------------:|-----------:|-----------:|-------------:|-------------:|--------:|------------:|----------:|----------:|-----------:|
| GenerateCsv | Syste(...)mple] [55] |     38.54 ms |    29.36 ms |   1.609 ms |   0.929 ms |     36.86 ms |     40.07 ms | 25.9479 |   6000.0000 |         - |         - |   24.31 MB |
| GenerateCsv | Syste(...)mple] [55] |  3,534.26 ms | 2,764.14 ms | 151.512 ms |  87.475 ms |  3,359.31 ms |  3,622.81 ms |  0.2829 | 429000.0000 |         - |         - | 2388.47 MB |
| GenerateCsv | Syste(...)mple] [55] | 12,569.28 ms | 7,729.68 ms | 423.690 ms | 244.618 ms | 12,091.53 ms | 12,899.43 ms |  0.0796 | 432000.0000 | 3000.0000 | 1000.0000 |  9545.3 MB |
