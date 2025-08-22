using A1.BulkExport.CSVHelper;
using A1.BulkExport.Model;
using A1.BulkExport.Model.Base;
using A1.BulkExport.Type;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.Configuration.Attributes;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace A1.Bulk;

/// <summary>
/// Exports in-memory objects as A1-spec CSVs, optionally split by action.
/// </summary>
public static class A1FileExport
{
    // Mapping from model type to file base + code (matches A1 spec naming we defined)
    private static readonly Dictionary<Type, (string Base, string Code)> Map = new()
    {
        { typeof(VpnAccount), ("vpn_account", "ACC") },
        { typeof(CorporateNumberStdExt), ("corporate_numbers_std_ext", "CNS") },
        { typeof(DestinationDependentRouting), ("destination_dependent_routing", "DDR") },
        { typeof(OriginDependentRouting), ("origin_dependent_routing", "ODR") },
        { typeof(BreakdownRouting), ("breakdown_routing", "BDR") },
        { typeof(ProfileBlocklist), ("profile_blocklist", "PBL") },
        { typeof(ProfileAllowlist), ("profile_allowlist", "PWL") },
        { typeof(VpnSubscriber), ("vpn_subscriber", "SUB") },
        { typeof(RoutingGroup), ("routing_group", "CRG") },
        { typeof(TimeDependentRouting), ("time_dependent_routing", "TDR") },
        { typeof(OriginDependentRoutingSubscriber), ("origin_dependent_routing_subscriber", "ORN") },
        { typeof(HuntingGroup), ("hunting_group", "HGR") },
        { typeof(HuntingGroupAllowlist), ("hunting_group_allowlist", "HGW") },
    };

    private static string ActionToToken(ActionOp op) => op switch
    {
        ActionOp.Add    => "add",
        ActionOp.Set    => "set",
        ActionOp.Remove => "remove",
        _ => throw new ArgumentOutOfRangeException(nameof(op))
    };

    /// <summary>
    /// Builds the output file name for the given type <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The model type to export.</typeparam>
    /// <param name="op">
    /// The action (Add/Set/Remove). Required if <paramref name="splitByAction"/> is <c>true</c>.
    /// </param>
    /// <param name="splitByAction">
    /// If <c>true</c>, include the action token in the file name; otherwise only base and code.
    /// </param>
    /// <returns>
    /// The file name matching the A1 specification, e.g. <c>vpn_account_add_ACC.csv</c>.
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown if the type has no file mapping.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// Thrown if <paramref name="splitByAction"/> is <c>true</c> and <paramref name="op"/> is <c>null</c>.
    /// </exception>
    public static string GetFileNameFor<T>(ActionOp? op = null, bool splitByAction = false)
    {
        if (!Map.TryGetValue(typeof(T), out var m))
            throw new InvalidOperationException($"No file mapping for {typeof(T).Name}.");
        return splitByAction
            ? $"{m.Base}_{ActionToToken(op ?? throw new ArgumentNullException(nameof(op)))}_{m.Code}.csv"
            : $"{m.Base}_{m.Code}.csv";
    }

