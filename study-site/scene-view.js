const svgNamespace = 'http://www.w3.org/2000/svg';

function html(tag, className, text) {
  const node = document.createElement(tag);
  node.className = className;
  if (text !== undefined) node.textContent = text;
  return node;
}

function svg(tag, className) {
  const node = document.createElementNS(svgNamespace, tag);
  node.setAttribute('class', className);
  return node;
}

// Keep participants in stable rows for the duration of the experiment.
function participantRows(nodes, edges) {
  const outgoing = new Map(nodes.map(({id}) => [id, []]));
  const hasParent = new Set();
  for (const {from, to} of edges) {
    outgoing.get(from).push(to);
    hasParent.add(to);
  }
  const queue = nodes.filter(({id}) => !hasParent.has(id)).map(({id}) => id);
  const levels = new Map(queue.map(id => [id, 0]));
  let cursor = 0;
  const visit = () => {
    while (cursor < queue.length) {
      const from = queue[cursor++];
      for (const to of outgoing.get(from)) {
        if (levels.has(to)) continue;
        levels.set(to, levels.get(from) + 1);
        queue.push(to);
      }
    }
  };

  visit();
  for (const {id} of nodes) {
    // A graph with a return path can contain a component with no root.
    if (levels.has(id)) continue;
    levels.set(id, 0);
    queue.push(id);
    visit();
  }

  const rows = [];
  for (const node of nodes) {
    const level = levels.get(node.id);
    (rows[level] ??= []).push(node);
  }
  return rows;
}

function edgeRoute(source, target, bounds, hasReturn) {
  const from = source.getBoundingClientRect();
  const to = target.getBoundingClientRect();
  const start = {x: from.left - bounds.left + from.width / 2, y: from.top - bounds.top + from.height / 2};
  const end = {x: to.left - bounds.left + to.width / 2, y: to.top - bounds.top + to.height / 2};
  const vertical = Math.abs(end.y - start.y) > Math.abs(end.x - start.x) * .55;
  if (vertical) {
    const direction = Math.sign(end.y - start.y);
    const lane = hasReturn ? 7 * direction : 0;
    start.x += lane;
    end.x += lane;
    start.y += direction * from.height / 2;
    end.y -= direction * (to.height / 2 + 5);
    const middle = (start.y + end.y) / 2;
    return `M ${start.x} ${start.y} C ${start.x} ${middle}, ${end.x} ${middle}, ${end.x} ${end.y}`;
  }

  const direction = Math.sign(end.x - start.x);
  const lane = hasReturn ? 7 * direction : 0;
  start.y += lane;
  end.y += lane;
  start.x += direction * from.width / 2;
  end.x -= direction * (to.width / 2 + 5);
  const middle = (start.x + end.x) / 2;
  return `M ${start.x} ${start.y} C ${middle} ${start.y}, ${middle} ${end.y}, ${end.x} ${end.y}`;
}

