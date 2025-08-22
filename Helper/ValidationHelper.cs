using A1.BulkExport.Model.Base;
using A1.BulkExport.Type;
using System.ComponentModel.DataAnnotations;

namespace A1.Bulk;

/// <summary>
/// Provides helper methods for validating objects using
/// <see cref="System.ComponentModel.DataAnnotations"/> attributes
/// and custom <see cref="IActionAwareValidatable"/> rules.
/// </summary>
public static class ValidationHelper
{
    /// <summary>
    /// Validates an object against data annotation attributes and,
    /// if applicable, additional rules defined in
    /// <see cref="IActionAwareValidatable"/> for the given operation.
    /// </summary>
    /// <param name="obj">The object instance to validate.</param>
    /// <param name="op">The action context (Add/Set/Remove).</param>
    /// <returns>
    /// A list of <see cref="ValidationResult"/> instances.
    /// The list is empty if the object is valid.
    /// </returns>
    /// <remarks>
    /// - Uses <see cref="Validator.TryValidateObject(object, ValidationContext, ICollection{ValidationResult}, bool)"/>  
    ///   to validate all annotated properties.  
    /// - If the object implements <see cref="IActionAwareValidatable"/>,  
    ///   its <c>ValidateForOperation</c> method is called and results are appended.
    /// </remarks>
    public static List<ValidationResult> ValidateObject(object obj, ActionOp op)
    {
        var results = new List<ValidationResult>();
        var ctx = new ValidationContext(obj);
        Validator.TryValidateObject(obj, ctx, results, validateAllProperties: true);
        if (obj is IActionAwareValidatable actionAware)
            results.AddRange(actionAware.ValidateForOperation(op));
        return results;
    }
}
