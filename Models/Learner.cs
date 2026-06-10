namespace StudentSupportInsights.Models;

/// <summary>
/// Represents a single learner record from the support survey.
/// </summary>
public class Learner
{
    public string LearnerId { get; set; } = "";
    public string AgeBand { get; set; } = "";
    public string Province { get; set; } = "";
    public string DeviceAccess { get; set; } = "";
    public string InternetAccess { get; set; } = "";
    public int DigitalConfidence { get; set; }
    public int ProgrammingConfidence { get; set; }
    public int AiFamiliarity { get; set; }
    public string EmploymentStatus { get; set; } = "";
    public string SupportNeed { get; set; } = "";
    public string AttendanceRisk { get; set; } = "";
    public string Notes { get; set; } = "";
}
