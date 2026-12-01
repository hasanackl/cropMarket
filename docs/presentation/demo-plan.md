# Final Demonstration Plan (8 minutes)

Version shown: tag `v1.0.0`, verified from a fresh clone on 30 November 2026 ([final verification](../testing/test-results.md#8-week-9-final-verification)).
The demonstration shows the running system; the slides are only the README, the architecture diagram and the report tables.

## Preparation (15 minutes before)

1. `git checkout v1.0.0` (or `main`), start the API: `dotnet run --project Presentation/CropMarket.API --launch-profile http`, check http://localhost:5045/swagger.
2. Start the web client: `cd Presentation/CropMarket.Web` → `npm run dev`, open http://localhost:5173.
3. Two browser windows: a normal window logged in as a farmer, a private window logged in as a consumer.
4. A terminal in the repository root with `dotnet test Tests/CropMarket.Tests` ready (about 16 s).
5. Open tabs: this README, [architecture diagram](../design/architecture.png), report Table 30 (traceability) and Table 39 (final verification).

## Timeline

| Time | Part | What is shown |
|---|---|---|
| 0:00–1:00 | Problem, users, objective | README: intermediaries take most of the price; farmers and consumers as the two roles; goal: a simple, tested, reproducible direct sales channel |
| 1:00–2:00 | Architecture and decisions | Architecture diagram: React client → layered ASP.NET Core API → SQL Server; all data rules on the server; order and stock update in one transaction with a RowVersion token |
| 2:00–5:00 | Live main use case | (1) Farmer creates a listing: Onion, 30 TL/kg, 80 kg, Ankara, photo. (2) Consumer searches “onion” with the Ankara filter. (3) Consumer tries 10.555 kg → rejected, stock unchanged. (4) Consumer orders 10 kg → “You will pay ₺300.00 on delivery”, stock 80 → 70. (5) Farmer: bell → Received Orders → Preparing → Delivered. (6) Consumer: My Orders shows Delivered |
| 5:00–6:30 | Testing and one real challenge | `dotnet test` → 42 passed; TC31 (five parallel orders of 10 kg on 20 kg: at most two succeed, stock never negative); the listing quantity defect (10.555 kg rounded to 10.56) found by TC35/TC36, fixed with a shared `QuantityRules` class and retested |
| 6:30–8:00 | Results, limitations, next steps | Final verification A1–A9; limitations (no real users, Windows/LocalDB only, photo type by extension, cash on delivery only); next: pilot with real users, second-person installation test, photo content check, React tests |

## Backup

If the live environment fails, the same flow is shown with the [final screenshots](../screenshots/) (01–10) and the
[final audit output](../../evidence/week-09/final-audit.txt), and the failure is explained honestly.
