namespace A1.BulkExport.Model.Base
{
    using A1.BulkExport.Converter;
    using A1.BulkExport.Type;
    using CsvHelper.Configuration.Attributes;
    using System;

    /// <summary
    /// >Common columns present in every table.
    /// </summary>
    public abstract class BulkRecordBase
    {
        /// <summary>
        /// Operation type A/S/R.
        /// </summary>
        [Index(0), Name("Action"), TypeConverter(typeof(ActionOpConverter))]
        public ActionOp Action { get; set; }

        /// <summary>
        /// Numeric VPN identifier.
        /// </summary>
        [Index(1), Name("VpnId")]
        public int VpnId { get; set; }
    }
}
