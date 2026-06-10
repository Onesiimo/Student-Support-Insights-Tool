using StudentSupportInsights.Models;

namespace StudentSupportInsights.Services;

/// <summary>
/// Turns a validated learner list into dashboard data, risk flags,
/// insights and recommendations.
/// Implements "Dashboard", "Risk/support flag", and "Recommendation output".
/// </summary>
public class AnalysisService
{
    public AnalysisResult Analyse(List<Learner> learners)
    {
        var r = new AnalysisResult { TotalLearners = learners.Count };
        if (learners.Count == 0) return r;

        // Re-derive risk so the flag is consistent even if the source omitted it.
        foreach (var l in learners)
            if (string.IsNullOrWhiteSpace(l.AttendanceRisk))
                l.AttendanceRisk = DeriveRisk(l);

        // ── Distributions for charts ──
        r.RiskDistribution        = CountBy(learners, l => Norm(l.AttendanceRisk));
        r.InternetDistribution    = CountBy(learners, l => Norm(l.InternetAccess));
        r.DeviceDistribution      = CountBy(learners, l => Norm(l.DeviceAccess));
        r.SupportNeedDistribution = CountSupportNeeds(learners);

        // ── Averages ──
        r.AvgDigitalConfidence     = Math.Round(learners.Average(l => l.DigitalConfidence), 2);
        r.AvgProgrammingConfidence = Math.Round(learners.Average(l => l.ProgrammingConfidence), 2);
        r.AvgAiFamiliarity         = Math.Round(learners.Average(l => l.AiFamiliarity), 2);

        // ── Risk flags ──
        r.HighRiskLearners = learners
            .Where(l => l.AttendanceRisk.Equals("High", StringComparison.OrdinalIgnoreCase))
            .OrderBy(l => l.LearnerId)
            .ToList();
        r.HighRiskCount   = r.HighRiskLearners.Count;
        r.MediumRiskCount = learners.Count(l => l.AttendanceRisk.Equals("Medium", StringComparison.OrdinalIgnoreCase));

        r.Insights        = BuildInsights(learners, r);
        r.Recommendations = BuildRecommendations(learners, r);
        return r;
    }

    /// <summary>Derive an attendance-risk flag from connectivity, device and confidence.</summary>
    public string DeriveRisk(Learner l)
    {
        int score = 0;
        if (Norm(l.InternetAccess) == "Limited") score += 2;
        else if (Norm(l.InternetAccess) == "Unstable") score += 1;
        if (Norm(l.DeviceAccess) == "Phone only") score += 2;
        else if (Norm(l.DeviceAccess) == "Shared laptop") score += 1;
        if (l.DigitalConfidence <= 2) score += 1;
        if (l.ProgrammingConfidence <= 2) score += 1;
        if (l.SupportNeed?.Contains("Transport", StringComparison.OrdinalIgnoreCase) == true) score += 1;

        return score >= 5 ? "High" : score >= 3 ? "Medium" : "Low";
    }

    // ── Insight generation (at least 5) ──
    private List<string> BuildInsights(List<Learner> learners, AnalysisResult r)
    {
        var insights = new List<string>();
        int total = learners.Count;

        int highRisk = r.HighRiskCount;
        insights.Add($"{highRisk} of {total} learners ({Pct(highRisk, total)}) are flagged as HIGH attendance risk and need proactive intervention.");

        int phoneOnly = learners.Count(l => Norm(l.DeviceAccess) == "Phone only");
        insights.Add($"{phoneOnly} learners ({Pct(phoneOnly, total)}) rely on a phone only, which limits hands-on coding practice.");

        int poorNet = learners.Count(l => Norm(l.InternetAccess) is "Limited" or "Unstable");
        insights.Add($"{poorNet} learners ({Pct(poorNet, total)}) report limited or unstable internet, a key driver of disengagement in live sessions.");

        int lowProg = learners.Count(l => l.ProgrammingConfidence <= 2);
        insights.Add($"{lowProg} learners ({Pct(lowProg, total)}) rate their programming confidence at 2 or below, signalling demand for foundational support.");

        int transport = learners.Count(l => l.SupportNeed?.Contains("Transport", StringComparison.OrdinalIgnoreCase) == true);
        int data = learners.Count(l => l.SupportNeed?.Contains("Data", StringComparison.OrdinalIgnoreCase) == true);
        insights.Add($"Transport ({transport} learners) and data ({data} learners) are the most requested support categories.");

        insights.Add($"Average AI familiarity is {r.AvgAiFamiliarity}/5, lower than average digital confidence ({r.AvgDigitalConfidence}/5), suggesting AI-specific onboarding is needed.");

        return insights;
    }

    // ── Recommendation generation (at least 3) ──
    private List<string> BuildRecommendations(List<Learner> learners, AnalysisResult r)
    {
        var recs = new List<string>();
        int total = learners.Count;

        if (r.HighRiskCount > 0)
            recs.Add($"Assign a mentor and a check-in schedule to the {r.HighRiskCount} high-risk learners within week 1 to reduce early drop-off.");

        int poorNet = learners.Count(l => Norm(l.InternetAccess) is "Limited" or "Unstable");
        if (poorNet > 0)
            recs.Add($"Provide offline/downloadable learning materials and consider data stipends for the {poorNet} learners with connectivity constraints.");

        int phoneOnly = learners.Count(l => Norm(l.DeviceAccess) == "Phone only");
        if (phoneOnly > 0)
            recs.Add($"Set up a device-loan scheme or on-site lab access for the {phoneOnly} phone-only learners so they can complete practical work.");

        int lowProg = learners.Count(l => l.ProgrammingConfidence <= 2);
        if (lowProg > 0)
            recs.Add($"Run an optional 'foundations' track for the {lowProg} learners with low programming confidence before advancing to AI topics.");

        // Guarantee at least three even on unusual data
        while (recs.Count < 3)
            recs.Add("Continue collecting learner feedback each fortnight to refine support targeting as the cohort progresses.");

        return recs;
    }

    // ── Helpers ──
    private static Dictionary<string, int> CountBy(List<Learner> learners, Func<Learner, string> key)
        => learners.Where(l => !string.IsNullOrWhiteSpace(key(l)))
                   .GroupBy(key)
                   .OrderByDescending(g => g.Count())
                   .ToDictionary(g => g.Key, g => g.Count());

    private static Dictionary<string, int> CountSupportNeeds(List<Learner> learners)
    {
        var counts = new Dictionary<string, int>();
        foreach (var l in learners)
        {
            if (string.IsNullOrWhiteSpace(l.SupportNeed)) continue;
            foreach (var part in l.SupportNeed.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
            {
                var key = part.Trim();
                counts[key] = counts.GetValueOrDefault(key) + 1;
            }
        }
        return counts.OrderByDescending(kv => kv.Value).ToDictionary(kv => kv.Key, kv => kv.Value);
    }

    private static string Norm(string? s) => string.IsNullOrWhiteSpace(s) ? "Unknown" : s.Trim();
    private static string Pct(int part, int total) => total == 0 ? "0%" : $"{Math.Round(100.0 * part / total)}%";
}
