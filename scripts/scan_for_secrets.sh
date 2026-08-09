#!/bin/bash
# Simple scanner for common sensitive strings in the repo
set -e
echo "Scanning repository for possible secrets..."
# Patterns to search
patterns=("Tuna.Tuna_0505" "SMTP_PASS" "SMTP_USER" "DB_CONNECTION" "Password=" "ayurt5264" "@gmail.com")
for p in "${patterns[@]}"; do
  echo "--- Searching for: $p ---"
  grep -nR --exclude-dir=.git --exclude=appsettings.example.json --exclude=*.png --exclude=*.jpg --binary-files=without-match "$p" || true
done

echo "Scan complete. If any hits are shown above, open the files and remove or replace sensitive values before committing."
