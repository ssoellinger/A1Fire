namespace A1.BulkExport.Helper
{
    /// <summary>Common regex patterns for field validation.</summary>
    public static class Patterns
    {
        /// <summary>
        /// 1–10 digits (private/internal numbers).
        /// </summary>
        public const string PrivateDigits_1_10 = @"^\d{1,10}$";

        /// <summary>
        /// Exactly four digits.
        /// </summary>
        public const string FourDigits = @"^\d{4}$";

        /// <summary>
        /// Corporate +43… up to 20 total chars.
        /// </summary>
        public const string CorporateNumber = @"^\+43\d{0,17}$";

        /// <summary>
        /// Time HHmm (0000–2359).
        /// </summary>
        public const string HHmm = @"^(?:[01]\d|2[0-3])[0-5]\d$";
    }
}
