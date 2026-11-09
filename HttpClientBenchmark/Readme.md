# HttpClient benchmark

I'm measuring how costly is the creation of an Http Client per request vs statics or http client factory.

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9818)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 3.42GHz), 1 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.403
  [Host]    : .NET 10.0.14 (10.0.14, 10.0.1426.52326), Arm64 RyuJIT armv8.0-a
  MediumRun : .NET 10.0.14 (10.0.14, 10.0.1426.52326), Arm64 RyuJIT armv8.0-a

Job=MediumRun  IterationCount=15  LaunchCount=2  
WarmupCount=10  

```
| Method            | Mean     | Error    | StdDev   | StdErr  | Min      | Max      | Op/s  | Allocated |
|------------------ |---------:|---------:|---------:|--------:|---------:|---------:|------:|----------:|
| HttpClientFactory | 282.7 ms | 18.11 ms | 26.55 ms | 4.93 ms | 251.6 ms | 350.3 ms | 3.537 | 127.82 KB |
| StaticHttpClient  | 295.0 ms | 16.58 ms | 24.81 ms | 4.53 ms | 246.3 ms | 339.2 ms | 3.390 |  176.6 KB |
| EachHttpClient    | 539.3 ms | 28.84 ms | 41.36 ms | 7.82 ms | 487.4 ms | 670.4 ms | 1.854 | 270.05 KB |
