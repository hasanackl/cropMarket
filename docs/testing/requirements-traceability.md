# Requirement traceability (Week 8)

Every requirement from [requirements.md](../requirements.md) (FR-01 to FR-14, NFR-01 to NFR-03) is linked to the code that
implements it and to the evidence that supports it. Status: **Pass** = evidence shows the expected result; **Partial** =
only part of the requirement is verified. TC = automated test ([test-results.md](test-results.md)),
UI = manual browser test, R = reproducibility check ([reproducibility-results.md](reproducibility-results.md)).

| Requirement | Implementation (main files) | Evidence | Status |
|---|---|---|---|
| FR-01 Register / log in with a role | `Application/Features/Auth/AuthService`, `API/Controllers/AuthController`, `Infrastructure/Security` (PasswordHasher, TokenService); web Login and Register pages | TC01–TC03, TC24, TC34, UI-01, R05 | Pass |
| FR-02 Create a listing | `ListingService.CreateAsync`, `ListingsController` (POST, Farmer), `Common/Rules/QuantityRules`; web New listing page | TC08, TC26, TC35, UI-02 | Pass |
| FR-03 Browse, search, filter | `ListingService.SearchAsync` (filtering in SQL), `GET /api/listings`; web Home page | TC06, TC07, TC29, TC32, UI-03 | Pass |
| FR-04 Place an order (cash on delivery) | `OrderService.CreateAsync`, `OrdersController` (POST, Consumer); web Listing detail and order form | TC11, TC16, TC29, UI-05, R05 | Pass |
| FR-05 Stock reduced after an order | `OrderService.CreateAsync` (one transaction, `Listing.RowVersion`) | TC11, TC14, TC17, TC21, TC31, UI-05 | Pass |
| FR-06 Farmer sees orders and updates the status | `OrderService.GetReceivedAsync`, `UpdateStatusAsync`; web Received Orders | TC19, TC20, TC29, UI-06, UI-07 | Pass |
| FR-07 Consumer edits a pending order | `OrderService.UpdateAsync`; web My Orders | TC22 | Pass |
| FR-08 Consumer cancels a pending order | `OrderService.CancelAsync`; web My Orders | TC21 | Pass |
| FR-09 New-order notifications | `OrderService` unseen count / list / mark seen, `Order.IsSeenByFarmer`; web notification bell | TC23, UI-06 | Pass |
| FR-10 Farmer views and edits own listings | `ListingService.GetMineAsync`, `GetForEditAsync`, `UpdateAsync`; web My Listings, Edit listing | TC09, TC10, TC36 | Pass |
| FR-11 81 provinces from the database | `City` entity, `CityConfiguration` (seed), `CityService`, `CitiesController`; web city select | TC07, TC08 (unknown city rejected), R04 (81 cities seeded), UI-09 | Pass |
| FR-12 One photo, JPG/PNG/WebP, max. 2 MB | `API/Services/ImageStorage` (extension and size), `ListingService.SetImageAsync`, `PUT /api/listings/{id}/image`; web photo picker | UI-02, UI-10 (2 MB limit in the browser), Week 5 manual check “not an image → 400” | Partial: file type is checked by extension only; the 2 MB limit of the API and other file types were not tested in the browser (UI-11 not run) |
| FR-13 Change password | `AuthService.ChangePasswordAsync`; web Settings | TC04, TC05 | Pass |
| FR-14 Logout when the token expires | Web authentication provider (timer on the token's expiry) | UI-12 (token lifetime set to 1 minute) | Pass |
| NFR-01 Search under 2 s with 100+ listings | Server-side search | TC32: p95 ≤ 32.1 ms with 1,005 listings (inside the test process) | Pass (API level; no browser measurement, UI-13 not run) |
| NFR-02 Invalid quantities rejected | `QuantityRules` used by orders and listings; `[Range]` on requests | TC12–TC15, TC30, TC33, TC35, TC36 | Pass (UI-04 in the browser not run) |
| NFR-03 Roles and ownership | `[Authorize(Roles = …)]`, ownership checks in the services, ProblemDetails 401/403 | TC09, TC18, TC25–TC28 | Pass |
