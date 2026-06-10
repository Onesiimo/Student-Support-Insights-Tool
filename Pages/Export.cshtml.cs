using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentSupportInsights.Services;

namespace StudentSupportInsights.Pages;

public class ExportModel : PageModel
{
    private readonly DataStore _store;
    public ExportModel(DataStore store) => _store = store;

    public bool HasData => _store.HasData;
    public string ReportText { get; private set; } = "";

    public void OnGet()
    {
        if (_store.HasData) ReportText = BuildReport();
    }

    public IActionResult OnGetDownload()
    {
        if (!_store.HasData) return RedirectToPage("/Index");
        var bytes = Encoding.UTF8.GetBytes(BuildReport());
        return File(bytes, "text/plain", $"support_insights_report_{DateTime.Now:yyyyMMdd_HHmm}.txt");
    }

    private string BuildReport()
    {
        var a = _store.Analysis!;
        var sb = new StringBuilder();
        sb.AppendLine("STUDENT SUPPORT INSIGHTS REPORT");
        sb.AppendLine("UWC CoLab · Future-Innovation Lab");
        sb.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}");
        sb.AppendLine(new string('=', 60));
        sb.AppendLine();
        sb.AppendLine($"Learners analysed : {a.TotalLearners}");
        sb.AppendLine($"High risk         : {a.HighRiskCount}");
        sb.AppendLine($"Medium risk       : {a.MediumRiskCount}");
        sb.AppendLine($"Avg digital conf. : {a.AvgDigitalConfidence}/5");
        sb.AppendLine($"Avg prog. conf.   : {a.AvgProgrammingConfidence}/5");
        sb.AppendLine($"Avg AI familiarity: {a.AvgAiFamiliarity}/5");
        sb.AppendLine();

        sb.AppendLine("KEY INSIGHTS");
        sb.AppendLine(new string('-', 60));
        int n = 1;
        foreach (var i in a.Insights) sb.AppendLine($"{n++}. {i}");
        sb.AppendLine();

        sb.AppendLine("RECOMMENDATIONS");
        sb.AppendLine(new string('-', 60));
        n = 1;
        foreach (var r in a.Recommendations) sb.AppendLine($"{n++}. {r}");
        sb.AppendLine();

        sb.AppendLine("HIGH-RISK LEARNERS (decision-support only — review before acting)");
        sb.AppendLine(new string('-', 60));
        foreach (var l in a.HighRiskLearners)
            sb.AppendLine($"{l.LearnerId} | {l.InternetAccess} | {l.DeviceAccess} | prog {l.ProgrammingConfidence} | {l.SupportNeed}");
        sb.AppendLine();

        sb.AppendLine("PRIVACY NOTICE");
        sb.AppendLine(new string('-', 60));
        sb.AppendLine("This report is based on synthetic/anonymised data processed for");
        sb.AppendLine("learner-support planning. Risk flags are advisory and must be");
        sb.AppendLine("reviewed by a human facilitator. No automated action is taken on");
        sb.AppendLine("any learner. Data is held in memory for the session only.");
        return sb.ToString();
    }
}
