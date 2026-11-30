# LFDE · démo Sentry

Mini « Espace Partenaires » (données fictives) pour montrer Sentry de bout en bout.

| Dossier | Stack | Projet Sentry (`codebusters-df`) |
|---|---|---|
| `back/` | .NET 11 Minimal API, EF Core + SQLite, `Sentry.AspNetCore` 7 | `lfde-sentry-demo-server` |
| `front/` | Angular 22 (standalone, signals), `@sentry/angular` 11 | `lfde-sentry-demo-frontend` |

Activé : erreurs, tracing distribué front → back, logs, Session Replay, User Feedback, release + environment, source maps.

## Prérequis

- .NET SDK 11 (`back/global.json`). Installé ici dans `~/.dotnet` : `export PATH="$HOME/.dotnet:$PATH" DOTNET_ROOT="$HOME/.dotnet"`
- Node 22+ / npm
- Sentry CLI connecté : `sentry auth status` (pour l'upload des source maps)

## Configuration

```sh
cp back/.env.example back/.env     # SENTRY_DSN du projet lfde-sentry-demo-server
cp front/.env.example front/.env   # SENTRY_DSN du projet lfde-sentry-demo-frontend
```

Les `.env` sont ignorés par git. Ne jamais committer de DSN ni de `SENTRY_AUTH_TOKEN`.

## Lancer

**Mode démo (recommandé le jour J)** : build de prod + source maps → stack traces lisibles.

```sh
cd front && npm install && npm run build:demo    # build, upload des source maps, suppression des .map
cd ../back && dotnet run --launch-profile http   # API + front servis sur http://localhost:5080
```

**Mode dev** (hot reload, stack traces non dé-minifiées dans Sentry) :

```sh
cd back && dotnet run --launch-profile http      # http://localhost:5080
cd front && npm start                            # http://localhost:4200 (proxy /api → 5080)
```

**Docker** (une image : le build Angular servi par l'API, Sentry désactivé sans DSN) :

```sh
docker compose up --build                        # http://localhost:5080
```

La base SQLite est recréée à chaque démarrage du back.

## Taux d'échantillonnage

| | traces | replays (session / erreur) |
|---|---|---|
| development, demo | 100 % | 100 % / 100 % |
| production | 10 % | 10 % / 100 % |

Voir [`DEMO_SCRIPT.md`](DEMO_SCRIPT.md) pour le déroulé.
