# Technical Pitch, CV Entry and LinkedIn Post

All numbers below are taken from the report and the repository evidence (42 tests: [test results](../testing/test-results.md);
parallel orders: TC31; fresh-clone check: [final verification](../testing/test-results.md#8-week-9-final-verification)).

## Technical pitch (about 95 seconds)

**Problem and users.** Small farmers usually sell through several intermediaries, so they keep only a small part of what
consumers pay, and consumers who want to buy directly have no simple way to find them. I built CropTrader, a web
marketplace where farmers publish their products and consumers order directly, paying cash on delivery.

**What I built.** I built the whole system myself: the requirements and design, an ASP.NET Core Web API with a layered
architecture, the SQL Server database model, a React and TypeScript client, the automated tests and the installation guide.

**Technologies and why.** I used .NET 10 and Entity Framework Core because they give transactions and optimistic
concurrency out of the box, and React for an interactive client that talks to a REST API that a mobile app could reuse later.

**Hardest challenge.** Keeping the stock correct when several consumers order at the same time. The order and the stock
update run in one transaction and the listing is protected with a RowVersion concurrency token, so a conflicting order
is rejected instead of overselling.

**Testing.** I wrote 42 automated unit and integration tests, including five parallel orders against a limited stock, and
before submission I cloned the repository into an empty folder and verified the build, the tests and the main workflow.

**Next improvement.** A small pilot with real farmers, which the project has not had yet, and online payment through a
licensed provider.

## CV entry

**CropTrader – Farmer-to-Consumer Marketplace** · Graduation project, Altınbaş University · Oct–Dec 2026
*ASP.NET Core (.NET 10), Entity Framework Core, SQL Server, React, TypeScript, xUnit*

- Designed and built a full-stack marketplace where farmers publish listings and consumers search and order directly; layered Web API with JWT role-based authorization and a React/TypeScript client.
- Implemented ordering with the stock update in a single transaction and optimistic concurrency (RowVersion), verified by integration tests with parallel orders.
- Wrote 42 automated unit and integration tests; found and fixed three defects at the application–database boundary and confirmed each fix by retesting.
- Made the project reproducible from a fresh clone (pinned SDK and tool versions, installation guide, verified clean-clone setup).
- GitHub: https://github.com/hasanackl/cropMarket

## LinkedIn post (draft)

> For my graduation project at Altınbaş University I built **CropTrader**, a web marketplace that lets farmers sell directly to consumers.
>
> **Why:** Small farmers often sell through several intermediaries and keep only a small share of the final price, while many consumers would like to buy straight from the producer but have no simple way to find them.
>
> **What I built:** Farmers publish listings with price, stock, city and a photo; consumers search on the server side, order directly and pay cash on delivery; farmers get notified and move each order from Pending to Preparing to Delivered. The backend is an ASP.NET Core Web API on .NET 10 with a layered architecture and Entity Framework Core on SQL Server; the frontend is React with TypeScript.
>
> **The challenge:** keeping the stock correct when several people order the last kilos at the same time. Each order and its stock update run in one transaction, and the listing carries a RowVersion concurrency token, so a conflicting order is rejected instead of overselling. An integration test sends five parallel orders against a 20 kg stock to prove it. Writing tests first also caught a quieter bug: the database silently rounded 10.555 kg to 10.56, which I fixed by moving the quantity rule into one shared class.
>
> **What I learned / next:** 42 automated tests and a clean-clone installation check taught me that a project is only finished when someone else can run and verify it. Next, I'd like to pilot it with real farmers and add online payment.
>
> Code, architecture diagram and installation guide: https://github.com/hasanackl/cropMarket
>
> #softwareengineering #dotnet #react #graduationproject

Suggested visuals: [architecture diagram](../design/architecture.png) and a final screenshot from [docs/screenshots](../screenshots/) (personal data blurred).
