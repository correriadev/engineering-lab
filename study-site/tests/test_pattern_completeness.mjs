import assert from 'node:assert/strict';
import {existsSync, readFileSync, readdirSync} from 'node:fs';
import {test} from 'node:test';
import {resolve} from 'node:path';
import {pathToFileURL} from 'node:url';

const manifestPaths = [
  'data/core-lessons.json',
  'data/operations-lessons.json'
];
const manifests = manifestPaths.map(path => JSON.parse(readFileSync(path, 'utf8')));
const builderPath = resolve('scripts/build-pattern-catalogue.mjs');
const builder = await import(pathToFileURL(builderPath));
const expectedEntries = builder.buildCatalogue(...manifests);
const generatedEntries = JSON.parse(readFileSync(
  'data/catalogue.json',
  'utf8'
));
const lessonModules = await Promise.all(Array.from({length: 11}, (_, index) =>
  import(pathToFileURL(resolve(`lessons/module-${String(index + 1).padStart(2, '0')}.js`)))
));
const authoredModules = lessonModules.map(module => module.lessons);

function requireBundleValidator() {
  assert.equal(
    typeof builder.validatePatternBundle,
    'function',
    'build-pattern-catalogue.mjs must export validatePatternBundle'
  );
  return builder.validatePatternBundle;
}

function copyModules(modules = authoredModules) {
  return modules.map(lessons => Object.fromEntries(Object.entries(lessons).map(([slug, lesson]) => [slug, {
    ...lesson,
    experiments: lesson.experiments.map(experiment => ({
      ...experiment,
      controls: experiment.controls?.map(control => ({...control})),
      branches: Object.fromEntries(Object.entries(experiment.branches).map(([name, branch]) => [name, {
        ...branch,
        nodes: branch.nodes?.map(node => ({...node})),
        edges: branch.edges?.map(edge => ({...edge}))
      }]))
    }))
  }])));
}

function copyBundle() {
  return {
    expected: expectedEntries.map(entry => ({...entry})),
    generated: generatedEntries.map(entry => ({...entry})),
    modules: copyModules()
  };
}

function assertRejected(validate, bundle, slug, issue) {
  let error;
  try {
    validate(bundle.expected, bundle.generated, bundle.modules);
  } catch (caught) {
    error = caught;
  }

  assert.ok(error instanceof Error, `expected ${slug} bundle mutation to be rejected`);
  assert.ok(error.message.includes(slug), `diagnostic must identify ${slug}: ${error.message}`);
  assert.match(error.message, issue, `diagnostic must explain the ${slug} issue: ${error.message}`);
}

function mutateCase(name, slug, issue, mutate) {
  test(name, () => {
    const validate = requireBundleValidator();
    const bundle = copyBundle();
    mutate(bundle);
    assertRejected(validate, bundle, slug, issue);
  });
}

function experiment(bundle, moduleIndex, slug, experimentIndex = 0) {
  return bundle.modules[moduleIndex][slug].experiments[experimentIndex];
}

test('the catalogue builder exports the bundle validator required by the CI gate', () => {
  assert.equal(
    typeof builder.validatePatternBundle,
    'function',
    'build-pattern-catalogue.mjs must export validatePatternBundle'
  );
});

test('the real manifest, generated catalogue, and eleven authored modules form a complete bundle', () => {
  assert.equal(expectedEntries.length, 192);
  assert.equal(generatedEntries.length, 192);
  assert.equal(authoredModules.length, 11);
  assert.doesNotThrow(() => requireBundleValidator()(expectedEntries, generatedEntries, authoredModules));
});

test('every catalogue pattern maps to a different numbered standalone project', () => {
  const folders = new Set();
  for (const entry of generatedEntries) {
    assert.match(entry.testFile, /^patterns\/\d{3}-[a-z0-9-]+\/[A-Za-z]+Tests\.cs$/);
    const [root, folder] = entry.testFile.split('/');
    assert.ok(!folders.has(folder), `duplicate project for ${entry.slug}`);
    folders.add(folder);

    const project = new URL(`../../${root}/${folder}/Pattern.csproj`, import.meta.url);
    assert.ok(existsSync(new URL(`../../${entry.testFile}`, import.meta.url)), entry.testFile);
    assert.ok(existsSync(new URL('README.md', project)), `${folder} needs run instructions`);
    assert.doesNotMatch(readFileSync(project, 'utf8'), /<ProjectReference\b/);
  }

  const patternRoot = new URL('../../patterns/', import.meta.url);
  const numberedFolders = readdirSync(patternRoot, {withFileTypes: true})
    .filter(entry => entry.isDirectory() && /^\d{3}-/.test(entry.name))
    .map(entry => entry.name);
  assert.deepEqual(numberedFolders.sort(), [...folders, '004-sidecar'].sort());
  assert.ok(existsSync(new URL('004-sidecar/test_sidecar.py', patternRoot)));
});

