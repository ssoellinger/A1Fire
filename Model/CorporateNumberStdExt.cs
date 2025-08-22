namespace A1.BulkExport.Model
{
    using A1.BulkExport.Helper;
    using A1.BulkExport.Model.Base;
    using A1.BulkExport.Type;
    using CsvHelper.Configuration.Attributes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Corporate Numbers &amp; Standard Extensions (Kap. 2.3).
    /// </summary>
    public sealed class CorporateNumberStdExt 
        : BulkRecordBase,
        IActionAwareValidatable
    {
        /// <summary>
        /// Corporate number starting with +43 (max length 20).
        /// </summary>
        [Index(2), Required, RegularExpression(Patterns.CorporateNumber), Name("CorporateNumber")]
        public string CorporateNumber { get; set; } = null!;

        /// <summary>
        /// Default extension: +E.164 (optional ‘?’), tel:+..., private, or an announcement (UUID.wav).
        /// </summary>
        [Index(3), Name("StandardExtension")]
        public string? StandardExtension { get; set; }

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
            if (op == ActionOp.Remove && string.IsNullOrWhiteSpace(CorporateNumber))
                yield return new ValidationResult("CorporateNumber required for Remove.", new[] { nameof(CorporateNumber) });
            if (op == ActionOp.Add && string.IsNullOrWhiteSpace(StandardExtension))
                yield return new ValidationResult("StandardExtension required for Add.", new[] { nameof(StandardExtension) });
        }
    }
}
