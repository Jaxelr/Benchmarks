# Linq sample benchmarks

This is a benchmark test using different types of methods for a list of integers.

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9818)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 3.42GHz), 1 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.404
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method      | list                 | value | Mean         | Error       | StdDev    | StdErr    | Min          | Max          | Op/s        | Gen0   | Allocated |
|------------ |--------------------- |------ |-------------:|------------:|----------:|----------:|-------------:|-------------:|------------:|-------:|----------:|
| AnyUsage    | Syste(...)nt32] [52] | 100   |     214.6 ns |    27.45 ns |   1.50 ns |   0.87 ns |     212.9 ns |     215.6 ns | 4,659,388.0 | 0.0153 |      64 B |
| FirstUsage  | Syste(...)nt32] [52] | 100   |     215.7 ns |    17.62 ns |   0.97 ns |   0.56 ns |     214.7 ns |     216.7 ns | 4,635,889.5 | 0.0153 |      64 B |
| AnyUsage    | Syste(...)nt32] [52] | 1000  |   2,163.2 ns |    53.58 ns |   2.94 ns |   1.70 ns |   2,160.0 ns |   2,165.9 ns |   462,287.4 | 0.0153 |      64 B |
| FirstUsage  | Syste(...)nt32] [52] | 1000  |   2,166.6 ns |    37.24 ns |   2.04 ns |   1.18 ns |   2,165.0 ns |   2,168.9 ns |   461,546.7 | 0.0153 |      64 B |
| CountUsage  | Syste(...)nt32] [52] | 100   |   2,172.7 ns |    69.64 ns |   3.82 ns |   2.20 ns |   2,169.6 ns |   2,177.0 ns |   460,247.5 | 0.0153 |      64 B |
| SingleUsage | Syste(...)nt32] [52] | 100   |   2,176.0 ns |     7.78 ns |   0.43 ns |   0.25 ns |   2,175.6 ns |   2,176.4 ns |   459,555.1 | 0.0305 |     128 B |
| WhereUsage  | Syste(...)nt32] [52] | 100   |   2,183.7 ns |    47.85 ns |   2.62 ns |   1.51 ns |   2,180.7 ns |   2,185.3 ns |   457,940.4 | 0.0591 |     248 B |
| WhereUsage  | Syste(...)nt32] [52] | 1000  |  21,250.6 ns |   106.79 ns |   5.85 ns |   3.38 ns |  21,244.5 ns |  21,256.2 ns |    47,057.6 | 0.0305 |     248 B |
| CountUsage  | Syste(...)nt32] [52] | 1000  |  21,333.8 ns |   273.38 ns |  14.98 ns |   8.65 ns |  21,316.9 ns |  21,345.6 ns |    46,874.0 |      - |      64 B |
| AnyUsage    | Syste(...)nt32] [52] | 10000 |  21,335.2 ns |   363.05 ns |  19.90 ns |  11.49 ns |  21,322.1 ns |  21,358.1 ns |    46,870.9 |      - |      64 B |
| FirstUsage  | Syste(...)nt32] [52] | 10000 |  21,349.3 ns |   152.69 ns |   8.37 ns |   4.83 ns |  21,340.7 ns |  21,357.4 ns |    46,840.0 |      - |      64 B |
| SingleUsage | Syste(...)nt32] [52] | 1000  |  21,859.4 ns |   791.21 ns |  43.37 ns |  25.04 ns |  21,829.1 ns |  21,909.1 ns |    45,746.9 | 0.0305 |     128 B |
| SingleUsage | Syste(...)nt32] [52] | 10000 | 212,419.2 ns | 6,781.05 ns | 371.69 ns | 214.60 ns | 212,187.9 ns | 212,847.9 ns |     4,707.7 |      - |     128 B |
| CountUsage  | Syste(...)nt32] [52] | 10000 | 212,899.0 ns |   872.80 ns |  47.84 ns |  27.62 ns | 212,848.3 ns | 212,943.4 ns |     4,697.1 |      - |      64 B |
| WhereUsage  | Syste(...)nt32] [52] | 10000 | 213,370.5 ns | 2,762.60 ns | 151.43 ns |  87.43 ns | 213,246.9 ns | 213,539.4 ns |     4,686.7 |      - |     248 B |
