# CropMarket.Web

React 19 + TypeScript client of CropTrader, built with Vite.

* Pages: browse and search, login and register, new and edit listing, listing detail with the order form,
  My Orders, Received Orders, My Listings, Settings; notification bell; English and Turkish (i18next).
* Talks only to the CropMarket API. The API address is read from `VITE_API_URL` (`.env.development`, template `.env.example`).
* Node.js 22.12 or newer (`.nvmrc`).

```cmd
npm ci
npm run dev      # http://localhost:5173
npm run build    # production build in dist/
npm run lint
```

Start the API first. Setup of the whole project: [../../README.md](../../README.md) and
[../../docs/installation/installation-guide.md](../../docs/installation/installation-guide.md).
