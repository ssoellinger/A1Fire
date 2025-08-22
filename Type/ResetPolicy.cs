namespace A1.BulkExport.Type
{
    /// <summary>
    /// Hunting group reset policy (CSV: 0..3).
    /// </summary>
    public enum ResetPolicy
    {
        /// <summary>
        /// No reset – the next call starts from the next member in sequence.
        /// </summary>
        NoReset = 0,

        /// <summary>
        /// Reset daily at the time specified in the ResetTime column.
        /// </summary>
        ResetDailyAtConfiguredTime = 1,

        /// <summary>
        /// Reset after each call.
        /// </summary>
        ResetAfterEachCall = 2,

        /// <summary>
        /// Reset according to a custom schedule configured in the PBX.
        /// </summary>
        CustomResetSchedule = 3
    }
}
