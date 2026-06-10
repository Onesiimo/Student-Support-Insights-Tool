# Student Support Insights Tool

A prototype web application for the **UWC CoLab Future-Innovation Lab** that helps
programme staff capture, validate, analyse and interpret learner support-survey data,
and turns it into practical recommendations.

Built with **ASP.NET Core 8 (Razor Pages)** and **C#**.

---

## What it does

| Capability | Where |
| --- | --- |
| Upload / load learner survey data (CSV) | Upload page |
| Validate data — missing values, out-of-range scores, duplicates | Upload page |
| Dashboard with 5 visualisations | Dashboard page |
| Risk/support flagging of learners | Dashboard page |
| Auto-generated insights (6) and recommendations (3–4) | Dashboard page |
| Ethics, consent and privacy notice | Upload page + report |
| Export findings (downloadable .txt report + copy to clipboard) | Export page |

---

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (LTS)
- Any modern browser
- Internet access on first run (Chart.js loads from a CDN; NuGet restores CsvHelper)

---

## How to run

```bash
# 1. From the project folder
cd StudentSupportInsights

# 2. Restore dependencies (first time only)
dotnet restore

# 3. Run
dotnet run
```

The console prints a URL such as `http://localhost:5xxx`. Open it in a browser.

### Quick start
1. On the **Upload** page click **Load sample dataset** (50 synthetic learners ship with the app).
2. Go to **Dashboard** to see charts, risk flags, insights and recommendations.
3. Go to **Export** to download or copy the report.

To use your own data, upload a CSV with these columns (header names are flexible/case-insensitive):

```
Learner ID, Age Band, Province / Area, Device Access, Internet Access,
Digital Confidence (1-5), Programming Confidence (1-5), AI Familiarity (1-5),
Employment Status, Support Need, Attendance Risk, Notes
```

---

## Project structure

```
StudentSupportInsights/
├── Program.cs                 App bootstrap + dependency injection
├── Models/
│   ├── Learner.cs             Learner record
│   └── Results.cs             ValidationResult, AnalysisResult
├── Services/
│   ├── DataService.cs         CSV parsing + validation
│   ├── AnalysisService.cs     Distributions, risk derivation, insights, recommendations
│   └── DataStore.cs           In-memory session store
├── Pages/
│   ├── Index.cshtml(.cs)      Upload, validation, ethics notice
│   ├── Dashboard.cshtml(.cs)  Charts, risk table, insights, recommendations
│   ├── Export.cshtml(.cs)     Report download / copy
│   └── Shared/_Layout.cshtml  Site layout
└── wwwroot/
    ├── css/site.css           Styling
    └── sample/sample_learners.csv   50-learner synthetic dataset
```

---

## How risk flagging works

Attendance risk is **derived**, not assumed, so the flag stays consistent even when the
source data omits it. Points are added for limited/unstable internet, phone-only or
shared-device access, low digital/programming confidence, and a transport support need.
`score ≥ 5 → High`, `≥ 3 → Medium`, otherwise `Low`.

Risk flags are **decision-support only**. The tool never acts on a learner automatically;
a facilitator reviews every flag.

---

## Tech / tools used

| Tool | Purpose |
| --- | --- |
| ASP.NET Core 8, Razor Pages | Web framework + server-rendered UI |
| C# | Application logic |
| CsvHelper (NuGet) | Robust CSV parsing |
| Chart.js (CDN) | Dashboard visualisations |
| Dependency injection (built-in) | Service wiring |

---

## Notes & limitations

- Data is held **in memory** for the session only; there is no database.
- The prototype is scoped for a single user (one dataset at a time).
- Only `.csv` upload is supported.
- Designed for **synthetic or anonymised data**. Do not upload real personal data
  without informed consent.
