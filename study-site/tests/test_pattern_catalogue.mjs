import assert from 'node:assert/strict';
import {existsSync, readFileSync} from 'node:fs';
import {test} from 'node:test';
import {resolve} from 'node:path';
import {pathToFileURL} from 'node:url';

const manifestFiles = [
  'data/core-lessons.json',
  'data/operations-lessons.json'
];
const manifests = manifestFiles.map(path => JSON.parse(readFileSync(path, 'utf8')));
const records = manifests.flat();
const familyNames = {
  creational: ['Abstract Factory', 'Builder', 'Factory Method', 'Prototype', 'Singleton'],
  structural: ['Adapter', 'Bridge', 'Composite', 'Decorator', 'Facade', 'Flyweight', 'Proxy'],
  behavioral: [
    'Chain of Responsibility', 'Command', 'Interpreter', 'Iterator', 'Mediator', 'Memento',
    'Observer', 'State', 'Strategy', 'Template Method', 'Visitor'
  ]
};
const familyByName = new Map(
  Object.entries(familyNames).flatMap(([family, names]) => names.map(name => [name, family]))
);
const expectedFields = [
  'id', 'slug', 'name', 'module', 'capability', 'family', 'scenario',
  'counterexample', 'limits', 'testFile'
];

function canonicalSlug(record) {
  const path = new URL(record.source).pathname.replace(/\/+$/, '');
  return path.slice(path.lastIndexOf('/') + 1);
}

function expectedEntry(record) {
  return {
    id: record.test,
    slug: canonicalSlug(record),
    name: record.pattern,
    module: record.module,
    capability: record.capability,
    family: familyByName.get(record.pattern) ?? null,
    scenario: record.scenario,
    counterexample: record.counterexample,
    limits: record.limits,
    testFile: record.testFile
  };
}

async function loadBuilder() {
  const path = 'scripts/build-pattern-catalogue.mjs';
  const filename = resolve(path);
  assert.ok(existsSync(filename), `missing production behavior: ${path}`);
  const module = await import(pathToFileURL(filename));
  assert.equal(typeof module.buildCatalogue, 'function', 'builder must export buildCatalogue');
  return module.buildCatalogue;
}

async function loadCatalogueHelpers() {
  const path = 'catalogue.js';
  const filename = resolve(path);
  assert.ok(existsSync(filename), `missing production behavior: ${path}`);
  const module = await import(pathToFileURL(filename));
  assert.equal(typeof module.filterCatalogue, 'function', 'catalogue must export filterCatalogue');
  assert.equal(typeof module.lessonHref, 'function', 'catalogue must export lessonHref');
  assert.equal(typeof module.resolveLesson, 'function', 'catalogue must export resolveLesson');
  return module;
}

function assertManifestParity(entries) {
  assert.equal(entries.length, 192, 'catalogue must contain every manifest entry');
  const identities = entries.map(entry => entry.id);
  const slugs = entries.map(entry => entry.slug);
  assert.equal(new Set(identities).size, 192, 'catalogue IDs must be unique');
  assert.equal(new Set(slugs).size, 192, 'catalogue slugs must be unique');
  assert.deepEqual([...identities].sort(), records.map(record => record.test).sort());

  const byIdentity = new Map(entries.map(entry => [entry.id, entry]));
  for (const record of records) {
    const entry = byIdentity.get(record.test);
    assert.ok(entry, `missing catalogue entry for ${record.test}`);
    const actual = Object.fromEntries(expectedFields.map(field => [field, entry[field]]));
    assert.deepEqual(actual, expectedEntry(record), `catalogue entry differs for ${record.pattern}`);
  }
}

test('source manifests contain 192 unique lessons and canonical stable slugs', () => {
  assert.deepEqual(manifests.map(manifest => manifest.length), [91, 101]);
  assert.equal(records.length, 192);
  assert.equal(new Set(records.map(record => record.pattern)).size, 192);
  assert.equal(new Set(records.map(record => record.test)).size, 192);
  assert.equal(new Set(records.map(canonicalSlug)).size, 192);

  for (const [name, slug] of [
    ['Curiously Recurring Template Pattern (CRTP)', 'curiously-recurring-template-pattern'],
    ['Model-View-Controller (MVC)', 'model-view-controller'],
    ['Arrange/Act/Assert', 'arrange-act-assert']
  ]) {
    assert.equal(canonicalSlug(records.find(record => record.pattern === name)), slug);
  }
});

