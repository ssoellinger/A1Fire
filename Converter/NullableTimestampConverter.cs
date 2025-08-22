namespace A1.BulkExport.Converter
{
    using CsvHelper;
    using CsvHelper.Configuration;
    using CsvHelper.TypeConversion;
    using System.Globalization;

    /// <summary>
    /// Type converter for handling nullable <see cref="DateTime"/> values in CSV files.
    /// Converts between <c>DateTime</c> and its string representation in the
    /// format <c>yyyyMMddHHmmss</c>, or <c>null</c> and an empty string.
    /// </summary>
    public sealed class NullableTimestampConverter 
        : DefaultTypeConverter
    {
        private static readonly string[] Formats = { "yyyyMMddHHmmss" };

        /// <summary>
        /// Converts a CSV string value into a nullable <see cref="DateTime"/>.
        /// </summary>
        /// <param name="text">The CSV cell value as a string.</param>
        /// <param name="row">The current reader row being processed.</param>
        /// <param name="memberMapData">Mapping metadata for the current member.</param>
        /// <returns>
        /// A <see cref="DateTime"/> instance if parsing succeeds, <c>null</c> if the string is empty.
        /// </returns>
        /// <exception cref="TypeConverterException">
        /// Thrown if the input string cannot be parsed as <c>yyyyMMddHHmmss</c>.
        /// </exception>
        public override object? ConvertFromString(string? text, IReaderRow row, MemberMapData memberMapData)
        {
            var t = (text ?? "").Trim();
            if (t.Length == 0) return null;
            if (DateTime.TryParseExact(t, Formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var dt))
                return dt;
            throw new TypeConverterException(this, memberMapData, text, row.Context, "Expected yyyymmddHHmmss.");
        }

        /// <summary>
        /// Converts a nullable <see cref="DateTime"/> into its string representation
        /// in the <c>yyyyMMddHHmmss</c> format for writing to a CSV file.
        /// </summary>
        /// <param name="value">The value to convert (nullable DateTime).</param>
        /// <param name="row">The current writer row being processed.</param>
        /// <param name="memberMapData">Mapping metadata for the current member.</param>
        /// <returns>
        /// A string representation of the date in <c>yyyyMMddHHmmss</c> format,
        /// or an empty string if <c>null</c>.
        /// </returns>
        public override string ConvertToString(object? value, IWriterRow row, MemberMapData memberMapData)
            => value is DateTime dt ? dt.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture) : "";
    }
}
