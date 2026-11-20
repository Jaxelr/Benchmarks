# HttpRequestBody benchmark

Measuring whats the best way to read the request body as a huge chunk of bytes

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 3.42GHz), 1 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.404
  [Host]  : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a
  LongRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a

Job=LongRun  IterationCount=100  LaunchCount=3  
WarmupCount=15  

```
| Method                     | Mean      | Error    | StdDev    | StdErr   | Min       | Max       | Op/s         | Gen0   | Allocated |
|--------------------------- |----------:|---------:|----------:|---------:|----------:|----------:|-------------:|-------:|----------:|
| GetRequestBodyCopy         |  26.43 ns | 0.240 ns |  1.249 ns | 0.072 ns |  22.60 ns |  29.54 ns | 37,831,473.2 | 0.0325 |     136 B |
| GetRequestBodyRent         |  34.01 ns | 0.513 ns |  2.632 ns | 0.154 ns |  29.28 ns |  41.53 ns | 29,399,873.5 | 0.0325 |     136 B |
| RunMultipleThreadsBodyCopy | 187.33 ns | 4.170 ns | 21.212 ns | 1.254 ns | 150.10 ns | 241.56 ns |  5,338,174.2 | 0.1471 |     616 B |
| RunMultipleThreadsBodyRent | 190.52 ns | 2.087 ns | 10.443 ns | 0.627 ns | 178.03 ns | 225.28 ns |  5,248,765.7 | 0.1471 |     616 B |
