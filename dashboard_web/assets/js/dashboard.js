/**
 * Tecnocril Indústria e Comércio de Tintas — Controlador Front-End do Dashboard Gerencial
 * Vanilla ES6 + Chart.js 4 (Responsivo Mobile-First, paleta padrão Boa Vista)
 */

(function () {
  'use strict';

  const cfg = window.TECNOCRIL_CONFIG || {};
  const basePath = cfg.basePath || '';
  const apiUrl = (path) => `${basePath}/${path.replace(/^\/+/, '')}`;
  const state = {
    activeTab: cfg.defaultTab || 'executivo',
    loaded: {},
    charts: {},
    selectedObraId: null,
    ultimaDataBase: null,
  };

  // Formatadores PT-BR
  const fmtBRL = new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' });
  const fmtInt = new Intl.NumberFormat('pt-BR');
  const fmtDec = (v, d = 1) => Number(v || 0).toLocaleString('pt-BR', { minimumFractionDigits: d, maximumFractionDigits: d });
  const fmtPct = (v) => `${fmtDec(v, 1)}%`;
  const fmtDate = (iso) => {
    if (!iso) return '-';
    const s = String(iso).slice(0, 10);
    const p = s.split('-');
    return p.length === 3 ? `${p[2]}/${p[1]}/${p[0]}` : s;
  };
  const fmtDateTime = (iso) => {
    if (!iso) return '-';
    const s = String(iso);
    return `${fmtDate(s.slice(0, 10))} ${s.slice(11, 16)}`.trim();
  };
  const fmtYM = (ym) => {
    if (!ym || !String(ym).includes('-')) return ym || '-';
    const [y, m] = String(ym).split('-');
    const nomes = ['Jan', 'Fev', 'Mar', 'Abr', 'Mai', 'Jun', 'Jul', 'Ago', 'Set', 'Out', 'Nov', 'Dez'];
    return `${nomes[Number(m) - 1] || m}/${y.slice(2)}`;
  };
  const esc = (str) => String(str ?? '').replace(/[&<>"']/g, (c) => ({
    '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;'
  }[c]));

  // Paleta oficial herdada do layout Boa Vista
  const COLORS = {
    green900: '#1a3822',
    green700: '#2f613c',
    green600: '#427d4a',
    green500: '#5f9f5f',
    gold500:  '#d9a223',
    gold400:  '#edb82b',
    urgent:   '#c2410c',
    danger:   '#991b1b',
    blue:     '#2563eb',
    slate:    '#64748b',
  };

  // Elementos principais
  const sidebar = document.getElementById('sidebar');
  const backdrop = document.getElementById('drawer-backdrop');
  const filterIni = document.getElementById('filter-ini');
  const filterFim = document.getElementById('filter-fim');
  const filterIniBr = document.getElementById('filter-ini-br');
  const filterFimBr = document.getElementById('filter-fim-br');
  const filterIniPicker = document.getElementById('filter-ini-picker');
  const filterFimPicker = document.getElementById('filter-fim-picker');
  const filterOrigem = document.getElementById('filter-origem');
  const globalAlert = document.getElementById('global-alert');

  // =========================================================================
  // CONTROLE DE DATAS PADRÃO BRASILEIRO (DD/MM/AAAA) + CALENDÁRIO SINCRONIZADO
  // =========================================================================
  function parseBrDateToIso(brText) {
    const clean = String(brText || '').trim();
    const m = /^(\d{2})\/(\d{2})\/(\d{4})$/.exec(clean);
    if (!m) return null;
    const dd = Number(m[1]);
    const mm = Number(m[2]);
    const yyyy = Number(m[3]);
    if (yyyy < 1990 || yyyy > 2099 || mm < 1 || mm > 12 || dd < 1 || dd > 31) return null;
    const d = new Date(yyyy, mm - 1, dd);
    if (d.getFullYear() !== yyyy || d.getMonth() !== mm - 1 || d.getDate() !== dd) return null;
    return `${yyyy}-${String(mm).padStart(2, '0')}-${String(dd).padStart(2, '0')}`;
  }

  function isoToBr(iso) {
    if (!iso || !/^\d{4}-\d{2}-\d{2}$/.test(iso)) return '';
    const [y, m, d] = iso.split('-');
    return `${d}/${m}/${y}`;
  }

  function maskBrDateInput(val) {
    const digits = String(val || '').replace(/\D/g, '').slice(0, 8);
    if (digits.length <= 2) return digits;
    if (digits.length <= 4) return `${digits.slice(0, 2)}/${digits.slice(2)}`;
    return `${digits.slice(0, 2)}/${digits.slice(2, 4)}/${digits.slice(4)}`;
  }

  function setDateField(hiddenEl, brEl, pickerEl, iso) {
    if (!iso || !/^\d{4}-\d{2}-\d{2}$/.test(iso)) return;
    if (hiddenEl) hiddenEl.value = iso;
    if (brEl) {
      brEl.value = isoToBr(iso);
      brEl.closest('.br-date-wrap')?.classList.remove('is-invalid');
    }
    if (pickerEl) pickerEl.value = iso;
  }

  function bindBrDateControl(hiddenEl, brEl, pickerEl) {
    if (!hiddenEl || !brEl) return;

    brEl.addEventListener('input', () => {
      brEl.value = maskBrDateInput(brEl.value);
      const iso = parseBrDateToIso(brEl.value);
      if (iso) {
        hiddenEl.value = iso;
        if (pickerEl) pickerEl.value = iso;
        brEl.closest('.br-date-wrap')?.classList.remove('is-invalid');
      }
    });

    brEl.addEventListener('blur', () => {
      const iso = parseBrDateToIso(brEl.value);
      if (iso) {
        setDateField(hiddenEl, brEl, pickerEl, iso);
      } else {
        brEl.closest('.br-date-wrap')?.classList.add('is-invalid');
      }
    });

    if (pickerEl) {
      pickerEl.addEventListener('change', () => {
        if (pickerEl.value && /^\d{4}-\d{2}-\d{2}$/.test(pickerEl.value)) {
          setDateField(hiddenEl, brEl, pickerEl, pickerEl.value);
          document.querySelectorAll('[data-preset]').forEach((b) => b.classList.remove('is-active'));
        }
      });

      const btnWrap = pickerEl.closest('.br-date-btn');
      btnWrap?.addEventListener('click', () => {
        if (typeof pickerEl.showPicker === 'function') {
          try { pickerEl.showPicker(); } catch (e) {}
        }
      });
    }
  }

  bindBrDateControl(filterIni, filterIniBr, filterIniPicker);
  bindBrDateControl(filterFim, filterFimBr, filterFimPicker);

  function showError(msg) {
    globalAlert.textContent = msg;
    globalAlert.hidden = false;
  }
  function clearError() {
    globalAlert.hidden = true;
  }

  function closeDrawer() {
    sidebar.classList.remove('is-open');
    backdrop.classList.remove('is-open');
    document.body.classList.remove('drawer-open');
  }
  function openDrawer() {
    sidebar.classList.add('is-open');
    backdrop.classList.add('is-open');
    document.body.classList.add('drawer-open');
  }

  document.getElementById('sidebar-open')?.addEventListener('click', openDrawer);
  document.getElementById('sidebar-close')?.addEventListener('click', closeDrawer);
  backdrop?.addEventListener('click', closeDrawer);
  document.getElementById('btn-print-page')?.addEventListener('click', () => { closeDrawer(); window.print(); });

  // Logout seguro (POST com CSRF)
  document.getElementById('btn-logout')?.addEventListener('click', async () => {
    try {
      await fetch(apiUrl('api/logout.php'), {
        method: 'POST',
        credentials: 'same-origin',
        headers: { 'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8', 'X-CSRF-Token': cfg.csrfToken || '' },
        body: new URLSearchParams({ csrf_token: cfg.csrfToken || '' }).toString(),
      });
    } finally {
      window.location.href = apiUrl('login.php');
    }
  });

  // Navegação por abas
  function switchTab(tabId) {
    const viewEl = document.getElementById('view-' + tabId);
    if (!viewEl) return;

    state.activeTab = tabId;
    document.querySelectorAll('.tab-view').forEach((v) => v.classList.toggle('is-active', v.id === 'view-' + tabId));
    document.querySelectorAll('[data-tab]').forEach((btn) => btn.classList.toggle('is-active', btn.dataset.tab === tabId));

    const meta = (cfg.tabs || []).find((t) => t.id === tabId);
    if (meta) {
      document.getElementById('page-title').textContent = meta.label;
      document.getElementById('page-subtitle').textContent = meta.subtitle || '';
    }

    closeDrawer();
    loadActiveTab();
  }

  document.querySelectorAll('[data-tab]').forEach((btn) => {
    btn.addEventListener('click', () => switchTab(btn.dataset.tab));
  });

  // Presets de período
  function toIso(d) {
    return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`;
  }

  document.querySelectorAll('[data-preset]').forEach((btn) => {
    btn.addEventListener('click', () => {
      document.querySelectorAll('[data-preset]').forEach((b) => b.classList.remove('is-active'));
      btn.classList.add('is-active');

      const now = new Date();
      let ini = new Date(now.getFullYear(), now.getMonth(), 1);
      let fim = new Date(now.getFullYear(), now.getMonth() + 1, 0);

      switch (btn.dataset.preset) {
        case 'mes_anterior':
          ini = new Date(now.getFullYear(), now.getMonth() - 1, 1);
          fim = new Date(now.getFullYear(), now.getMonth(), 0);
          break;
        case 'ultimos_30':
          fim = now;
          ini = new Date(now.getTime() - 29 * 86400000);
          break;
        case 'trimestre':
          ini = new Date(now.getFullYear(), now.getMonth() - 2, 1);
          fim = new Date(now.getFullYear(), now.getMonth() + 1, 0);
          break;
        case 'ano_atual':
          ini = new Date(now.getFullYear(), 0, 1);
          fim = new Date(now.getFullYear(), 11, 31);
          break;
        case 'ultimos_12m':
          fim = now;
          ini = new Date(now.getFullYear() - 1, now.getMonth(), now.getDate());
          break;
        case 'ultimo_ano_base': {
          const refIso = state.ultimaDataBase || toIso(now);
          const [ry, rm, rd] = refIso.split('-').map(Number);
          fim = new Date(ry, rm - 1, rd);
          ini = new Date(ry - 1, rm - 1, rd);
          break;
        }
        case 'todo_periodo':
          ini = new Date(2000, 0, 1);
          fim = now;
          break;
      }

      setDateField(filterIni, filterIniBr, filterIniPicker, toIso(ini));
      setDateField(filterFim, filterFimBr, filterFimPicker, toIso(fim));
      state.loaded = {};
      loadActiveTab(true);
    });
  });

  document.getElementById('global-filter-form')?.addEventListener('submit', (e) => {
    e.preventDefault();
    const isoIni = parseBrDateToIso(filterIniBr?.value);
    const isoFim = parseBrDateToIso(filterFimBr?.value);

    if (!isoIni || !isoFim) {
      if (!isoIni) filterIniBr?.closest('.br-date-wrap')?.classList.add('is-invalid');
      if (!isoFim) filterFimBr?.closest('.br-date-wrap')?.classList.add('is-invalid');
      showError('Informe datas válidas no formato DD/MM/AAAA (ex.: 01/01/2020 a 31/12/2020).');
      return;
    }

    if (isoIni > isoFim) {
      setDateField(filterIni, filterIniBr, filterIniPicker, isoFim);
      setDateField(filterFim, filterFimBr, filterFimPicker, isoIni);
    } else {
      setDateField(filterIni, filterIniBr, filterIniPicker, isoIni);
      setDateField(filterFim, filterFimBr, filterFimPicker, isoFim);
    }

    document.querySelectorAll('[data-preset]').forEach((b) => b.classList.remove('is-active'));
    state.loaded = {};
    loadActiveTab(true);
  });

  filterOrigem?.addEventListener('change', () => {
    state.loaded = {};
    loadActiveTab(true);
  });

  document.getElementById('btn-refresh')?.addEventListener('click', () => {
    state.loaded = {};
    loadActiveTab(true);
  });

  // Chamada REST
  async function apiGet(section, extraParams = {}) {
    clearError();
    const qs = new URLSearchParams({
      section,
      data_ini: filterIni.value,
      data_fim: filterFim.value,
      origem: filterOrigem.value,
      ...extraParams,
    });
    const resp = await fetch(apiUrl('api/dashboard.php') + '?' + qs.toString(), { credentials: 'same-origin' });
    if (resp.status === 401) {
      window.location.href = apiUrl('login.php');
      throw new Error('Sessão expirada');
    }
    const raw = await resp.text();
    let json;
    try {
      json = JSON.parse(raw);
    } catch (e) {
      const snippet = raw.replace(/<[^>]+>/g, ' ').replace(/\s+/g, ' ').trim().slice(0, 200);
      throw new Error(`Resposta inválida do servidor (HTTP ${resp.status}).${snippet ? ' Detalhe: ' + snippet : ' Reenvie api/dashboard.php atualizado e verifique a versão do PHP (>= 7.4/8.1).'}`);
    }
    if (!resp.ok || !json.ok) {
      throw new Error(json.message || 'Erro ao consultar indicadores.');
    }
    return json.data;
  }

  function renderChart(canvasId, config) {
    if (typeof window.Chart === 'undefined') return;
    if (state.charts[canvasId]) {
      state.charts[canvasId].destroy();
    }
    const ctx = document.getElementById(canvasId);
    if (!ctx) return;
    state.charts[canvasId] = new window.Chart(ctx, config);
  }

  function updateFreshness(info) {
    if (!info) return;
    const el = document.getElementById('freshness-text');
    if (info.ultima_data) {
      state.ultimaDataBase = String(info.ultima_data).slice(0, 10);
      el.textContent = `Base atualizada até ${fmtDate(info.ultima_data)}`;
    } else {
      el.textContent = `Atualizado ${fmtDateTime(info.consultado_em)}`;
    }
  }

  function setVarBadge(elId, pct) {
    const el = document.getElementById(elId);
    if (!el) return;
    if (pct === null || pct === undefined) {
      el.textContent = 'Período';
      el.className = 'kpi-badge';
    } else {
      const sinal = pct >= 0 ? '+' : '';
      el.textContent = `${sinal}${fmtDec(pct, 1)}%`;
      el.className = pct >= 0 ? 'kpi-badge' : 'kpi-badge badge-danger';
    }
  }

  // =========================================================================
  // 1. VISÃO EXECUTIVA
  // =========================================================================
  async function loadExecutivo() {
    const data = await apiGet('executivo');
    const k = data.kpis;
    updateFreshness(data.atualizacao);

    document.getElementById('kpi-faturamento').textContent = fmtBRL.format(k.faturamento_liquido);
    document.getElementById('kpi-fat-sub').textContent = `${fmtInt.format(k.qtd_faturas)} faturas • ${fmtDec(k.metragem_faturada, 1)} m² faturados`;
    setVarBadge('kpi-var-fat', k.variacao_faturamento_pct);

    document.getElementById('kpi-receita').textContent = fmtBRL.format(k.receita_recebida);
    document.getElementById('kpi-rec-sub').textContent = `${fmtInt.format(k.qtd_baixas_rec)} baixas • Juros: ${fmtBRL.format(k.total_juros_rec)}`;
    setVarBadge('kpi-var-rec', k.variacao_receita_pct);

    document.getElementById('kpi-saidas').textContent = fmtBRL.format(k.saidas_pagas);
    document.getElementById('kpi-qtd-saidas').textContent = `${fmtInt.format(k.qtd_saidas_pagas)} títulos`;
    document.getElementById('kpi-saldo-op').textContent = `Saldo operacional (Rec − Pag): ${fmtBRL.format(k.saldo_operacional_periodo)}`;

    document.getElementById('kpi-saldo-caixa').textContent = fmtBRL.format(k.saldo_caixa_atual);
    const flBadge = document.getElementById('kpi-fluxo-badge');
    flBadge.textContent = `${k.fluxo_liquido_periodo >= 0 ? '+' : ''}${fmtBRL.format(k.fluxo_liquido_periodo)}`;
    flBadge.className = k.fluxo_liquido_periodo >= 0 ? 'kpi-badge' : 'kpi-badge badge-danger';
    document.getElementById('kpi-fluxo-sub').textContent = `Ent.: ${fmtBRL.format(k.fluxo_entradas_periodo)} • Saí.: ${fmtBRL.format(k.fluxo_saidas_periodo)}`;

    document.getElementById('kpi-inad-val').textContent = fmtBRL.format(k.inadimplencia_valor);
    document.getElementById('kpi-inad-qtd').textContent = `${fmtInt.format(k.inadimplencia_qtd)} vencidos`;
    document.getElementById('kpi-inad-sub').textContent = `${fmtInt.format(k.clientes_inadimplentes)} clientes • A Pagar venc.: ${fmtBRL.format(k.pagar_vencido_valor)}`;

    document.getElementById('kpi-obras-and').textContent = `${fmtInt.format(k.obras_andamento)} em andamento`;
    document.getElementById('kpi-conv-badge').textContent = `${fmtPct(k.taxa_conversao_pct)} conv.`;
    document.getElementById('kpi-obras-sub').textContent = `${k.propostas_aprovadas} aprovadas de ${k.propostas_emitidas} propostas (${fmtBRL.format(k.valor_propostas_aprovadas)})`;

    // Gráfico 1: Recebido x Pago 12m
    const s1 = data.series.recebido_vs_pago_12m || [];
    renderChart('chart-rec-pag-12m', {
      type: 'bar',
      data: {
        labels: s1.map((r) => fmtYM(r.ym)),
        datasets: [
          { label: 'Receita Recebida', data: s1.map((r) => Number(r.recebido)), backgroundColor: COLORS.green700, borderRadius: 5 },
          { label: 'Despesas Pagas', data: s1.map((r) => Number(r.pago)), backgroundColor: 'rgba(194, 65, 12, 0.78)', borderRadius: 5 },
        ],
      },
      options: { responsive: true, maintainAspectRatio: false, plugins: { legend: { position: 'bottom' } }, scales: { y: { beginAtZero: true } } },
    });

    // Gráfico 2: Fluxo de Caixa 12m
    const s2 = data.series.fluxo_12m || [];
    renderChart('chart-fluxo-12m', {
      type: 'line',
      data: {
        labels: s2.map((r) => fmtYM(r.ym)),
        datasets: [
          { label: 'Entradas', data: s2.map((r) => Number(r.entradas)), borderColor: COLORS.green700, backgroundColor: 'rgba(47, 97, 60, 0.14)', fill: true, tension: 0.3 },
          { label: 'Saídas', data: s2.map((r) => Number(r.saidas)), borderColor: COLORS.urgent, backgroundColor: 'rgba(194, 65, 12, 0.10)', fill: true, tension: 0.3 },
        ],
      },
      options: { responsive: true, maintainAspectRatio: false, plugins: { legend: { position: 'bottom' } }, scales: { y: { beginAtZero: true } } },
    });

    // Gráfico 3: Faturamento x Propostas Aprovadas 12m
    const s3 = data.series.faturamento_vs_propostas_12m || [];
    renderChart('chart-fat-prop-12m', {
      type: 'bar',
      data: {
        labels: s3.map((r) => fmtYM(r.ym)),
        datasets: [
          { label: 'Propostas Aprovadas', data: s3.map((r) => Number(r.aprovado)), backgroundColor: 'rgba(217, 162, 35, 0.75)', borderRadius: 5 },
          { label: 'Faturamento Líquido', data: s3.map((r) => Number(r.faturado)), backgroundColor: COLORS.green700, borderRadius: 5 },
        ],
      },
      options: { responsive: true, maintainAspectRatio: false, plugins: { legend: { position: 'bottom' } }, scales: { y: { beginAtZero: true } } },
    });

    // Gráfico 4: Top Obras Recebido x Gastos
    const s4 = data.series.top_obras_resultado || [];
    renderChart('chart-top-obras', {
      type: 'bar',
      data: {
        labels: s4.map((o) => String(o.obra).slice(0, 22)),
        datasets: [
          { label: 'Recebido', data: s4.map((o) => Number(o.recebido)), backgroundColor: COLORS.green700, borderRadius: 4 },
          { label: 'Gastos', data: s4.map((o) => Number(o.gastos)), backgroundColor: COLORS.gold500, borderRadius: 4 },
        ],
      },
      options: {
        indexAxis: 'y',
        responsive: true,
        maintainAspectRatio: false,
        plugins: { legend: { position: 'bottom' } },
        scales: { x: { beginAtZero: true } },
      },
    });
  }

  // =========================================================================
  // 2. FINANCEIRO — RECEBER, PAGAR & DESPESAS FIXAS
  // =========================================================================
  async function loadFinanceiro() {
    const data = await apiGet('financeiro');
    const r = data.resumo;

    document.getElementById('fin-rec-prev').textContent = fmtBRL.format(r.receber_previsto_periodo);
    document.getElementById('fin-taxa-rec').textContent = fmtPct(r.receber_taxa_pct);
    document.getElementById('fin-rec-prev-sub').textContent = `Pago: ${fmtBRL.format(r.receber_pago_periodo)} • Aberto: ${fmtBRL.format(r.receber_aberto_periodo)}`;

    document.getElementById('fin-rec-cart').textContent = fmtBRL.format(r.receber_carteira_aberta);
    document.getElementById('fin-rec-venc-badge').textContent = `${fmtInt.format(r.receber_vencido_qtd)} venc.`;
    document.getElementById('fin-rec-cart-sub').textContent = `Vencido: ${fmtBRL.format(r.receber_vencido_valor)} (${fmtInt.format(r.receber_carteira_qtd)} títulos abertos)`;

    document.getElementById('fin-pag-cart').textContent = fmtBRL.format(r.pagar_carteira_aberta);
    document.getElementById('fin-pag-venc-badge').textContent = `${fmtInt.format(r.pagar_vencido_qtd)} venc.`;
    document.getElementById('fin-pag-cart-sub').textContent = `Período: ${fmtBRL.format(r.pagar_previsto_periodo)} • Vencido: ${fmtBRL.format(r.pagar_vencido_valor)}`;

    document.getElementById('fin-fix-prev').textContent = fmtBRL.format(r.fixas_previsto);
    document.getElementById('fin-fix-badge').textContent = `${fmtInt.format(r.fixas_qtd_abertas)} abertas`;
    document.getElementById('fin-fix-sub').textContent = `Pagas: ${fmtBRL.format(r.fixas_pago)} • Abertas: ${fmtBRL.format(r.fixas_aberto)}`;

    // Aging comparativo (Receber vs Pagar)
    const faixas = ['A vencer', '1 a 30 dias', '31 a 60 dias', '61 a 90 dias', '91 a 180 dias', 'Acima de 180 dias'];
    const mapRec = Object.fromEntries((data.aging_receber || []).map((x) => [x.faixa, x]));
    const mapPag = Object.fromEntries((data.aging_pagar || []).map((x) => [x.faixa, x]));

    renderChart('chart-aging-fin', {
      type: 'bar',
      data: {
        labels: faixas,
        datasets: [
          { label: 'A Receber', data: faixas.map((f) => Number(mapRec[f]?.valor || 0)), backgroundColor: COLORS.green700, borderRadius: 4 },
          { label: 'A Pagar', data: faixas.map((f) => Number(mapPag[f]?.valor || 0)), backgroundColor: COLORS.urgent, borderRadius: 4 },
        ],
      },
      options: { responsive: true, maintainAspectRatio: false, plugins: { legend: { position: 'bottom' } }, scales: { y: { beginAtZero: true } } },
    });

    document.getElementById('tbl-aging-fin').innerHTML = faixas.map((f) => {
      const ar = mapRec[f] || { qtd: 0, valor: 0 };
      const ap = mapPag[f] || { qtd: 0, valor: 0 };
      return `
        <tr>
          <td>${esc(f)}</td>
          <td class="num">${fmtInt.format(ar.qtd)}</td>
          <td class="num">${fmtBRL.format(ar.valor)}</td>
          <td class="num">${fmtInt.format(ap.qtd)}</td>
          <td class="num">${fmtBRL.format(ap.valor)}</td>
        </tr>`;
    }).join('');

    // Locais de recebimento
    const locs = data.recebimentos_por_local || [];
    renderChart('chart-locais-rec', {
      type: 'doughnut',
      data: {
        labels: locs.map((l) => l.local_cobranca),
        datasets: [{
          data: locs.map((l) => Number(l.total_pago)),
          backgroundColor: [COLORS.green700, COLORS.gold500, COLORS.green500, COLORS.blue, COLORS.urgent, COLORS.slate, '#0d9488', '#7c3aed'],
          borderColor: '#fff',
          borderWidth: 2,
        }],
      },
      options: { responsive: true, maintainAspectRatio: false, cutout: '58%', plugins: { legend: { position: 'bottom' } } },
    });

    document.getElementById('tbl-locais-rec').innerHTML = locs.length
      ? locs.map((l) => `
          <tr>
            <td>${esc(l.local_cobranca)}</td>
            <td class="num">${fmtInt.format(l.qtd)}</td>
            <td class="num">${fmtBRL.format(l.total_juros)}</td>
            <td class="num">${fmtBRL.format(l.total_desconto)}</td>
            <td class="num"><strong>${fmtBRL.format(l.total_pago)}</strong></td>
          </tr>`).join('')
      : '<tr><td colspan="5" class="empty-cell">Nenhuma baixa registrada no período.</td></tr>';

    // Top Inadimplentes
    const inad = data.top_inadimplentes || [];
    document.getElementById('tbl-inadimplentes').innerHTML = inad.length
      ? inad.map((c) => `
          <tr>
            <td><strong>${esc(c.cliente)}</strong></td>
            <td class="num">${fmtInt.format(c.qtd_titulos)}</td>
            <td>${fmtDate(c.vencimento_mais_antigo)}</td>
            <td class="num"><span class="status-pill st-danger">${fmtInt.format(c.maior_atraso_dias)} d</span></td>
            <td class="num val-neg">${fmtBRL.format(c.valor_vencido)}</td>
          </tr>`).join('')
      : '<tr><td colspan="5" class="empty-cell">Nenhum cliente inadimplente encontrado.</td></tr>';

    // Despesas Fixas
    const fix = data.despesas_fixas || [];
    document.getElementById('tbl-desp-fixas').innerHTML = fix.length
      ? fix.map((d) => `
          <tr>
            <td>${esc(d.descricao)}</td>
            <td>${esc(d.mes || '-')}</td>
            <td>${fmtDate(d.vencimento)}</td>
            <td class="num">${fmtBRL.format(d.posicao === 'P' ? (d.valorpago || d.valor) : d.valor)}</td>
            <td><span class="status-pill ${d.posicao === 'P' ? 'st-green' : 'st-gold'}">${d.posicao === 'P' ? 'Paga' : 'Aberta'}</span></td>
          </tr>`).join('')
      : '<tr><td colspan="5" class="empty-cell">Sem despesas fixas com vencimento no período.</td></tr>';

    await loadTitulosLista();
  }

  async function loadTitulosLista() {
    const data = await apiGet('titulos', {
      carteira: document.getElementById('tit-carteira')?.value || 'RECEBER',
      por_pagamento: document.getElementById('tit-data-modo')?.value || '0',
      status: document.getElementById('tit-status')?.value || '',
      busca: document.getElementById('tit-busca')?.value || '',
    });
    const itens = data.itens || [];
    const todayIso = toIso(new Date());
    document.getElementById('tbl-titulos').innerHTML = itens.length
      ? itens.map((t) => {
          let stLbl = 'Aberto';
          let stCls = 'st-gold';
          if (t.posicao === 'P') { stLbl = 'Pago'; stCls = 'st-green'; }
          else if (t.posicao === 'C' || t.posicao === 'X') { stLbl = 'Cancelado'; stCls = 'st-muted'; }
          else if (t.vencimento && t.vencimento < todayIso) { stLbl = 'Vencido'; stCls = 'st-danger'; }

          return `
            <tr>
              <td><code>${esc(t.dupnumero)}</code></td>
              <td>${esc(t.razaosocial)}</td>
              <td>${fmtDate(t.vencimento)}</td>
              <td>${fmtDate(t.datapgto)}</td>
              <td class="num">${fmtBRL.format(t.valor)}</td>
              <td class="num">${t.totalpago > 0 ? fmtBRL.format(t.totalpago) : '-'}</td>
              <td class="num">${t.faltapagar > 0 ? fmtBRL.format(t.faltapagar) : '-'}</td>
              <td><span class="status-pill ${stCls}">${stLbl}</span></td>
              <td>${esc(t.local)}${t.formapgto && t.formapgto !== '-' ? ` <small style="color:var(--ink-400)">/ ${esc(t.formapgto)}</small>` : ''}</td>
            </tr>`;
        }).join('')
      : '<tr><td colspan="9" class="empty-cell">Nenhum título encontrado para os filtros informados.</td></tr>';
  }

  document.getElementById('btn-tit-filtrar')?.addEventListener('click', () => loadTitulosLista().catch((e) => showError(e.message)));
  document.getElementById('tit-carteira')?.addEventListener('change', () => loadTitulosLista().catch((e) => showError(e.message)));

  // =========================================================================
  // 3. FLUXO DE CAIXA & PROJEÇÃO
  // =========================================================================
  async function loadCaixa() {
    const horiz = document.getElementById('cx-horizonte')?.value || '90';
    const data = await apiGet('caixa', {
      tipo: document.getElementById('cx-tipo')?.value || '',
      busca: document.getElementById('cx-busca')?.value || '',
      horizonte: horiz,
    });

    const r = data.resumo;
    document.getElementById('cx-saldo-ant').textContent = fmtBRL.format(r.saldo_anterior);
    document.getElementById('cx-entradas').textContent = fmtBRL.format(r.entradas_periodo);
    document.getElementById('cx-saidas').textContent = fmtBRL.format(r.saidas_periodo);
    document.getElementById('cx-saldo-atual').textContent = fmtBRL.format(r.saldo_atual_total);
    document.getElementById('cx-saldo-fim-per').textContent = `Saldo ao fim do período: ${fmtBRL.format(r.saldo_final_periodo)}`;

    // Projeção
    const pr = data.projecao || {};
    document.getElementById('proj-resumo-text').textContent =
      `Horizonte ${pr.horizonte_dias || horiz}d: Entradas prev. ${fmtBRL.format(pr.entradas_previstas || 0)} • Saídas prev. ${fmtBRL.format(pr.saidas_previstas || 0)} • Saldo final projetado: ${fmtBRL.format(pr.saldo_final_projetado || 0)}`;

    const alNeg = document.getElementById('proj-alerta-neg');
    if (pr.alerta_negativo) {
      alNeg.textContent = `Atenção: projeção indica saldo negativo mínimo de ${fmtBRL.format(pr.menor_saldo)} em ${fmtDate(pr.data_menor_saldo)}.`;
      alNeg.hidden = false;
    } else {
      alNeg.hidden = true;
    }

    const pItens = pr.itens || [];
    renderChart('chart-projecao', {
      type: 'line',
      data: {
        labels: pItens.map((i) => fmtDate(i.data)),
        datasets: [
          {
            label: 'Saldo Projetado (R$)',
            data: pItens.map((i) => Number(i.saldo_projetado)),
            borderColor: COLORS.green700,
            backgroundColor: 'rgba(47, 97, 60, 0.12)',
            fill: true,
            tension: 0.25,
          },
          {
            label: 'Entradas Prev.',
            data: pItens.map((i) => Number(i.entradas)),
            borderColor: COLORS.gold500,
            borderDash: [4, 4],
            tension: 0.2,
          },
          {
            label: 'Saídas Prev.',
            data: pItens.map((i) => Number(i.saidas)),
            borderColor: COLORS.urgent,
            borderDash: [4, 4],
            tension: 0.2,
          },
        ],
      },
      options: { responsive: true, maintainAspectRatio: false, plugins: { legend: { position: 'bottom' } } },
    });

    // Extrato
    const origCls = { DUPREC: 'st-green', DUPPAG: 'st-danger', DESPFIX: 'st-gold', MANUAL: 'st-info' };
    const movs = data.movimentos || [];
    document.getElementById('tbl-fluxo').innerHTML = movs.length
      ? movs.map((m) => `
          <tr>
            <td>${fmtDate(m.data)}</td>
            <td><span class="status-pill ${origCls[m.tipocontrole] || 'st-muted'}">${esc(m.tipocontrole)}</span></td>
            <td>${esc(m.descricao || '-')}</td>
            <td>${esc(m.usuario || '-')}</td>
            <td class="num val-pos">${Number(m.entrada) > 0 ? fmtBRL.format(m.entrada) : '-'}</td>
            <td class="num val-neg">${Number(m.saida) > 0 ? fmtBRL.format(m.saida) : '-'}</td>
            <td class="num"><strong>${fmtBRL.format(m.saldo_posterior)}</strong></td>
          </tr>`).join('')
      : '<tr><td colspan="7" class="empty-cell">Nenhuma movimentação encontrada no período.</td></tr>';

    // Fechamentos Diários
    const fd = data.fechamentos_diarios || [];
    document.getElementById('tbl-fech-diarios').innerHTML = fd.length
      ? fd.map((f) => `
          <tr>
            <td>${fmtDate(f.data)}</td>
            <td>${esc(f.codusuario || '-')}</td>
            <td class="num">${fmtBRL.format(f.entradas)}</td>
            <td class="num">${fmtBRL.format(f.saidas)}</td>
            <td class="num"><strong>${fmtBRL.format(f.saldoposterior)}</strong></td>
          </tr>`).join('')
      : '<tr><td colspan="5" class="empty-cell">Sem fechamentos diários registrados.</td></tr>';

    // Fechamentos Mensais
    const fm = data.fechamentos_mensais || [];
    document.getElementById('tbl-fech-mensais').innerHTML = fm.length
      ? fm.map((f) => `
          <tr>
            <td>${fmtDate(f.datainicial)} a ${fmtDate(f.datafinal)}</td>
            <td class="num">${fmtBRL.format(f.saldomesanterior)}</td>
            <td class="num">${fmtBRL.format(f.entradas)}</td>
            <td class="num">${fmtBRL.format(f.saidas)}</td>
            <td class="num"><strong>${fmtBRL.format(f.saldomes)}</strong></td>
          </tr>`).join('')
      : '<tr><td colspan="5" class="empty-cell">Sem fechamentos mensais registrados.</td></tr>';
  }

  document.getElementById('btn-cx-filtrar')?.addEventListener('click', () => loadCaixa().catch((e) => showError(e.message)));
  document.getElementById('cx-horizonte')?.addEventListener('change', () => loadCaixa().catch((e) => showError(e.message)));

  // =========================================================================
  // 4. OBRAS & LUCRATIVIDADE
  // =========================================================================
  function renderObraDre(det) {
    const tb = document.getElementById('tbl-dre-obra');
    if (!det || !det.cabecalho) {
      document.getElementById('dre-obra-titulo').textContent = 'DRE da Obra Selecionada';
      document.getElementById('dre-obra-sub').textContent = 'Selecione uma obra na lista abaixo.';
      tb.innerHTML = '<tr><td colspan="4" class="empty-cell">Nenhuma obra selecionada.</td></tr>';
      return;
    }
    const c = det.cabecalho;
    document.getElementById('dre-obra-titulo').textContent = `DRE — ${c.obra} (#${c.codigo})`;
    document.getElementById('dre-obra-sub').textContent =
      `Posição: ${c.posicao} • Medido: ${fmtDec(c.metragem_final, 1)} m² (${fmtPct(c.porc_medido)}) • Consumo: ${fmtDec(c.kgrm2, 2)} kg/m² • Produtiv.: ${fmtDec(c.prod_m2_hora, 2)} m²/h`;

    tb.innerHTML = (det.dre || []).map((row) => {
      const isTot = row.categoria.startsWith('TOTAL') || row.categoria.startsWith('RESULTADO');
      const vCls = row.valor > 0 ? 'val-pos' : (row.valor < 0 ? 'val-neg' : '');
      return `
        <tr class="${isTot ? 'row-total' : ''}">
          <td><span class="status-pill st-muted">${esc(row.categoria)}</span></td>
          <td>${esc(row.descricao)}</td>
          <td class="num ${vCls}">${fmtBRL.format(row.valor)}</td>
          <td class="num"><small>${esc(row.pct)}</small></td>
        </tr>`;
    }).join('');
  }

  async function loadObras() {
    const data = await apiGet('obras', {
      posicao: document.getElementById('ob-posicao')?.value || '',
      busca: document.getElementById('ob-busca')?.value || '',
      obra_id: state.selectedObraId || '',
    });

    const r = data.resumo;
    document.getElementById('ob-total').textContent = `${fmtInt.format(r.total_obras)} obras`;
    document.getElementById('ob-status-sub').textContent = `${r.andamento} andamento • ${r.paradas} paradas • ${r.fechadas} fechadas`;
    document.getElementById('ob-recebido').textContent = fmtBRL.format(r.total_recebido);
    document.getElementById('ob-faturado-sub').textContent = `Faturado: ${fmtBRL.format(r.total_faturado)} • Prev.: ${fmtBRL.format(r.valor_previsto)}`;
    document.getElementById('ob-gastos').textContent = fmtBRL.format(r.gastos_totais);
    document.getElementById('ob-lucro').textContent = fmtBRL.format(r.lucro_total);
    document.getElementById('ob-margem').textContent = `Margem ${fmtPct(r.margem_media_pct)}`;
    document.getElementById('ob-diag-sub').textContent = `${r.diag_lucro} lucro • ${r.diag_areceber} a receber • ${r.diag_prejuizo} prejuízo`;

    // Gráfico Composição Custos
    const cc = data.composicao_custos || [];
    renderChart('chart-obras-custos', {
      type: 'doughnut',
      data: {
        labels: cc.map((i) => i.label),
        datasets: [{
          data: cc.map((i) => Number(i.valor)),
          backgroundColor: [COLORS.green700, COLORS.gold500, COLORS.urgent, COLORS.blue],
          borderColor: '#fff',
          borderWidth: 2,
        }],
      },
      options: { responsive: true, maintainAspectRatio: false, cutout: '58%', plugins: { legend: { position: 'bottom' } } },
    });

    state.selectedObraId = data.obra_selecionada_id;
    renderObraDre(data.obra_detalhe);

    // Tabela de Obras
    const diagCls = { LUCRO: 'st-green', 'A RECEBER': 'st-gold', 'PREJUÍZO': 'st-danger' };
    const posCls = { ANDAMENTO: 'st-info', PARADA: 'st-gold', FECHADA: 'st-muted' };
    const obras = data.obras || [];
    const tbObras = document.getElementById('tbl-obras');
    tbObras.innerHTML = obras.length
      ? obras.map((o) => `
          <tr class="is-clickable ${Number(o.codigo) === Number(state.selectedObraId) ? 'is-selected' : ''}" data-obra-id="${o.codigo}">
            <td><strong>${esc(o.obra)}</strong><br><small style="color:var(--ink-400)">#${o.codigo} ${esc(o.endereco || '')}</small></td>
            <td><span class="status-pill ${posCls[o.posicao] || 'st-muted'}">${esc(o.posicao)}</span></td>
            <td><span class="status-pill ${diagCls[o.diagnostico] || 'st-muted'}">${esc(o.diagnostico)}</span></td>
            <td class="num">${fmtBRL.format(o.valor_previsto)}</td>
            <td class="num">${fmtBRL.format(o.total_faturado)}</td>
            <td class="num">${fmtBRL.format(o.total_recebido)}</td>
            <td class="num">${fmtBRL.format(o.gastos_totais)}</td>
            <td class="num ${o.lucro_caixa >= 0 ? 'val-pos' : 'val-neg'}">${fmtBRL.format(o.lucro_caixa)}</td>
            <td class="num">${fmtPct(o.margem_caixa_pct)}</td>
            <td class="num">${fmtPct(o.porc_medido)}</td>
          </tr>`).join('')
      : '<tr><td colspan="10" class="empty-cell">Nenhuma obra encontrada para os filtros selecionados.</td></tr>';

    tbObras.querySelectorAll('[data-obra-id]').forEach((tr) => {
      tr.addEventListener('click', async () => {
        state.selectedObraId = Number(tr.dataset.obraId);
        tbObras.querySelectorAll('tr').forEach((rEl) => rEl.classList.toggle('is-selected', Number(rEl.dataset.obraId) === state.selectedObraId));
        try {
          const detResp = await apiGet('obra_detalhe', { obra_id: state.selectedObraId });
          renderObraDre(detResp.obra_detalhe);
        } catch (err) {
          showError(err.message);
        }
      });
    });

    // Medições Pendentes
    const meds = data.medicoes_pendentes || [];
    document.getElementById('tbl-med-pend').innerHTML = meds.length
      ? meds.map((m) => `
          <tr>
            <td>${fmtDate(m.data)}</td>
            <td><code>#${esc(m.mednumero || m.codigo)}</code></td>
            <td><strong>${esc(m.obra || m.cliente || '-')}</strong> <small style="color:var(--ink-400)">${esc(m.propn)}</small></td>
            <td class="num">${fmtDec(m.quantm2total, 2)} m²</td>
            <td><span class="status-pill st-gold">${esc(m.faturada)}</span></td>
          </tr>`).join('')
      : '<tr><td colspan="5" class="empty-cell">Nenhuma medição pendente de faturamento.</td></tr>';

    // Plano de Faturamento
    const planos = data.plano_faturamento || [];
    document.getElementById('tbl-plano-fat').innerHTML = planos.length
      ? planos.map((p) => `
          <tr>
            <td>${fmtDate(p.vencimento)}</td>
            <td><code>${esc(p.dupnumero || p.codigodup)}</code></td>
            <td>${esc(p.razaosocial || '-')}</td>
            <td class="num">${fmtBRL.format(p.valor)}</td>
            <td><span class="status-pill ${p.posicao === 'P' ? 'st-green' : 'st-gold'}">${p.posicao === 'P' ? 'Faturado' : 'Previsto'}</span></td>
          </tr>`).join('')
      : '<tr><td colspan="5" class="empty-cell">Nenhuma parcela no plano de faturamento para o período.</td></tr>';
  }

  document.getElementById('btn-ob-filtrar')?.addEventListener('click', () => loadObras().catch((e) => showError(e.message)));

  // =========================================================================
  // 5. OPERACIONAL (COMERCIAL, INDÚSTRIA/ESTOQUE & RH/FOLHA)
  // =========================================================================
  async function loadOperacional() {
    const data = await apiGet('operacional');
    const c = data.comercial;
    const ind = data.industria;
    const rh = data.rh;

    // Comercial
    document.getElementById('op-prop-tot').textContent = fmtInt.format(c.total_propostas);
    document.getElementById('op-prop-val').textContent = `Valor emitido: ${fmtBRL.format(c.valor_emitido)}`;
    document.getElementById('op-prop-aprov').textContent = fmtInt.format(c.aprovadas_total);
    document.getElementById('op-prop-conv').textContent = fmtPct(c.taxa_conversao_pct);
    document.getElementById('op-prop-aprov-sub').textContent = `${c.aprovadas_nf} Com NF (AC) • ${c.aprovadas_sem_nf} Sem NF (AS)`;
    document.getElementById('op-val-aprov').textContent = fmtBRL.format(c.valor_aprovado);
    document.getElementById('op-prop-aberto').textContent = `${fmtInt.format(c.em_aberto)} propostas aguardando aprovação`;
    document.getElementById('op-cons-val').textContent = fmtBRL.format(c.cons_final_valor);
    document.getElementById('op-cons-qtd').textContent = `${fmtInt.format(c.cons_final_qtd)} vendas consumidor final`;

    const vends = c.ranking_vendedores || [];
    document.getElementById('tbl-vendedores').innerHTML = vends.length
      ? vends.map((v) => `
          <tr>
            <td><strong>${esc(v.vendedor)}</strong></td>
            <td class="num">${fmtInt.format(v.qtd_pedidos)}</td>
            <td class="num">${fmtInt.format(v.qtd_varejo)}</td>
            <td class="num"><strong>${fmtBRL.format(v.valor_total)}</strong></td>
            <td class="num">${fmtBRL.format(v.ticket_medio)}</td>
          </tr>`).join('')
      : '<tr><td colspan="5" class="empty-cell">Nenhum pedido/OS emitido no período.</td></tr>';

    const coms = c.comissoes || [];
    document.getElementById('tbl-comissoes').innerHTML = coms.length
      ? coms.map((cm) => {
          const liq = Number(cm.total_comissao || 0) - Number(cm.total_despesas || 0);
          return `
            <tr>
              <td><code>${esc(cm.codmes)}</code></td>
              <td>${esc(cm.vendedor)}</td>
              <td class="num">${fmtBRL.format(cm.total_comissao)}</td>
              <td class="num">${fmtBRL.format(cm.total_despesas)}</td>
              <td class="num val-pos">${fmtBRL.format(liq)}</td>
            </tr>`;
        }).join('')
      : '<tr><td colspan="5" class="empty-cell">Sem fechamentos de comissão registrados.</td></tr>';

    // Indústria & Estoque
    document.getElementById('ind-mp-baixo').textContent = `${fmtInt.format(ind.mp_abaixo_minimo)} itens`;
    document.getElementById('ind-mp-tot').textContent = `De ${fmtInt.format(ind.total_mp)} matérias-primas cadastradas`;
    document.getElementById('ind-mp-val').textContent = fmtBRL.format(ind.valor_estoque_mp);
    document.getElementById('ind-ofs').textContent = `${fmtInt.format(ind.qtd_ofs_periodo)} OFs`;
    document.getElementById('ind-pronto-kg').textContent = `Estoque pronto: ${fmtDec(ind.estoque_prod_pronto_kg, 1)} kg`;
    document.getElementById('ind-transf-kg').textContent = `${fmtDec(ind.kg_transferido_periodo, 1)} kg`;
    document.getElementById('ind-transf-qtd').textContent = `${fmtInt.format(ind.qtd_transf_periodo)} transferências para obras`;

    const mpAl = ind.alertas_mp || [];
    document.getElementById('tbl-mp-alertas').innerHTML = mpAl.length
      ? mpAl.map((m) => `
          <tr>
            <td><strong>${esc(m.descricao)}</strong></td>
            <td>${esc(m.fornecedor || '-')}</td>
            <td class="num val-neg">${fmtDec(m.estoque, 1)} ${esc(m.unidade)}</td>
            <td class="num">${fmtDec(m.estoqueminimo, 1)}</td>
            <td class="num"><span class="status-pill st-danger">-${fmtDec(m.deficit, 1)}</span></td>
          </tr>`).join('')
      : '<tr><td colspan="5" class="empty-cell">Nenhuma matéria-prima abaixo do estoque mínimo.</td></tr>';

    const comp = ind.compras_recentes || [];
    const compCls = { LIBERADO: 'st-green', ENTREGUE: 'st-info', PENDENTE: 'st-gold' };
    document.getElementById('tbl-compras').innerHTML = comp.length
      ? comp.map((cp) => `
          <tr>
            <td><code>${esc(cp.pedidon)}</code>${cp.nffornecedor ? ` <small>NF ${esc(cp.nffornecedor)}</small>` : ''}</td>
            <td>${esc(cp.fornecedor)}</td>
            <td>${fmtDate(cp.data_compra)}</td>
            <td class="num">${fmtBRL.format(cp.valor_liquido)}</td>
            <td><span class="status-pill ${compCls[cp.status_compra] || 'st-muted'}">${esc(cp.status_compra)}</span></td>
          </tr>`).join('')
      : '<tr><td colspan="5" class="empty-cell">Nenhuma compra registrada no período.</td></tr>';

    // RH & Folha
    document.getElementById('rh-ativos').textContent = `${fmtInt.format(rh.funcionarios_ativos)} ativos`;
    document.getElementById('rh-horas-norm').textContent = `${fmtDec(rh.horas_normais, 1)} h`;
    document.getElementById('rh-horas-sub').textContent = `${fmtDec(rh.horas_extras, 1)} h extras • ${fmtDec(rh.horas_faltas, 1)} h faltas • ${fmtInt.format(rh.ponto_nao_confirmados)} não conf.`;

    const uf = rh.ultima_folha;
    if (uf) {
      document.getElementById('rh-folha-bruto').textContent = fmtBRL.format(uf.total_bruto);
      document.getElementById('rh-folha-comp').textContent = `Comp.: ${String(uf.mes).padStart(2, '0')}/${uf.ano} (${uf.qtd_funcionarios} func.) • FGTS 8%: ${fmtBRL.format(uf.fgts_estimado)}`;
      document.getElementById('rh-folha-liq').textContent = fmtBRL.format(uf.total_liquido);
      document.getElementById('rh-folha-adiant').textContent = `Adiantamentos: ${fmtBRL.format(uf.total_adiantamento)} • Desc.: ${fmtBRL.format(uf.total_descontos)}`;
    }

    const f12 = rh.folha_12m || [];
    renderChart('chart-folha-12m', {
      type: 'bar',
      data: {
        labels: f12.map((x) => fmtYM(x.ym)),
        datasets: [
          { label: 'Total Bruto', data: f12.map((x) => Number(x.total_bruto)), backgroundColor: COLORS.green700, borderRadius: 4 },
          { label: 'Salário Líquido', data: f12.map((x) => Number(x.total_liquido)), backgroundColor: COLORS.gold500, borderRadius: 4 },
          { label: 'FGTS 8%', data: f12.map((x) => Number(x.fgts_estimado)), backgroundColor: COLORS.blue, borderRadius: 4 },
        ],
      },
      options: { responsive: true, maintainAspectRatio: false, plugins: { legend: { position: 'bottom' } }, scales: { y: { beginAtZero: true } } },
    });
  }

  // =========================================================================
  // 6. AUDITORIA & ACESSOS
  // =========================================================================
  async function loadAuditoria() {
    const selMod = document.getElementById('aud-modulo');
    const data = await apiGet('auditoria', {
      modulo: selMod?.value || '',
      busca: document.getElementById('aud-busca')?.value || '',
    });

    if (selMod && selMod.options.length <= 1) {
      (data.modulos_disponiveis || []).forEach((m) => {
        const opt = document.createElement('option');
        opt.value = m;
        opt.textContent = m;
        selMod.appendChild(opt);
      });
    }

    const users = data.usuarios || [];
    document.getElementById('tbl-usuarios').innerHTML = users.length
      ? users.map((u) => `
          <tr>
            <td><code>${esc(u.usuario)}</code></td>
            <td><strong>${esc(u.perfil)}</strong></td>
            <td><span class="status-pill ${u.senha_segura ? 'st-green' : 'st-gold'}">${u.senha_segura ? 'PBKDF2-SHA256' : 'Legado (upgrade no login)'}</span></td>
            <td><div class="tag-list">${(u.modulos || []).map((m) => `<span class="status-pill st-muted">${esc(m)}</span>`).join('')}</div></td>
          </tr>`).join('')
      : '<tr><td colspan="4" class="empty-cell">Nenhum usuário cadastrado.</td></tr>';

    const logs = data.logs || [];
    document.getElementById('tbl-logs').innerHTML = logs.length
      ? logs.map((l) => `
          <tr>
            <td>${fmtDateTime(l.data_hora)}</td>
            <td><code>${esc(l.usuario || '-')}</code></td>
            <td><span class="status-pill st-info">${esc(l.modulo || '-')}</span></td>
            <td><strong>${esc(l.acao)}</strong></td>
            <td>${esc(l.detalhes || '-')}</td>
          </tr>`).join('')
      : '<tr><td colspan="5" class="empty-cell">Nenhum registro de auditoria para os filtros informados.</td></tr>';
  }

  document.getElementById('btn-aud-filtrar')?.addEventListener('click', () => loadAuditoria().catch((e) => showError(e.message)));

  // Exportação CSV
  document.querySelectorAll('[data-export]').forEach((btn) => {
    btn.addEventListener('click', () => {
      const tipo = btn.dataset.export;
      const qs = new URLSearchParams({
        tipo,
        data_ini: filterIni.value,
        data_fim: filterFim.value,
        origem: filterOrigem.value,
      });
      if (tipo === 'titulos') {
        qs.set('carteira', document.getElementById('tit-carteira')?.value || 'RECEBER');
        qs.set('por_pagamento', document.getElementById('tit-data-modo')?.value || '0');
        qs.set('status', document.getElementById('tit-status')?.value || '');
        qs.set('busca', document.getElementById('tit-busca')?.value || '');
      } else if (tipo === 'fluxo' || tipo === 'projecao') {
        qs.set('tipo_fluxo', document.getElementById('cx-tipo')?.value || '');
        qs.set('busca', document.getElementById('cx-busca')?.value || '');
        qs.set('horizonte', document.getElementById('cx-horizonte')?.value || '90');
      } else if (tipo === 'obras') {
        qs.set('posicao', document.getElementById('ob-posicao')?.value || '');
        qs.set('busca', document.getElementById('ob-busca')?.value || '');
      }
      window.location.href = apiUrl('api/export_csv.php') + '?' + qs.toString();
    });
  });

  // Carregamento sob demanda da aba ativa
  async function loadActiveTab(force = false) {
    const tab = state.activeTab;
    if (!force && state.loaded[tab]) return;
    try {
      if (tab === 'executivo') await loadExecutivo();
      else if (tab === 'financeiro') await loadFinanceiro();
      else if (tab === 'caixa') await loadCaixa();
      else if (tab === 'obras') await loadObras();
      else if (tab === 'operacional') await loadOperacional();
      else if (tab === 'auditoria') await loadAuditoria();
      state.loaded[tab] = true;
    } catch (err) {
      if (err.message !== 'Sessão expirada') {
        showError(err.message || 'Não foi possível carregar os dados.');
      }
    }
  }

  loadActiveTab(true);
})();
