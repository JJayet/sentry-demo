# syntax=docker/dockerfile:1
# The demo as one image: the Angular build served by the .NET API on port 5080.
# Sentry stays off unless SENTRY_DSN is set (back) or front/.env exists at build time (front).

FROM node:22-bookworm-slim AS front
WORKDIR /src/front
COPY front/package.json front/package-lock.json ./
RUN npm ci
COPY front/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS back
WORKDIR /src/back
COPY back/global.json back/Lfde.SentryDemo.Api.csproj ./
RUN dotnet restore
COPY back/ ./
RUN dotnet publish -c Release -o /out --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0
# Program.cs serves ../front/dist/front/browser from its content root, and writes the SQLite file there.
WORKDIR /app/back
COPY --from=back --chown=app:app /out ./
RUN chown app:app /app/back
COPY --from=front /src/front/dist/front/browser /app/front/dist/front/browser
ENV ASPNETCORE_URLS=http://0.0.0.0:5080
EXPOSE 5080
USER app
HEALTHCHECK --interval=5s --timeout=3s --retries=20 CMD ["bash", "-c", "exec 3<>/dev/tcp/127.0.0.1/5080"]
ENTRYPOINT ["dotnet", "Lfde.SentryDemo.Api.dll"]
