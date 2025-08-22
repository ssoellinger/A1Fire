using A1.BulkExport.Converter;
using A1.BulkExport.Type;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;

namespace A1.BulkExport.CSVHelper;

/// <summary>
/// Factory for CsvHelper configured to A1 bulk spec.
/// </summary>
public static class A1Csv
{
    /// <summary>
    /// Creates CsvHelper configuration (delimiter, trimming, etc.).
    /// </summary>
    public static CsvConfiguration CreateConfig() => new CsvConfiguration(CultureInfo.InvariantCulture)
    {
        Delimiter = ";",
        HasHeaderRecord = true,
        TrimOptions = TrimOptions.Trim,
        IgnoreBlankLines = true,
        MissingFieldFound = null,
        DetectColumnCountChanges = false,
        PrepareHeaderForMatch = args => args.Header
    };

    /// <summary>
    /// Creates a CsvWriter with all required converters registered.
    /// </summary>
    public static CsvWriter CreateWriter(TextWriter writer)
    {
        var csv = new CsvWriter(writer, CreateConfig());
        csv.Context.TypeConverterCache.AddConverter<ActionOp>(new ActionOpConverter());
        csv.Context.TypeConverterCache.AddConverter<bool?>(new NullableBool01Converter());
        csv.Context.TypeConverterCache.AddConverter<DateTime?>(new NullableTimestampConverter());
        return csv;
    }
}
