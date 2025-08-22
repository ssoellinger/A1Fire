namespace A1.BulkExport.Type
{
    /// <summary>
    /// Time dependent routing frequency (CSV: 1..7).
    /// </summary>
    public enum TdrFrequency
    {
        /// <summary>
        /// Every day (Monday to Sunday).
        /// </summary>
        Everyday = 1,

        /// <summary>
        /// Monday only.
        /// </summary>
        Monday = 2,

        /// <summary>
        /// Tuesday only.
        /// </summary>
        Tuesday = 3,

        /// <summary>
        /// Wednesday only.
        /// </summary>
        Wednesday = 4,

        /// <summary>
        /// Thursday only.
        /// </summary>
        Thursday = 5,

        /// <summary>
        /// Friday only.
        /// </summary>
        Friday = 6,

        /// <summary>
        /// Saturday only.
        /// </summary>
        Saturday = 7
    }
}
