import {lstatSync, mkdirSync, readFileSync, realpathSync, writeFileSync} from 'node:fs';
import {dirname, isAbsolute, join, relative, resolve, sep} from 'node:path';
import {fileURLToPath, pathToFileURL} from 'node:url';

const repositoryRoot = realpathSync(fileURLToPath(new URL('../../', import.meta.url)));
const manifestPaths = [
  'study-site/data/core-lessons.json',
  'study-site/data/operations-lessons.json'
];
const outputPath = 'study-site/data/catalogue.json';
const expectedManifestCounts = [91, 101];
const expectedModuleCounts = [22, 19, 13, 17, 20, 19, 10, 15, 12, 22, 23];
const moduleCapabilities = new Map([
  [1, 'Initiation and receipt'],
  [2, 'Balance, limits, and validation'],
  [3, 'Simulated participant and directory'],
  [4, 'Ledger, reservation, and persistence'],
  [5, 'Settlement, events, and reconciliation'],
  [6, 'Concurrency and statement processing'],
  [7, 'Capacity and slow dependencies'],
  [8, 'Closing and in-memory simulation'],
  [9, 'Operations and topology'],
  [10, 'Principles and composition in C#'],
  [11, 'Payer and reconciliation portal']
]);
const GoFNames = {
  creational: ['Abstract Factory', 'Builder', 'Factory Method', 'Prototype', 'Singleton'],
  structural: ['Adapter', 'Bridge', 'Composite', 'Decorator', 'Facade', 'Flyweight', 'Proxy'],
  behavioral: [
    'Chain of Responsibility', 'Command', 'Interpreter', 'Iterator', 'Mediator', 'Memento',
    'Observer', 'State', 'Strategy', 'Template Method', 'Visitor'
  ]
};
const familyByName = new Map(
  Object.entries(GoFNames).flatMap(([family, names]) => names.map(name => [name, family]))
);
const requiredTextFields = ['pattern', 'capability', 'scenario', 'counterexample', 'limits', 'test', 'testFile'];
const slugPattern = /^[a-z0-9]+(?:-[a-z0-9]+)*$/;

function ensureContainedPath(relativePath) {
  if (typeof relativePath !== 'string' || isAbsolute(relativePath) || relativePath.includes('\\')) {
    throw new TypeError(`Expected a repository-relative path: ${relativePath}`);
  }
  const parts = relativePath.split(/[\\/]/);
  if (parts.some(part => part === '' || part === '.' || part === '..')) {
    throw new TypeError(`Unsafe repository-relative path: ${relativePath}`);
  }

  const destination = resolve(repositoryRoot, relativePath);
  const fromRoot = relative(repositoryRoot, destination);
  if (!fromRoot || fromRoot === '..' || fromRoot.startsWith(`..${sep}`) || isAbsolute(fromRoot)) {
    throw new Error(`Path escapes the repository: ${relativePath}`);
  }

  let current = repositoryRoot;
  for (const part of fromRoot.split(sep)) {
    current = join(current, part);
    try {
      const info = lstatSync(current);
      if (info.isSymbolicLink()) throw new Error(`Refusing symlink traversal: ${current}`);
    } catch (error) {
      if (error.code === 'ENOENT') break;
      throw error;
    }
  }

  try {
    const resolvedDestination = realpathSync(destination);
    const resolvedRelative = relative(repositoryRoot, resolvedDestination);
    if (resolvedRelative === '..' || resolvedRelative.startsWith(`..${sep}`) || isAbsolute(resolvedRelative)) {
      throw new Error(`Resolved path escapes the repository: ${relativePath}`);
    }
  } catch (error) {
    if (error.code !== 'ENOENT') throw error;
  }
  return destination;
}

function canonicalSlug(record) {
  let source;
  try {
    source = new URL(record.source);
  } catch {
    throw new TypeError(`Invalid source URL for ${record.pattern}`);
  }
  if (source.protocol !== 'https:' || !source.hostname || source.username || source.password) {
    throw new TypeError(`Invalid source URL for ${record.pattern}`);
  }

  const pathname = source.pathname.replace(/\/+$/, '');
  const slug = pathname.slice(pathname.lastIndexOf('/') + 1);
  if (!slugPattern.test(slug)) throw new TypeError(`Invalid canonical slug for ${record.pattern}`);
  return slug;
}

