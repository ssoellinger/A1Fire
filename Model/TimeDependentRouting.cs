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
    /// Time Dependent Routing (Kap. 2.11).
    /// </summary>
    public sealed class TimeDependentRouting 
        : BulkRecordBase,
        IActionAwareValidatable
    {
        /// <summary>
        /// Private number this TDR applies to (1–10 digits).
        /// </summary>
        [Index(2), Required, RegularExpression(Patterns.PrivateDigits_1_10), Name("PrivateNumber")]
        public string PrivateNumber { get; set; } = null!;

        /// <summary>
        /// Time window ID (1–26).
        /// </summary>
        [Index(3), Range(1, 26), Name("TimewindowId")]
        public int TimeWindowId { get; set; }

        /// <summary>
        /// Frequency for when this time dependent routing applies (1–7).
        /// </summary>
        [Index(4), Range(1, 7), Name("Frequency")]
        public TdrFrequency Frequency { get; set; }

        /// <summary>
        /// Begin timestamp (CSV: yyyyMMddHHmmss).
        /// </summary>
        [Index(5), Name("Begin")]
        public DateTime? BeginTimestamp { get; set; }

        /// <summary>
        /// End timestamp (CSV: yyyyMMddHHmmss).
        /// </summary>
        [Index(6), Name("End")]
        public DateTime? EndTimestamp { get; set; }

        /// <summary>
        /// Day table identifier (optional; spec mentions empty or '1').
        /// </summary>
        [Index(7), Name("Daytab")]
        public int? DayTable { get; set; }

        /// <summary>
        /// Routing group to apply within this time window (1–8).
        /// </summary>
        [Index(8), Range(1, 8), Name("RoutingGroupId")]
        public int? RoutingGroupId { get; set; }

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
            if (TimeWindowId < 1 || TimeWindowId > 26)
                yield return new ValidationResult("TimewindowId must be 1..26.", new[] { nameof(TimeWindowId) });
        }
    }
  }
