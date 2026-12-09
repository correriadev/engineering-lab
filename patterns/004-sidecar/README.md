# Sidecar

## Pattern

A sidecar is a companion process or container that provides an operational capability to a colocated workload. The two can communicate through a local volume or socket and have distinct process lifecycles.

[Kubernetes sidecar containers](https://kubernetes.io/docs/concepts/workloads/pods/sidecar-containers/)

## Use case

Use it to collect logs or export telemetry alongside a service that needs to continue its own work during a collector restart.

## How it works

```mermaid
sequenceDiagram
    participant W as Workload
    participant V as Shared volume
    participant C as Collector
    W->>V: Write a sequence value
    C->>V: Read and report it
    Note over C: Stop the collector
    W->>V: Continue advancing the sequence
    Note over C: Start a new collector
    C->>V: Read a newer value
```

## In this project

The Python workload writes sequence numbers to a shared directory. The test stops the collector, checks that the same workload process keeps advancing, and starts a fresh collector that reads newer values.

**Counterexample.** Putting the collector in the workload's execution path would make the workload wait for it. The test verifies that the collector can be absent while the workload still writes.

**Scope.** The test starts and stops local Python processes. The optional Pod packages the same scripts in containers and can be rendered with Kustomize.

[test_sidecar.py](test_sidecar.py) · [workload.py](workload.py) · [collector.py](collector.py) · [pod.yaml](pod.yaml)

## Tradeoffs

- **Benefit.** The collector can use a different runtime and restart independently of the workload process.
- **Cost.** Each workload replica carries the companion's resource cost. A sidecar in the same Pod shares that Pod's scheduling and failure boundary.

## Run

From this folder, run the local exercise with Python 3.

```sh
python3 -m unittest -v
```

## Kubernetes

On a cluster with native sidecar support, use the same scripts as a Pod. Choose the Kubernetes context for your lab before deploying.

```sh
kubectl apply -k .
kubectl wait --for=condition=Ready pod/sidecar-example --timeout=120s
kubectl logs pod/sidecar-example -c collector
kubectl delete -k .
```

Run `kubectl kustomize .` to render the Pod and ConfigMap locally. [Pod definition](pod.yaml) · [Kustomize configuration](kustomization.yaml)

## Further reading

[Ambassador](../137-ambassador/README.md) · [Bulkhead](../116-microservices-bulkhead/README.md)