function iconForPosition(position) {
  const encodedValue = (position * 0x5bd1e9) & 0xffffff;
  const encodedPosition = encodedValue.toString(2).padStart(24, '0');
  return `${encodedPosition.slice(0, 12)}1${encodedPosition.slice(12)}`;
}

function validateRecord(record, sourceIndex) {
  if (!record || typeof record !== 'object' || Array.isArray(record)) {
    throw new TypeError(`Manifest record ${sourceIndex} must be an object`);
  }
  for (const field of requiredTextFields) {
    if (typeof record[field] !== 'string' || !record[field].trim()) {
      throw new TypeError(`Manifest record ${sourceIndex} has an invalid ${field}`);
    }
  }
  if (!Number.isInteger(record.module) || !moduleCapabilities.has(record.module)) {
    throw new TypeError(`Manifest record ${sourceIndex} has an invalid module id`);
  }
  if (record.capability !== moduleCapabilities.get(record.module)) {
    throw new TypeError(`Non-canonical capability for module ${record.module}`);
  }
  return canonicalSlug(record);
}

export function buildCatalogue(coreRecords, operationsRecords) {
  const manifests = [coreRecords, operationsRecords];
  for (let index = 0; index < manifests.length; index += 1) {
    const records = manifests[index];
    if (!Array.isArray(records) || records.length !== expectedManifestCounts[index]) {
      throw new TypeError(`Manifest ${index + 1} must contain ${expectedManifestCounts[index]} records`);
    }
  }

  const identities = new Set();
  const names = new Set();
  const slugs = new Set();
  const moduleCounts = Array(11).fill(0);
  const familyCounts = {creational: 0, structural: 0, behavioral: 0};
  const entries = [];

  for (const [manifestIndex, records] of manifests.entries()) {
    for (const [recordIndex, record] of records.entries()) {
      const sourceIndex = `manifest ${manifestIndex + 1}, record ${recordIndex + 1}`;
      const slug = validateRecord(record, sourceIndex);
      if (identities.has(record.test)) throw new TypeError(`Duplicate test identity: ${record.test}`);
      if (names.has(record.pattern)) throw new TypeError(`Duplicate pattern name: ${record.pattern}`);
      if (slugs.has(slug)) throw new TypeError(`Duplicate canonical slug: ${slug}`);
      identities.add(record.test);
      names.add(record.pattern);
      slugs.add(slug);
      moduleCounts[record.module - 1] += 1;

      const family = familyByName.get(record.pattern) ?? null;
      if (family) familyCounts[family] += 1;
      entries.push({
        id: record.test,
        slug,
        name: record.pattern,
        module: record.module,
        capability: record.capability,
        family,
        scenario: record.scenario,
        counterexample: record.counterexample,
        limits: record.limits,
        testFile: record.testFile
      });
    }
  }

  if (entries.length !== 192) throw new TypeError(`Expected 192 catalogue entries, found ${entries.length}`);
  if (moduleCounts.some((count, index) => count !== expectedModuleCounts[index])) {
    throw new TypeError('Manifest module counts do not match the canonical catalogue');
  }
  if (familyCounts.creational !== 5 || familyCounts.structural !== 7 || familyCounts.behavioral !== 11) {
    throw new TypeError('GoF family membership does not match the canonical catalogue');
  }

  entries.sort((left, right) => left.module - right.module
    || (left.slug < right.slug ? -1 : left.slug > right.slug ? 1 : 0)
    || (left.id < right.id ? -1 : left.id > right.id ? 1 : 0));
  const catalogue = entries.map((entry, index) => ({...entry, icon: iconForPosition(index + 1)}));
  if (new Set(catalogue.map(entry => entry.icon)).size !== catalogue.length) {
    throw new TypeError('Catalogue icon signatures must be unique');
  }
  return catalogue;
}

function bundleError(slug, message) {
  throw new TypeError(`${slug ? `Pattern ${slug}` : 'Pattern bundle'}: ${message}`);
}

function entrySlug(entry, index) {
  return typeof entry?.slug === 'string' && entry.slug ? entry.slug : `catalogue entry ${index + 1}`;
}

