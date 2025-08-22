using A1.Bulk;
using A1.BulkExport.Model;
using A1.BulkExport.Model.Base;
using A1.BulkExport.Type;
using Microsoft.Extensions.Configuration;
using System.Globalization;

internal class Program
{
    static void Main(string[] args)
    {
        var config = new ConfigurationBuilder()
      .SetBasePath(AppContext.BaseDirectory)
      .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
      .Build();

        var exportCfg = config.GetSection("Export");
        var outDir = Path.GetFullPath(exportCfg.GetValue<string>("OutputDirectory") ?? "out");
        Directory.CreateDirectory(outDir);
        int vpnId = 12345;

        // ----- Sample data -----
        var subs = new List<VpnSubscriber>
        {
            new()
            {
                Action = ActionOp.Add,
                VpnId = vpnId,
                PrivateNumber = "1001",
                StandardDestination = "+43123456789",
                StandardDestinationWeight = 100,
                RoutingMode = RoutingSelectMode.Standard,
                IncomingProfileBypass = false
            },
            new()
            {
                Action = ActionOp.Remove,
                VpnId = vpnId,
                PrivateNumber = "1002"
            }
        };

        var tdr = new List<TimeDependentRouting>
        {
            new()
            {
                Action = ActionOp.Add,
                VpnId = vpnId,
                PrivateNumber = "2001",
                TimeWindowId = 1,
                Frequency = TdrFrequency.Everyday,
                BeginTimestamp = DateTime.ParseExact("20250101080000","yyyyMMddHHmmss", CultureInfo.InvariantCulture),
                EndTimestamp   = DateTime.ParseExact("20250101160000","yyyyMMddHHmmss", CultureInfo.InvariantCulture),
                RoutingGroupId = 1
            },
            new()
            {
                Action = ActionOp.Set,
                VpnId = vpnId,
                PrivateNumber = "2001",
                TimeWindowId = 1,
                Frequency = TdrFrequency.Everyday
            }
        };

        var vpnAcc = new List<VpnAccount>
        {
            new()
            {
                Action = ActionOp.Set,
                VpnId = vpnId,
                IncomingProfileName = "Default-In",
                IncomingProfileBypass = false,
                BreakdownRoutingEnabled = true
            }
        };

        var rg = new List<RoutingGroup>
        {
            new()
            {
                Action = ActionOp.Add,
                VpnId = vpnId,
                PrivateNumber = "2001",
                RoutingGroupId = 1,
                Scenario = DestinationSelect.Standard,
                NoAnswerTimerStandardDestSeconds = 20
            }
        };

        // Collect issues across all model lists (add more lists as needed)
        var issues = new List<ValidationIssue>();
        issues.AddRange(CollectIssues(subs, s => $"PrivateNumber={s.PrivateNumber}"));

        // Build & save HTML report
        var html = EmailReport.BuildHtmlReport(issues, "A1 Bulk Validation Report");
        var reportPath = EmailReport.SaveHtml(html, outDir);
        Console.WriteLine($"Validation report saved: {reportPath}");

        // Optionally send email
        var smtpSection = config.GetSection("Smtp");
        if (smtpSection.Exists() && smtpSection.GetValue<string>("Host") is { Length: > 0 })
        {
            var smtp = smtpSection.Get<SmtpOptions>()!;

            // Attach generated CSVs if present
            var attachments = Directory.GetFiles(outDir, "*.csv");

            try
            {
                EmailReport.SendHtmlReport(html, smtp, attachments);
                Console.WriteLine("Validation report email sent.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to send email: " + ex.Message);
            }
        }
        else
        {
            Console.WriteLine("SMTP not configured. Skipping email send.");
        }

        // ----- Export -----
        A1FileExport.ExportBySpec(subs, outDir, splitByAction: true, validate: true, createEmptyActionFiles: false);
        A1FileExport.ExportBySpec(tdr,  outDir, splitByAction: true, validate: true, createEmptyActionFiles: false);
        A1FileExport.ExportBySpec(vpnAcc, outDir, splitByAction: true, validate: true, createEmptyActionFiles: false);
        A1FileExport.ExportBySpec(rg, outDir, splitByAction: true, validate: true, createEmptyActionFiles: false);

        Console.WriteLine($"Done. Check folder: {outDir}");
    }

    static IEnumerable<ValidationIssue> CollectIssues<T>(IEnumerable<T> records, Func<T, string> keySelector)
       where T : BulkRecordBase
    {
        foreach (var r in records)
        {
            var errs = ValidationHelper.ValidateObject(r, r.Action);
            foreach (var e in errs)
            {
                yield return new ValidationIssue(
                    Model: typeof(T).Name,
                    Action: r.Action,
                    VpnId: r.VpnId,
                    Key: keySelector(r),
                    Message: e.ErrorMessage ?? "Validation error",
                    Members: (e.MemberNames?.ToArray() ?? Array.Empty<string>())
                );
            }
        }
    }
}
