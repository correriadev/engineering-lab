"""Focused checks for the sqlcmd output consumed by the operational exercise."""
import json
import unittest
from unittest.mock import patch

import exercise


class SqlcmdOutputTests(unittest.TestCase):
    def test_query_accepts_headers_and_long_json(self):
        data = [{"paymentId": str(i), "payer": "synthetic" * 10} for i in range(120)]
        encoded = json.dumps(data)
        output = "JSON_F52E2B61\n-------------\n" + encoded[:5000] + "\n" + encoded[5000:] + "\n"
        self.assertGreater(len(output), 256)
        with patch.object(exercise, "compose", return_value=output) as compose:
            self.assertEqual(exercise.query("SELECT 1 FOR JSON PATH"), data)
        shell_command = compose.call_args.args[5]
        self.assertIn("-y 0", shell_command)
        self.assertNotIn("-h -1", shell_command)

    def test_missing_json_fails(self):
        with patch.object(exercise, "sql", return_value="heading\n----\n"):
            with self.assertRaises(ValueError):
                exercise.query("SELECT 1")


if __name__ == "__main__":
    unittest.main()