export function makeScene(branch, label) {
  const stage = html('div', 'scene-stage');
  stage.setAttribute('role', 'group');
  stage.setAttribute('aria-label', `${label} simulation`);
  const graph = html('div', 'scene-graph');
  const overlay = svg('svg', 'scene-links');
  overlay.setAttribute('aria-hidden', 'true');
  graph.append(overlay);

  const captions = html('ul', 'scene-actions');
  captions.hidden = true;
  const tiles = new Map();
  const labels = new Map(branch.nodes.map(node => [node.id, node.label]));
  const motionPreference = window.matchMedia('(prefers-reduced-motion: reduce)');
  for (const row of participantRows(branch.nodes, branch.edges)) {
    const container = html('div', 'scene-row');
    container.style.setProperty('--columns', Math.min(row.length, 3));
    for (const {id, label: name} of row) {
      const tile = html('div', 'scene-node', name);
      tiles.set(id, tile);
      container.append(tile);
    }
    graph.append(container);
  }

  const pathKey = (from, to) => JSON.stringify([from, to]);
  const paths = new Map();
  const routeById = new Map();
  const edgeById = new Map(branch.edges.map(edge => [edge.id, edge]));
  for (const edge of branch.edges) {
    const key = pathKey(edge.from, edge.to);
    if (!paths.has(key)) {
      const group = svg('g', 'scene-route');
      const line = svg('path', 'scene-edge');
      const arrow = svg('path', 'scene-arrow');
      arrow.setAttribute('d', 'M -5 -3 L 0 0 L -5 3');
      const stop = svg('path', 'scene-stop');
      stop.setAttribute('d', 'M -5 -3 L 1 3 M -5 3 L 1 -3');
      const signal = svg('circle', 'scene-signal');
      signal.setAttribute('r', '3.2');
      group.append(line, arrow, stop, signal);
      overlay.append(group);
      paths.set(key, {from: edge.from, to: edge.to, group, line, arrow, stop, signal});
    }
    routeById.set(edge.id, paths.get(key));
  }
  stage.append(graph, captions);

  function layout() {
    const bounds = overlay.getBoundingClientRect();
    if (!bounds.width || !bounds.height) return;
    overlay.setAttribute('viewBox', `0 0 ${bounds.width} ${bounds.height}`);
    for (const {from, to, line, arrow, stop, signal} of paths.values()) {
      const shape = edgeRoute(tiles.get(from), tiles.get(to), bounds, paths.has(pathKey(to, from)));
      line.setAttribute('d', shape);
      signal.style.offsetPath = `path("${shape}")`;
      const length = line.getTotalLength();
      const point = line.getPointAtLength(length);
      const previous = line.getPointAtLength(Math.max(length - 5, 0));
      const angle = Math.atan2(point.y - previous.y, point.x - previous.x) * 180 / Math.PI;
      const position = `translate(${point.x} ${point.y}) rotate(${angle})`;
      arrow.setAttribute('transform', position);
      stop.setAttribute('transform', position);
    }
  }

  const resize = new ResizeObserver(layout);
  resize.observe(graph);
  let previousFrame = -1;
  let wasBusy = false;

  function update(frame, busy) {
    const newFrame = previousFrame !== frame.frameIndex || (busy && !wasBusy);
    previousFrame = frame.frameIndex;
    wasBusy = busy;
    if (!newFrame) return;

    stage.dataset.frame = String(frame.frameIndex);
    const lit = new Set(frame.active);
    for (const [id, tile] of tiles) tile.dataset.active = String(lit.has(id));
    for (const route of paths.values()) {
      route.animation?.cancel();
      route.group.dataset.route = '';
    }

    const items = [];
    const moving = new Set();
    for (const id of frame.activeEdges) {
      const edge = edgeById.get(id);
      const route = routeById.get(id);
      if (edge.blocked && route.group.dataset.route !== 'active') route.group.dataset.route = 'blocked';
      if (!edge.blocked) {
        route.group.dataset.route = 'active';
        moving.add(route);
      }

      const item = html('li', 'scene-action');
      if (edge.blocked) item.dataset.blocked = 'true';
      const direction = html('span', 'scene-action-roles', `${labels.get(edge.from)} → ${labels.get(edge.to)}`);
      item.append(direction, html('span', 'scene-action-label', edge.label));
      items.push(item);
    }
    captions.replaceChildren(...items);
    captions.hidden = items.length === 0;
    layout();

    if (busy && !motionPreference.matches) {
      for (const [index, route] of [...moving].entries()) {
        route.animation = route.signal.animate([
          {opacity: 0, offsetDistance: '0%'},
          {opacity: 1, offset: .12},
          {opacity: 1, offset: .85},
          {opacity: 0, offsetDistance: '100%'}
        ], {duration: 640, delay: Math.min(index, 4) * 65, easing: 'ease-out'});
      }
    }
  }

  return {stage, update};
}
