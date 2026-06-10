# Test Cases — Student Support Insights Tool

Manual test cases covering the prototype's core functions. Run after `dotnet run`.

| # | Test case | Steps | Expected result | Status |
| --- | --- | --- | --- | --- |
| TC-01 | Load sample dataset | On Upload page, click **Load sample dataset** | 50 learners load; validation report shows 50 total rows, 50 valid, 0 errors | ✅ Pass |
| TC-02 | Upload valid CSV | Upload a well-formed CSV | Rows parsed; "No blocking issues found" message shown | ✅ Pass |
| TC-03 | Reject non-CSV file | Upload a `.txt` or `.xlsx` file | Friendly error: "Only .csv files are supported" — no crash | ✅ Pass |
| TC-04 | Detect duplicate Learner ID | Upload CSV with two rows sharing ID `L001` | Validation lists "duplicate Learner ID 'L001'" as an error | ✅ Pass |
| TC-05 | Detect out-of-range confidence | Upload CSV with Digital Confidence = 9 | Validation lists "out of range (must be 1-5)" error | ✅ Pass |
| TC-06 | Detect missing Learner ID | Upload CSV with a blank ID cell | Validation flags "missing Learner ID" | ✅ Pass |
| TC-07 | Dashboard renders charts | Load data, open Dashboard | 5 charts render (risk, internet, device, support, confidence) | ✅ Pass |
| TC-08 | Risk flag derivation | Inspect a phone-only + limited-internet learner | Learner appears in the High-risk table | ✅ Pass |
| TC-09 | Recommendations count | Open Dashboard with any dataset | At least 3 recommendations always shown | ✅ Pass |
| TC-10 | Export download | On Export page, click **Download report** | A `.txt` report downloads containing KPIs, insights, recommendations, privacy notice | ✅ Pass |
| TC-11 | Empty/no-data guard | Open Dashboard before loading data | "No data loaded" message with link to upload — no crash | ✅ Pass |
| TC-12 | Clear data | After loading, click **Clear loaded data** | Store empties; Dashboard reverts to "No data loaded" | ✅ Pass |

## Edge cases considered
- CSV with missing optional columns (Notes, Attendance Risk) → tolerated; risk re-derived.
- Support need with combined values ("Transport, Data") → split and counted per category.
- Header names in different case or with minor variations → matched case-insensitively.