function validateCatalogueEntries(entries, source) {
  if (!Array.isArray(entries)) bundleError(null, `${source} catalogue entries must be an array`);

  const bySlug = new Map();
  const seen = {id: new Set(), slug: new Set(), icon: new Set(), name: new Set()};
  const moduleCounts = Array(11).fill(0);
  const familyCounts = {creational: 0, structural: 0, behavioral: 0};
  for (const [index, entry] of entries.entries()) {
    const slug = entrySlug(entry, index);
    if (!entry || typeof entry !== 'object' || Array.isArray(entry)) {
      bundleError(slug, `${source} catalogue entry must be an object`);
    }
    for (const field of Object.keys(seen)) {
      const value = entry[field];
      if (typeof value !== 'string' || !value.trim()) {
        bundleError(slug, `${source} catalogue ${field} must be a non-empty string`);
      }
      if (seen[field].has(value)) bundleError(slug, `duplicate ${source} catalogue ${field}: ${value}`);
      seen[field].add(value);
    }
    bySlug.set(entry.slug, entry);
  }

  for (const [index, entry] of entries.entries()) {
    const slug = entrySlug(entry, index);
    for (const field of ['capability', 'scenario', 'counterexample', 'limits', 'testFile']) {
      if (typeof entry[field] !== 'string' || !entry[field].trim()) {
        bundleError(slug, `${source} catalogue has an invalid ${field}`);
      }
    }
    if (!slugPattern.test(entry.slug)) bundleError(slug, 'invalid canonical catalogue slug');
    if (!Number.isInteger(entry.module) || !moduleCapabilities.has(entry.module)) {
      bundleError(slug, 'invalid catalogue module id');
    }
    if (entry.capability !== moduleCapabilities.get(entry.module)) {
      bundleError(slug, `non-canonical capability for module ${entry.module}`);
    }
    if (entry.family !== (familyByName.get(entry.name) ?? null)) {
      bundleError(slug, 'catalogue family does not match the canonical pattern name');
    }
    if (!/^[01]{25}$/.test(entry.icon)) bundleError(slug, 'invalid catalogue icon signature');
    moduleCounts[entry.module - 1] += 1;
    if (entry.family) familyCounts[entry.family] += 1;
  }
  return {bySlug, moduleCounts, familyCounts};
}

function hasConcreteLabel(value) {
  return typeof value === 'string' && value.trim().length > 0;
}

function validateControls(experiment, slug) {
  const controls = experiment.controls;
  if (!Array.isArray(controls)) bundleError(slug, 'experiment controls must be an array');
  const ids = new Set();
  const labels = new Set();
  for (const control of controls) {
    if (!control || typeof control !== 'object' || Array.isArray(control)) {
      bundleError(slug, 'experiment control must be an object');
    }
    if (!hasConcreteLabel(control.id)) bundleError(slug, 'experiment control requires an id');
    if (!hasConcreteLabel(control.label)) bundleError(slug, 'experiment control requires a label');
    if (ids.has(control.id)) bundleError(slug, `duplicate control id: ${control.id}`);
    if (labels.has(control.label)) bundleError(slug, `duplicate control label: ${control.label}`);
    if (typeof control.initial !== 'boolean') bundleError(slug, `control ${control.id} default must be Boolean`);
    ids.add(control.id);
    labels.add(control.label);
  }
  return controls;
}

function validateBranchGraph(branch, branchName, slug) {
  if (!branch || typeof branch !== 'object' || Array.isArray(branch)) {
    bundleError(slug, `${branchName} branch must be an object`);
  }
  if (typeof branch.run !== 'function') bundleError(slug, `${branchName} branch requires an executable trace`);
  if (!Array.isArray(branch.nodes) || !Array.isArray(branch.edges)) {
    bundleError(slug, `${branchName} branch requires graph nodes and edges`);
  }
  if (branch.nodes.length === 0) bundleError(slug, `${branchName} graph requires at least one node`);

  const nodeIds = new Set();
  for (const node of branch.nodes) {
    if (!node || typeof node !== 'object' || Array.isArray(node) || !hasConcreteLabel(node.id)) {
      bundleError(slug, `${branchName} graph node requires an id`);
    }
    if (nodeIds.has(node.id)) bundleError(slug, `${branchName} graph has duplicate node id ${node.id}`);
    if (!hasConcreteLabel(node.label)) {
      bundleError(slug, `${branchName} graph node ${node.id} requires a label`);
    }
    nodeIds.add(node.id);
  }

  const edgeIds = new Set();
  for (const edge of branch.edges) {
    if (!edge || typeof edge !== 'object' || Array.isArray(edge) || !hasConcreteLabel(edge.id)) {
      bundleError(slug, `${branchName} graph edge requires an id`);
    }
    if (edgeIds.has(edge.id)) bundleError(slug, `${branchName} graph has duplicate edge id ${edge.id}`);
    if (!hasConcreteLabel(edge.label)) {
      bundleError(slug, `${branchName} graph edge ${edge.id} requires a label`);
    }
    if (!nodeIds.has(edge.from) || !nodeIds.has(edge.to)) {
      bundleError(slug, `${branchName} graph edge ${edge.id} has a dangling node endpoint`);
    }
    edgeIds.add(edge.id);
  }
  return {nodeIds, edgeIds};
}

