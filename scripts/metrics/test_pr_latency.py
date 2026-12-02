import unittest
from pr_latency import summarize


class Feedback(unittest.TestCase):
    def test_counts_first_actual_failure_and_excludes_reruns(self):
        run = {"created_at": "2026-01-01T10:00:00Z", "run_attempt": 1, "conclusion": "failure"}
        job = {"completed_at": "2026-01-01T10:05:00Z", "conclusion": "failure",
               "steps": [{"conclusion": "failure", "completed_at": "2026-01-01T10:01:00Z"}]}
        result = summarize([(run, [job]), (dict(run, run_attempt=2), [job])])
        self.assertEqual(result["first_failed_step_p50_s"], 60)
        self.assertEqual(result["pr_duration_p95_s"], 300)
        self.assertEqual(result["excluded"], 1)

    def test_no_failure_has_no_failure_latency(self):
        self.assertIsNone(summarize([])["first_failed_step_p50_s"])
