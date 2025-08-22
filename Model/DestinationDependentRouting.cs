namespace A1.BulkExport.Model
{
    using A1.BulkExport.Model.Base;
    using A1.BulkExport.Type;
    using CsvHelper.Configuration.Attributes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Destination Dependent Routing (Kap. 2.4).
    /// </summary>
    public sealed class DestinationDependentRouting : 
        BulkRecordBase,
        IActionAwareValidatable
    {
        /// <summary>
        /// Destination category code (must exist in VPN).
        /// </summary>
        [Index(2), Required, RegularExpression(@"^\d+$"), Name("DestinationCategory")]
        public string DestinationCategoryCode { get; set; } = null!;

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
            if (string.IsNullOrWhiteSpace(DestinationCategoryCode))
                yield return new ValidationResult("DestinationCategory required.", new[] { nameof(DestinationCategoryCode) });
        }
    }
}
