import copy
import unittest
from manifest import validate


class ManifestTests(unittest.TestCase):
    def setUp(self):
        self.manifest = {"schema": 1, "databaseSchemaVersion": 1, "commit": "a" * 40,
                         "images": {name: f"ghcr.io/owner/repo-pix-{name}@sha256:" + "b" * 64
                                    for name in ("psp", "worker", "participant")}}

    def test_valid(self):
        self.assertEqual(validate(self.manifest), self.manifest)

    def test_rejects_mutable_tags_missing_or_swapped_images_and_wrong_commit(self):
        cases = []
        for mutation in (lambda m: m["images"].__setitem__("psp", "ghcr.io/owner/repo-pix-psp:latest"),
                         lambda m: m["images"].pop("worker"),
                         lambda m: m["images"].__setitem__("psp", m["images"]["worker"]),
                         lambda m: m.__setitem__("commit", "main"),
                         lambda m: m["images"].__setitem__("worker", m["images"]["worker"].replace("owner", "other"))):
            manifest = copy.deepcopy(self.manifest)
            mutation(manifest)
            cases.append(manifest)
        for manifest in cases:
            with self.subTest(manifest=manifest), self.assertRaises(ValueError):
                validate(manifest)


if __name__ == "__main__":
    unittest.main()
