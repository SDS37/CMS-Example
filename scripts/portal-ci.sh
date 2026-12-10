#!/usr/bin/env bash
# Unit tests, SPA build, and web publish. GitHub Actions and Azure Pipelines both call this.
set -euo pipefail

root="$(cd "$(dirname "$0")/.." && pwd)"
publish_dir="${PUBLISH_DIR:?Set PUBLISH_DIR to the web publish folder}"

cd "$root"
echo "Test .NET"
dotnet test Company.Portal.sln --configuration Release

cd "$root/frontend"
echo "Install frontend dependencies"
npm ci --ignore-scripts
echo "Test Angular"
npm test -- --watch=false
echo "Build the SPA into wwwroot"
npm run build:wwwroot

cd "$root"
echo "Publish the web host"
dotnet publish src/Company.Portal.Web/Company.Portal.Web.csproj --configuration Release --output "$publish_dir"
