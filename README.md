# Restoranko Backend

.NET 10 backend for the Restoranko restaurant procurement platform. See [CLAUDE.md](CLAUDE.md)
for architecture and conventions.

## Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (for local MySQL)

## Run locally

**1. Start local MySQL** (one-time container, matches the connection string already in
`appsettings.Development.json`):
```bash
docker run --name restoranko-mysql -e MYSQL_ROOT_PASSWORD=root -e MYSQL_DATABASE=restoranko -p 3306:3306 -d mysql:8
```
On subsequent runs, just start the existing container: `docker start restoranko-mysql`.

**2. Run the API**:
```bash
cd Restoranko
dotnet run
```
This uses the `Development` launch profile (see `Properties/launchSettings.json`), listening on
`http://localhost:5001` (and `https://localhost:7051` under the `https` profile).

**3. Verify**:
- Health check: http://localhost:5001/health
- Swagger UI: http://localhost:5001/swagger/index.html

## Database viewer
[DBeaver Community](https://dbeaver.io/) is recommended for browsing the local MySQL database
(connect to `localhost:3306`, database `restoranko`, user `root` / password `root`).

## Docker build (production image)
```bash
docker build -t restoranko-backend .
docker run -p 8080:8080 -e ConnectionStrings__RestorankoDatabase="<connection string>" restoranko-backend
```
The container reads `PORT` at runtime (defaults to `8080`) — this is how Railway assigns the
listening port in production.

## Deploying
Deploys are manual: GitHub Actions → **Deploy Backend** workflow → **Run workflow**. This runs
`railway up --service Backend` against the `Backend` Railway service. See
`.github/workflows/deploy.yml`.
