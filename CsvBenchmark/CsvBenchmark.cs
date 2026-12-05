using System.Collections.Generic;
using System.Globalization;
using System.IO;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using CsvHelper;

namespace CsvBenchmark;

[BenchmarkCategory("Csv")]
[AllStatisticsColumn]
[MemoryDiagnoser]
[HideColumns("Q1", "Q3", "Median", "RatioSD")]
[ShortRunJob]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[MarkdownExporterAttribute.GitHub]
public class CsvBenchmark
{
    private const string TestFile = "test.csv";

    [Benchmark]
    [ArgumentsSource(nameof(Arrays))]
    public void GenerateCsv(List<Example> examples)
    {
        using var writer = new StreamWriter(TestFile);

        var config = new CsvWriterOptions
        {
            FormatProvider = CultureInfo.InvariantCulture,
            /* This Assures that all strings types are quoted */
            ShouldQuote = (_, fieldType, _, rowIndex) =>
            {
                if (fieldType == typeof(string) && rowIndex != 0) /* Exclude the header */
                {
                    return true;
                }

                return false;
            }
        };

        using var csv = CsvWriter.Create(writer, config);

        csv.WriteRecords(examples);
    }

    [IterationCleanup]
    public static void DeleteExisting()
    {
        if (File.Exists(TestFile))
        {
            File.Delete(TestFile);
        }
    }

    public static IEnumerable<List<Example>> Arrays()
    {
        yield return CreateList(5_000);
        yield return CreateList(50_000);
        yield return CreateList(100_000);
    }

    public static List<Example> CreateList(int capacity)
    {
        var list = new List<Example>(capacity);
        for (int i = 0; i < capacity; i++)
            list.Add(new Example() { Id = i, Value = new string('x', i) });

        return list;
    }
}
