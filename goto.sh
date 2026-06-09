#!/usr/bin/env bash
# goto.sh — jump to a workshop checkpoint tag
# Usage: ./goto.sh <tag>   e.g.  ./goto.sh p1-02-spawn
#        ./goto.sh          lists available tags

set -e

TAGS=$(git tag --sort=version:refname 2>/dev/null)

if [ -z "$1" ]; then
    echo "Available checkpoint tags:"
    echo "$TAGS"
    exit 0
fi

TAG="$1"

if ! echo "$TAGS" | grep -qx "$TAG"; then
    echo "Error: tag '$TAG' not found."
    echo ""
    echo "Available tags:"
    echo "$TAGS"
    exit 1
fi

echo "Stashing local changes (if any)..."
git stash --include-untracked --quiet || true

echo "Checking out $TAG..."
git checkout "$TAG" --detach

echo ""
echo "You are now at checkpoint: $TAG"
echo "This is a detached HEAD — your stashed changes are safe."
echo "To return to your branch: git checkout <branch-name>"
