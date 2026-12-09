const copy = value => JSON.parse(JSON.stringify(value));

function freezeTree(value) {
  if (value && typeof value === 'object' && !Object.isFrozen(value)) {
    Object.freeze(value);
    for (const child of Object.values(value)) freezeTree(child);
  }
  return value;
}

function defaultWait(signal) {
  if (globalThis.matchMedia?.('(prefers-reduced-motion: reduce)').matches) return Promise.resolve();
  return new Promise(resolve => {
    if (signal.aborted) {
      resolve();
      return;
    }
    const timer = setTimeout(() => {
      signal.removeEventListener('abort', abort);
      resolve();
    }, 1050);
    function abort() {
      clearTimeout(timer);
      signal.removeEventListener('abort', abort);
      resolve();
    }
    signal.addEventListener('abort', abort, {once: true});
  });
}

/**
 * Define a synthetic two-branch lesson from authored graph traces.
 * Each branch is either {nodes, edges, trace(state, input)} or
 * {steps: [{moves: [[sender, action, receiver, optionalBlockedMarker]], result}], state}.
 * The authored moves define both the visible topology and the active routes. Custom traces
 * return {frames: [{activeNodes, activeEdges, result}], state, result}.
 * The trigger is the shared action value; controls supply its boolean inputs.
 */
export function tracedExperiment({id, title, action, controls = [], initial, branches}) {
  if (!branches?.counterexample || !branches?.reference) {
    throw new TypeError('A traced experiment requires counterexample and reference branches');
  }

  const makeBranch = branch => {
    if (Array.isArray(branch.steps)) {
      const nodes = new Map();
      const edges = new Map();
      const participant = label => {
        if (!nodes.has(label)) nodes.set(label, {id: `node-${nodes.size + 1}`, label});
        return nodes.get(label).id;
      };

      const frames = branch.steps.map(({moves, result}) => {
        if (!Array.isArray(moves) || !moves.length || typeof result !== 'string' || !result.trim()) {
          throw new TypeError(`${id} requires a movement and result for every step`);
        }
        const activeNodes = new Set();
        const activeEdges = new Set();
        for (const move of moves) {
          if (!Array.isArray(move) || move.length < 3 || move.length > 4
            || move.slice(0, 3).some(label => typeof label !== 'string' || !label.trim())
            || (move.length === 4 && move[3] !== 'blocked')) {
            throw new TypeError(`${id} requires a sender, action and receiver for every movement`);
          }
          const [sender, label, receiver, status] = move;
          const from = participant(sender);
          const to = participant(receiver);
          if (from === to) throw new TypeError(`${id} movement must connect different participants`);
          const blocked = status === 'blocked';
          const key = JSON.stringify([from, label, to, blocked]);
          if (!edges.has(key)) edges.set(key, {id: `route-${edges.size + 1}`, from, to, label, blocked});
          activeEdges.add(edges.get(key).id);
          activeNodes.add(from);
          if (!blocked) activeNodes.add(to);
        }
        return {activeNodes: [...activeNodes], activeEdges: [...activeEdges], result};
      });
      return {
        nodes: [...nodes.values()],
        edges: [...edges.values()],
        run(state) {
          const resultState = typeof branch.state === 'function'
            ? branch.state(copy(state))
            : {...state, ...copy(branch.state ?? {})};
          return {state: resultState, frames: copy(frames), result: frames.at(-1)?.result ?? ''};
        }
      };
    }

    if (typeof branch.trace !== 'function' || !Array.isArray(branch.nodes) || !Array.isArray(branch.edges)) {
      throw new TypeError('Each traced branch requires nodes, edges, and a trace function or serial steps');
    }
    return {nodes: branch.nodes, edges: branch.edges, run: (state, input) => branch.trace(copy(state), input)};
  };

  return {
    id,
    title,
    action,
    controls,
    initial,
    branches: {
      counterexample: makeBranch(branches.counterexample),
      reference: makeBranch(branches.reference)
    }
  };
}

