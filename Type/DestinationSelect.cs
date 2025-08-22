namespace A1.BulkExport.Type
{

    /// <summary>
    /// Routing destination block selector.
    /// </summary>
    public enum DestinationSelect 
    {
        /// <summary>
        /// Standard destination (default).
        /// </summary>
        Standard = 0,

        /// <summary>
        /// Busy destination.
        /// </summary>
        Busy = 1,

        /// <summary>
        /// No answer destination.
        /// </summary>
        NoAnswer = 2,

        /// <summary>
        /// Route select failure destination.
        /// </summary>
        RouteSelectFailure = 3 
    }
}
