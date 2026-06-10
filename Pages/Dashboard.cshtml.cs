using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentSupportInsights.Models;
using StudentSupportInsights.Services;

namespace StudentSupportInsights.Pages;

public class DashboardModel : PageModel
{
    private readonly DataStore _store;
    public DashboardModel(DataStore store) => _store = store;

    public bool HasData => _store.HasData;
    public AnalysisResult? Analysis => _store.Analysis;

    // JSON blobs consumed by Chart.js in the view
    public string RiskJson { get; private set; } = "{}";
    public string InternetJson { get; private set; } = "{}";
    public string DeviceJson { get; private set; } = "{}";
    public string SupportJson { get; private set; } = "{}";
    public string ConfidenceJson { get; private set; } = "{}";

    public IActionResult OnGet()
    {
        if (!_store.HasData) return Page();

        var a = _store.Analysis!;
        RiskJson       = Json(a.RiskDistribution);
        InternetJson   = Json(a.InternetDistribution);
        DeviceJson     = Json(a.DeviceDistribution);
        SupportJson    = Json(a.SupportNeedDistribution);
        ConfidenceJson = JsonSerializer.Serialize(new
        {
            labels = new[] { "Digital", "Programming", "AI Familiarity" },
            values = new[] {
                double.Parse(a.AvgDigitalConfidence.ToString("0.0")),
                double.Parse(a.AvgProgrammingConfidence.ToString("0.0")),
                double.Parse(a.AvgAiFamiliarity.ToString("0.0"))
            }
        });
        return Page();
    }

    private static string Json(Dictionary<string, int> d) => JsonSerializer.Serialize(new
    {
        labels = d.Keys.ToArray(),
        values = d.Values.ToArray()
    });
}
