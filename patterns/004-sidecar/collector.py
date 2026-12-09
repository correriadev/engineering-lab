"""Report changes from the workload without participating in its execution."""

import sys
import time
from pathlib import Path


if __name__ == "__main__":
    sequence = Path(sys.argv[1]) / "sequence"
    last = None
    while True:
        try:
            current = sequence.read_text()
        except FileNotFoundError:
            time.sleep(0.05)
            continue
        if current != last:
            print(current, flush=True)
            last = current
        time.sleep(0.05)
