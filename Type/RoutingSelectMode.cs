namespace A1.BulkExport.Type
{
    /// <summary>
    /// Routing selection behavior for VPN subscriber.
    /// </summary>
    public enum RoutingSelectMode 
    {
        /// <summary>
        /// Standard routing (default).
        /// </summary>
        Standard = 0,

        /// <summary>
        /// Weighted routing (1–100).
        /// </summary>
        Weighted = 1,

        /// <summary>
        /// Secondary routing (2).
        /// </summary>
        Secondary = 2 
    }
}
