# HttpRequestBody benchmark

Measuring whats the best way to read the request body as a huge chunk of bytes

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9818)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 3.42GHz), 1 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.403
  [Host]  : .NET 10.0.14 (10.0.14, 10.0.1426.52326), Arm64 RyuJIT armv8.0-a
  LongRun : .NET 10.0.14 (10.0.14, 10.0.1426.52326), Arm64 RyuJIT armv8.0-a

Job=LongRun  IterationCount=100  LaunchCount=3  
WarmupCount=15  

```
| Method                     | Mean      | Error    | StdDev    | StdErr   | Min       | Max       | Op/s         | Gen0   | Allocated |
|--------------------------- |----------:|---------:|----------:|---------:|----------:|----------:|-------------:|-------:|----------:|
| GetRequestBodyCopy         |  25.76 ns | 0.211 ns |  1.049 ns | 0.063 ns |  23.16 ns |  29.46 ns | 38,818,414.5 | 0.0325 |     136 B |
| GetRequestBodyRent         |  30.59 ns | 0.143 ns |  0.740 ns | 0.043 ns |  28.58 ns |  33.60 ns | 32,685,543.8 | 0.0325 |     136 B |
| RunMultipleThreadsBodyCopy | 168.02 ns | 1.718 ns |  8.879 ns | 0.517 ns | 151.53 ns | 200.49 ns |  5,951,830.7 | 0.1471 |     616 B |
| RunMultipleThreadsBodyRent | 207.58 ns | 6.070 ns | 31.039 ns | 1.826 ns | 175.10 ns | 264.18 ns |  4,817,394.0 | 0.1471 |     616 B |
