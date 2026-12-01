# Week 9 – Final Demonstration and Career Presentation

| Field | Response |
|-------|----------|
| Student | Hasan Açıkel |
| Project title | CropTrader – A Web Marketplace Connecting Farmers and Consumers |
| Tasks planned | Final technical audit of the submitted version; final report corrections; demonstration plan; technical pitch; CV entry and LinkedIn post; final submission package. |
| Tasks completed | All planned tasks. Final audit from a fresh clone of commit d029c24: build, 42/42 tests, web build, dependency audit, secret scan and the main use case passed (A1–A9). [Demonstration plan](../presentation/demo-plan.md) and [pitch, CV entry and LinkedIn post](../presentation/career-materials.md) added. Final version tagged `v1.0.0`. |
| GitHub commits | See pull request #16 (Issue #15) and tag `v1.0.0` |
| Problems encountered | No defects were found. The report still had a few Week 2–3 sentences (planned tests, future tense) and did not record a final verification of the submitted version. |
| Solutions attempted | Report corrected (new section 19.8 Final Verification, conclusion with result, limitation and next step); no code changes. |
| References consulted | Week 9 programme handout; the sources of the report. |
| Tests / checks performed | `dotnet build`, `dotnet test` (42 passed), `npm ci`, `npm run build`, `npm audit --omit=dev` (0 vulnerabilities), secret scan of all 53 commits, manual main use case (order #12 delivered). Evidence: [evidence/week-09](../../evidence/week-09/), [test results §8](../testing/test-results.md#8-week-9-final-verification). |
| Report sections updated | Cover (final version), Abstract, 9, 11 (Table 7), 12, 14, 16 (risk R1), 19.8 Final Verification, 19.9, 20.4, 22 Conclusion. |
| Remaining limitations | No real users and no installation test by another person; LocalDB runs only on Windows; photo type checked by extension only; no automated tests for the React client. See [README – Known Limitations](../../README.md#known-limitations). |
| Next week plan | Project completed. Possible second-semester work: pilot with real users, online payment, mobile client (README – Future Improvements). |
