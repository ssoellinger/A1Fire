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
    /// Origin Dependent Routing - Subscriber (Kap. 2.12).
    /// </summary>
    public sealed class OriginDependentRoutingSubscriber 
        : BulkRecordBase,
        IActionAwareValidatable
    {
        /// <summary>
        /// Private number this rule applies to (1–10 digits).
        /// </summary>
        [Index(2), Required, RegularExpression(Patterns.PrivateDigits_1_10), Name("PrivateNumber")]
        public string PrivateNumber { get; set; } = null!;

        /// <summary>
        /// Origin prefix (+E.164/tel:+...) or 4-digit PAI.
        /// </summary>
        [Index(3), Required, Name("OriginPrefix")]
        public string OriginPrefix { get; set; } = null!;

        /// <summary>
        /// Destination to route when origin matches (phone/tel/internal).
        /// </summary>
        [Index(4), Name("OriginDestination")]
        public string? OriginDestination { get; set; }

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
            if (string.IsNullOrWhiteSpace(PrivateNumber))
                yield return new ValidationResult("PrivateNumber required.", new[] { nameof(PrivateNumber) });
            if (string.IsNullOrWhiteSpace(OriginPrefix))
                yield return new ValidationResult("OriginPrefix required.", new[] { nameof(OriginPrefix) });
        }
    }
}