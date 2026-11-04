# Append an element to an array

I needed to benchmark an addition of an element to an array using multiple scenarios [as described on this article](https://www.techiedelight.com/add-new-elements-array-csharp/).

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9818)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 3.42GHz), 1 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.403
  [Host]   : .NET 10.0.14 (10.0.14, 10.0.1426.52326), Arm64 RyuJIT armv8.0-a
  ShortRun : .NET 10.0.14 (10.0.14, 10.0.1426.52326), Arm64 RyuJIT armv8.0-a

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method       | array        | value | Mean       | Error       | StdDev    | StdErr    | Min        | Max        | Op/s        | Ratio | Gen0    | Gen1   | Allocated | Alloc Ratio |
|------------- |------------- |------ |-----------:|------------:|----------:|----------:|-----------:|-----------:|------------:|------:|--------:|-------:|----------:|------------:|
| AppendCopyTo | Int32[1000]  | 4     |   169.0 ns |    31.94 ns |   1.75 ns |   1.01 ns |   167.0 ns |   170.1 ns | 5,916,222.3 |  0.33 |  0.9632 |      - |   3.94 KB |        1.00 |
| AppendConcat | Int32[1000]  | 4     |   197.0 ns |   234.72 ns |  12.87 ns |   7.43 ns |   188.9 ns |   211.8 ns | 5,076,388.4 |  0.38 |  0.9842 |      - |   4.02 KB |        1.02 |
| Append       | Int32[1000]  | 4     |   515.7 ns |    20.46 ns |   1.12 ns |   0.65 ns |   514.5 ns |   516.7 ns | 1,939,173.4 |  1.00 |  0.9632 |      - |   3.94 KB |        1.00 |
| AppendToList | Int32[1000]  | 4     |   642.1 ns |    38.37 ns |   2.10 ns |   1.21 ns |   639.7 ns |   643.9 ns | 1,557,510.6 |  1.25 |  3.8452 |      - |  15.73 KB |        4.00 |
| AppendConcat | Int32[10000] | 4     | 1,192.0 ns |   321.59 ns |  17.63 ns |  10.18 ns | 1,171.9 ns | 1,204.5 ns |   838,895.1 |  2.31 |  9.5215 |      - |  39.18 KB |        9.95 |
| AppendCopyTo | Int32[10000] | 4     | 1,405.5 ns |   787.49 ns |  43.16 ns |  24.92 ns | 1,361.9 ns | 1,448.2 ns |   711,473.1 |  2.73 |  9.5234 |      - |  39.09 KB |        9.93 |
| Append       | Int32[10000] | 4     | 3,894.1 ns | 1,314.02 ns |  72.03 ns |  41.58 ns | 3,844.0 ns | 3,976.6 ns |   256,801.1 |  7.55 |  9.5215 |      - |  39.09 KB |        9.93 |
| AppendToList | Int32[10000] | 4     | 4,846.2 ns |   373.79 ns |  20.49 ns |  11.83 ns | 4,823.6 ns | 4,863.6 ns |   206,349.0 |  9.40 | 37.9715 | 6.3248 | 156.36 KB |       39.71 |
|              |              |       |            |             |           |           |            |            |             |       |         |        |           |             |
| AppendCopyTo | Int32[1000]  | 101   |   175.3 ns |    35.57 ns |   1.95 ns |   1.13 ns |   173.2 ns |   177.1 ns | 5,703,591.4 |  0.33 |  0.9632 |      - |   3.94 KB |        1.00 |
| AppendConcat | Int32[1000]  | 101   |   193.2 ns |   152.16 ns |   8.34 ns |   4.82 ns |   184.1 ns |   200.4 ns | 5,177,236.4 |  0.36 |  0.9842 |      - |   4.02 KB |        1.02 |
| Append       | Int32[1000]  | 101   |   535.6 ns |   101.78 ns |   5.58 ns |   3.22 ns |   529.1 ns |   538.9 ns | 1,867,172.5 |  1.00 |  0.9632 |      - |   3.94 KB |        1.00 |
| AppendToList | Int32[1000]  | 101   |   635.5 ns |   215.44 ns |  11.81 ns |   6.82 ns |   622.0 ns |   643.7 ns | 1,573,532.8 |  1.19 |  3.8452 |      - |  15.73 KB |        4.00 |
| AppendConcat | Int32[10000] | 101   | 1,476.3 ns | 3,429.02 ns | 187.96 ns | 108.52 ns | 1,350.4 ns | 1,692.4 ns |   677,347.1 |  2.76 |  9.5215 |      - |  39.18 KB |        9.95 |
| AppendCopyTo | Int32[10000] | 101   | 1,747.7 ns |   708.78 ns |  38.85 ns |  22.43 ns | 1,711.1 ns | 1,788.5 ns |   572,172.9 |  3.26 |  9.5234 |      - |  39.09 KB |        9.93 |
| Append       | Int32[10000] | 101   | 4,274.0 ns |   747.82 ns |  40.99 ns |  23.67 ns | 4,229.9 ns | 4,310.8 ns |   233,970.3 |  7.98 |  9.5215 |      - |  39.09 KB |        9.93 |
| AppendToList | Int32[10000] | 101   | 4,973.4 ns | 1,693.22 ns |  92.81 ns |  53.58 ns | 4,914.2 ns | 5,080.4 ns |   201,069.9 |  9.29 | 37.9715 | 6.3248 | 156.36 KB |       39.71 |
