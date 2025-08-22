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
    /// Hunting Group (Kap. 2.13).
    /// </summary>
    public sealed class HuntingGroup : 
        BulkRecordBase,
        IActionAwareValidatable
    {
        /// <summary>
        /// Dialed extension that invokes this hunting group (1–10 digits).
        /// </summary>
        [Index(2), Required, RegularExpression(Patterns.PrivateDigits_1_10), Name("DialledExtension")]
        public string DialedExtension { get; set; } = null!;

        /// <summary>
        /// Last-resort destination if group cannot serve the call.
        /// </summary>
        [Index(3), Name("LastResortDest")]
        public string? LastResortDestination { get; set; }

        /// <summary>
        /// Destination if group is empty.
        /// </summary>
        [Index(4), Name("EmptyGroupDest")]
        public string? EmptyGroupDestination { get; set; }

        /// <summary>
        /// Maximum hops between members (1–10).
        /// </summary>
        [Index(5), Range(1, 10), Name("MaxHops")]
        public int? MaxHops { get; set; }

        /// <summary>
        /// Maximum members in the group (1–10000).
        /// </summary>
        [Index(6), Range(1, 10000), Name("MaxMembers")]
        public int? MaxMembers { get; set; }

        /// <summary>
        /// Reset policy of the group (0–3).
        /// </summary>
        [Index(7), Name("ResetPolicy")]
        public ResetPolicy? ResetPolicy { get; set; }

        /// <summary>
        /// Reset time in HHmm (0000–2359).
        /// </summary>
        [Index(8), RegularExpression(Patterns.HHmm), Name("ResetTime")]
        public string? ResetTimeHHmm { get; set; }

        /// <summary>
        /// No-answer timer (seconds, 1–300).
        /// </summary>
        [Index(9), Range(1, 300), Name("NoAnswerTimer")]
        public int? NoAnswerTimerSeconds { get; set; }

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
            if (string.IsNullOrWhiteSpace(DialedExtension))
                yield return new ValidationResult("DialledExtension required.", new[] { nameof(DialedExtension) });
        }
    }
}
