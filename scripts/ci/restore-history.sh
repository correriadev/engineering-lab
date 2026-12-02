#!/usr/bin/env bash
# Restrict history to successful runs of this workflow on the repository's main branch.
set -euo pipefail
mkdir -p artifacts/history
previous=$(gh run list --repo "$GITHUB_REPOSITORY" --workflow pix-lab.yml --branch main --event push --status success --limit 1 --json databaseId --jq '.[0].databaseId // empty')
if [[ -z $previous ]]; then exit 0; fi
archive="pix-history-$previous"
exists=$(gh api "repos/$GITHUB_REPOSITORY/actions/runs/$previous/artifacts" --jq ".artifacts[] | select(.name==\"$archive\" and .expired==false) | .id")
if [[ -n $exists ]]; then gh run download "$previous" --repo "$GITHUB_REPOSITORY" --name "$archive" --dir artifacts/history; fi
