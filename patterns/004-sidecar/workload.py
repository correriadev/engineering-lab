"""Publish a sequence number to the volume shared with the collector."""

import sys
import time
from pathlib import Path


if __name__ == "__main__":
    directory = Path(sys.argv[1])
    staging = directory / "sequence.tmp"
    sequence = directory / "sequence"
    count = int(sequence.read_text()) if sequence.exists() else 0
    while True:
        count += 1
        staging.write_text(str(count))
        staging.replace(sequence)
        time.sleep(0.1)
