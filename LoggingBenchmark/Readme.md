# Logging benchmark

I'm measuring the difference between using different types of logging formats.

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10075)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 3.42GHz), 1 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.404
  [Host]  : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a
  LongRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a

Job=LongRun  InvocationCount=1  IterationCount=100  
LaunchCount=3  UnrollFactor=1  WarmupCount=15  

```
| Method                | Mean     | Error     | StdDev   | StdErr    | Min      | Max      | Op/s      | Allocated |
|---------------------- |---------:|----------:|---------:|----------:|---------:|---------:|----------:|----------:|
| LogInformationMessage | 3.051 μs | 0.3015 μs | 1.497 μs | 0.0906 μs | 1.200 μs | 10.10 μs | 327,731.1 |     216 B |
| LogInformationConst   | 4.489 μs | 0.4594 μs | 2.357 μs | 0.1382 μs | 1.700 μs | 13.60 μs | 222,766.6 |     184 B |
