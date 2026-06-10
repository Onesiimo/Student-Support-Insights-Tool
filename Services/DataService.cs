using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using StudentSupportInsights.Models;

namespace StudentSupportInsights.Services;

/// <summary>
/// Reads learner data from CSV and validates it.
/// Implements the "Data input" and "Data validation" minimum requirements.
/// </summary>
public class DataService
{
    private static readonly string[] ValidRisk = { "Low", "Medium", "High" };

    /// <summary>
    /// Parse a CSV stream into a list of learners.
    /// Expected headers (case-insensitive, flexible):
    /// Learner ID, Age Band, Province, Device Access, Internet Access,
    /// Digital Confidence, Programming Confidence, AI Familiarity,
    /// Employment Status, Support Need, Attendance Risk, Notes
    /// </summary>
    public List<Learner> ParseCsv(Stream stream)
    {
        var learners = new List<Learner>();
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HeaderValidated = null,   // don't throw on header mismatch
            MissingFieldFound = null, // tolerate missing optional fields
            PrepareHeaderForMatch = args => args.Header.Trim().ToLowerInvariant(),
            TrimOptions = TrimOptions.Trim
        };

        using var reader = new StreamReader(stream);
        using var csv = new CsvReader(reader, config);
        csv.Read();
        csv.ReadHeader();

        while (csv.Read())
        {
            var learner = new Learner
            {
                LearnerId         = Get(csv, "learner id", "learnerid", "id"),
                AgeBand           = Get(csv, "age band", "ageband", "age"),
                Province          = Get(csv, "province / area", "province", "area"),
                DeviceAccess      = Get(csv, "device access", "device"),
                InternetAccess    = Get(csv, "internet access", "internet"),
                DigitalConfidence = GetInt(csv, "digital confidence (1-5)", "digital confidence"),
                ProgrammingConfidence = GetInt(csv, "programming confidence (1-5)", "programming confidence"),
                AiFamiliarity     = GetInt(csv, "ai familiarity (1-5)", "ai familiarity"),
                EmploymentStatus  = Get(csv, "employment status", "employment"),
                SupportNeed       = Get(csv, "support need", "support"),
                AttendanceRisk    = Get(csv, "attendance risk", "risk"),
                Notes             = Get(csv, "notes", "note")
            };
            learners.Add(learner);
        }
        return learners;
    }

    /// <summary>
    /// Validate the dataset: missing values, invalid ranges, duplicates.
    /// </summary>
    public ValidationResult Validate(List<Learner> learners)
    {
        var result = new ValidationResult { TotalRows = learners.Count };
        var seenIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int valid = 0;

        for (int i = 0; i < learners.Count; i++)
        {
            var l = learners[i];
            int rowNum = i + 2; // +2 accounts for header row + 1-based display
            bool rowOk = true;

            // Missing Learner ID
            if (string.IsNullOrWhiteSpace(l.LearnerId))
            {
                result.Issues.Add($"Row {rowNum}: missing Learner ID.");
                rowOk = false;
            }
            else if (!seenIds.Add(l.LearnerId))
            {
                result.Issues.Add($"Row {rowNum}: duplicate Learner ID '{l.LearnerId}'.");
                rowOk = false;
            }

            // Confidence ranges 1-5
            CheckRange(result, rowNum, "Digital Confidence", l.DigitalConfidence, ref rowOk);
            CheckRange(result, rowNum, "Programming Confidence", l.ProgrammingConfidence, ref rowOk);
            CheckRange(result, rowNum, "AI Familiarity", l.AiFamiliarity, ref rowOk);

            // Attendance risk value (warning only — we can re-derive it)
            if (!string.IsNullOrWhiteSpace(l.AttendanceRisk) &&
                !ValidRisk.Contains(l.AttendanceRisk, StringComparer.OrdinalIgnoreCase))
            {
                result.Warnings.Add($"Row {rowNum}: unexpected Attendance Risk value '{l.AttendanceRisk}'.");
            }

            // Missing key categorical fields (warning)
            if (string.IsNullOrWhiteSpace(l.InternetAccess))
                result.Warnings.Add($"Row {rowNum}: missing Internet Access.");
            if (string.IsNullOrWhiteSpace(l.DeviceAccess))
                result.Warnings.Add($"Row {rowNum}: missing Device Access.");

            if (rowOk) valid++;
        }

        result.ValidRows = valid;
        return result;
    }

    private static void CheckRange(ValidationResult r, int row, string field, int value, ref bool rowOk)
    {
        if (value < 1 || value > 5)
        {
            r.Issues.Add($"Row {row}: {field} = {value} is out of range (must be 1-5).");
            rowOk = false;
        }
    }

    private static string Get(CsvReader csv, params string[] names)
    {
        foreach (var n in names)
            if (csv.TryGetField<string>(n, out var v) && !string.IsNullOrEmpty(v))
                return v.Trim();
        return "";
    }

    private static int GetInt(CsvReader csv, params string[] names)
    {
        foreach (var n in names)
            if (csv.TryGetField<string>(n, out var v) && int.TryParse(v, out var num))
                return num;
        return 0;
    }
}
