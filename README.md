# Stock Analysis MVP

Two-tier stock analysis web app: .NET 8 Web API with SignalR + EF Core (SQL Server) backend, and Angular 17 frontend. Features: shared watchlist, fundamentals uploads, charts with SMA/EMA/RSI, live updates via SignalR.

## Quickstart

- Prereqs: Docker Desktop
- Run:

```
docker-compose up --build
```

- API: http://localhost:5000
- Web: http://localhost:8080

## Local dev

Backend:
- Run SQL Server or use docker-compose
- Set CORS origins in `appsettings.json` if needed
- Run:
```
dotnet build ./backend/StockAnalysis.sln -v minimal
```

Frontend:
- Install deps and build:
```
npm ci --prefix ./frontend/stock-app
npm run build --prefix ./frontend/stock-app
```
- Dev server:
```
(cd frontend/stock-app && npm start)
```

## API routes
- GET /api/watchlist
- POST /api/watchlist { symbol }
- DELETE /api/watchlist/{symbol}
- GET /api/stocks/{symbol}/prices?range=1d
- POST /api/stocks/{symbol}/refresh
- GET /api/stocks/{symbol}/fundamentals
- POST /api/fundamentals/upload (multipart: symbol, fileType, file)
- GET /api/fundamentals/{id}/download

## SignalR
- Hub: `/hubs/quotes`
- Client methods: `JoinSymbol(symbol)`, `LeaveSymbol(symbol)`
- Server pushes: `priceTick` { symbol, t, price }, `candleUpdate` { symbol, t, o, h, l, c, v }

## Notes
- EF Core EnsureCreated used for dev only; adopt migrations later
- Uploads stored on disk at FileStorage:RootPath (docker-compose mounts `uploads` volume)