    /// <summary>
    /// Exports a collection of in-memory records as CSV files according to the A1 specification.
    /// </summary>
    /// <typeparam name="T">The record type (must be annotated with CsvHelper attributes).</typeparam>
    /// <param name="records">The records to export.</param>
    /// <param name="directory">The target directory to write CSV files to (created if missing).</param>
    /// <param name="splitByAction">If <c>true</c>, writes one file per action (add/set/remove).</param>
    /// <param name="validate">
    /// If <c>true</c>, validates records using DataAnnotations and
    /// <see cref="IActionAwareValidatable"/> before exporting.
    /// </param>
    /// <param name="createEmptyActionFiles">
    /// If <c>true</c>, creates empty CSV files (headers only) for missing actions.
    /// </param>
    /// <param name="throwOnValidationError">
    /// If <c>true</c>, throws on validation errors; otherwise skips invalid records.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// Thrown if <paramref name="records"/> is <c>null</c>.
    /// </exception>
    /// <exception cref="ValidationException">
    /// Thrown if <paramref name="throwOnValidationError"/> is <c>true</c> and validation fails.
    /// </exception>
    public static void ExportBySpec<T>(
        IEnumerable<T> records,
        string directory,
        bool splitByAction = true,
        bool validate = true,
        bool createEmptyActionFiles = false,
        bool throwOnValidationError = false
    ) where T : class
    {
        if (records is null) throw new ArgumentNullException(nameof(records));
        Directory.CreateDirectory(directory);

        // Validate (DataAnnotations + IActionAwareValidatable)
        var valid = new List<T>();
        foreach (var rec in records)
        {
            if (!validate) { valid.Add(rec); continue; }

            var errs = new List<ValidationResult>();
            var ctx  = new ValidationContext(rec!);
            Validator.TryValidateObject(rec!, ctx, errs, true);

            var action = GetAction(rec);
            if (rec is IActionAwareValidatable aav)
                errs.AddRange(aav.ValidateForOperation(action));

            if (errs.Count == 0) valid.Add(rec);
            else if (throwOnValidationError)
                throw new System.ComponentModel.DataAnnotations.ValidationException($"Validation failed for {typeof(T).Name} ({action}): " +
                    string.Join("; ", errs.Select(e => e.ErrorMessage)));
            // else: skip invalid
        }

        if (!splitByAction)
        {
            var single = Path.Combine(directory, GetFileNameFor<T>(splitByAction: false));
            if (valid.Count == 0)
            {
                if (createEmptyActionFiles) WriteHeaderOnly<T>(single);
                return;
            }
            WriteRecords(single, valid);
            return;
        }

        // Split by action
        var add = new List<T>(); var set = new List<T>(); var rem = new List<T>();
        foreach (var rec in valid)
        {
            switch (GetAction(rec))
            {
                case ActionOp.Add:    add.Add(rec); break;
                case ActionOp.Set:    set.Add(rec); break;
                case ActionOp.Remove: rem.Add(rec); break;
            }
        }

        WriteGroup(add, ActionOp.Add);
        WriteGroup(set, ActionOp.Set);
        WriteGroup(rem, ActionOp.Remove);

        void WriteGroup(List<T> list, ActionOp op)
        {
            var path = Path.Combine(directory, GetFileNameFor<T>(op, splitByAction: true));
            if (list.Count > 0) WriteRecords(path, list);
            else if (createEmptyActionFiles) WriteHeaderOnly<T>(path);
        }
    }

    private static ActionOp GetAction<T>(T rec)
    {
        var t = rec!.GetType();
        var p = t.GetProperty("Action") ?? t.GetProperty("Operation");
        if (p == null) throw new InvalidOperationException($"Type {t.Name} has no Action/Operation property.");
        var val = p.GetValue(rec) ?? throw new InvalidOperationException($"Action/Operation is null on {t.Name}.");
        return (ActionOp)val;
    }

    private static void WriteRecords<T>(string path, IEnumerable<T> data)
    {
        using var writer = new StreamWriter(path);
        using var csv = A1Csv.CreateWriter(writer); // uses converters/config
        csv.WriteRecords(data);
    }

    // Header-only file using [Index]/[Name] attributes.
    private static void WriteHeaderOnly<T>(string path)
    {
        using var writer = new StreamWriter(path);
        var cfg = new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
        {
            Delimiter = ";",
            HasHeaderRecord = true,
            PrepareHeaderForMatch = args => args.Header
        };
        using var csv = new CsvWriter(writer, cfg);

        var props = typeof(T).GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)
            .Select(p => new
            {
                Idx  = p.GetCustomAttribute<IndexAttribute>()?.Index ?? int.MaxValue,
                Name = p.GetCustomAttribute<NameAttribute>()?.Names?.FirstOrDefault() ?? p.Name
            })
            .OrderBy(x => x.Idx)
            .ThenBy(x => x.Name, StringComparer.Ordinal)
            .Select(x => x.Name);

        foreach (var h in props) csv.WriteField(h);
        csv.NextRecord();
    }
}
