const expectedCount = 192;
const slugPattern = /^[a-z0-9]+(?:-[a-z0-9]+)*$/;
const familyNames = new Set(['creational', 'structural', 'behavioral']);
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

export function filterCatalogue(entries, filters = {}) {
  if (!Array.isArray(entries)) return [];
  const options = filters && typeof filters === 'object' ? filters : {};
  const query = typeof options.query === 'string' ? options.query.trim().toLowerCase() : '';
  const family = typeof options.family === 'string' ? options.family : '';
  let module = null;
  if (options.module !== undefined && options.module !== null && options.module !== '') {
    module = Number(options.module);
    if (!Number.isInteger(module)) return [];
  }

  return entries.filter(entry => {
    if (module !== null && entry.module !== module) return false;
    if (family && entry.family !== family) return false;
    if (!query) return true;
    return typeof entry.name === 'string' && entry.name.toLowerCase().includes(query);
  });
}

export function lessonHref(entry) {
  if (!entry || typeof entry.slug !== 'string' || !slugPattern.test(entry.slug)) {
    throw new TypeError('A lesson requires a canonical slug');
  }
  return `./pattern.html?lesson=${encodeURIComponent(entry.slug)}`;
}

export function resolveLesson(entries, searchParams) {
  if (!Array.isArray(entries) || !(searchParams instanceof URLSearchParams)) return null;
  const selections = searchParams.getAll('lesson');
  if (selections.length !== 1 || !slugPattern.test(selections[0])) return null;
  return entries.find(entry => entry.slug === selections[0]) ?? null;
}

function isCatalogueEntry(entry) {
  if (!entry || typeof entry !== 'object' || Array.isArray(entry)) return false;
  const requiredStrings = ['id', 'slug', 'name', 'capability', 'scenario', 'counterexample', 'limits', 'testFile'];
  if (requiredStrings.some(field => typeof entry[field] !== 'string' || !entry[field].trim())) return false;
  return slugPattern.test(entry.slug)
    && Number.isInteger(entry.module)
    && moduleCapabilities.get(entry.module) === entry.capability
    && (entry.family === null || familyNames.has(entry.family))
    && typeof entry.icon === 'string'
    && /^[01]{25}$/.test(entry.icon)
    && entry.icon[12] === '1';
}

export async function readCatalogue() {
  const response = await fetch(new URL('./data/catalogue.json?v=2', import.meta.url));
  if (!response.ok) throw new Error(`Catalogue request failed with status ${response.status}`);

  let entries;
  try {
    entries = await response.json();
  } catch {
    throw new Error('Catalogue response is not valid JSON');
  }
  if (!Array.isArray(entries) || entries.length !== expectedCount || !entries.every(isCatalogueEntry)) {
    throw new Error('Catalogue response has an invalid payload shape');
  }

  const ids = new Set(entries.map(entry => entry.id));
  const slugs = new Set(entries.map(entry => entry.slug));
  const icons = new Set(entries.map(entry => entry.icon));
  if (ids.size !== expectedCount || slugs.size !== expectedCount || icons.size !== expectedCount) {
    throw new Error('Catalogue response contains duplicate identities, slugs, or icons');
  }
  return entries;
}
