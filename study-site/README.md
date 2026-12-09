# Study site

The study site is a static catalogue of the Engineering Lab patterns, with examples drawn from instant payments. Filter the list, open an interactive comparison, or take the quiz. Each catalogue lesson points to the numbered project that contains its runnable C# example. Sidecar has its own guide. [Engineering Lab](../README.md) · [Pattern projects](../patterns/)

## Run locally

From this directory, serve the files with Python 3.

```sh
python3 -m http.server 8000 --bind 127.0.0.1
```

Open <http://127.0.0.1:8000/>. The HTTP server lets the browser fetch catalogue data and import lesson modules.

## How lessons load

The generated catalogue holds names, stable slugs, module IDs, and paths to the standalone tests. A detail URL such as `pattern.html?lesson=builder` resolves the slug and loads the appropriate module. Each trace step names the participants and the action between them. Solid moving signals follow deliveries, and a dashed route with a cross marks a blocked handoff. The project README explains how to run the corresponding local test. [Catalogue data](data/catalogue.json) · [Lesson modules](lessons/) · [Quiz question bank](quiz-questions.js)

```mermaid
flowchart TD
    manifests["Lesson manifests"] --> build["Catalogue builder"]
    build --> catalogue["catalogue.json"]
    catalogue --> browse["Catalogue and lesson lookup"]
    browse --> comparison["Reference and counterexample comparison"]
    modules["Authored movements in lesson modules"] --> comparison
    questions["Question bank"] --> quiz["Quiz"]
    quiz --> browse
```

The quiz reads `pix-pattern-quiz:v1` to resume rounds stored by the previous release. New progress uses `instant-payment-pattern-quiz:v1`. Session tests cover coexistence with `pix-open-intent`, the retired portal's pending submission key.

## Check changes

Run these commands from `study-site/` in the repository checkout, using Node.js 24. Regenerate the catalogue after changing either lesson manifest. The test suite checks the published catalogue, simulation outcomes, quiz behavior, and project paths.

```sh
node scripts/build-pattern-catalogue.mjs
node --test tests/test_pattern_*.mjs
```

[Core lesson manifest](data/core-lessons.json) · [Operations lesson manifest](data/operations-lessons.json) · [Catalogue builder](scripts/build-pattern-catalogue.mjs) · [Site tests](tests/)
