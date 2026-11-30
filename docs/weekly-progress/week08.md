# Week 8 – Report Completion and Professional GitHub Portfolio

| Field | Response |
|-------|----------|
| Student | Hasan Açıkel |
| Project title | CropTrader – A Web Marketplace Connecting Farmers and Consumers |
| Tasks planned | Audit the report against the actual system; requirement traceability; close the open items of Week 7; final architecture and ER diagrams; final screenshots; professional README; repository cleanup; complete the report (related work, limitations, conclusion, future work); prepare the Week 9 demonstration. |
| Tasks completed | All planned tasks. Listing quantities with more than two decimals are now rejected (TC35, TC36; 42/42 tests). FR-11, FR-12 and FR-14 checked in the browser (UI-09, UI-10, UI-12). [Requirement traceability](../testing/requirements-traceability.md), [final diagrams](../design/), [screenshots](../screenshots/) and the [README](../../README.md) updated. |
| GitHub commits | [c47b244](https://github.com/hasanackl/cropmarket/commit/c47b244) (test), [6534f93](https://github.com/hasanackl/cropmarket/commit/6534f93) (fix), [857f82c](https://github.com/hasanackl/cropmarket/commit/857f82c), [f686675](https://github.com/hasanackl/cropmarket/commit/f686675), [ce851f0](https://github.com/hasanackl/cropmarket/commit/ce851f0), [52f2d80](https://github.com/hasanackl/cropmarket/commit/52f2d80); Issue #13; pull request #14 |
| Problems encountered | Listing quantities such as 10.555 kg were rounded silently to 10.56 (the Week 6 rule covered orders only). Three requirements had no test evidence. The report still contained plan language from Weeks 2–3. |
| Solutions attempted | Tests first (3 of 3 failed), then a shared `QuantityRules` class for orders and listings, retest (3 of 3 passed) and regression (42 of 42). Manual browser tests for the missing evidence. Full report revision. |
| References consulted | Renting et al. (2003), Yi et al. (2021), Pesci et al. (2024), Little & Sylvester (2022), Open Food Network, Fielding (2000), RFC 7519 (JWT), Kung & Robinson (1981). |
| Tests / checks performed | `dotnet test` before and after the fix, regression 42/42; UI-09, UI-10, UI-12; secret scan of the history; repository inventory. Evidence in [evidence/week-08](../../evidence/week-08/); earlier evidence: [test results](../testing/test-results.md), [reproducibility results](../testing/reproducibility-results.md). |
| Report sections updated | Abstract and contents, 3.2 Background and Related Work, 5, 9, 11–16, 18.6, 19.2, 19.7, 21 Limitations, 22 Conclusion, 23 Future Work, References. |
| Remaining limitations | No real users and no installation test by another person; LocalDB runs only on Windows; photo type checked by extension only; no automated tests for the React client; UI-04, UI-11 and UI-13 not performed. See [README – Known Limitations](../../README.md#known-limitations). |
| Next week plan | Week 9: final corrections only, rehearsal of the main use case, final demonstration and presentation, CV and LinkedIn. |
