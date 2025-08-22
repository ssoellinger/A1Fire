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
    /// Routing Group (Kap. 2.10).
    /// </summary>
    public sealed class RoutingGroup 
        : BulkRecordBase,
        IActionAwareValidatable
    {
        /// <summary>
        /// Private number this routing group belongs to (1–10 digits).
        /// </summary>
        [Index(2), Required, RegularExpression(Patterns.PrivateDigits_1_10), Name("PrivateNumber")]
        public string PrivateNumber { get; set; } = null!;

        /// <summary>
        /// Routing group ID (1–8).
        /// </summary>
        [Index(3), Range(1, 8), Name("RoutingGroupId")]
        public int RoutingGroupId { get; set; }

        /// <summary>
        /// Scenario (0=Standard,1=Busy,2=NoAnswer,3=RouteSelectFailure).
        /// </summary>
        [Index(4), Name("DestinationSelect")]
        public DestinationSelect? Scenario { get; set; }

        /// <summary>
        /// Busy primary destination.
        /// </summary>
        [Index(5), Name("BusyDestination_1")]
        public string? BusyDestinationPrimary { get; set; }

        /// <summary>
        /// Busy primary announcement.
        /// </summary>
        [Index(6), Name("BusyAnnouncement_1")]
        public string? BusyAnnouncementPrimary { get; set; }

        /// <summary>
        /// Busy secondary destination.
        /// </summary>
        [Index(7), Name("BusyDestination_2")]
        public string? BusyDestinationSecondary { get; set; }

        /// <summary>
        /// Busy secondary announcement.
        /// </summary>
        [Index(8), Name("BusyAnnouncement_2")]
        public string? BusyAnnouncementSecondary { get; set; }

        /// <summary>
        /// Busy tertiary destination.
        /// </summary>
        [Index(9), Name("BusyDestination_3")]
        public string? BusyDestinationTertiary { get; set; }

        /// <summary>
        /// Busy tertiary announcement.
        /// </summary>
        [Index(10), Name("BusyAnnouncement_3")]
        public string? BusyAnnouncementTertiary { get; set; }

        /// <summary>
        /// NoAnswer primary destination.
        /// </summary>
        [Index(11), Name("NoAnswerDestination_1")]
        public string? NoAnswerDestinationPrimary { get; set; }

        /// <summary>
        /// NoAnswer primary announcement.
        /// </summary>
        [Index(12), Name("NoAnswerAnnouncement_1")]
        public string? NoAnswerAnnouncementPrimary { get; set; }

        /// <summary>
        /// NoAnswer secondary destination.
        /// </summary>
        [Index(13), Name("NoAnswerDestination_2")]
        public string? NoAnswerDestinationSecondary { get; set; }

        /// <summary>
        /// NoAnswer secondary announcement.
        /// </summary>
        [Index(14), Name("NoAnswerAnnouncement_2")]
        public string? NoAnswerAnnouncementSecondary { get; set; }

        /// <summary>
        /// NoAnswer tertiary destination.
        /// </summary>
        [Index(15), Name("NoAnswerDestination_3")]
        public string? NoAnswerDestinationTertiary { get; set; }

        /// <summary>
        /// NoAnswer tertiary announcement.
        /// </summary>
        [Index(16), Name("NoAnswerAnnouncement_3")]
        public string? NoAnswerAnnouncementTertiary { get; set; }

        /// <summary>
        /// RouteSelectFailure primary destination.
        /// </summary>
        [Index(17), Name("RouteSelectFailureDestination_1")]
        public string? RouteSelectFailureDestinationPrimary { get; set; }

        /// <summary>
        /// RouteSelectFailure primary announcement.
        /// </summary>
        [Index(18), Name("RouteSelectFailureAnnouncement_1")]
        public string? RouteSelectFailureAnnouncementPrimary { get; set; }

        /// <summary>
        /// RouteSelectFailure secondary destination.
        /// </summary>
        [Index(19), Name("RouteSelectFailureDestination_2")]
        public string? RouteSelectFailureDestinationSecondary { get; set; }

        /// <summary>
        /// RouteSelectFailure secondary announcement.
        /// </summary>
        [Index(20), Name("RouteSelectFailureAnnouncement_2")]
        public string? RouteSelectFailureAnnouncementSecondary { get; set; }

        /// <summary>
        /// RouteSelectFailure tertiary destination.
        /// </summary>
        [Index(21), Name("RouteSelectFailureDestination_3")]
        public string? RouteSelectFailureDestinationTertiary { get; set; }

        /// <summary>
        /// RouteSelectFailure tertiary announcement.
        /// </summary>
        [Index(22), Name("RouteSelectFailureAnnouncement_3")]
        public string? RouteSelectFailureAnnouncementTertiary { get; set; }

        /// <summary>
        /// No-answer timer for standard destination (seconds, 1–300).
        /// </summary>
        [Index(23), Range(1, 300), Name("NoAnswerTimerForStandardDest")]
        public int? NoAnswerTimerStandardDestSeconds { get; set; }

        /// <summary>
        /// No-answer timer for first cascade (seconds, 1–300).
        /// </summary>
        [Index(24), Range(1, 300), Name("NoAnswerTimerForFirstCascade")]
        public int? NoAnswerTimerFirstCascadeSeconds { get; set; }

        /// <summary>
        /// No-answer timer for second cascade (seconds, 1–300).
        /// </summary>
        [Index(25), Range(1, 300), Name("NoAnswerTimerForSecondCascade")]
        public int? NoAnswerTimerSecondCascadeSeconds { get; set; }

        /// <summary>
        /// Secondary (fallback) destination.
        /// </summary>
        [Index(26), Name("SecondaryDestination")]
        public string? SecondaryDestination { get; set; }

        /// <summary>
        /// User-specified announcement.
        /// </summary>
        [Index(27), Name("UserSpecifiedAnnouncement")]
        public string? UserSpecifiedAnnouncement { get; set; }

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
            if (RoutingGroupId < 1 || RoutingGroupId > 8)
                yield return new ValidationResult("RoutingGroupId must be 1..8.", new[] { nameof(RoutingGroupId) });
        }
    }
}
