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
                '<Output><StdOut>debito=160</StdOut><ErrorInfo><Message>duplicate</Message>'
                '</ErrorInfo></Output></UnitTestResult></Results><TestDefinitions>'
                '<UnitTest id="p"><TestMethod className="Pix.Cases"/></UnitTest>'
                '</TestDefinitions></TestRun>')
            (raw / "bruno.xml").write_text('<testsuites><testsuite><testcase classname="participante" '
                                         'name="status" time=".02"/></testsuite></testsuites>')
            convert(raw, output)
            cases = {c["name"]: c for c in (json.loads(f.read_text()) for f in output.glob("*-result.json"))}
            self.assertEqual({"pix80", "status"}, set(cases))
            failed = cases["pix80"]
            self.assertEqual("failed", failed["status"])
            self.assertEqual("duplicate", failed["statusDetails"]["message"])
            self.assertEqual("debito=160", (output / failed["attachments"][0]["source"]).read_text())
            self.assertEqual("passed", cases["status"]["status"])

    def test_empty_suite_fails(self):
        with tempfile.TemporaryDirectory() as directory:
            raw = Path(directory)
            (raw / "bruno.xml").write_text("<testsuite/>")
            with self.assertRaisesRegex(ValueError, "No test cases"):
                convert(raw, raw / "out")
