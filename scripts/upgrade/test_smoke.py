"""Check the two HTTP contracts used across upgrade and rollback."""
import unittest
from unittest.mock import patch

import smoke


class UpgradeContracts(unittest.TestCase):
    def test_baseline_and_candidate_requests(self):
        for legacy, path, payload in (
            (True, '/pix/pagamentos', {'pagador': 'payer', 'recebedor': 'receiver', 'valorCentavos': 8000}),
            (False, '/pix/payments', {'payer': 'payer', 'receiver': 'receiver', 'amountCents': 8000}),
        ):
            with self.subTest(legacy=legacy), patch.object(smoke, 'legacy_api', legacy), patch.object(smoke, 'http') as http:
                smoke.submit('payer', 'receiver', 'key')
                http.assert_called_once_with('psp', path, payload,
                                             {'X-Client-Id': 'payer', 'Idempotency-Key': 'key'})

    def test_baseline_and_candidate_statements_are_normalized(self):
        for legacy, path, row in (
            (True, '/extrato', {'endToEndId': 'E1', 'pagador': 'payer', 'recebedor': 'receiver', 'valorCentavos': 8000, 'status': 'liquidado'}),
            (False, '/statement', {'endToEndId': 'E1', 'amountCents': 8000, 'status': 'settled'}),
        ):
            with self.subTest(legacy=legacy), patch.object(smoke, 'legacy_api', legacy), patch.object(smoke, 'http', return_value=[row]) as http:
                result = smoke.external('E1')
                http.assert_called_once_with('participant', path)
                self.assertEqual(8000, result[0]['amountCents'])
                self.assertEqual('settled', result[0]['status'])
                self.assertEqual([], smoke.external('other'))


if __name__ == '__main__':
    unittest.main()
