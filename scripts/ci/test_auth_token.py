import base64
import hashlib
import hmac
import json
import unittest
from unittest.mock import patch

from lab_token import token


class RefundTokenTests(unittest.TestCase):
    def test_token_binds_subject_audience_and_expiration_to_signature(self):
        secret = "a" * 32
        with patch("lab_token.time.time", return_value=1000):
            header, payload, signature = token("account-a", secret).split(".")
        decode = lambda value: base64.urlsafe_b64decode(value + "=" * (-len(value) % 4))
        self.assertEqual({"alg": "HS256", "typ": "JWT"}, json.loads(decode(header)))
        self.assertEqual({"iss": "engineering-lab", "aud": "pix-refund", "sub": "account-a", "exp": 1300},
                         json.loads(decode(payload)))
        expected = hmac.new(secret.encode(), f"{header}.{payload}".encode(), hashlib.sha256).digest()
        self.assertTrue(hmac.compare_digest(expected, decode(signature)))

    def test_short_key_is_rejected(self):
        with self.assertRaises(ValueError):
            token("account-a", "short")
