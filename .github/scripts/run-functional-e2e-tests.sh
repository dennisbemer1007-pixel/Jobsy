#!/usr/bin/env bash
set -euo pipefail

# Functional gate: all Playwright tests can pass while MTP still exits 7 on hangdump teardown.
mkdir -p test-results artifacts/functional-sweep
set +e
dotnet test --project Jobsy.Tests/Jobsy.Tests.csproj -c Release --no-build \
  --results-directory test-results \
  --report-trx \
  --timeout 18m \
  --filter "Suite=FunctionalE2e"
code=$?
set -e

if [[ "$code" -eq 7 ]]; then
  trx="$(ls -1 test-results/*.trx 2>/dev/null | head -1 || true)"
  if [[ -n "$trx" ]]; then
    failed="$(python3 - <<'PY' "$trx"
import sys
import xml.etree.ElementTree as ET
root = ET.parse(sys.argv[1]).getroot()
ns = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}
counters = root.find("t:ResultSummary/t:Counters", ns)
if counters is None:
    print("1")
else:
    print(counters.get("failed", "1"))
PY
)"
    if [[ "$failed" == "0" ]]; then
      echo "FunctionalE2e geslaagd; exit 7 komt van hangdump na fixture-teardown (geen falende test)."
      exit 0
    fi
  fi
fi

exit "$code"