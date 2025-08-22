namespace A1.BulkExport.Model
{
    using A1.BulkExport.Model.Base;
    using A1.BulkExport.Type;
    using CsvHelper.Configuration.Attributes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Hunting Group Allowlist (Kap. 2.14).
    /// </summary>
    public sealed class HuntingGroupAllowlist 
        : BulkRecordBase,
        IActionAwareValidatable
    {
        /// <summary>
        /// Calling party prefix allowed to join the group (+... numeric).
        /// </summary>
        [Index(2), Required, Name("CallingPartyPrefix")]
        public string CallingPartyPrefix { get; set; } = null!;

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
            if (string.IsNullOrWhiteSpace(CallingPartyPrefix))
                yield return new ValidationResult("CallingPartyPrefix required.", new[] { nameof(CallingPartyPrefix) });
        }
    }
}
