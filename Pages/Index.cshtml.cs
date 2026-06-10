using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using StudentSupportInsights.Models;
using StudentSupportInsights.Services;

namespace StudentSupportInsights.Pages;

public class IndexModel : PageModel
{
    private readonly DataService _data;
    private readonly AnalysisService _analysis;
    private readonly DataStore _store;
    private readonly IWebHostEnvironment _env;

    public IndexModel(DataService data, AnalysisService analysis, DataStore store, IWebHostEnvironment env)
    {
        _data = data;
        _analysis = analysis;
        _store = store;
        _env = env;
    }

    [BindProperty]
    public IFormFile? Upload { get; set; }

    public ValidationResult? Validation { get; private set; }
    public string? Message { get; private set; }
    public bool Success { get; private set; }

    public void OnGet()
    {
        if (_store.HasData)
        {
            Validation = _store.Validation;
            Success = true;
        }
    }

    public IActionResult OnPostUpload()
    {
        if (Upload is null || Upload.Length == 0)
        {
            Message = "Please choose a CSV file to upload.";
            return Page();
        }
        if (!Upload.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
        {
            Message = "Only .csv files are supported in this prototype.";
            return Page();
        }

        using var stream = Upload.OpenReadStream();
        return Process(stream);
    }

    public IActionResult OnPostSample()
    {
        var path = Path.Combine(_env.WebRootPath, "sample", "sample_learners.csv");
        if (!System.IO.File.Exists(path))
        {
            Message = "Sample file not found.";
            return Page();
        }
        using var stream = System.IO.File.OpenRead(path);
        return Process(stream);
    }

    public IActionResult OnPostClear()
    {
        _store.Clear();
        Message = "Dataset cleared.";
        return Page();
    }

    private IActionResult Process(Stream stream)
    {
        try
        {
            var learners = _data.ParseCsv(stream);
            if (learners.Count == 0)
            {
                Message = "No rows found. Check the file has a header row and data.";
                return Page();
            }

            var validation = _data.Validate(learners);
            var analysis = _analysis.Analyse(learners);
            _store.Set(learners, validation, analysis);

            Validation = validation;
            Success = true;
            Message = $"Loaded {learners.Count} learners. " +
                      (validation.HasErrors
                        ? $"{validation.Issues.Count} issue(s) found — see below."
                        : "No blocking issues found.");
        }
        catch (Exception ex)
        {
            Message = $"Could not read the file: {ex.Message}";
        }
        return Page();
    }
}
