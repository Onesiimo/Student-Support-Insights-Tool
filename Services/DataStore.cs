using StudentSupportInsights.Models;

namespace StudentSupportInsights.Services;

/// <summary>
/// Holds the currently loaded dataset and its analysis in memory.
/// Single-user prototype scope — no database required.
/// </summary>
public class DataStore
{
    public List<Learner> Learners { get; private set; } = new();
    public ValidationResult? Validation { get; private set; }
    public AnalysisResult? Analysis { get; private set; }
    public bool HasData => Learners.Count > 0;

    public void Set(List<Learner> learners, ValidationResult validation, AnalysisResult analysis)
    {
        Learners = learners;
        Validation = validation;
        Analysis = analysis;
    }

    public void Clear()
    {
        Learners = new();
        Validation = null;
        Analysis = null;
    }
}
