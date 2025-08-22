namespace A1.BulkExport.Model
{
    using A1.BulkExport.Helper;
    using A1.BulkExport.Model.Base;
    using A1.BulkExport.Type;
    using CsvHelper.Configuration.Attributes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    /// <summary>
    /// VPN Subscriber (Kap. 2.9).
    /// </summary>
    public sealed class VpnSubscriber 
        : BulkRecordBase,
        IActionAwareValidatable,
        IValidatableObject
    {
        /// <summary>
        /// Private (internal) number, 1–10 digits.
        /// </summary>
        [Index(2), Required, RegularExpression(Patterns.PrivateDigits_1_10), Name("PrivateNumber")]
        public string PrivateNumber { get; set; } = null!;

        /// <summary>
        /// Public E.164/tel:+ number (optional).
        /// </summary>
        [Index(3), Name("PublicNumber")]
        public string? PublicNumber { get; set; }

        /// <summary>
        /// Standard destination (+E.164/tel:+..., optional ‘?’).
        /// </summary>
        [Index(4), Name("StandardDestination")]
        public string? StandardDestination { get; set; }

        /// <summary>
        /// Weight for StandardDestination (0–100).
        /// </summary>
        [Index(5), Range(0, 100), Name("StdDest_Weight_1")]
        public int? StandardDestinationWeight { get; set; }

        /// <summary>
        /// Secondary destination #2.
        /// </summary>
        [Index(6), Name("StdDest_2")]
        public string? SecondaryDestination2 { get; set; }

        /// <summary>
        /// Weight for destination #2 (0–100).
        /// </summary>
        [Index(7), Range(0, 100), Name("StdDest_Weight_2")]
        public int? SecondaryDestination2Weight { get; set; }

        /// <summary>
        /// Secondary destination #3.
        /// </summary>
        [Index(8), Name("StdDest_3")]
        public string? SecondaryDestination3 { get; set; }

        /// <summary>
        /// Weight for destination #3 (0–100).
        /// </summary>
        [Index(9), Range(0, 100), Name("StdDest_Weight_3")]
        public int? SecondaryDestination3Weight { get; set; }

        /// <summary>
        /// Secondary destination #4.
        /// </summary>
        [Index(10), Name("StdDest_4")]
        public string? SecondaryDestination4 { get; set; }

        /// <summary>
        /// Weight for destination #4 (0–100).
        /// </summary>
        [Index(11), Range(0, 100), Name("StdDest_Weight_4")]
        public int? SecondaryDestination4Weight { get; set; }

        /// <summary>
        /// Secondary destination #5.
        /// </summary>
        [Index(12), Name("StdDest_5")]
        public string? SecondaryDestination5 { get; set; }

        /// <summary>
        /// Weight for destination #5 (0–100).
        /// </summary>
        [Index(13), Range(0, 100), Name("StdDest_Weight_5")]
        public int? SecondaryDestination5Weight { get; set; }

        /// <summary>
        /// Routing select (0 Standard, 1 Weighted, 2 Secondary).
        /// </summary>
        [Index(14), Name("RoutingSelect")]
        public RoutingSelectMode? RoutingMode { get; set; }

        /// <summary>
        /// Default routing group ID (1–8).
        /// </summary>
        [Index(15), Range(1, 8), Name("StandardRoutingGroupId")]
        public int? DefaultRoutingGroupId { get; set; }

        /// <summary>
        /// Routing group if no TDR match (1–8).
        /// </summary>
        [Index(16), Range(1, 8), Name("TDRNoMatchGroupId")]
        public int? TdrNoMatchRoutingGroupId { get; set; }

        /// <summary>
        /// Charge string (4 digits).
        /// </summary>
        [Index(17), RegularExpression(Patterns.FourDigits), Name("ChargeString")]
        public string? ChargeString { get; set; }

        /// <summary>
        /// Incoming profile name (must exist in VPN).
        /// </summary>
        [Index(18), Name("IncomingProfileName")]
        public string? IncomingProfileName { get; set; }

        /// <summary>
        /// Whether incoming profile is bypassed (0/1).
        /// </summary>
        [Index(19), Name("IncomingProfileBypass")]
        public bool? IncomingProfileBypass { get; set; }

        /// <summary>
        /// Announcement when callee is busy.
        /// </summary>
        [Index(20), Name("RR_OnBusy_Announcement")]
        public string? AnnouncementOnBusy { get; set; }

        /// <summary>
        /// Announcement when no answer.
        /// </summary>
        [Index(21), Name("RR_OnNoAnswer_Announcement")]
        public string? AnnouncementOnNoAnswer { get; set; }

        /// <summary>
        /// Announcement when route selection fails.
        /// </summary>
        [Index(22), Name("RR_OnRouteSelectFailure_Announcement")]
        public string? AnnouncementOnRouteSelectFailure { get; set; }

        /// <summary>
        /// Corporate call announcement.
        /// </summary>
        [Index(23), Name("CorporateCall_Announcement")]
        public string? CorporateCallAnnouncement { get; set; }

        /// <summary>
        /// Hunting group PIN (4 digits).
        /// </summary>
        [Index(24), RegularExpression(Patterns.FourDigits), Name("HgPIN")]
        public string? HuntingGroupPin { get; set; }

        /// <summary>
        /// Cross-field checks (e.g., weight sum).
        /// </summary>
        public IEnumerable<ValidationResult> Validate(ValidationContext _)
        {
            var weights = new[]
            {
            StandardDestinationWeight,
            SecondaryDestination2Weight,
            SecondaryDestination3Weight,
            SecondaryDestination4Weight,
            SecondaryDestination5Weight
        };
            if (weights.Any(w => w.HasValue) && weights.Sum(w => w ?? 0) != 100)
                yield return new ValidationResult("Sum of StdDest_Weight_* must be 100.",
                    new[] {
                    nameof(StandardDestinationWeight),
                    nameof(SecondaryDestination2Weight),
                    nameof(SecondaryDestination3Weight),
                    nameof(SecondaryDestination4Weight),
                    nameof(SecondaryDestination5Weight) });
        }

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
            if (op == ActionOp.Add && string.IsNullOrWhiteSpace(StandardDestination))
                yield return new ValidationResult("StandardDestination required for Add.", new[] { nameof(StandardDestination) });
        }
    }
}