/** Run the same immutable control snapshot through isolated experiment branches. */
export function createComparison(experiment, options = {}) {
  const controls = Array.isArray(experiment?.controls) ? experiment.controls : [];
  const initialState = experiment?.initial?.state ?? {};
  const initialResult = typeof experiment?.initial?.result === 'string'
    ? experiment.initial.result
    : 'Ready to run.';
  const wait = typeof options.wait === 'function' ? options.wait : defaultWait;
  const onChange = typeof options.onChange === 'function' ? options.onChange : () => {};
  let generation = 0;
  let controller = null;
  const state = {
    busy: false,
    branches: Object.fromEntries(['counterexample', 'reference'].map(name => [name, {
      state: copy(initialState),
      active: [],
      activeEdges: [],
      result: initialResult,
      frameResult: initialResult,
      frameIndex: 0,
      frameCount: 0
    }]))
  };

  function snapshot() {
    return copy(state);
  }

  function publish() {
    onChange(snapshot());
  }

  function normalizedInput(values) {
    const source = values && typeof values === 'object' ? values : null;
    const input = Object.fromEntries(controls.map(control => [
      control.id,
      Boolean(source && Object.hasOwn(source, control.id) ? source[control.id] : control.initial)
    ]));
    return freezeTree(input);
  }

  function reset() {
    generation += 1;
    controller?.abort();
    controller = null;
    state.busy = false;
    for (const branch of Object.values(state.branches)) {
      branch.state = copy(initialState);
      branch.active = [];
      branch.activeEdges = [];
      branch.result = initialResult;
      branch.frameResult = initialResult;
      branch.frameIndex = 0;
      branch.frameCount = 0;
    }
    publish();
  }

  function applyAction(values) {
    if (state.busy) return Promise.resolve(false);

    const runId = ++generation;
    const currentController = new AbortController();
    controller = currentController;
    const input = normalizedInput(values);
    const outputs = {};
    state.busy = true;
    for (const branch of Object.values(state.branches)) {
      branch.state = copy(initialState);
      branch.active = [];
      branch.activeEdges = [];
      branch.result = initialResult;
      branch.frameResult = initialResult;
      branch.frameIndex = 0;
    }

    try {
      for (const name of ['counterexample', 'reference']) {
        const branch = experiment.branches[name];
        const branchState = copy(initialState);
        const output = branch.run(branchState, input);
        if (!output || !Array.isArray(output.frames)) {
          throw new TypeError(`${name} branch must return ordered frames`);
        }
        outputs[name] = {
          state: copy(output.state ?? branchState),
          frames: output.frames,
          result: String(output.result ?? '')
        };
        state.branches[name].frameCount = output.frames.length;
      }
    } catch (error) {
      state.busy = false;
      controller = null;
      publish();
      return Promise.reject(error);
    }

    return play(runId, currentController, outputs);
  }

  async function play(runId, currentController, outputs) {
    const frameCount = Math.max(...Object.values(outputs).map(output => output.frames.length), 0);
    try {
      for (let index = 0; index < frameCount; index += 1) {
        if (runId !== generation || currentController.signal.aborted) return false;
        for (const name of ['counterexample', 'reference']) {
          const frame = outputs[name].frames[index];
          if (!frame) continue;
          state.branches[name].active = [...(frame.activeNodes ?? [])];
          state.branches[name].activeEdges = [...(frame.activeEdges ?? [])];
          state.branches[name].frameResult = String(frame.result ?? '');
          state.branches[name].result = state.branches[name].frameResult;
          state.branches[name].frameIndex = index + 1;
        }
        publish();
        await wait(currentController.signal);
      }

      if (runId !== generation || currentController.signal.aborted) return false;
      for (const name of ['counterexample', 'reference']) {
        state.branches[name].state = copy(outputs[name].state);
        state.branches[name].result = outputs[name].result;
      }
      publish();
      return true;
    } finally {
      if (runId === generation) {
        controller = null;
        state.busy = false;
        publish();
      }
    }
  }

  return {snapshot, applyAction, reset};
}
