const API = '/api/v1';
const TOKEN = 'demo-token'; // Placeholder — real auth via OIDC

async function api(path, options = {}) {
  const res = await fetch(`${API}${path}`, {
    headers: { 'Content-Type': 'application/json', 'Authorization': `Bearer ${TOKEN}`, ...options.headers },
    ...options
  });
  if (!res.ok) { const err = await res.json().catch(() => ({ error: res.statusText })); throw new Error(err.error || res.statusText); }
  return res.status === 204 ? null : res.json();
}

function $(sel) { return document.querySelector(sel); }
function $$(sel) { return document.querySelectorAll(sel); }

function showToast(message, type = 'success') {
  const container = $('#toastContainer');
  const el = document.createElement('div');
  el.className = `toast toast-${type}`;
  el.textContent = message;
  container.appendChild(el);
  setTimeout(() => el.remove(), 5000);
}

const app = { currentListingId: null, listings: [], descriptions: {} };

function showLoading() { $('#loading').classList.remove('hidden'); $('#pageContent').innerHTML = ''; }
function hideLoading() { $('#loading').classList.add('hidden'); }

function cloneTemplate(id) { return document.getElementById(id).content.cloneNode(true); }

function render() {
  const route = location.hash.slice(1) || 'dashboard';
  showLoading();
  if (route === 'dashboard') renderDashboard();
  else if (route.startsWith('listing/')) renderListingDetail(route.split('/')[1]);
  else if (route === 'about') renderAbout();
  else renderDashboard();
  $$('.nav-links a').forEach(a => a.classList.toggle('active', a.dataset.route === route.split('/')[0]));
}

// ── Dashboard ──
async function renderDashboard() {
  const page = cloneTemplate('dashboardPage');
  const content = $('#pageContent');
  content.innerHTML = '';
  content.appendChild(page);
  try {
    app.listings = await api('/listings?agentId=00000000-0000-0000-0000-000000000001&page=1&limit=50');
    const grid = $('#listingGrid');
    if (!app.listings || app.listings.length === 0) {
      grid.innerHTML = '<p style="text-align:center;padding:48px;color:var(--text-muted)">No listings yet. Click "+ Import Listing" to get started.</p>';
    } else {
      grid.innerHTML = app.listings.map(l => `
        <div class="listing-card" data-id="${l.id}">
          <div>
            <div class="mls-id">${l.externalMlsId}</div>
            <div class="address">${new Date(l.createdAt).toLocaleDateString()}</div>
          </div>
          <div class="meta">
            <span class="state-badge state-badge-${l.state}">${l.state}</span>
            <span style="color:var(--text-muted)">→</span>
          </div>
        </div>
      `).join('');
      grid.querySelectorAll('.listing-card').forEach(el => {
        el.addEventListener('click', () => { location.hash = `listing/${el.dataset.id}`; });
      });
    }
  } catch (e) { grid.innerHTML = `<p style="color:var(--danger)">Error: ${e.message}</p>`; }
  $('#btnImportListing').addEventListener('click', showImportForm);
  hideLoading();
}

// ── Import Form ──
function showImportForm() {
  const form = cloneTemplate('importForm');
  document.body.appendChild(form);
  const modal = $('#importModal');
  modal.addEventListener('click', e => { if (e.target === modal) modal.remove(); });
  $('#btnCancelImport').addEventListener('click', () => modal.remove());
  $('#btnSubmitImport').addEventListener('click', async () => {
    const data = JSON.stringify({
      address: $('#inputAddress').value,
      city: $('#inputCity').value,
      state: $('#inputState').value,
      zip: $('#inputZip').value,
      price: parseFloat($('#inputPrice').value) || 0,
      bedrooms: parseInt($('#inputBeds').value) || 0,
      bathrooms: parseFloat($('#inputBaths').value) || 0,
      squareFeet: parseInt($('#inputSqft').value) || 0,
      yearBuilt: parseInt($('#inputYear').value) || 0,
      description: $('#inputDescription').value
    });
    // Convert photos to base64
    const photos = [];
    const fileInput = $('#inputPhotos');
    if (fileInput && fileInput.files) {
      for (const file of fileInput.files) {
        const b64 = await new Promise((resolve) => {
          const reader = new FileReader();
          reader.onload = () => resolve(reader.result.split(',')[1]);
          reader.readAsDataURL(file);
        });
        photos.push(b64);
      }
    }
    try {
      await api('/listings/import', {
        method: 'POST',
        body: JSON.stringify({ externalMlsId: $('#inputMlsId').value, propertyData: data, photos })
      });
      modal.remove();
      renderDashboard();
    } catch (e) { showToast(`Import failed: ${e.message}`, 'error'); }
  });
}