test('builder and generated JSON preserve exact manifest identity, fields, modules, and slugs', async () => {
  const buildCatalogue = await loadBuilder();
  const built = buildCatalogue(...manifests);
  assertManifestParity(built);

  const dataPath = 'data/catalogue.json';
  const dataFilename = resolve(dataPath);
  assert.ok(existsSync(dataFilename), `missing generated catalogue asset: ${dataPath}`);
  const generated = JSON.parse(readFileSync(dataFilename, 'utf8'));
  assertManifestParity(generated);
  assert.deepEqual(
    generated.map(entry => entry.id).sort(),
    built.map(entry => entry.id).sort(),
    'generated browser data must match the builder output'
  );
});

test('builder rejects missing and malformed manifest fields', async () => {
  const buildCatalogue = await loadBuilder();

  const missingIdentity = structuredClone(manifests[0]);
  delete missingIdentity[0].test;
  assert.throws(() => buildCatalogue(missingIdentity, manifests[1]));

  const missingSlugSource = structuredClone(manifests[0]);
  delete missingSlugSource[0].source;
  assert.throws(() => buildCatalogue(missingSlugSource, manifests[1]));

  const malformedModule = structuredClone(manifests[0]);
  malformedModule[0].module = '1';
  assert.throws(() => buildCatalogue(malformedModule, manifests[1]));
});

test('builder rejects duplicate test identities and duplicate canonical slugs', async () => {
  const buildCatalogue = await loadBuilder();

  const duplicateIdentity = structuredClone(manifests[0]);
  duplicateIdentity[1].test = duplicateIdentity[0].test;
  assert.throws(() => buildCatalogue(duplicateIdentity, manifests[1]));

  const duplicateSlug = structuredClone(manifests[0]);
  duplicateSlug[1].source = duplicateSlug[0].source;
  assert.throws(() => buildCatalogue(duplicateSlug, manifests[1]));
});

test('GoF families contain exactly 5 creational, 7 structural, and 11 behavioral patterns', async () => {
  const buildCatalogue = await loadBuilder();
  const entries = buildCatalogue(...manifests);
  const counts = Object.fromEntries(
    Object.keys(familyNames).map(family => [family, entries.filter(entry => entry.family === family).length])
  );
  assert.deepEqual(counts, {creational: 5, structural: 7, behavioral: 11});

  for (const entry of entries) {
    assert.equal(entry.family, familyByName.get(entry.name) ?? null, `wrong family for ${entry.name}`);
  }
});

test('search, module, and family filters intersect and clearing them restores all entries', async () => {
  const buildCatalogue = await loadBuilder();
  const {filterCatalogue} = await loadCatalogueHelpers();
  const entries = buildCatalogue(...manifests);

  assert.equal(filterCatalogue(entries, {query: 'abstract factory'}).length, 1);
  assert.equal(filterCatalogue(entries, {module: 1}).length, 22);
  assert.equal(filterCatalogue(entries, {family: 'creational'}).length, 5);
  const intersection = filterCatalogue(entries, {
    query: 'abstract factory',
    module: 1,
    family: 'creational'
  });
  assert.deepEqual(intersection.map(entry => entry.name), ['Abstract Factory']);
  assert.deepEqual(filterCatalogue(entries, {
    query: 'abstract factory',
    module: 1,
    family: 'structural'
  }), []);
  assert.deepEqual(filterCatalogue(entries), entries, 'clearing filters must restore the full inventory');
});

test('direct lesson links resolve valid slugs and reject missing, repeated, malformed, and unknown selections', async () => {
  const buildCatalogue = await loadBuilder();
  const {lessonHref, resolveLesson} = await loadCatalogueHelpers();
  const entries = buildCatalogue(...manifests);
  const entry = entries.find(candidate => candidate.name === 'Model-View-Controller (MVC)');

  assert.equal(lessonHref(entry), './pattern.html?lesson=model-view-controller');
  assert.deepEqual(resolveLesson(entries, new URLSearchParams('lesson=model-view-controller')), entry);
  assert.equal(resolveLesson(entries, new URLSearchParams()), null);
  assert.equal(resolveLesson(entries, new URLSearchParams('lesson=model-view-controller&lesson=model-view-controller')), null);
  assert.equal(resolveLesson(entries, new URLSearchParams('lesson=%E0%A4%A')), null);
  assert.equal(resolveLesson(entries, new URLSearchParams('lesson=unknown-pattern')), null);
});
