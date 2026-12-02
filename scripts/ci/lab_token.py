"""Issue a short-lived synthetic refund token for the local laboratory."""
import argparse
import base64
import hashlib
import hmac
import json
import os
import time


def token(subject, secret):
    if not subject or len(secret.encode()) < 32:
        raise ValueError("A subject and a signing key of at least 32 bytes are required")

    def encode(value):
        return base64.urlsafe_b64encode(value).rstrip(b"=").decode("ascii")

    header = encode(json.dumps({"alg": "HS256", "typ": "JWT"}, separators=(",", ":")).encode())
    payload = encode(json.dumps({"iss": "engineering-lab", "aud": "pix-refund", "sub": subject,
                                 "exp": int(time.time()) + 300}, separators=(",", ":")).encode())
    data = f"{header}.{payload}"
    signature = hmac.new(secret.encode(), data.encode("ascii"), hashlib.sha256).digest()
    return f"{data}.{encode(signature)}"


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("subject")
    args = parser.parse_args()
    print(token(args.subject, os.environ.get("PIX_AUTH_SECRET", "")))