// ── Listing Detail ──
async function renderListingDetail(id) {
  app.currentListingId = id;
  const page = cloneTemplate('listingDetailPage');
  const content = $('#pageContent');
  content.innerHTML = '';
  content.appendChild(page);
  try {
    const listing = await api(`/listings/${id}`);
    $('#detailTitle').textContent = listing.externalMlsId;
    $('#detailState').textContent = listing.state;
    $('#detailState').className = `state-badge state-badge-${listing.state}`;
    const pd = JSON.parse(listing.propertyData || '{}');
    $('#detailProperty').innerHTML = `
      <div class="price">${pd.price ? '$' + pd.price.toLocaleString() : ''}</div>
      <div class="stats">
        ${pd.bedrooms ? `<span>${pd.bedrooms} bed</span>` : ''}
        ${pd.bathrooms ? `<span>${pd.bathrooms} bath</span>` : ''}
        ${pd.squareFeet ? `<span>${pd.squareFeet.toLocaleString()} sqft</span>` : ''}
        ${pd.yearBuilt ? `<span>Built ${pd.yearBuilt}</span>` : ''}
      </div>
      <p style="margin-top:8px">${pd.address || ''}${pd.city ? ', ' + pd.city : ''}${pd.state ? ', ' + pd.state : ''}</p>
    `;
    // Tab switching
    $$('.tab-btn').forEach(btn => {
      btn.addEventListener('click', () => {
        $$('.tab-btn').forEach(b => b.classList.remove('active'));
        btn.classList.add('active');
        switchTab(btn.dataset.tab);
      });
    });
    switchTab('description');
  } catch (e) { content.innerHTML = `<p style="color:var(--danger)">Error: ${e.message}</p>`; }
  hideLoading();
}

async function switchTab(tab) {
  const tc = $('#tabContent');
  if (tab === 'description') { renderDescriptionTab(); }
  else if (tab === 'compliance') { renderComplianceTab(); }
  else if (tab === 'cma') { renderCmaTab(); }
  else if (tab === 'marketing') { renderMarketingTab(); }
}

// ── Description Tab ──
function renderDescriptionTab() {
  const t = cloneTemplate('descriptionTab');
  const tc = $('#tabContent');
  tc.innerHTML = '';
  tc.appendChild(t);
  $('#btnGenerateDesc').addEventListener('click', generateDescription);
  $('#btnCheckCompliance').addEventListener('click', runComplianceCheck);
  $('#btnSubmitRevision').addEventListener('click', submitManualRevision);
}

async function generateDescription() {
  const btn = $('#btnGenerateDesc');
  btn.disabled = true; btn.textContent = 'Generating...';
  try {
    const result = await api(`/listings/${app.currentListingId}/descriptions/generate`, {
      method: 'POST',
      body: JSON.stringify({ includeHighlights: true, highlightCount: 5, language: 'en-US' })
    });
    app.descriptions[app.currentListingId] = { id: result.id, body: result.body, highlights: result.highlights };
    $('#descResult').classList.remove('hidden');
    $('#descBody').textContent = result.body;
    $('#descHighlights').innerHTML = (result.highlights || []).map(h => `<li>${h}</li>`).join('');
    $('#reviseSection').classList.remove('hidden');
    $('#reviseBody').value = result.body;
  } catch (e) { showToast(`Generation failed: ${e.message}`, 'error'); }
  btn.disabled = false; btn.textContent = 'Generate Description';
}

async function runComplianceCheck() {
  const desc = app.descriptions[app.currentListingId];
  if (!desc) { showToast('Generate a description first.', 'info'); return; }
  try {
    const result = await api(`/listings/${app.currentListingId}/compliance/check`, {
      method: 'POST', body: JSON.stringify({ descriptionId: desc.id })
    });
    // Switch to compliance tab
    $$('.tab-btn').forEach(b => b.classList.remove('active'));
    $$('[data-tab="compliance"]')[0].classList.add('active');
    renderComplianceTab(result);
  } catch (e) { showToast(`Compliance check failed: ${e.message}`, 'error'); }
}

