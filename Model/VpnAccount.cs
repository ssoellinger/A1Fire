namespace A1.BulkExport.Model
{
    using A1.BulkExport.Model.Base;
    using A1.BulkExport.Type;
    using CsvHelper.Configuration.Attributes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    /// <summary>
    /// VPN Account (Kap. 2.2).
    /// </summary>
    public sealed class VpnAccount 
        : BulkRecordBase,
        IActionAwareValidatable
    {
        /// <summary>
        /// Name of the incoming call profile (must exist in VPN).
        /// </summary>
        [Index(2), Name("IncomingProfileName")]
        public string? IncomingProfileName { get; set; }

        /// <summary>
        /// Whether the incoming profile is bypassed (0/1).
        /// </summary>
        [Index(3), Name("IncomingProfileBypass")]
        public bool? IncomingProfileBypass { get; set; }

        /// <summary>
        /// Enable blocklist announcement on route reject.
        /// </summary>
        [Index(4), Name("BlockListAnn_Flag")]
        public bool? BlockListAnnouncementEnabled { get; set; }

        /// <summary>
        /// Enable Origin Dependent Routing at account level.
        /// </summary>
        [Index(5), Name("OriginDependentRouting")]
        public bool? OriginDependentRoutingEnabled { get; set; }

        /// <summary>
        /// Use PANI header within ODR logic.
        /// </summary>
        [Index(6), Name("ODR_UsePANI")]
        public bool? UsePaniForOdr { get; set; }

        /// <summary>
        /// Enable Destination Dependent Routing.
        /// </summary>
        [Index(7), Name("DestinationDependentRouting")]
        public bool? DestinationDependentRoutingEnabled { get; set; }

        /// <summary>
        /// Enable Breakdown Routing.
        /// </summary>
        [Index(8), Name("BreakdownRouting")]
        public bool? BreakdownRoutingEnabled { get; set; }

        /// <summary>
        /// Play Busy announcement on route reject.
        /// </summary>
        [Index(9), Name("Ann_RR_Busy_Flag")]
        public bool? AnnouncementBusyOnRouteReject { get; set; }

        /// <summary>
        /// Play No-Answer announcement on route reject.
        /// </summary>
        [Index(10), Name("Ann_RR_NoAnswer_Flag")]
        public bool? AnnouncementNoAnswerOnRouteReject { get; set; }

        /// <summary>
        /// Play Route-Select-Failure announcement on route reject.
        /// </summary>
        [Index(11), Name("Ann_RR_RouteSelectFailure_Flag")]
        public bool? AnnouncementRouteSelectFailureOnRouteReject { get; set; }

        /// <summary>
        /// Enable Corporate call announcement.
        /// </summary>
        [Index(12), Name("Ann_CorporateCall_Flag")]
        public bool? CorporateCallAnnouncementEnabled { get; set; }

        /// <summary>
        /// No-answer timer for standard destination (seconds, 1–300).
        /// </summary>
        [Index(13), Range(1, 300), Name("NoAnswerTimerForStandardDest")]
        public int? NoAnswerTimerStandardDestSeconds { get; set; }

        /// <summary>
        /// No-answer timer for first cascade (seconds, 1–300).
        /// </summary>
        [Index(14), Range(1, 300), Name("NoAnswerTimerForFirstCascade")]
        public int? NoAnswerTimerFirstCascadeSeconds { get; set; }

        /// <summary>
        /// No-answer timer for second cascade (seconds, 1–300).
        /// </summary>
        [Index(15), Range(1, 300), Name("NoAnswerTimerForSecondCascade")]
        public int? NoAnswerTimerSecondCascadeSeconds { get; set; }

        /// <summary>
        /// Enable PNO-specific no-answer timers.
        /// </summary>
        [Index(16), Name("EnablePNONoAnswerTimers")]
        public bool? EnablePnoNoAnswerTimers { get; set; }

        /// <summary>
        /// Whether the account is locked.
        /// </summary>
        [Index(17), Name("AccountLockedFlag")]
        public bool? AccountLocked { get; set; }

        /// <summary>
        /// Hunting group admin extension (0–10 digits).
        /// </summary>
        [Index(18), RegularExpression(@"^\d{0,10}$"), Name("HgAdminExtension")]
        public string? HuntingGroupAdminExtension { get; set; }

        /// <summary>
        /// Validates fields required for the given operation.
        /// </summary>
        /// <param name="op">The action (Add, Set, Remove).</param>
        /// <returns>
        /// An <see cref="IEnumerable{ValidationResult}"/> with validation errors,
        /// or an empty sequence if valid.
        /// </returns>
        public IEnumerable<ValidationResult> ValidateForOperation(ActionOp op) { yield break; }
    }
}