function isConcreteJson(value, ancestors = new Set()) {
  if (value === null || typeof value === 'string' || typeof value === 'boolean') return true;
  if (typeof value === 'number') return Number.isFinite(value);
  if (!value || typeof value !== 'object' || ancestors.has(value)) return false;
  if (!Array.isArray(value) && Object.getPrototypeOf(value) !== Object.prototype
    && Object.getPrototypeOf(value) !== null) return false;
  ancestors.add(value);
  const valid = Object.values(value).every(child => isConcreteJson(child, ancestors));
  ancestors.delete(value);
  return valid;
}

function validateBranchOutput(branch, graph, experiment, branchName, slug, controls) {
  let output;
  let initialState;
  try {
    initialState = JSON.parse(JSON.stringify(experiment.initial?.state ?? {}));
    const input = Object.freeze(Object.fromEntries(controls.map(control => [control.id, control.initial])));
    output = branch.run(initialState, input);
  } catch (error) {
    bundleError(slug, `${branchName} branch trace failed: ${error.message}`);
  }
  if (!output || typeof output !== 'object' || Array.isArray(output) || !Array.isArray(output.frames)
    || output.frames.length === 0) {
    bundleError(slug, `${branchName} branch trace must return ordered frames`);
  }
  if (!hasConcreteLabel(output.result)) bundleError(slug, `${branchName} branch trace requires a terminal result`);

  for (const [index, frame] of output.frames.entries()) {
    if (!frame || typeof frame !== 'object' || Array.isArray(frame) || !hasConcreteLabel(frame.result)) {
      bundleError(slug, `${branchName} trace frame ${index + 1} requires a result`);
    }
    for (const [field, validIds] of [['activeNodes', graph.nodeIds], ['activeEdges', graph.edgeIds]]) {
      const references = frame[field] ?? [];
      if (!Array.isArray(references)) bundleError(slug, `${branchName} frame ${field} must be an array`);
      for (const id of references) {
        if (typeof id !== 'string' || !validIds.has(id)) {
          bundleError(slug, `${branchName} frame references an unknown ${field === 'activeNodes' ? 'node' : 'edge'} id: ${id}`);
        }
      }
    }
  }

  const terminalState = output.state ?? initialState;
  if (!terminalState || typeof terminalState !== 'object' || Array.isArray(terminalState)
    || Object.keys(terminalState).length === 0 || !isConcreteJson(terminalState)) {
    bundleError(slug, `${branchName} branch must produce a concrete terminal state`);
  }
}

