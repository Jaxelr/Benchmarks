using CsvHelper;

namespace CsvBenchmark;

[CsvRecord]
public partial record Example
{
    public int Id { get; set; }
    public string Value { get; set; }
}
