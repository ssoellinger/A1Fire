namespace A1.BulkExport.Converter
{
    using A1.BulkExport.Type;
    using CsvHelper;
    using CsvHelper.Configuration;
    using CsvHelper.TypeConversion;

    /// <summary>
    /// Type converter for mapping string values in CSV to <see cref="ActionOp"/> enum values
    /// and back. Supports both short (A/S/R) and long (ADD/SET/REMOVE) forms.
    /// </summary>
    public sealed class ActionOpConverter 
        : DefaultTypeConverter
    {
        /// <summary>
        /// Converts a string from the CSV file into an <see cref="ActionOp"/> value.
        /// </summary>
        /// <param name="text">The input string value from the CSV cell.</param>
        /// <param name="row">The current reader row being processed.</param>
        /// <param name="mapData">Mapping data for the member.</param>
        /// <returns>
        /// An <see cref="ActionOp"/> value corresponding to the provided text.
        /// </returns>
        /// <exception cref="TypeConverterException">
        /// Thrown if the input string does not match any valid action (A/S/R, ADD/SET/REMOVE).
        /// </exception>
        public override object ConvertFromString(string? text, IReaderRow row, MemberMapData mapData)
        {
            var t = (text ?? "").Trim().ToUpperInvariant();
            return t switch
            {
                "A" or "ADD" => ActionOp.Add,
                "S" or "SET" => ActionOp.Set,
                "R" or "REMOVE" => ActionOp.Remove,
                _ => throw new TypeConverterException(this, mapData, text, row.Context, "Action must be A/S/R.")
            };
        }


        /// <summary>
        /// Converts an <see cref="ActionOp"/> value into its string representation
        /// for writing to the CSV file.
        /// </summary>
        /// <param name="value">The <see cref="ActionOp"/> enum value.</param>
        /// <param name="row">The current writer row being processed.</param>
        /// <param name="mapData">Mapping data for the member.</param>
        /// <returns>
        /// A string representation of the action: "A" for <see cref="ActionOp.Add"/>,
        /// "S" for <see cref="ActionOp.Set"/>, "R" for <see cref="ActionOp.Remove"/>.
        /// Returns an empty string for unsupported values.
        /// </returns>
        public override string ConvertToString(object? value, IWriterRow row, MemberMapData mapData) => value switch
        {
            ActionOp.Add => "A",
            ActionOp.Set => "S",
            ActionOp.Remove => "R",
            _ => ""
        };
    }
}
