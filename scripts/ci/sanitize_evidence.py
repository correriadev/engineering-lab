"""Scrub run credentials before serializing results, attachments, or diagnostic artifacts."""
import argparse
import os
import re
from pathlib import Path
from xml.etree import ElementTree as ET

SQL = re.compile(r"(?i)\b(?:server|data source|initial catalog|database)\s*=\s*[^\r\n;]+;[^\r\n]*")
HEADER = re.compile(r'(?i)(authorization|proxy-authorization|password|pwd|api[-_]key|access[-_]token)(["\x27]?\s*[:=]\s*["\x27]?)(?:bearer\s+|basic\s+)?[^\s,;"\x27\r\n}]+')
CREDENTIAL_URI = re.compile(r"(\w+://)[^\s/:@]+:[^\s/@]+@")


def scrub(value):
    if not value:
        return value
    for key in ("PIX_SQL_CONNECTION", "PIX_SQL_PASSWORD", "PIX_BROKER_PASSWORD", "PIX_AUTH_SECRET"):
        secret = os.environ.get(key)
        if secret:
            value = value.replace(secret, "[redacted]")
    value = SQL.sub("[redacted connection string]", value)
    value = CREDENTIAL_URI.sub(r"\1[redacted]@", value)
    return HEADER.sub(r"\1\2[redacted]", value)


def clean_tree(root):
    for node in root.iter():
        node.text = scrub(node.text)
        node.tail = scrub(node.tail)
        for key, value in node.attrib.items():
            node.set(key, scrub(value))
    return root


def clean_reports(raw, destination):
    destination.mkdir(parents=True, exist_ok=True)
    for report in sorted(raw.iterdir()):
        if report.suffix.lower() in {".trx", ".xml"}:
            tree = ET.parse(report)
            clean_tree(tree.getroot())
            tree.write(destination / report.name, encoding="utf-8", xml_declaration=True)


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("raw", type=Path)
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    clean_reports(args.raw, args.output)
