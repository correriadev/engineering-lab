import {tracedExperiment} from '../simulation.js?v=9';

export const entry = {
  slug: 'sidecar',
  name: 'Sidecar',
  capability: 'Operations and topology',
  scenario: 'Restart a telemetry collector while a workload writes to a shared directory.',
  counterexample: 'Tie telemetry and work to the same process lifecycle.',
  limits: 'The local test uses two Python processes. The coupled branch illustrates the consequence of a shared lifecycle. The optional Kubernetes Pod uses the same workload and collector scripts.'
};

export const lesson = {
  experiments: [tracedExperiment({
    id: 'sidecar-restart',
    title: 'Restart the collector',
    action: 'Stop and restart the collector while the workload is producing sequence numbers.',
    initial: {state: {sequence: 0, workloadRunning: true, collectorRunning: true}, result: 'The workload and collector start together.'},
    branches: {
      counterexample: {
        steps: [
          {
            moves: [['Shared process', 'Write sequence 1 and report it', 'Telemetry output']],
            result: 'Both responsibilities are running in one process.'
          },
          {
            moves: [
              ['Collector restart', 'Stop process that owns both roles', 'Shared process'],
              ['Shared process', 'Sequence cannot advance while stopped', 'Telemetry output', 'blocked']
            ],
            result: 'Restarting collection stops the workload too. The sequence stays at 1.'
          },
          {
            moves: [['Shared process', 'Restart workload and collector together', 'Telemetry output']],
            result: 'Collection returns only after the workload also restarts.'
          }
        ],
        state: {sequenceDuringRestart: 1, sameWorkloadProcess: false}
      },
      reference: {
        steps: [
          {
            moves: [
              ['Workload', 'Write sequence 1', 'Shared directory'],
              ['Shared directory', 'Read sequence 1', 'Collector']
            ],
            result: 'The collector observes work through a shared directory, with its own process.'
          },
          {
            moves: [
              ['Collector restart', 'Stop only the collector', 'Collector'],
              ['Workload', 'Continue writing, sequence advances to 4', 'Shared directory'],
              ['Shared directory', 'No collector reads during the pause', 'Collector', 'blocked']
            ],
            result: 'The same workload process keeps writing while the collector is stopped.'
          },
          {
            moves: [
              ['Collector restart', 'Start a new collector process', 'Collector'],
              ['Workload', 'Continue writing, sequence advances to 5', 'Shared directory'],
              ['Shared directory', 'New collector observes sequence 5', 'Collector']
            ],
            result: 'A new collector sees newer values while the original workload keeps running.'
          }
        ],
        state: {sequenceDuringRestart: 4, observedAfterRestart: 5, sameWorkloadProcess: true}
      }
    }
  })]
};
