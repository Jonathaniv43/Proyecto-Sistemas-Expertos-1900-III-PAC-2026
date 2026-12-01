# E2E (Playwright)

Stack efímero (Postgres + **Norvia.E2E** + `vite preview`), no staging ni Neon.

## Configuración

Todo queda **en código**, no en `.env` de la API:

| Pieza | Ubicación |
|--------|-----------|
| API de prueba (JWT/CORS fijos, JSONL en `e2e/correos.jsonl`) | `backend/Norvia.E2E/` |
| URL API, login (cookie refresh) y ruta del JSONL | `e2e/helpers/api.ts` |
| CI | `.github/workflows/e2e-stack.yml` (también **Run workflow** en GitHub, sin `cd-ci`) |

Arranque local:

```bash
# Postgres `norvia_e2e` en 5432 + migraciones (misma cadena que Norvia.E2E)
$env:ConnectionStrings__PostgresConnection="Host=localhost;Port=5432;Database=norvia_e2e;Username=norvia;Password=norvia_e2e"
dotnet ef database update -p Norvia.Infrastructure -s Norvia.API --connection "Host=localhost;Port=5432;Database=norvia_e2e;Username=norvia;Password=norvia_e2e"

dotnet run --project backend/Norvia.E2E

cd frontend && pnpm build
$env:VITE_API_PROXY='http://127.0.0.1:5167'
pnpm exec vite preview --host 127.0.0.1 --port 4173
pnpm exec playwright test
```

## Specs

| Archivo | Flujo |
|---------|--------|
| `auth-login-empresa.spec.ts` | F1 |
| `auth-sesion-refresh.spec.ts` | F2 |
| `riesgo-crear.spec.ts` | F3 |
| `encuesta-crear-responder.spec.ts` | F4 |