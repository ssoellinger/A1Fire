namespace A1.BulkExport.Converter
{
    using CsvHelper;
    using CsvHelper.Configuration;
    using CsvHelper.TypeConversion;

    /// <summary>
    /// Type converter for handling nullable boolean values in CSV files.
    /// Converts between <c>true</c>/<c>false</c> and string values <c>"1"</c>/<c>"0"</c>,
    /// or <c>null</c> and an empty string.
    /// </summary>
    public sealed class NullableBool01Converter 
        : DefaultTypeConverter
    {
        /// <summary>
        /// Converts a CSV string value into a nullable <see cref="bool"/>.
        /// </summary>
        /// <param name="text">The CSV cell value as a string.</param>
        /// <param name="row">The current reader row being processed.</param>
        /// <param name="memberMapData">Mapping metadata for the current member.</param>
        /// <returns>
        /// <c>true</c> if the input is <c>"1"</c>, <c>false</c> if <c>"0"</c>,
        /// <c>null</c> if empty, otherwise throws <see cref="TypeConverterException"/>.
        /// </returns>
        /// <exception cref="TypeConverterException">
        /// Thrown if the value is not <c>"0"</c>, <c>"1"</c>, or empty.
        /// </exception>
        public override object? ConvertFromString(string? text, IReaderRow row, MemberMapData memberMapData)
        {
            var t = (text ?? "").Trim();
            if (t.Length == 0) return null;
            return t switch
            {
                "0" => false,
                "1" => true,
                _ => throw new TypeConverterException(this, memberMapData, text, row.Context, "Expected 0/1 or empty.")
            };
        }

        /// <summary>
        /// Converts a nullable <see cref="bool"/> into its string representation
        /// for writing to a CSV file.
        /// </summary>
        /// <param name="value">The value to convert (nullable boolean).</param>
        /// <param name="row">The current writer row being processed.</param>
        /// <param name="memberMapData">Mapping metadata for the current member.</param>
        /// <returns>
        /// <c>"1"</c> if <c>true</c>, <c>"0"</c> if <c>false</c>, or an empty string if <c>null</c>.
        /// </returns>
        public override string ConvertToString(object? value, IWriterRow row, MemberMapData memberMapData)
            => value is bool b ? b ? "1" : "0" : "";
    }
}
