#!/usr/bin/env bash
set -euo pipefail

APP_DIR="/app"
STORAGE_DIR="${APP_DIR}/Storage"
APP_USER="appuser"
APP_GROUP="appgroup"

mkdir -p "${STORAGE_DIR}"

# Ensure ownership of the persistent bind mount before dropping privileges.
chown -R "${APP_USER}:${APP_GROUP}" "${STORAGE_DIR}" || true
chmod 0775 "${STORAGE_DIR}" || true

# Drop privileges and run the CMD as the non-root user
exec gosu "${APP_USER}:${APP_GROUP}" "$@"
