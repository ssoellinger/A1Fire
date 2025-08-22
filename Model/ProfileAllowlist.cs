namespace A1.BulkExport.Model
{
    using A1.BulkExport.Model.Base;
    using A1.BulkExport.Type;
    using CsvHelper.Configuration.Attributes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// Profile Allowlist (Kap. 2.8).
    /// </summary>
    public sealed class ProfileAllowlist 
        : BulkRecordBase,
        IActionAwareValidatable
    {
        /// <summary>
        /// Profile name (created on use if missing).
        /// </summary>
        [Index(2), Required, Name("ProfileName")]
        public string ProfileName { get; set; } = null!;

        /// <summary>
        /// Allowed prefix (“+…”, may end with ‘?’) or “anonymous”.
        /// </summary>
        [Index(3), Name("AllowlistEntry")]
        public string? AllowedPrefixOrAnonymous { get; set; }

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
            if (string.IsNullOrWhiteSpace(ProfileName))
                yield return new ValidationResult("ProfileName required.", new[] { nameof(ProfileName) });
        }
    }
}