async function submitManualRevision() {
  const body = $('#reviseBody').value;
  try {
    const result = await api(`/listings/${app.currentListingId}/descriptions/${app.descriptions[app.currentListingId]?.id || '000'}/revise`, {
      method: 'POST', body: JSON.stringify({ mode: 'manual', body, highlights: [] })
    });
    app.descriptions[app.currentListingId] = { id: result.id, body: result.body, highlights: result.highlights };
    $('#descBody').textContent = result.body;
    showToast('Revision saved.');
  } catch (e) { showToast(`Revision failed: ${e.message}`, 'error'); }
}

// ── Compliance Tab ──
function renderComplianceTab(existingResult) {
  const t = cloneTemplate('complianceTab');
  const tc = $('#tabContent');
  tc.innerHTML = '';
  tc.appendChild(t);
  const section = $('#complianceResult');
  if (existingResult) {
    section.classList.remove('hidden');
    const badge = $('#complianceStatus');
    badge.textContent = existingResult.status;
    badge.className = `compliance-badge compliance-${existingResult.status}`;
    const terms = $('#flaggedTerms');
    if (existingResult.flaggedTerms && existingResult.flaggedTerms.length > 0) {
      terms.innerHTML = '<h4>Flagged Terms</h4>' +
        existingResult.flaggedTerms.map(f =>
          `<div class="flagged-item"><strong>${f.term}</strong><br>${f.reason}</div>`
        ).join('');
    } else {
      terms.innerHTML = '<p style="color:var(--success)">No issues found.</p>';
    }
  }
}

// ── CMA Tab ──
function renderCmaTab() {
  const t = cloneTemplate('cmaTab');
  const tc = $('#tabContent');
  tc.innerHTML = '';
  tc.appendChild(t);
  $('#btnGenerateCma').addEventListener('click', async () => {
    try {
      const result = await api(`/listings/${app.currentListingId}/cma/generate`, { method: 'POST' });
      $('#cmaResult').classList.remove('hidden');
      $('#cmaComparables').innerHTML = (result.comparableProperties || []).map(c =>
        `<div class="cma-comparable"><span>${c.address}</span><span>$${c.price.toLocaleString()}</span><span>${c.sqft.toLocaleString()} sqft</span></div>`
      ).join('');
      $('#cmaPriceRange').textContent = `$${result.suggestedPriceRangeLow.toLocaleString()} – $${result.suggestedPriceRangeHigh.toLocaleString()}`;
      $('#cmaNotes').textContent = result.marketNotes;
    } catch (e) { showToast(`CMA failed: ${e.message}`, 'error'); }
  });
}

// ── Marketing Tab ──
function renderMarketingTab() {
  const t = cloneTemplate('marketingTab');
  const tc = $('#tabContent');
  tc.innerHTML = '';
  tc.appendChild(t);
  $('#btnBuildKit').addEventListener('click', async () => {
    const desc = app.descriptions[app.currentListingId];
    if (!desc) { showToast('Generate a description first.', 'info'); return; }
    const platforms = [...document.querySelectorAll('.checkbox-group input:checked')].map(cb => cb.value);
    try {
      const result = await api(`/listings/${app.currentListingId}/marketing/build`, {
        method: 'POST', body: JSON.stringify({ descriptionId: desc.id, platforms, brandTemplateId: null })
      });
      $('#kitResult').classList.remove('hidden');
      $('#kitSocialPosts').innerHTML = (result.socialPosts || []).map(p =>
        `<div class="social-post"><div class="platform">${p.platform}</div><div class="content">${p.content}</div></div>`
      ).join('');
      $('#kitEmail').textContent = result.emailTemplate;
    } catch (e) { showToast(`Marketing kit failed: ${e.message}`, 'error'); }
  });
}

// ── About ──
function renderAbout() {
  const page = cloneTemplate('aboutPage');
  const content = $('#pageContent');
  content.innerHTML = '';
  content.appendChild(page);
  hideLoading();
}

// ── Init ──
window.addEventListener('hashchange', render);
render();