mutateCase(
  'rejects a missing generated catalogue record with its slug',
  'abstract-document',
  /missing|catalogue|entry|parity/i,
  bundle => {
    bundle.generated = bundle.generated.filter(entry => entry.slug !== 'abstract-document');
  }
);

mutateCase(
  'rejects a missing expected catalogue record with its slug',
  'abstract-document',
  /missing|catalogue|entry|parity/i,
  bundle => {
    bundle.expected = bundle.expected.filter(entry => entry.slug !== 'abstract-document');
  }
);

mutateCase(
  'rejects a missing authored lesson with its slug',
  'abstract-document',
  /missing|lesson|author|coverage/i,
  bundle => {
    delete bundle.modules[0]['abstract-document'];
  }
);

mutateCase(
  'rejects an unexpected authored lesson with its slug',
  'unexpected-pattern',
  /unexpected|extra|catalogue|lesson/i,
  bundle => {
    bundle.modules[0]['unexpected-pattern'] = bundle.modules[0]['abstract-document'];
  }
);

mutateCase(
  'rejects an authored lesson placed under the wrong module with its slug',
  'abstract-document',
  /module/i,
  bundle => {
    const lesson = bundle.modules[0]['abstract-document'];
    delete bundle.modules[0]['abstract-document'];
    bundle.modules[1]['abstract-document'] = lesson;
  }
);

mutateCase(
  'rejects duplicate catalogue IDs with the affected slug',
  expectedEntries[1].slug,
  /duplicate|unique|id|identity/i,
  bundle => {
    bundle.generated[1].id = bundle.generated[0].id;
  }
);

mutateCase(
  'rejects duplicate catalogue icons with the affected slug',
  expectedEntries[1].slug,
  /duplicate|unique|icon/i,
  bundle => {
    bundle.generated[1].icon = bundle.generated[0].icon;
  }
);

mutateCase(
  'rejects stale generated metadata with its slug',
  'abstract-document',
  /stale|metadata|match|differ|scenario|catalogue/i,
  bundle => {
    bundle.generated.find(entry => entry.slug === 'abstract-document').scenario = 'Outdated scenario.';
  }
);

mutateCase(
  'rejects duplicate control IDs with the affected slug',
  'observer',
  /duplicate|unique|control|id/i,
  bundle => {
    const controls = experiment(bundle, 4, 'observer').controls;
    controls[1].id = controls[0].id;
  }
);

mutateCase(
  'rejects duplicate control labels with the affected slug',
  'observer',
  /duplicate|unique|control|label/i,
  bundle => {
    const controls = experiment(bundle, 4, 'observer').controls;
    controls[1].label = controls[0].label;
  }
);

mutateCase(
  'rejects a non-Boolean control default with the affected slug',
  'observer',
  /boolean|default|initial|control/i,
  bundle => {
    experiment(bundle, 4, 'observer').controls[0].initial = 'enabled';
  }
);

mutateCase(
  'rejects graph edges with dangling endpoints and identifies the lesson',
  'observer',
  /endpoint|node|edge|reference/i,
  bundle => {
    experiment(bundle, 4, 'observer').branches.counterexample.edges[0].to = 'missing-node';
  }
);

mutateCase(
  'rejects a graph node without a label or caption',
  'observer',
  /label|caption|graph|node/i,
  bundle => {
    experiment(bundle, 4, 'observer').branches.counterexample.nodes[0].label = '';
  }
);

mutateCase(
  'rejects a graph edge without a label or caption',
  'observer',
  /label|caption|graph|edge/i,
  bundle => {
    experiment(bundle, 4, 'observer').branches.counterexample.edges[0].label = '';
  }
);

mutateCase(
  'rejects a lesson experiment without an action',
  'abstract-document',
  /action|experiment|lesson/i,
  bundle => {
    experiment(bundle, 0, 'abstract-document').action = ' ';
  }
);

mutateCase(
  'rejects a lesson branch without an executable trace',
  'abstract-document',
  /trace|branch|run|experiment/i,
  bundle => {
    experiment(bundle, 0, 'abstract-document').branches.reference.run = null;
  }
);

mutateCase(
  'rejects frames that reference graph nodes which do not exist',
  'observer',
  /frame|node|reference|graph/i,
  bundle => {
    const branch = experiment(bundle, 4, 'observer').branches.counterexample;
    const run = branch.run;
    branch.run = (...args) => {
      const result = run(...args);
      result.frames[0] = {...result.frames[0], activeNodes: ['missing-node']};
      return result;
    };
  }
);
