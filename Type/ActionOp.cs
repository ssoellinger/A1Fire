namespace A1.BulkExport.Type
{

    /// <summary>
    /// Row operation for bulk import.
    /// </summary>
    public enum ActionOp 
    {
        /// <summary>
        /// Add a new record.
        /// </summary>
        Add = 1,

        /// <summary>
        /// Set an existing record.
        /// </summary>
        Set = 2,

        /// <summary>
        /// Remove an existing record.
        /// </summary>
        Remove = 3 
    }

}
