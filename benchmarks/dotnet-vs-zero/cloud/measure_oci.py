#!/usr/bin/env python3
"""Read the compressed layer sizes from two locally exported OCI images."""

import json
import sys
import tarfile


def layers(path):
    with tarfile.open(path) as archive:
        def read_json(name):
            return json.load(archive.extractfile(name))

        def resolve(descriptor):
            algorithm, digest = descriptor["digest"].split(":", 1)
            data = read_json(f"blobs/{algorithm}/{digest}")
            if "layers" in data:
                return data["layers"]
            for item in data.get("manifests", []):
                platform = item.get("platform", {})
                if platform and (platform.get("os") != "linux" or platform.get("architecture") != "arm64"):
                    continue
                found = resolve(item)
                if found is not None:
                    return found
            return None

        index = read_json("index.json")
        for descriptor in index["manifests"]:
            found = resolve(descriptor)
            if found is not None:
                result = {}
                for item in found:
                    algorithm, digest = item["digest"].split(":", 1)
                    actual = archive.getmember(f"blobs/{algorithm}/{digest}").size
                    if actual != item["size"]:
                        raise RuntimeError("OCI layer size does not match its descriptor")
                    result[item["digest"]] = actual
                return result
    raise RuntimeError("No Linux ARM64 image manifest found")


if __name__ == "__main__":
    if len(sys.argv) != 3:
        raise SystemExit("usage: measure_oci.py BASELINE_TAR AOT_TAR")
    baseline, candidate = layers(sys.argv[1]), layers(sys.argv[2])
    shared = baseline.keys() & candidate.keys()
    original_size, candidate_size = sum(baseline.values()), sum(candidate.values())
    print(json.dumps({"baseline_bytes": original_size, "native_aot_bytes": candidate_size,
                      "reduction_bytes": original_size - candidate_size,
                      "reduction_percent": 100 * (1 - candidate_size / original_size),
                      "shared_layer_bytes": sum(baseline[digest] for digest in shared),
                      "baseline_unique_layer_bytes": sum(size for digest, size in baseline.items() if digest not in shared),
                      "native_aot_unique_layer_bytes": sum(size for digest, size in candidate.items() if digest not in shared),
                      "baseline_layers": baseline, "native_aot_layers": candidate}, indent=2))
