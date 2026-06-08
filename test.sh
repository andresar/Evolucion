#!/usr/bin/env bash
# test.sh — Run Evolucion Unity tests from CLI (EditMode + PlayMode)
# Usage: ./test.sh [editmode|playmode|both]
#
# Requires Unity Editor to be CLOSED on this project.
# Unity Hub + license must be configured.

set -euo pipefail

UNITY="/home/aarias/Unity/Hub/Editor/6000.4.10f1/Editor/Unity"
PROJECT="/home/aarias/Proyectos/Evolucion"
RESULTS_DIR="/tmp/evolucion-test-results"
MODE="${1:-both}"

mkdir -p "$RESULTS_DIR"

run_tests() {
    local platform="$1"   # EditMode or PlayMode
    local results_file="$RESULTS_DIR/${platform}.xml"

    echo "═══════════════════════════════════════════"
    echo "  Running $platform tests..."
    echo "═══════════════════════════════════════════"

    "$UNITY" -batchmode -nographics \
        -projectPath "$PROJECT" \
        -runTests \
        -testPlatform "$platform" \
        -testResults "$results_file" \
        -logFile "$RESULTS_DIR/${platform}.log" \
        2>&1 || true

    # Parse result
    if grep -q 'result="Failed"' "$results_file" 2>/dev/null; then
        local failed
        failed=$(grep -oP 'failed="\K[0-9]+' "$results_file" | head -1)
        if [ "$failed" != "0" ]; then
            echo "❌ $platform: $failed test(s) FAILED"
            grep -B1 -A5 'result="Failed"' "$results_file" | grep -v 'result="Failed".*Child' | head -40
            return 1
        fi
    fi

    local passed total
    passed=$(grep -oP 'passed="\K[0-9]+' "$results_file" | head -1)
    total=$(grep -oP 'total="\K[0-9]+' "$results_file" | head -1)
    echo "✅ $platform: $passed/$total passed"
}

# Check Unity isn't running
if pgrep -f "Unity -projectpath $PROJECT" > /dev/null 2>&1; then
    echo "❌ ERROR: Unity Editor está abierto en este proyecto."
    echo "   Cerrá el Editor primero antes de usar test.sh"
    echo "   O corré los tests desde el Editor (Window > General > Test Runner)"
    exit 1
fi

EXIT_CODE=0

case "$MODE" in
    editmode|edit|e)
        run_tests "EditMode" || EXIT_CODE=1
        ;;
    playmode|play|p)
        run_tests "PlayMode" || EXIT_CODE=1
        ;;
    both|all|"")
        run_tests "EditMode" || EXIT_CODE=1
        run_tests "PlayMode" || EXIT_CODE=1
        ;;
    *)
        echo "Usage: $0 [editmode|playmode|both]"
        exit 1
        ;;
esac

echo ""
echo "═══════════════════════════════════════════"
if [ "$EXIT_CODE" -eq 0 ]; then
    echo "  ✅ ALL TESTS PASSED"
else
    echo "  ❌ SOME TESTS FAILED (check results above)"
fi
echo "  Results: $RESULTS_DIR/"
echo "═══════════════════════════════════════════"

exit "$EXIT_CODE"
