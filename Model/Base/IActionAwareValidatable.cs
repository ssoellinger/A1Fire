namespace A1.BulkExport.Model.Base
{
    using A1.BulkExport.Type;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;


    /// <summary>
    /// Add per-action validation for an export record.
    /// </summary>
    public interface IActionAwareValidatable
    {
        /// <summary>Validates the record for the given operation.</summary>
        /// <param name="op">The operation being performed (Add, Set, Remove).</param>
        /// <returns>A sequence of <see cref="ValidationResult"/> errors; empty if valid.</returns>
        IEnumerable<ValidationResult> ValidateForOperation(ActionOp op);
    }
}
