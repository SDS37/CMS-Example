#!/usr/bin/env bash
# Install Cypress, start the published site, and run the invoices spec against it.
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
site_url="${SITE_URL:?Set SITE_URL to the test site}"
content_root="${CONTENT_ROOT:?Set CONTENT_ROOT to the published web folder}"
log_file="${LOG_FILE:?Set LOG_FILE to the web host log}"
ready_attempts=40
pause_seconds=2

cd "$root/frontend"
echo "Install Cypress"
npm ci --ignore-scripts
./node_modules/.bin/cypress install

echo "Start the test site"
ASPNETCORE_ENVIRONMENT=Development \
  ASPNETCORE_URLS="$site_url" \
  dotnet "$content_root/Company.Portal.Web.dll" \
    --contentRoot "$content_root" > "$log_file" 2>&1 &
pid=$!
cleanup() { kill "$pid" 2>/dev/null || true; }
trap cleanup EXIT

ready=0
for _ in $(seq 1 "$ready_attempts"); do
  code=$(curl -s -o /dev/null -w '%{http_code}' "$site_url/api/me/invoices-page" || true)
  if [ "$code" = "401" ] || [ "$code" = "200" ]; then
    ready=1
    break
  fi
  sleep "$pause_seconds"
done
if [ "$ready" != 1 ]; then
  echo "Test site did not start"
  cat "$log_file"
  exit 1
fi

export CYPRESS_BASE_URL="$site_url"
./node_modules/.bin/cypress run --browser chrome
