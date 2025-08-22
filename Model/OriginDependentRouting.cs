namespace A1.BulkExport.Model
{
    using A1.BulkExport.Model.Base;
    using A1.BulkExport.Type;
    using CsvHelper.Configuration.Attributes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Origin Dependent Routing (Kap. 2.5).
    /// </summary>
    public sealed class OriginDependentRouting 
        : BulkRecordBase,
        IActionAwareValidatable
    {
        /// <summary>
        /// Origin category: +43… or 4-digit PAI.
        /// </summary>
        [Index(2), Required, RegularExpression(@"^(?:\+43\d+|\d{4})$"), Name("OriginCategory")]
        public string OriginCategory { get; set; } = null!;

        /// <summary>
        /// Routed extension (+E.164/tel:+... or private).
        /// </summary>
        [Index(3), Name("RoutedExtension")]
        public string? RoutedExtension { get; set; }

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
            if (string.IsNullOrWhiteSpace(OriginCategory))
                yield return new ValidationResult("OriginCategory required.", new[] { nameof(OriginCategory) });
        }
    }
}
