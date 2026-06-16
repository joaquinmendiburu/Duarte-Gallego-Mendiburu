#!/bin/sh
set -e

if [ -z "$ConnectionStrings__DefaultConnection" ]; then
  echo "ERROR: ConnectionStrings__DefaultConnection is not set."
  exit 1
fi

echo "Running EF migrations..."

attempt=1
max_attempts=30

until ./efbundle --connection "$ConnectionStrings__DefaultConnection"; do
  if [ "$attempt" -ge "$max_attempts" ]; then
    echo "ERROR: Migration failed after $max_attempts attempts."
    exit 1
  fi

  echo "Migration failed, SQL Server not ready yet. Retrying in 5s... Attempt $attempt/$max_attempts"
  attempt=$((attempt + 1))
  sleep 5
done

echo "Migrations applied. Starting API..."
exec dotnet DarkKitchen.WebAPI.dll