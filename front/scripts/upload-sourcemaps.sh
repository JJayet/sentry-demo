#!/bin/sh
# Uploads the production build's source maps to Sentry, then deletes the .map files
# so they are never served to browsers (angular.json uses hidden source maps).
# Auth: `sentry auth login` locally, or SENTRY_AUTH_TOKEN in CI (never commit it).
set -eu

DIST=dist/front/browser
RELEASE="${SENTRY_RELEASE:-$(sed -n 's/^SENTRY_RELEASE=//p' .env 2>/dev/null || true)}"
RELEASE="${RELEASE:-lfde-sentry-demo@1.0.0}"

export SENTRY_ORG="${SENTRY_ORG:-codebusters-df}"
export SENTRY_PROJECT="${SENTRY_PROJECT:-lfde-sentry-demo-frontend}"

SENTRY_BIN="$(command -v sentry || echo "$HOME/.local/bin/sentry")"

"$SENTRY_BIN" sourcemap upload "$DIST" --release "$RELEASE"
find "$DIST" -name '*.map' -delete
echo "Source maps uploaded for $RELEASE and removed from $DIST"
