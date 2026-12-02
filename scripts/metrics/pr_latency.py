"""Measure queue-inclusive feedback for the latest completed first-attempt Pix PR runs."""
import argparse
import json
import math
import os
import re
from datetime import datetime
from urllib.parse import urlencode
from urllib.request import Request, urlopen


def seconds(start, stop):
    return (datetime.fromisoformat(stop.replace("Z", "+00:00")) -
            datetime.fromisoformat(start.replace("Z", "+00:00"))).total_seconds()


def percentile(values, q):
    if not values:
        return None
    return sorted(values)[math.ceil(len(values) * q) - 1]


def summarize(samples):
    durations = []
    feedback = []
    excluded = 0
    failures = 0
    for run, jobs in samples:
        if run["run_attempt"] != 1 or run["conclusion"] not in {"success", "failure", "timed_out"}:
            excluded += 1
            continue
        ends = [j["completed_at"] for j in jobs if j.get("completed_at") and j["conclusion"] != "skipped"]
        if not ends:
            excluded += 1
            continue
        durations.append(seconds(run["created_at"], max(ends)))
        if run["conclusion"] != "success":
            failures += 1
            failed_steps = [s["completed_at"] for j in jobs for s in j.get("steps", [])
                            if s.get("conclusion") in {"failure", "timed_out"} and s.get("completed_at")]
            if failed_steps:
                feedback.append(seconds(run["created_at"], min(failed_steps)))
    return {"completed_first_attempts": len(durations), "excluded": excluded, "failed_runs": failures,
            "failed_runs_with_step_evidence": len(feedback), "pr_duration_p50_s": percentile(durations, .5),
            "pr_duration_p95_s": percentile(durations, .95),
            "first_failed_step_p50_s": percentile(feedback, .5), "first_failed_step_p95_s": percentile(feedback, .95)}


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--repo", default=os.getenv("GITHUB_REPOSITORY", "correriadev/engineering-lab"))
    p.add_argument("--limit", type=int, choices=range(1, 101), default=30, metavar="1..100")
    opts = p.parse_args()
    if not re.fullmatch(r"[\w.-]+/[\w.-]+", opts.repo):
        p.error("expected owner/repository")
    def get(path):
        req = Request("https://api.github.com/repos/" + opts.repo + path,
                      headers={"Accept": "application/vnd.github+json", "User-Agent": "pix-ci-metrics"})
        if token := os.getenv("GH_TOKEN"):
            req.add_header("Authorization", "Bearer " + token)
        with urlopen(req, timeout=20) as response:
            return json.load(response)

    runs = get("/actions/workflows/pix-lab.yml/runs?" + urlencode(
        {"event": "pull_request", "status": "completed", "per_page": opts.limit}))["workflow_runs"]
    samples = []
    for run in runs:
        jobs = []
        if run["run_attempt"] == 1 and run["conclusion"] in {"success", "failure", "timed_out"}:
            page = 1
            while True:
                chunk = get(f"/actions/runs/{run['id']}/attempts/1/jobs?per_page=100&page={page}")["jobs"]
                jobs.extend(chunk)
                if len(chunk) < 100:
                    break
                page += 1
        samples.append((run, jobs))
    print(json.dumps(summarize(samples), indent=2))


if __name__ == "__main__":
    main()
