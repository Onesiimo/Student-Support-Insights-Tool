namespace StudentSupportInsights.Models;

/// <summary>
/// Holds the outcome of validating an uploaded dataset.
/// </summary>
public class ValidationResult
{
    public int TotalRows { get; set; }
    public int ValidRows { get; set; }
    public List<string> Issues { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
    public bool HasErrors => Issues.Count > 0;
}

/// <summary>
/// Aggregated results used to drive the dashboard, risk flags and recommendations.
/// </summary>
public class AnalysisResult
{
    public int TotalLearners { get; set; }

    // Chart data: category -> count
    public Dictionary<string, int> RiskDistribution { get; set; } = new();
    public Dictionary<string, int> InternetDistribution { get; set; } = new();
    public Dictionary<string, int> DeviceDistribution { get; set; } = new();
    public Dictionary<string, int> SupportNeedDistribution { get; set; } = new();

    // Average confidence scores
    public double AvgDigitalConfidence { get; set; }
    public double AvgProgrammingConfidence { get; set; }
    public double AvgAiFamiliarity { get; set; }

    // Learners flagged as needing support
    public List<Learner> HighRiskLearners { get; set; } = new();
    public int HighRiskCount { get; set; }
    public int MediumRiskCount { get; set; }

    // Generated insights and recommendations
    public List<string> Insights { get; set; } = new();
    public List<string> Recommendations { get; set; } = new();
}
