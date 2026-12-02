# Infra

## Environments
| Environment | Status | URL | How it is deployed | Configuration and secrets live in | Deploy command | Check URL | Version (deployed on) |
|---|---|---|---|---|---|---|---|
| local | provisioned | | dotnet run | none | not declared | | |
| staging | provisioned | | container on the runner | none | `dotnet publish src/Shop.Web/Shop.Web.csproj -c Release -t:PublishContainer && docker run -d --rm -p 18080:8080 shop687-web:$AGILE_VERSION` | http://localhost:18080/ | |
| production | provisioned | | container on the runner | none | `dotnet publish src/Shop.Web/Shop.Web.csproj -c Release -t:PublishContainer && docker run -d --rm -p 18080:8080 shop687-web:$AGILE_VERSION` | http://localhost:18080/ | |

## Expected secrets
| Name | Used by | Kept in (per environment) |
|---|---|---|