export function validatePatternBundle(expectedEntries, generatedEntries, modules) {
  if (!Array.isArray(expectedEntries) || !Array.isArray(generatedEntries)) {
    bundleError(null, 'expected and generated catalogue entries must be arrays');
  }
  const expected = validateCatalogueEntries(expectedEntries, 'expected');
  const generated = validateCatalogueEntries(generatedEntries, 'generated');

  for (const [slug, entry] of expected.bySlug) {
    const actual = generated.bySlug.get(slug);
    if (!actual) bundleError(slug, 'missing generated catalogue entry');
    const expectedKeys = Object.keys(entry).sort();
    const actualKeys = Object.keys(actual).sort();
    if (expectedKeys.length !== actualKeys.length || expectedKeys.some((key, index) => key !== actualKeys[index])) {
      bundleError(slug, 'stale generated catalogue metadata fields do not match the builder');
    }
    for (const key of expectedKeys) {
      if (!Object.is(entry[key], actual[key])) {
        bundleError(slug, `stale generated catalogue metadata differs in ${key}`);
      }
    }
  }
  for (const slug of generated.bySlug.keys()) {
    if (!expected.bySlug.has(slug)) bundleError(slug, 'unexpected generated catalogue entry');
  }
  if (expectedEntries.length !== 192) {
    bundleError(expectedEntries[0]?.slug, `builder catalogue must contain 192 entries, found ${expectedEntries.length}`);
  }
  for (const [index, count] of expectedModuleCounts.entries()) {
    if (expected.moduleCounts[index] !== count) {
      bundleError(expectedEntries.find(entry => entry.module === index + 1)?.slug,
        `builder catalogue module ${index + 1} must contain ${count} entries`);
    }
  }
  if (expected.familyCounts.creational !== 5 || expected.familyCounts.structural !== 7
    || expected.familyCounts.behavioral !== 11) {
    bundleError(expectedEntries[0]?.slug, 'builder catalogue family counts are not canonical');
  }

  if (!Array.isArray(modules) || modules.length !== 11) {
    bundleError(null, 'authored lessons must be supplied as eleven ordered module maps');
  }

  const authored = new Map();
  for (const [index, lessons] of modules.entries()) {
    if (!lessons || typeof lessons !== 'object' || Array.isArray(lessons)) {
      bundleError(null, `module ${index + 1} lessons must be a map`);
    }
    for (const [slug, lesson] of Object.entries(lessons)) {
      const entry = expected.bySlug.get(slug);
      if (!entry) bundleError(slug, 'unexpected authored lesson is not in the catalogue');
      if (entry.module !== index + 1) {
        bundleError(slug, `authored lesson is in module ${index + 1}; catalogue requires module ${entry.module}`);
      }
      if (authored.has(slug)) bundleError(slug, 'duplicate authored lesson across modules');
      authored.set(slug, lesson);
    }
  }
  for (const entry of expectedEntries) {
    if (!authored.has(entry.slug)) bundleError(entry.slug, `missing authored lesson coverage for module ${entry.module}`);
  }

  for (const entry of expectedEntries) {
    const slug = entry.slug;
    const lesson = authored.get(slug);
    if (!lesson || typeof lesson !== 'object' || Array.isArray(lesson)) {
      bundleError(slug, 'authored lesson must be an object');
    }
    if (!Array.isArray(lesson.experiments) || lesson.experiments.length === 0) {
      bundleError(slug, 'authored lesson requires at least one experiment');
    }
    for (const experiment of lesson.experiments) {
      if (!experiment || typeof experiment !== 'object' || Array.isArray(experiment)) {
        bundleError(slug, 'lesson experiment must be an object');
      }
      if (!hasConcreteLabel(experiment.id)) bundleError(slug, 'lesson experiment requires an id');
      if (!hasConcreteLabel(experiment.title)) bundleError(slug, 'lesson experiment requires a title');
      if (!hasConcreteLabel(experiment.action)) bundleError(slug, 'lesson experiment requires a concrete action');
      if (!experiment.initial || typeof experiment.initial !== 'object' || Array.isArray(experiment.initial)
        || !hasConcreteLabel(experiment.initial.result) || !experiment.initial.state
        || typeof experiment.initial.state !== 'object' || Array.isArray(experiment.initial.state)) {
        bundleError(slug, 'lesson experiment requires a nonblank initial result and object initial state');
      }
      const controls = validateControls(experiment, slug);
      if (!experiment.branches || typeof experiment.branches !== 'object' || Array.isArray(experiment.branches)
        || Object.keys(experiment.branches).sort().join(',') !== 'counterexample,reference') {
        bundleError(slug, 'lesson experiment requires exactly counterexample and reference branches');
      }
      for (const branchName of ['counterexample', 'reference']) {
        const branch = experiment.branches[branchName];
        const graph = validateBranchGraph(branch, branchName, slug);
        validateBranchOutput(branch, graph, experiment, branchName, slug, controls);
      }
    }
  }

  return true;
}

function readManifest(relativePath) {
  const filename = ensureContainedPath(relativePath);
  return JSON.parse(readFileSync(filename, 'utf8'));
}

function generateCatalogue() {
  const [coreRecords, operationsRecords] = manifestPaths.map(readManifest);
  const catalogue = buildCatalogue(coreRecords, operationsRecords);
  const filename = ensureContainedPath(outputPath);
  mkdirSync(dirname(filename), {recursive: true});
  ensureContainedPath(outputPath);
  writeFileSync(filename, `${JSON.stringify(catalogue, null, 2)}\n`, 'utf8');
}

if (process.argv[1] && pathToFileURL(resolve(process.argv[1])).href === import.meta.url) {
  generateCatalogue();
}
