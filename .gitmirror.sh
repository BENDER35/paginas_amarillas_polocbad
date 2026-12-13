#!/bin/bash
# Bidirectional mirror script for GitHub and GitLab
# This script mirrors changes between GitHub and GitLab repositories

set -e

BASE_DIR="$(cd "$(dirname "$0")" && pwd)"
cd "$BASE_DIR"

GITHUB_REMOTE="origin"
GITLAB_REMOTE="gitlab"

echo "=== Mirror de GitHub a GitLab ==="
# Fetch from GitHub and push to GitLab
git fetch $GITHUB_REMOTE
git push $GITLAB_REMOTE $(git rev-parse --abbrev-ref HEAD):main

echo "=== Mirror de GitLab a GitHub ==="
# Fetch from GitLab and push to GitHub
git fetch $GITLAB_REMOTE
git push $GITHUB_REMOTE $(git rev-parse --abbrev-ref HEAD):main

echo "=== Mirror completado ==="