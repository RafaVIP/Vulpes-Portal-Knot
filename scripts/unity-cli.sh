#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
PROJECT_PATH="$ROOT_DIR/unity-project"
BUILD_DIR="$ROOT_DIR/builds/webgl-local"
LOCK_FILE="/tmp/vulpes-knot-unity-cli.lock"
UNITY_BIN="${UNITY_BIN:-unity-editor}"

mkdir -p "$BUILD_DIR"

exec 9>"$LOCK_FILE"
flock -x 9

MODE="${1:-editmode}"
if [[ "$MODE" == "webgl" ]]; then
  "$UNITY_BIN" -batchmode -nographics -quit \
    -projectPath "$PROJECT_PATH" \
    -buildTarget WebGL \
    -executeMethod BuildScript.BuildWebGL \
    -logFile "$BUILD_DIR/unity-webgl.log"
else
  "$UNITY_BIN" -batchmode -nographics -quit \
    -projectPath "$PROJECT_PATH" \
    -runTests -testPlatform EditMode \
    -testResults "$BUILD_DIR/test-editmode.xml" \
    -logFile "$BUILD_DIR/unity-tests.log"
fi
EOF
