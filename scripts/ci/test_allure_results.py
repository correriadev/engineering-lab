import json
import tempfile
import unittest
from pathlib import Path

from allure_results import convert


class ReportConversion(unittest.TestCase):
    def test_preserves_trx_failures_evidence_and_junit_contracts(self):
        with tempfile.TemporaryDirectory() as directory:
            raw, output = Path(directory) / "raw", Path(directory) / "allure"
            raw.mkdir()
            (raw / "Pix.E2E.Tests.trx").write_text(
                '<TestRun xmlns="urn:test"><Results><UnitTestResult testName="pix80" testId="p" '
                'startTime="2025-01-01T10:00:00Z" endTime="2025-01-01T10:00:01Z" outcome="Failed">'
                '<Output><StdOut>debit=160</StdOut><ErrorInfo><Message>duplicate</Message>'
                '</ErrorInfo></Output></UnitTestResult></Results><TestDefinitions>'
                '<UnitTest id="p"><TestMethod className="Pix.Cases"/></UnitTest>'
                '</TestDefinitions></TestRun>')
            (raw / "bruno.xml").write_text('<testsuites><testsuite><testcase classname="participant" '
                                         'name="status" time=".02"/></testsuite></testsuites>')
            convert(raw, output)
            cases = {c["name"]: c for c in (json.loads(f.read_text()) for f in output.glob("*-result.json"))}
            self.assertEqual({"pix80", "status"}, set(cases))
            failed = cases["pix80"]
            self.assertEqual("failed", failed["status"])
            self.assertEqual("duplicate", failed["statusDetails"]["message"])
            self.assertEqual("debit=160", (output / failed["attachments"][0]["source"]).read_text())
            self.assertEqual("passed", cases["status"]["status"])

    def test_empty_suite_fails(self):
        with tempfile.TemporaryDirectory() as directory:
            raw = Path(directory)
            (raw / "bruno.xml").write_text("<testsuite/>")
            with self.assertRaisesRegex(ValueError, "No test cases"):
                convert(raw, raw / "out")

    def test_maps_parameterized_trx_and_removes_sensitive_details_from_raw_and_attachments(self):
        import os
        from unittest.mock import patch
        from sanitize_evidence import clean_reports
        from catalogue import verify_coverage

        with tempfile.TemporaryDirectory() as directory, patch.dict(os.environ, {"PIX_BROKER_PASSWORD":"synthetic-secret"}):
            raw, clean, out = [Path(directory) / name for name in ("raw", "clean", "out")]
            raw.mkdir()
            project, cls, method = "Pix.Lessons.Core.Tests", "Pix.Tests.Money", "PreservesCents"
            trx = ('<TestRun><Results><UnitTestResult testName="PreservesCents(amount:80)" testId="a" '
                   'startTime="2025-01-01T10:00:00Z" endTime="2025-01-01T10:00:01Z" outcome="Failed">'
                   '<Output><StdOut>amqp://me:testpass@broker\nsynthetic-secret\nAuthorization: Bearer some-token'
                   '</StdOut><ErrorInfo><Message>Server=sql;Database=Pix;User Id=sa;Password=sql-secret;'
                   '</Message></ErrorInfo></Output></UnitTestResult></Results><TestDefinitions>'
                   f'<UnitTest id="a"><TestMethod className="{cls}" name="{method}(amount:80)"/></UnitTest>'
                   '</TestDefinitions></TestRun>')
            (raw / (project + ".trx")).write_text(trx)
            key = project, cls, method
            record = dict(scenario="R$ 80", counterexample="Double debit", capability="Balance",
                          module=2, testClass=cls, testMethod=method, pattern="Money", source="https://example.org/")
            clean_reports(raw, clean)
            self.assertTrue(convert(clean, out, catalogue={key:record}, coverage=out / "coverage.json"))
            result = json.loads(next(out.glob("*-result.json")).read_text())
            self.assertIn("Double debit", result["description"])
            self.assertIn({"name":"story","value":"Money"}, result["labels"])
            self.assertIn({"name":"feature","value":"Balance"}, result["labels"])
            files = list(clean.iterdir()) + list(out.iterdir())
            evidence = "\n".join(p.read_text() for p in files)
            for term in ("testpass", "synthetic-secret", "some-token", "sql-secret", "Server=sql"):
                self.assertNotIn(term, evidence)
            self.assertFalse(verify_coverage({key:record}, set(), {"orphan"}, out / "coverage.json"))
            incomplete = json.loads((out / "coverage.json").read_text())
            self.assertEqual(["Money"], incomplete["missingPatterns"])
            self.assertEqual(["orphan"], incomplete["unmappedLessonTests"])

    def test_browser_and_operation_attachments_survive_report_conversion(self):
        import base64

        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            raw, out, shots = [root / item for item in ("raw", "out", "shots")]
            raw.mkdir()
            shots.mkdir()
            shot = "receipt-" + "a" * 32 + ".png"
            png = base64.b64decode("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+jZGoAAAAASUVORK5CYII=")
            (shots / shot).write_bytes(png)
            (raw / "Pix.Sample.Tests.trx").write_text(
                '<TestRun><Results><UnitTestResult testName="Portal" startTime="2025-01-01T00:00:00Z" '
                'endTime="2025-01-01T00:00:01Z" outcome="Passed"><Output>'
                f'<StdOut>PIX_BROWSER_CAPTURE={shot}</StdOut></Output></UnitTestResult></Results></TestRun>')
            (raw / "sidecar.xml").write_text(
                '<testsuite><testcase name="collector"><system-out>Captured stdout\n'
                '{"sidecarRestarts":1,"pspRestarts":0}</system-out></testcase></testsuite>')
            for suite in ("upgrade", "operations"):
                (raw / f"{suite}.xml").write_text(
                    f'<testsuite><testcase name="{suite}"><system-out>{{"result":"passed"}}'
                    '</system-out></testcase></testsuite>')
            convert(raw, out, browser_artifacts=shots)
            cases = {c["name"]: c for c in (json.loads(f.read_text()) for f in out.glob("*-result.json"))}
            [image] = [a for a in cases["Portal"]["attachments"] if a["type"] == "image/png"]
            self.assertEqual(png, (out / image["source"]).read_bytes())
            [details] = [a for a in cases["collector"]["attachments"] if a["type"] == "application/json"]
            self.assertEqual([{"sidecarRestarts":1, "pspRestarts":0}], json.loads((out / details["source"]).read_text()))
            for suite in ("upgrade", "operations"):
                [details] = [a for a in cases[suite]["attachments"] if a["type"] == "application/json"]
                self.assertEqual([{"result": "passed"}], json.loads((out / details["source"]).read_text()))
                self.assertIn({"name": "parentSuite", "value": "Operations"}, cases[suite]["labels"])
