namespace A1.BulkExport.Model
{
    using A1.BulkExport.Model.Base;
    using A1.BulkExport.Type;
    using CsvHelper.Configuration.Attributes;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Breakdown Routing (Kap. 2.6).
    /// </summary>
    public sealed class BreakdownRouting 
        : BulkRecordBase,
        IActionAwareValidatable
    {
        /// <summary>
        /// Prefix to match (must exist). +E.164/tel:+... form.
        /// </summary>
        [Index(2), Required, Name("Prefix")]
        public string BreakdownPrefix { get; set; } = null!;

        /// <summary>
        /// Destination for matched prefix (+E.164/tel:+... or private).
        /// </summary>
        [Index(3), Name("Dest")]
        public string? BreakdownDestination { get; set; }

        /// <summary>
        /// Replace full destination flag (0/1).
        /// </summary>
        [Index(4), Name("FullReplace_Flag")]
        public bool? FullReplace { get; set; }

        /// <summary>
        /// Announcement name (must belong to VPN).
        /// </summary>
        [Index(5), Name("Anno")]
        public string? AnnouncementName { get; set; }

        /// <summary>
        /// Validates fields required for the given operation.
        /// </summary>
        /// <param name="op">The action (Add, Set, Remove).</param>
        /// <returns>
        /// An <see cref="IEnumerable{ValidationResult}"/> with validation errors,
        /// or an empty sequence if valid.
        /// </returns>
        public IEnumerable<ValidationResult> ValidateForOperation(ActionOp op)
        {
            if (string.IsNullOrWhiteSpace(BreakdownPrefix))
                yield return new ValidationResult("Prefix required.", new[] { nameof(BreakdownPrefix) });
        }
    }
}
