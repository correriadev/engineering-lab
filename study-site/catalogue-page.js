import {filterCatalogue, lessonHref, readCatalogue} from './catalogue.js?v=2';

const content = document.querySelector('#catalogue-content');
const search = document.querySelector('#pattern-search');
const moduleFilter = document.querySelector('#module-filter');
const familyFilter = document.querySelector('#family-filter');
const resultCount = document.querySelector('#result-count');
const clearFilters = document.querySelector('#clear-filters');
const version = new URL(import.meta.url).searchParams.get('v');
let entries = [];
let moduleNames = new Map();

function iconMarkup(entry) {
  if (entry.slug === 'observer') return '<span class="observer-mark" aria-hidden="true"><i></i></span>';
  const pixels = [...entry.icon].map(bit => `<i${bit === '1' ? ' class="is-filled"' : ''}></i>`).join('');
  return `<span class="pattern-icon" aria-hidden="true">${pixels}</span>`;
}

function renderCatalogue() {
  const filtered = filterCatalogue(entries, {
    query: search.value,
    module: moduleFilter.value,
    family: familyFilter.value
  });
  const patternCount = count => `${count} ${count === 1 ? 'pattern' : 'patterns'}`;
  resultCount.textContent = `${filtered.length} of ${patternCount(entries.length)}`;

  const groups = new Map([...moduleNames].map(([module, capability]) => [module, {capability, entries: []}]));
  for (const entry of filtered) groups.get(entry.module)?.entries.push(entry);

  content.replaceChildren();
  content.dataset.empty = String(filtered.length === 0);
  if (!filtered.length) {
    const empty = document.createElement('p');
    empty.className = 'notice empty-state';
    empty.textContent = 'No pattern names match these filters. Clear one or more filters to continue browsing.';
    content.append(empty);
    content.setAttribute('aria-busy', 'false');
    return;
  }

  for (const [module, group] of groups) {
    if (!group.entries.length) continue;
    const section = document.createElement('section');
    section.className = 'capability-section';
    section.setAttribute('aria-labelledby', `capability-${module}`);
    const heading = document.createElement('div');
    heading.className = 'capability-heading';
    heading.innerHTML = `<p class="eyebrow">Capability ${String(module).padStart(2, '0')} <span>· ${patternCount(group.entries.length)}</span></p><h2 id="capability-${module}">${group.capability}</h2>`;
    const grid = document.createElement('div');
    grid.className = 'pattern-grid';

    for (const entry of group.entries) {
      const card = document.createElement('article');
      card.className = 'pattern-card';
      const link = document.createElement('a');
      link.className = 'pattern-card-link';
      link.href = lessonHref(entry) + (version ? `&v=${encodeURIComponent(version)}` : '');
      link.setAttribute('aria-label', `Open ${entry.name} pattern lesson`);
      link.innerHTML = `${iconMarkup(entry)}<span class="pattern-card-copy"><span class="pattern-card-title">${escapeHtml(entry.name)}</span><span class="pattern-family">${entry.family ? escapeHtml(capitalize(entry.family)) : 'Payment systems'}</span></span><span class="card-arrow" aria-hidden="true">↗</span>`;
      const scenario = document.createElement('p');
      scenario.className = 'pattern-scenario';
      scenario.textContent = entry.scenario;
      const counterexample = document.createElement('p');
      counterexample.className = 'pattern-counterexample';
      counterexample.innerHTML = `<span>Shortcut to challenge</span> ${escapeHtml(entry.counterexample)}`;
      card.append(link, scenario, counterexample);
      grid.append(card);
    }

    section.append(heading, grid);
    content.append(section);
  }
  content.setAttribute('aria-busy', 'false');
}

function escapeHtml(value) {
  return String(value).replace(/[&<>"']/g, character => ({
    '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;'
  })[character]);
}

function capitalize(value) {
  return value.charAt(0).toUpperCase() + value.slice(1);
}

for (const control of [search, moduleFilter, familyFilter]) {
  control.addEventListener('input', renderCatalogue);
  control.addEventListener('change', renderCatalogue);
}
clearFilters.addEventListener('click', () => {
  search.value = '';
  moduleFilter.value = '';
  familyFilter.value = '';
  search.focus();
  renderCatalogue();
});

try {
  entries = await readCatalogue();
  moduleNames = new Map([...new Map(entries.map(entry => [entry.module, entry.capability])).entries()].sort((a, b) => a[0] - b[0]));
  for (const [module, capability] of moduleNames) {
    const option = document.createElement('option');
    option.value = String(module);
    option.textContent = `${module}. ${capability}`;
    moduleFilter.append(option);
  }
  renderCatalogue();
} catch (error) {
  content.replaceChildren();
  content.setAttribute('aria-busy', 'false');
  const notice = document.createElement('section');
  notice.className = 'notice notice-error';
  notice.setAttribute('role', 'alert');
  const heading = document.createElement('h2');
  heading.textContent = 'The pattern catalogue could not be loaded.';
  const detail = document.createElement('p');
  detail.textContent = 'Reload this page to try again. The catalogue data is unavailable or malformed.';
  notice.append(heading, detail);
  content.append(notice);
  resultCount.textContent = 'Catalogue unavailable';
  console.error('Unable to read the pattern catalogue.', error);
}
