# Append an element to an array

I needed to benchmark an addition of an element to an array using multiple scenarios [as described on this article](https://www.techiedelight.com/add-new-elements-array-csharp/).

```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 3.42GHz), 1 CPU, 12 logical and 12 physical cores
.NET SDK 10.0.404
  [Host]   : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a
  ShortRun : .NET 10.0.15 (10.0.15, 10.0.1526.53008), Arm64 RyuJIT armv8.0-a

Job=ShortRun  IterationCount=3  LaunchCount=1  
WarmupCount=3  

```
| Method       | array        | value | Mean       | Error        | StdDev    | StdErr    | Min        | Max        | Op/s        | Ratio | Gen0    | Gen1   | Allocated | Alloc Ratio |
|------------- |------------- |------ |-----------:|-------------:|----------:|----------:|-----------:|-----------:|------------:|------:|--------:|-------:|----------:|------------:|
| AppendCopyTo | Int32[1000]  | 4     |   197.3 ns |     48.27 ns |   2.65 ns |   1.53 ns |   195.1 ns |   200.3 ns | 5,067,884.3 |  0.28 |  0.9632 |      - |   3.94 KB |        1.00 |
| AppendConcat | Int32[1000]  | 4     |   245.8 ns |     45.09 ns |   2.47 ns |   1.43 ns |   244.2 ns |   248.7 ns | 4,067,811.5 |  0.35 |  0.9842 |      - |   4.02 KB |        1.02 |
| Append       | Int32[1000]  | 4     |   702.9 ns |    114.20 ns |   6.26 ns |   3.61 ns |   695.7 ns |   707.1 ns | 1,422,714.4 |  1.00 |  0.9632 |      - |   3.94 KB |        1.00 |
| AppendToList | Int32[1000]  | 4     |   704.7 ns |    134.96 ns |   7.40 ns |   4.27 ns |   697.5 ns |   712.3 ns | 1,419,143.8 |  1.00 |  3.8452 |      - |  15.73 KB |        4.00 |
| AppendConcat | Int32[10000] | 4     | 1,655.3 ns |    828.88 ns |  45.43 ns |  26.23 ns | 1,626.2 ns | 1,707.7 ns |   604,108.0 |  2.36 |  9.5234 |      - |  39.18 KB |        9.95 |
| AppendCopyTo | Int32[10000] | 4     | 2,071.4 ns |  1,522.35 ns |  83.45 ns |  48.18 ns | 1,984.0 ns | 2,150.2 ns |   482,763.3 |  2.95 |  9.5215 |      - |  39.09 KB |        9.93 |
| Append       | Int32[10000] | 4     | 5,230.9 ns |  4,638.65 ns | 254.26 ns | 146.80 ns | 5,059.6 ns | 5,523.0 ns |   191,171.8 |  7.44 |  9.5215 |      - |  39.09 KB |        9.93 |
| AppendToList | Int32[10000] | 4     | 5,467.0 ns |    867.25 ns |  47.54 ns |  27.45 ns | 5,421.1 ns | 5,516.0 ns |   182,916.4 |  7.78 | 37.9715 | 6.3248 | 156.36 KB |       39.71 |
|              |              |       |            |              |           |           |            |            |             |       |         |        |           |             |
| AppendCopyTo | Int32[1000]  | 101   |   188.5 ns |    115.41 ns |   6.33 ns |   3.65 ns |   181.9 ns |   194.6 ns | 5,306,425.3 |  0.33 |  0.9632 |      - |   3.94 KB |        1.00 |
| AppendConcat | Int32[1000]  | 101   |   214.7 ns |     32.01 ns |   1.75 ns |   1.01 ns |   213.0 ns |   216.5 ns | 4,657,540.1 |  0.38 |  0.9842 |      - |   4.02 KB |        1.02 |
| Append       | Int32[1000]  | 101   |   563.7 ns |     97.70 ns |   5.36 ns |   3.09 ns |   557.6 ns |   567.6 ns | 1,774,045.6 |  1.00 |  0.9632 |      - |   3.94 KB |        1.00 |
| AppendToList | Int32[1000]  | 101   |   729.4 ns |    148.94 ns |   8.16 ns |   4.71 ns |   720.2 ns |   735.9 ns | 1,370,974.9 |  1.29 |  3.8452 |      - |  15.73 KB |        4.00 |
| AppendCopyTo | Int32[10000] | 101   | 1,497.3 ns |    864.92 ns |  47.41 ns |  27.37 ns | 1,447.0 ns | 1,541.2 ns |   667,850.0 |  2.66 |  9.5234 |      - |  39.09 KB |        9.93 |
| AppendConcat | Int32[10000] | 101   | 2,038.8 ns |    572.71 ns |  31.39 ns |  18.12 ns | 2,006.8 ns | 2,069.6 ns |   490,494.5 |  3.62 |  9.5215 |      - |  39.18 KB |        9.95 |
| Append       | Int32[10000] | 101   | 5,019.0 ns | 10,142.04 ns | 555.92 ns | 320.96 ns | 4,689.2 ns | 5,660.8 ns |   199,244.5 |  8.90 |  9.5215 |      - |  39.09 KB |        9.93 |
| AppendToList | Int32[10000] | 101   | 6,128.0 ns |  8,485.49 ns | 465.12 ns | 268.54 ns | 5,853.5 ns | 6,665.0 ns |   163,186.5 | 10.87 | 37.9715 | 6.3248 | 156.36 KB |       39.71 |
