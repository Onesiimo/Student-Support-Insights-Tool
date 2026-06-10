# Bug Log — Student Support Insights Tool

A record of issues identified during development and how they were resolved.
(Required evidence for the PROG skill: at least two bugs found and fixed.)

---

## BUG-01 — Attendance risk missing when source CSV omits the column

**Severity:** Medium
**Found during:** TC-07 (dashboard render) with a trimmed CSV

**Description:**
When an uploaded CSV did not include an `Attendance Risk` column, the risk doughnut
chart and the high-risk table came back empty, even though learners clearly had
risk factors (phone-only, limited internet).

**Root cause:**
The dashboard relied on the `AttendanceRisk` value coming straight from the file.
If it was blank, nothing populated the chart.

**Fix:**
Added `AnalysisService.DeriveRisk()`. In `Analyse()`, any learner with a blank
`AttendanceRisk` now has it derived from connectivity, device and confidence before
distributions are calculated. Risk is therefore always present and consistent.

**Verified by:** TC-08 — phone-only + limited-internet learner now correctly appears as High risk.

---

## BUG-02 — Combined support needs were under-counted

**Severity:** Low
**Found during:** TC-07 (support-needs chart review)

**Description:**
Learners with a combined support need such as `"Transport, Data"` were counted as a
single distinct category, so the support-needs chart showed misleading one-off bars
instead of aggregating "Transport" and "Data" totals.

**Root cause:**
The grouping used the raw field value as a single key.

**Fix:**
Added `CountSupportNeeds()` which splits each value on commas, trims, and counts each
component separately. "Transport, Data" now increments both Transport and Data.

**Verified by:** Re-running TC-07 — support chart totals now match manual counts.

---

## BUG-03 — App crashed when opening Dashboard before uploading data

**Severity:** High
**Found during:** TC-11 (no-data guard)

**Description:**
Navigating directly to `/Dashboard` with no dataset loaded threw a null-reference
exception because the analysis object did not exist yet.

**Root cause:**
The page assumed `_store.Analysis` was always populated.

**Fix:**
Added a `HasData` guard in `DashboardModel` and a friendly "No data loaded" panel in
the view that links back to the upload page. Same guard added to the Export page.

**Verified by:** TC-11 — opening Dashboard/Export with no data now shows guidance, no crash.

---

## Refactoring / improvements made
- Extracted percentage and counting helpers (`Pct`, `CountBy`, `Norm`) in
  `AnalysisService` to remove repetition across insight and recommendation logic.
- Centralised the loaded dataset in a single `DataStore` service rather than passing
  it between pages, simplifying the page code-behind classes.
- Made CSV header matching case-insensitive with fallback names so real-world exports
  with slightly different headers still parse.
