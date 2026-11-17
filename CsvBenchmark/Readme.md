# Csv sample benchmarks

This is a benchmark run displaying how much time it would take to generate a csv using sample list data on multiple sizes.

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 3.42GHz), 1 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.404
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a

Job=ShortRun  InvocationCount=1  IterationCount=3  
LaunchCount=1  UnrollFactor=1  WarmupCount=3  

```
| Method      | examples             | Mean         | Error       | StdDev     | StdErr     | Min          | Max          | Op/s    | Gen0        | Gen1      | Gen2      | Allocated  |
|------------ |--------------------- |-------------:|------------:|-----------:|-----------:|-------------:|-------------:|--------:|------------:|----------:|----------:|-----------:|
| GenerateCsv | Syste(...)mple] [55] |     18.65 ms |    12.20 ms |   0.669 ms |   0.386 ms |     17.95 ms |     19.29 ms | 53.6330 |   6000.0000 |         - |         - |   24.31 MB |
| GenerateCsv | Syste(...)mple] [55] |  2,903.28 ms | 2,208.01 ms | 121.028 ms |  69.876 ms |  2,779.77 ms |  3,021.66 ms |  0.3444 | 431000.0000 | 2000.0000 | 1000.0000 | 2388.48 MB |
| GenerateCsv | Syste(...)mple] [55] | 10,676.09 ms | 8,061.52 ms | 441.879 ms | 255.119 ms | 10,173.18 ms | 11,002.16 ms |  0.0937 | 432000.0000 | 3000.0000 | 1000.0000 |  9545.3 MB |
