#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
PROJECT_PATH="$ROOT_DIR/unity-project"
BUILD_DIR="$ROOT_DIR/builds/webgl-local"
LOCK_FILE="/tmp/vulpes-knot-unity-cli.lock"
UNITY_BIN="${UNITY_BIN:-unity-editor}"

mkdir -p "$BUILD_DIR"

if [[ "$OSTYPE" == cygwin || "$OSTYPE" == msys* ]]; then
  # Git Bash lacks flock. An atomic directory creation guards this checkout.
  lock_dir="$BUILD_DIR/.unity-lock"
  mkdir "$lock_dir" || { echo "Unity lock: $lock_dir" >&2; exit 1; }
  trap 'rmdir "$lock_dir"' EXIT
  if [[ "$UNITY_BIN" == unity-editor ]]; then
    UNITY_BIN="C:/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Unity.exe"
  fi
else
  exec 9>"$LOCK_FILE"
  flock -x 9
fi

MODE="${1:-editmode}"
if [[ "$MODE" == "atlas-review" ]]; then
  export KNOT_REVIEW="$BUILD_DIR/atlas-review"
  if [[ "$OSTYPE" == msys* || "$OSTYPE" == cygwin ]]; then
    KNOT_REVIEW="$(cygpath -m "$KNOT_REVIEW")"
  fi
  "$UNITY_BIN" -batchmode -projectPath "$PROJECT_PATH" \
    -runTests -testPlatform EditMode -testFilter AtlasRuntimeTests.VisitChapters \
    -testResults "$BUILD_DIR/review.xml" -logFile "$BUILD_DIR/review.log"
elif [[ "$MODE" == "webgl" ]]; then
  "$UNITY_BIN" -batchmode -nographics -quit \
    -projectPath "$PROJECT_PATH" \
    -buildTarget WebGL \
    -executeMethod BuildScript.BuildWebGL \
    -logFile "$BUILD_DIR/unity-webgl.log"
  if [[ "$(git -C "$ROOT_DIR" config --local --bool vulpes.publishPages || true)" == true ]]; then
    bash "$ROOT_DIR/scripts/publish-webgl.sh"
  fi
else
  "$UNITY_BIN" -batchmode -nographics \
    -projectPath "$PROJECT_PATH" \
    -runTests -testPlatform EditMode \
    -testResults "$BUILD_DIR/test-editmode.xml" \
    -logFile "$BUILD_DIR/unity-tests.log"
fi
