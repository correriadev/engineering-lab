import subprocess
import sys
import tempfile
import time
import unittest
from contextlib import contextmanager
from pathlib import Path


PROJECT = Path(__file__).resolve().parent


@contextmanager
def process(script, directory, log):
    with log.open("wb") as output:
        child = subprocess.Popen(
            [sys.executable, str(PROJECT / script), str(directory)],
            stdout=output,
            stderr=subprocess.STDOUT,
        )
        try:
            yield child
        finally:
            if child.poll() is None:
                child.terminate()
                try:
                    child.wait(timeout=3)
                except subprocess.TimeoutExpired:
                    child.kill()
                    child.wait(timeout=3)


def wait_for_value(file, minimum):
    deadline = time.monotonic() + 5
    while time.monotonic() < deadline:
        if file.exists():
            values = [int(line) for line in file.read_text().splitlines() if line.isdigit()]
            if values and values[-1] >= minimum:
                return values[-1]
        time.sleep(0.02)
    raise AssertionError(f"{file.name} did not reach sequence {minimum}")


class SidecarTests(unittest.TestCase):
    def test_collector_restart_does_not_interrupt_workload(self):
        with tempfile.TemporaryDirectory() as temporary:
            shared = Path(temporary)
            sequence = shared / "sequence"
            first_log = shared / "first.log"
            restarted_log = shared / "restarted.log"

            with process("workload.py", shared, shared / "workload.log") as workload:
                with process("collector.py", shared, first_log) as collector:
                    observed = wait_for_value(first_log, 2)
                    self.assertIsNone(collector.poll())

                self.assertIsNotNone(collector.returncode)
                stopped_at = wait_for_value(sequence, observed)
                while_stopped = wait_for_value(sequence, stopped_at + 3)
                self.assertIsNone(workload.poll())

                with process("collector.py", shared, restarted_log):
                    after_restart = wait_for_value(restarted_log, while_stopped + 1)
                    self.assertGreater(after_restart, observed)
                    self.assertIsNone(workload.poll())


if __name__ == "__main__":
    unittest.main()
