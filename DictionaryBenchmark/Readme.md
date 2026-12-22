# Dictionary benchmark

This is a benchmark performing operations to the different types of dictionaries in dotnet.

```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10253)
Snapdragon X 12-core X1E80100 3.40 GHz (Max: 2.98GHz), 1 CPU, 12 logical and 12 physical cores
Memory: 31.56 GB Total, 4.99 GB Available
.NET SDK 11.0.101
  [Host]  : .NET 11.0.1 (11.0.1, 11.0.126.57004), Arm64 RyuJIT armv8.0-a
  LongRun : .NET 11.0.1 (11.0.1, 11.0.126.57004), Arm64 RyuJIT armv8.0-a

Job=LongRun  InvocationCount=1  IterationCount=100  
LaunchCount=3  UnrollFactor=1  WarmupCount=15  

```
| Method                    | Items | Mean           | Error         | StdDev          | StdErr       | Min               | Max             | Op/s        | Ratio | Gen0      | Allocated  | Alloc Ratio |
|-------------------------- |------ |---------------:|--------------:|----------------:|-------------:|------------------:|----------------:|------------:|------:|----------:|-----------:|------------:|
| AddPlainDictionary        | 100   |     6,088.9 ns |     171.42 ns |       887.30 ns |     51.57 ns |     5,000.0000 ns |      8,500.0 ns |   164,234.6 |  1.00 |         - |    16248 B |        1.00 |
| AddReadOnlyDictionary     | 100   |     6,472.9 ns |     168.08 ns |       841.04 ns |     50.53 ns |     5,000.0000 ns |      9,000.0 ns |   154,489.7 |  1.08 |         - |    16288 B |        1.00 |
| AddFrozenDictionary       | 100   |     8,425.0 ns |     160.55 ns |       795.91 ns |     48.26 ns |     6,700.0000 ns |     10,000.0 ns |   118,694.4 |  1.41 |         - |    21968 B |        1.35 |
| AddImmutableDictionary    | 100   |    21,863.3 ns |     386.73 ns |     1,966.99 ns |    116.31 ns |    18,500.0000 ns |     27,300.0 ns |    45,738.8 |  3.66 |         - |    68696 B |        4.23 |
|                           |       |                |               |                 |              |                   |                 |             |       |           |            |             |
| AddReadOnlyDictionary     | 1000  |    62,775.4 ns |   1,142.02 ns |     5,756.46 ns |    343.40 ns |    53,900.0000 ns |     88,400.0 ns |    15,929.8 |  0.93 |         - |   161320 B |        1.00 |
| AddPlainDictionary        | 1000  |    68,473.8 ns |   1,485.07 ns |     7,458.37 ns |    446.52 ns |    58,500.0000 ns |     88,600.0 ns |    14,604.1 |  1.00 |         - |   161280 B |        1.00 |
| AddFrozenDictionary       | 1000  |    72,241.2 ns |     704.95 ns |     3,540.41 ns |    211.96 ns |    61,000.0000 ns |     82,900.0 ns |    13,842.5 |  1.07 |         - |   217400 B |        1.35 |
| AddImmutableDictionary    | 1000  |   283,110.5 ns |   2,342.72 ns |    11,679.22 ns |    704.28 ns |   238,200.0000 ns |    316,900.0 ns |     3,532.2 |  4.18 |         - |   901560 B |        5.59 |
|                           |       |                |               |                 |              |                   |                 |             |       |           |            |             |
| AddPlainDictionary        | 10000 |   756,734.3 ns |  10,069.76 ns |    50,941.72 ns |  3,028.17 ns |   638,600.0000 ns |    930,300.0 ns |     1,321.5 |  1.00 |         - |  1548600 B |        1.00 |
| AddReadOnlyDictionary     | 10000 |   798,109.8 ns |  24,539.34 ns |   125,034.38 ns |  7,380.55 ns |   608,200.0000 ns |  1,203,300.0 ns |     1,253.0 |  1.06 |         - |  1548640 B |        1.00 |
| AddFrozenDictionary       | 10000 | 1,152,304.0 ns |  17,314.07 ns |    85,833.82 ns |  5,204.44 ns | 1,005,000.0000 ns |  1,426,700.0 ns |       867.8 |  1.53 |         - |  2108720 B |        1.36 |
| AddImmutableDictionary    | 10000 | 7,299,133.0 ns | 231,207.28 ns | 1,161,178.03 ns | 69,517.91 ns | 5,557,600.0000 ns | 11,523,900.0 ns |       137.0 |  9.69 | 1000.0000 | 11190264 B |        7.23 |
|                           |       |                |               |                 |              |                   |                 |             |       |           |            |             |
| ReadFrozenDictionary      | 100   |       114.1 ns |      14.27 ns |        73.99 ns |      4.29 ns |         0.0000 ns |        300.0 ns | 8,761,061.9 |  0.53 |         - |          - |          NA |
| ReadPlainDictionary       | 100   |       246.3 ns |      15.54 ns |        78.91 ns |      4.67 ns |       100.0000 ns |        400.0 ns | 4,059,829.1 |  1.00 |         - |          - |          NA |
| ReadReadOnlyDictionary    | 100   |       268.4 ns |      13.11 ns |        64.27 ns |      3.94 ns |       100.0000 ns |        400.0 ns | 3,725,490.2 |  1.24 |         - |          - |          NA |
| ReadImmutableDictionary   | 100   |     2,388.5 ns |      63.56 ns |       323.83 ns |     19.12 ns |     1,500.0000 ns |      3,000.0 ns |   418,672.5 | 11.01 |         - |          - |          NA |
|                           |       |                |               |                 |              |                   |                 |             |       |           |            |             |
| ReadFrozenDictionary      | 1000  |       509.5 ns |      17.02 ns |        87.94 ns |      5.12 ns |       300.0000 ns |        800.0 ns | 1,962,741.2 |  0.30 |         - |          - |          NA |
| ReadPlainDictionary       | 1000  |     1,720.3 ns |      20.71 ns |       105.34 ns |      6.23 ns |     1,500.0000 ns |      2,000.0 ns |   581,300.8 |  1.00 |         - |          - |          NA |
| ReadReadOnlyDictionary    | 1000  |     2,201.4 ns |      31.73 ns |       163.08 ns |      9.54 ns |     1,900.0000 ns |      2,800.0 ns |   454,262.6 |  1.28 |         - |          - |          NA |
| ReadImmutableDictionary   | 1000  |    32,023.9 ns |     715.78 ns |     3,685.83 ns |    215.33 ns |    26,300.0000 ns |     46,600.0 ns |    31,226.7 | 18.68 |         - |          - |          NA |
|                           |       |                |               |                 |              |                   |                 |             |       |           |            |             |
| ReadFrozenDictionary      | 10000 |     4,226.4 ns |      47.77 ns |       246.84 ns |     14.37 ns |     3,700.0000 ns |      4,900.0 ns |   236,605.7 |  0.25 |         - |          - |          NA |
| ReadPlainDictionary       | 10000 |    16,871.9 ns |     209.50 ns |     1,069.37 ns |     63.01 ns |    15,400.0000 ns |     20,300.0 ns |    59,270.2 |  1.00 |         - |          - |          NA |
| ReadReadOnlyDictionary    | 10000 |    21,467.6 ns |     248.76 ns |     1,274.23 ns |     74.83 ns |    19,200.0000 ns |     25,800.0 ns |    46,581.9 |  1.28 |         - |          - |          NA |
| ReadImmutableDictionary   | 10000 |   310,741.4 ns |   3,926.20 ns |    19,933.72 ns |  1,180.77 ns |   283,800.0000 ns |    370,300.0 ns |     3,218.1 | 18.49 |         - |          - |          NA |
|                           |       |                |               |                 |              |                   |                 |             |       |           |            |             |
| RemovePlainDictionary     | 100   |       293.8 ns |      13.85 ns |        66.57 ns |      4.16 ns |       200.0000 ns |        500.0 ns | 3,404,255.3 |  1.00 |         - |          - |          NA |
| RemoveFrozenDictionary    | 100   |       366.8 ns |      16.45 ns |        83.65 ns |      4.95 ns |       200.0000 ns |        800.0 ns | 2,726,406.1 |  1.31 |         - |          - |          NA |
| RemoveReadOnlyDictionary  | 100   |       571.2 ns |      29.56 ns |       149.00 ns |      8.89 ns |       300.0000 ns |      1,100.0 ns | 1,750,778.8 |  2.04 |         - |       40 B |          NA |
| RemoveImmutableDictionary | 100   |    10,864.4 ns |     138.53 ns |       712.12 ns |     41.67 ns |     9,700.0000 ns |     12,900.0 ns |    92,043.9 | 38.89 |         - |    29112 B |          NA |
|                           |       |                |               |                 |              |                   |                 |             |       |           |            |             |
| RemovePlainDictionary     | 1000  |     2,373.3 ns |      20.37 ns |       104.00 ns |      6.13 ns |     2,200.0000 ns |      2,800.0 ns |   421,360.6 |  1.00 |         - |          - |          NA |
| RemoveFrozenDictionary    | 1000  |     2,412.1 ns |      21.74 ns |       109.39 ns |      6.54 ns |     2,200.0000 ns |      2,800.0 ns |   414,569.1 |  1.02 |         - |          - |          NA |
| RemoveReadOnlyDictionary  | 1000  |     2,730.2 ns |      49.59 ns |       253.11 ns |     14.91 ns |     2,300.0000 ns |      3,600.0 ns |   366,272.4 |  1.15 |         - |       40 B |          NA |
| RemoveImmutableDictionary | 1000  |   141,342.9 ns |   1,459.73 ns |     7,085.39 ns |    438.57 ns |   130,000.0000 ns |    162,700.0 ns |     7,075.0 | 59.67 |         - |   442968 B |          NA |
|                           |       |                |               |                 |              |                   |                 |             |       |           |            |             |
| RemovePlainDictionary     | 10000 |    23,436.7 ns |     184.30 ns |       923.90 ns |     55.41 ns |    22,500.0000 ns |     26,200.0 ns |    42,668.1 |  1.00 |         - |          - |          NA |
| RemoveReadOnlyDictionary  | 10000 |    24,167.8 ns |     229.58 ns |     1,167.70 ns |     69.05 ns |    22,600.0000 ns |     27,000.0 ns |    41,377.3 |  1.03 |         - |       40 B |          NA |
| RemoveFrozenDictionary    | 10000 |    25,002.5 ns |     328.54 ns |     1,662.06 ns |     98.80 ns |    22,700.0000 ns |     29,700.0 ns |    39,996.0 |  1.07 |         - |          - |          NA |
| RemoveImmutableDictionary | 10000 | 1,965,828.6 ns |  27,228.48 ns |   140,452.92 ns |  8,191.38 ns | 1,751,000.0000 ns |  2,475,100.0 ns |       508.7 | 84.00 | 1000.0000 |  6003416 B |          NA |
|                           |       |                |               |                 |              |                   |                 |             |       |           |            |             |
| WriteReadOnlyDictionary   | 100   |     6,475.4 ns |      92.98 ns |       467.82 ns |     27.96 ns |     5,800.0000 ns |      7,900.0 ns |   154,431.6 |  0.97 |         - |     9640 B |        1.00 |
| WritePlainDictionary      | 100   |     6,701.8 ns |     115.67 ns |       586.21 ns |     34.78 ns |     5,800.0000 ns |      8,500.0 ns |   149,214.5 |  1.00 |         - |     9600 B |        1.00 |
| WriteFrozenDictionary     | 100   |     7,094.3 ns |     124.83 ns |       630.34 ns |     37.54 ns |     6,200.0000 ns |      9,200.0 ns |   140,957.7 |  1.07 |         - |    10888 B |        1.13 |
| WriteImmutableDictionary  | 100   |    22,023.9 ns |     257.11 ns |     1,303.05 ns |     77.32 ns |    19,600.0000 ns |     25,800.0 ns |    45,405.1 |  3.31 |         - |    50720 B |        5.28 |
|                           |       |                |               |                 |              |                   |                 |             |       |           |            |             |
| WritePlainDictionary      | 1000  |    57,632.5 ns |     365.25 ns |     1,857.76 ns |    109.85 ns |    55,700.0000 ns |     64,400.0 ns |    17,351.3 |  1.00 |         - |    96000 B |        1.00 |
| WriteReadOnlyDictionary   | 1000  |    59,610.4 ns |     688.87 ns |     3,459.66 ns |    207.12 ns |    55,900.0000 ns |     72,700.0 ns |    16,775.6 |  1.04 |         - |    96040 B |        1.00 |
| WriteFrozenDictionary     | 1000  |    63,352.1 ns |     538.47 ns |     2,644.24 ns |    161.82 ns |    59,900.0000 ns |     71,600.0 ns |    15,784.8 |  1.10 |         - |   108088 B |        1.13 |
| WriteImmutableDictionary  | 1000  |   260,923.2 ns |   1,756.03 ns |     8,835.32 ns |    528.01 ns |   250,800.0000 ns |    291,100.0 ns |     3,832.5 |  4.53 |         - |   711168 B |        7.41 |
|                           |       |                |               |                 |              |                   |                 |             |       |           |            |             |
| WriteReadOnlyDictionary   | 10000 |   579,687.4 ns |   4,275.26 ns |    21,705.92 ns |  1,285.75 ns |   559,000.0000 ns |    653,900.0 ns |     1,725.1 |  0.99 |         - |   960040 B |        1.00 |
| WritePlainDictionary      | 10000 |   586,134.0 ns |   5,175.47 ns |    26,134.82 ns |  1,556.31 ns |   559,700.0000 ns |    678,900.0 ns |     1,706.1 |  1.00 |         - |   960000 B |        1.00 |
| WriteFrozenDictionary     | 10000 |   635,794.0 ns |   6,041.43 ns |    30,562.90 ns |  1,816.78 ns |   601,400.0000 ns |    767,400.0 ns |     1,572.8 |  1.09 |         - |  1080088 B |        1.13 |
| WriteImmutableDictionary  | 10000 | 4,664,566.4 ns |  52,696.40 ns |   273,704.69 ns | 15,855.29 ns | 4,197,300.0000 ns |  5,500,500.0 ns |       214.4 |  7.97 | 1000.0000 |  9272384 B |        9.66 |
