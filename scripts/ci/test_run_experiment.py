import json
import sys
import tempfile
import unittest
from pathlib import Path
from xml.etree import ElementTree as ET

from run_experiment import run


class ExperimentResults(unittest.TestCase):
    def test_real_evidence_is_recorded(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            evidence, output = root / "evidence.json", root / "raw" / "upgrade.xml"
            command = [sys.executable, "-c", "from pathlib import Path; Path(__import__('sys').argv[1]).write_text('{\"value\": 42}')", str(evidence)]
            self.assertEqual(0, run("upgrade", evidence, output, command))
            case = ET.parse(output).find("testcase")
            self.assertIsNone(case.find("failure"))
            self.assertEqual({"value": 42}, json.loads(case.findtext("system-out")))

    def test_stale_or_missing_evidence_cannot_create_a_passing_case(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            evidence, output = root / "evidence.json", root / "upgrade.xml"
            evidence.write_text('{"old": true}')
            self.assertEqual(1, run("upgrade", evidence, output, [sys.executable, "-c", "pass"]))
            self.assertFalse(evidence.exists())
            self.assertIsNotNone(ET.parse(output).find("testcase/failure"))

    def test_failed_experiment_is_reported_even_when_it_produces_evidence(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            evidence, output = root / "evidence.json", root / "operations.xml"
            command = [sys.executable, "-c", "from pathlib import Path; import sys; Path(sys.argv[1]).write_text('{\"result\":\"failed\"}'); sys.exit(3)", str(evidence)]
            self.assertEqual(3, run("operations", evidence, output, command))
            case = ET.parse(output).find("testcase")
            self.assertIsNotNone(case.find("failure"))
            self.assertEqual("failed", json.loads(case.findtext("system-out"))["result"])
