/* ============================================================================
 * Tecnocril — App Android de Medições de Obras & Propostas
 * Compatível com: APK Android (WebView nativa), PWA Mobile e Navegador Desktop
 * ============================================================================ */
(() => {
  'use strict';

  const STORAGE_TOKEN = 'tecnocril_med_token';
  const STORAGE_USER = 'tecnocril_med_user';
  const STORAGE_API = 'tecnocril_med_api_base';
  const DEFAULT_ANDROID_API = 'https://tecnocrilonline.com.br/backend'; // Servidor de produção Tecnocril (alterável na tela de login/perfil)

  const LOCAIS_PADRAO = [
    'Fachada frontal', 'Fachada lateral', 'Fachada fundos',
    'Muro frontal', 'Platibanda', 'Área interna', 'Hall / Escada'
  ];

  const state = {
    token: localStorage.getItem(STORAGE_TOKEN) || '',
    user: JSON.parse(localStorage.getItem(STORAGE_USER) || 'null'),
    activeTab: 'dashboard',
    dashStatus: 'ANDAMENTO',
    obrasMode: 'pedidos', // 'pedidos' | 'historico'
    propStatus: 'ABERTAS',
    dashData: null,
    obrasPedidos: [],
    medicoesHist: [],
    propostas: [],
    editor: null,
    // Estado do Cliente Final (Google Play Store)
    cliObras: [],
    cliCatalogo: [],
    cliEditor: null, // { codigo, status, titulo_obra, tipo_imovel, cep, endereco, cidade, uf, obs, selectedProd, detalhes }
    modalProdTarget: 'equipe' // 'equipe' | 'cliente'
  };

  function isClienteMode() {
    return state.user && state.user.tipo_conta === 'cliente';
  }

  const $ = (id) => document.getElementById(id);

  // ======================== CONFIGURAÇÃO DE API ============================
  function normalizeApiBase(raw) {
    return String(raw || '')
      .trim()
      .replace(/\/index\.html?$/i, '')
      .replace(/\/+$/, '')
      .replace(/\/api$/i, '');
  }

  function getApiBase() {
    const saved = normalizeApiBase(localStorage.getItem(STORAGE_API));
    if (saved) return saved;
    // Se estiver rodando empacotado dentro do APK (file:///android_asset/... ou https://appassets.androidplatform.net/...)
    if (location.protocol === 'file:' || location.hostname === 'appassets.androidplatform.net') {
      return DEFAULT_ANDROID_API;
    }
    return ''; // Relativo ao próprio servidor (KingHost ou LocalServer)
  }

  function updateServerLabels() {
    const base = getApiBase();
    const label = base ? base.replace(/^https?:\/\//, '') : 'Mesmo servidor';
    const elShort = $('lblServerShort');
    if (elShort) elShort.textContent = label;
    const i1 = $('inpApiUrlLogin');
    const i2 = $('inpApiUrlPerfil');
    if (i1) i1.value = normalizeApiBase(localStorage.getItem(STORAGE_API)) || (location.protocol === 'file:' || location.hostname === 'appassets.androidplatform.net' ? DEFAULT_ANDROID_API : '');
    if (i2) i2.value = i1 ? i1.value : '';
  }

  async function apiFetch(path, options = {}) {
    const base = getApiBase();
    const cleanPath = String(path || '').replace(/^\/+/, '');
    const url = base ? `${base}/${cleanPath}` : cleanPath;
    const headers = Object.assign({ 'Accept': 'application/json' }, options.headers || {});
    if (state.token) {
      headers['Authorization'] = `Bearer ${state.token}`;
    }
    if (options.body && typeof options.body === 'object' && !(options.body instanceof FormData)) {
      headers['Content-Type'] = 'application/json';
      options.body = JSON.stringify(options.body);
    }

    let resp;
    try {
      resp = await fetch(url, Object.assign({}, options, { headers }));
    } catch (err) {
      throw new Error(`Falha de conexão com o servidor (${base || location.origin}). Verifique o Wi-Fi ou a URL da API.`);
    }

    let json;
    try {
      json = await resp.json();
    } catch {
      throw new Error(`Resposta inválida do servidor (HTTP ${resp.status}).`);
    }

    if (resp.status === 401 && !path.includes('login.php')) {
      doLogout(false);
      showToast(json.message || 'Sessão expirada. Entre novamente.', 'err');
      throw new Error(json.message || 'Não autorizado');
    }

    if (!resp.ok || json.ok === false) {
      throw new Error(json.message || `Erro HTTP ${resp.status}`);
    }
    return json;
  }

  // ======================== UTILITÁRIOS UI =================================
  function showLoading(show, text = 'Carregando...') {
    $('loadingText').textContent = text;
    $('loadingOverlay').classList.toggle('hidden', !show);
  }

  let toastTimer = null;
  function showToast(msg, type = 'ok') {
    const el = $('toast');
    el.textContent = msg;
    el.className = `toast ${type}`;
    clearTimeout(toastTimer);
    toastTimer = setTimeout(() => el.classList.add('hidden'), 3200);
  }

  function esc(str) {
    return String(str ?? '')
      .replace(/&/g, '&amp;').replace(/</g, '&lt;')
      .replace(/>/g, '&gt;').replace(/"/g, '&quot;');
  }

  function parseNum(val) {
    if (typeof val === 'number') return Number.isFinite(val) ? val : 0;
    let s = String(val ?? '').trim();
    if (!s) return 0;
    // Aceita vírgula brasileira e ponto decimal
    if (s.includes(',') && s.includes('.')) {
      s = s.replace(/\./g, '').replace(',', '.');
    } else {
      s = s.replace(',', '.');
    }
    const n = parseFloat(s);
    return Number.isFinite(n) ? n : 0;
  }

  function fmtNum(n, dec = 2) {
    const v = Number.isFinite(Number(n)) ? Number(n) : 0;
    return v.toLocaleString('pt-BR', { minimumFractionDigits: dec, maximumFractionDigits: dec });
  }

  function fmtDate(iso) {
    if (!iso) return '-';
    const m = String(iso).match(/^(\d{4})-(\d{2})-(\d{2})/);
    return m ? `${m[3]}/${m[2]}/${m[1]}` : String(iso);
  }

  function calcTotalM2(comp, altura, x, faixa) {
    const ehFaixa = String(faixa || 'N').trim().toUpperCase() === 'S';
    const raw = ehFaixa ? (altura * x) : (comp * altura * x);
    return Math.round((raw + Number.EPSILON) * 10000) / 10000;
  }

  // ======================== AUTENTICAÇÃO ===================================
  async function handleLogin(e) {
    e.preventDefault();
    const usuario = $('loginUsuario').value.trim();
    const senha = $('loginSenha').value;
    const errBox = $('loginErro');
    errBox.classList.add('hidden');

    if (!usuario || !senha) {
      errBox.textContent = 'Informe usuário e senha.';
      errBox.classList.remove('hidden');
      return;
    }

    showLoading(true, 'Validando acesso...');
    try {
      const res = await apiFetch('api/login.php', {
        method: 'POST',
        body: { usuario, senha }
      });
      state.token = res.token;
      state.user = res.user;
      localStorage.setItem(STORAGE_TOKEN, state.token);
      localStorage.setItem(STORAGE_USER, JSON.stringify(state.user));
      $('loginSenha').value = '';
      enterApp();
      showToast(`Bem-vindo, ${state.user.login}!`, 'ok');
    } catch (err) {
      errBox.textContent = err.message;
      errBox.classList.remove('hidden');
    } finally {
      showLoading(false);
    }
  }

  async function handleClienteLogin(e) {
    e.preventDefault();
    const email = $('cliLoginEmail').value.trim();
    const senha = $('cliLoginSenha').value;
    const errBox = $('cliLoginErro');
    errBox.classList.add('hidden');

    showLoading(true, 'Entrando na sua conta...');
    try {
      const res = await apiFetch('api/cliente_auth.php', {
        method: 'POST',
        body: { action: 'login', email, senha }
      });
      state.token = res.token;
      state.user = res.user;
      localStorage.setItem(STORAGE_TOKEN, state.token);
      localStorage.setItem(STORAGE_USER, JSON.stringify(state.user));
      $('cliLoginSenha').value = '';
      enterApp();
      showToast(`Bem-vindo, ${state.user.nome}!`, 'ok');
    } catch (err) {
      errBox.textContent = err.message;
      errBox.classList.remove('hidden');
    } finally {
      showLoading(false);
    }
  }

  async function handleClienteRegister(e) {
    e.preventDefault();
    const errBox = $('cliRegErro');
    errBox.classList.add('hidden');
    const payload = {
      action: 'register',
      nome: $('regNome').value.trim(),
      email: $('regEmail').value.trim(),
      telefone: $('regTel').value.trim(),
      cpf_cnpj: $('regDoc').value.trim(),
      cidade: $('regCidade').value.trim(),
      uf: $('regUf').value.trim(),
      senha: $('regSenha').value
    };
    showLoading(true, 'Criando sua conta...');
    try {
      const res = await apiFetch('api/cliente_auth.php', { method: 'POST', body: payload });
      state.token = res.token;
      state.user = res.user;
      localStorage.setItem(STORAGE_TOKEN, state.token);
      localStorage.setItem(STORAGE_USER, JSON.stringify(state.user));
      $('regSenha').value = '';
      enterApp();
      showToast('Conta criada! Agora cadastre sua obra e faça a medição.', 'ok');
    } catch (err) {
      errBox.textContent = err.message;
      errBox.classList.remove('hidden');
    } finally {
      showLoading(false);
    }
  }

  function doLogout(showMsg = true) {
    state.token = '';
    state.user = null;
    state.editor = null;
    state.cliEditor = null;
    localStorage.removeItem(STORAGE_TOKEN);
    localStorage.removeItem(STORAGE_USER);
    $('appShell').classList.add('hidden');
    $('viewLogin').classList.remove('hidden');
    updateServerLabels();
    if (showMsg) showToast('Você saiu da conta.', 'ok');
  }

  function enterApp() {
    $('viewLogin').classList.add('hidden');
    $('appShell').classList.remove('hidden');
    renderPerfil();
    if (isClienteMode()) {
      $('bottomNav').classList.add('hidden');
      $('bottomNavCliente').classList.remove('hidden');
      switchTab('cli_obras');
    } else {
      $('bottomNavCliente').classList.add('hidden');
      $('bottomNav').classList.remove('hidden');
      switchTab('dashboard');
    }
  }

  // ======================== NAVEGAÇÃO ======================================
  function switchTab(tab) {
    state.editor = null;
    state.cliEditor = null;
    state.activeTab = tab;

    ['tabDashboard', 'tabObras', 'tabPropostas', 'tabPerfil', 'viewEditorMedicao', 'tabCliObras', 'tabCliCatalogo', 'viewCliEditor'].forEach((id) => {
      $(id).classList.add('hidden');
    });
    $('btnBack').classList.add('hidden');
    $('bottomNav').classList.toggle('hidden', isClienteMode());
    $('bottomNavCliente').classList.toggle('hidden', !isClienteMode());

    document.querySelectorAll('#bottomNav .nav-item').forEach((btn) => {
      btn.classList.toggle('active', btn.dataset.tab === tab);
    });
    document.querySelectorAll('#bottomNavCliente .nav-item').forEach((btn) => {
      btn.classList.toggle('active', btn.dataset.ctab === tab);
    });

    const titles = {
      dashboard: ['Evolução de Obras', 'Dashboard em tempo real'],
      obras: ['Obras em Andamento', 'Medições oficiais & Fechamento'],
      propostas: ['Propostas (Orçamento)', 'Medição em campo pré-obra'],
      cli_obras: ['Minhas Obras', 'Cadastre sua obra e envie sua medição'],
      cli_catalogo: ['Produtos Tecnocril', 'Catálogo oficial de revestimentos'],
      perfil: [isClienteMode() ? 'Minha Conta' : 'Perfil & Servidor', isClienteMode() ? (state.user?.email || '') : (state.user ? `${state.user.login} • ${state.user.perfil}` : 'Configurações')]
    };
    const t = titles[tab] || ['Tecnocril Medições', ''];
    $('topbarTitle').textContent = t[0];
    $('topbarSub').textContent = t[1];

    if (tab === 'dashboard') {
      $('tabDashboard').classList.remove('hidden');
      loadDashboard();
    } else if (tab === 'obras') {
      $('tabObras').classList.remove('hidden');
      loadObrasTab();
    } else if (tab === 'propostas') {
      $('tabPropostas').classList.remove('hidden');
      loadPropostas();
    } else if (tab === 'cli_obras') {
      $('tabCliObras').classList.remove('hidden');
      loadCliObras();
    } else if (tab === 'cli_catalogo') {
      $('tabCliCatalogo').classList.remove('hidden');
      loadCliCatalogo();
    } else if (tab === 'perfil') {
      $('tabPerfil').classList.remove('hidden');
      renderPerfil();
    }
  }

  function openEditorView(title, sub) {
    ['tabDashboard', 'tabObras', 'tabPropostas', 'tabPerfil', 'tabCliObras', 'tabCliCatalogo', 'viewCliEditor'].forEach((id) => $(id).classList.add('hidden'));
    $('viewEditorMedicao').classList.remove('hidden');
    $('btnBack').classList.remove('hidden');
    $('bottomNav').classList.add('hidden');
    $('bottomNavCliente').classList.add('hidden');
    $('topbarTitle').textContent = title;
    $('topbarSub').textContent = sub;
    window.scrollTo({ top: 0, behavior: 'instant' });
  }

  function closeEditor() {
    if (state.cliEditor) {
      switchTab('cli_obras');
      return;
    }
    const backTab = state.editor && state.editor.mode === 'proposta' ? 'propostas' : (state.activeTab || 'dashboard');
    switchTab(backTab);
  }

  // Hook chamado pela MainActivity Kotlin quando o usuário aperta o botão Voltar do Android
  window.handleAndroidBack = () => {
    if (!$('modalProduto').classList.contains('hidden')) {
      $('modalProduto').classList.add('hidden');
      return true;
    }
    if (state.editor || state.cliEditor) {
      closeEditor();
      return true;
    }
    const homeTab = isClienteMode() ? 'cli_obras' : 'dashboard';
    if (state.token && state.activeTab !== homeTab) {
      switchTab(homeTab);
      return true;
    }
    return false;
  };

  // ======================== ABA 1: DASHBOARD ===============================
  async function loadDashboard() {
    showLoading(true, 'Atualizando evolução das obras...');
    try {
      const q = encodeURIComponent($('txtBuscaDash').value.trim());
      const res = await apiFetch(`api/dashboard.php?status=${encodeURIComponent(state.dashStatus)}&q=${q}`);
      state.dashData = res.data;
      renderDashboard();
      loadSolicitacoesDash();
    } catch (err) {
      showToast(err.message, 'err');
    } finally {
      showLoading(false);
    }
  }

  async function loadSolicitacoesDash() {
    try {
      const res = await apiFetch('api/solicitacoes.php?status=ENVIADA');
      const list = res.data || [];
      const card = $('cardSolicitacoesDash');
      if (!list.length) {
        card.classList.add('hidden');
        return;
      }
      card.classList.remove('hidden');
      $('badgeSolicCount').textContent = `${list.length} nova(s)`;
      $('listaSolicDash').innerHTML = list.slice(0, 6).map((s) => `
        <div class="item-card">
          <div class="item-head">
            <div>
              <div class="item-title">${esc(s.titulo_obra)} • ${fmtNum(s.total_m2, 2)} m²</div>
              <div class="item-sub">${esc(s.cliente_nome)} ${s.cliente_telefone ? `• ${esc(s.cliente_telefone)}` : ''} • ${esc(s.cidade || '')}</div>
            </div>
            <span class="badge badge-warn">ENVIADA</span>
          </div>
        </div>
      `).join('');
    } catch { }
  }

  function renderDashboard() {
    const d = state.dashData;
    if (!d) return;
    const k = d.kpis;
    $('kpiObras').textContent = k.obras_andamento;
    $('kpiAlertas').textContent = k.alertas_acima_previsto > 0
      ? `⚠ ${k.alertas_acima_previsto} acima de 105%`
      : 'Todas dentro do previsto';
    $('kpiEvolucao').textContent = `${fmtNum(k.porc_geral, 1)}%`;
    $('kpiMedidoPrev').textContent = `${fmtNum(k.total_medido_m2, 0)} / ${fmtNum(k.total_previsto_m2, 0)} m²`;
    $('kpiPropostas').textContent = k.propostas_abertas;
    $('kpiMed30d').textContent = k.medicoes_30d;
    $('kpiSaldo').textContent = `Saldo: ${fmtNum(k.saldo_m2, 0)} m²`;

    renderChartEvolucao(d.chart_obras || []);

    const wrap = $('listaObrasDash');
    const obras = d.obras || [];
    if (obras.length === 0) {
      wrap.innerHTML = '<div class="empty-state">Nenhuma obra encontrada com este filtro.</div>';
    } else {
      wrap.innerHTML = obras.map((o) => {
        const pct = Math.max(0, Number(o.porc_medido || 0));
        const barW = Math.min(100, pct);
        const fillCls = pct > 105 ? 'fill-red' : (pct >= 90 ? 'fill-green' : 'fill-blue');
        const badgeCls = o.posicao === 'ANDAMENTO' ? 'badge-primary' : (o.posicao === 'FECHADA' ? 'badge-ok' : 'badge-warn');
        const podeMedir = o.codprop_principal && o.codprop_principal > 0;
        return `
          <div class="item-card">
            <div class="item-head">
              <div>
                <div class="item-title">${esc(o.obra || `Obra #${o.codigo}`)}</div>
                <div class="item-sub">${esc(o.propostas_texto ? `Prop: ${o.propostas_texto}` : (o.endereco || 'Sem proposta vinculada'))}</div>
              </div>
              <span class="badge ${badgeCls}">${esc(o.posicao)}</span>
            </div>
            <div class="progress-track"><div class="progress-fill ${fillCls}" style="width:${barW}%"></div></div>
            <div class="item-metrics">
              <div class="metric-box"><span>Previsto</span><strong>${fmtNum(o.previsao_m2, 1)} m²</strong></div>
              <div class="metric-box"><span>Medido (${fmtNum(pct, 1)}%)</span><strong>${fmtNum(o.medido_m2, 1)} m²</strong></div>
              <div class="metric-box"><span>Medições</span><strong>${o.qtd_medicoes} (${fmtDate(o.ultima_medicao)})</strong></div>
            </div>
            ${podeMedir ? `
              <div class="item-actions">
                <button type="button" class="btn btn-primary btn-sm btn-block" data-nova-med-obra="${o.codprop_principal}">
                  + Nova Medição nesta Obra
                </button>
              </div>
            ` : ''}
          </div>
        `;
      }).join('');

      wrap.querySelectorAll('[data-nova-med-obra]').forEach((btn) => {
        btn.addEventListener('click', () => abrirNovaMedicaoObra(Number(btn.dataset.novaMedObra)));
      });
    }

    const recWrap = $('listaRecentesDash');
    const recs = d.medicoes_recentes || [];
    if (recs.length === 0) {
      recWrap.innerHTML = '<div class="empty-state">Nenhuma medição recente encontrada.</div>';
    } else {
      recWrap.innerHTML = recs.map((m) => `
        <div class="item-card" data-abrir-med="${m.codigo}" style="cursor:pointer;">
          <div class="item-head">
            <div>
              <div class="item-title">Medição Nº ${esc(m.mednumero ?? m.codigo)} • Prop. ${esc(m.propn || m.codproposta)}</div>
              <div class="item-sub">${esc(m.obra || m.cliente)} • ${fmtDate(m.data)}</div>
            </div>
            <span class="badge ${String(m.faturada).toUpperCase() === 'FATURADA' ? 'badge-ok' : 'badge-soft'}">${fmtNum(m.quantm2total, 2)} m²</span>
          </div>
        </div>
      `).join('');
      recWrap.querySelectorAll('[data-abrir-med]').forEach((el) => {
        el.addEventListener('click', () => abrirMedicaoExistente(Number(el.dataset.abrirMed)));
      });
    }
  }

  function renderChartEvolucao(items) {
    const canvas = $('chartEvolucao');
    const ctx = canvas.getContext('2d');
    const dpr = window.devicePixelRatio || 1;
    const cssW = Math.max(300, canvas.parentElement.clientWidth || 320);
    const rowH = 34;
    const cssH = Math.max(120, items.length * rowH + 30);
    canvas.width = cssW * dpr;
    canvas.height = cssH * dpr;
    canvas.style.height = `${cssH}px`;
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    ctx.clearRect(0, 0, cssW, cssH);

    if (!items.length) {
      ctx.fillStyle = '#64748B';
      ctx.font = '13px Segoe UI, Roboto, sans-serif';
      ctx.fillText('Sem dados de metragem para exibir no gráfico.', 12, 48);
      return;
    }

    const maxVal = Math.max(...items.map((x) => Math.max(Number(x.previsao_m2 || 0), Number(x.medido_m2 || 0))), 1);
    const padL = 8;
    const barAreaW = cssW - 24;

    // Legenda
    ctx.font = 'bold 11px Segoe UI, Roboto, sans-serif';
    ctx.fillStyle = '#CBD5E1'; ctx.fillRect(padL, 6, 12, 8);
    ctx.fillStyle = '#475569'; ctx.fillText('Previsto (m²)', padL + 16, 14);
    ctx.fillStyle = '#1D4ED8'; ctx.fillRect(padL + 102, 6, 12, 8);
    ctx.fillStyle = '#475569'; ctx.fillText('Medido (m²)', padL + 118, 14);

    items.forEach((o, idx) => {
      const y = 26 + idx * rowH;
      const nome = (o.obra || `Obra #${o.codigo}`).slice(0, 32);
      ctx.fillStyle = '#0F172A';
      ctx.font = 'bold 11.5px Segoe UI, Roboto, sans-serif';
      ctx.fillText(nome, padL, y + 10);

      const pctTxt = `${fmtNum(o.porc_medido, 0)}%`;
      ctx.fillStyle = Number(o.porc_medido) > 105 ? '#B91C1C' : '#15803D';
      ctx.textAlign = 'right';
      ctx.fillText(pctTxt, cssW - 10, y + 10);
      ctx.textAlign = 'left';

      const wPrev = Math.max(3, (Number(o.previsao_m2 || 0) / maxVal) * barAreaW);
      const wMed = Math.max(2, (Number(o.medido_m2 || 0) / maxVal) * barAreaW);

      ctx.fillStyle = '#E2E8F0';
      ctx.fillRect(padL, y + 15, wPrev, 9);
      ctx.fillStyle = Number(o.porc_medido) > 105 ? '#DC2626' : '#1D4ED8';
      ctx.fillRect(padL, y + 15, wMed, 9);
    });
  }

  // ======================== ABA 2: OBRAS & HISTÓRICO =======================
  async function loadObrasTab() {
    const q = encodeURIComponent($('txtBuscaObras').value.trim());
    showLoading(true, 'Carregando obras...');
    try {
      if (state.obrasMode === 'pedidos') {
        const res = await apiFetch(`api/obras.php?q=${q}`);
        state.obrasPedidos = res.data || [];
        renderObrasPedidos();
      } else {
        const res = await apiFetch(`api/medicoes.php?q=${q}`);
        state.medicoesHist = res.data || [];
        renderMedicoesHist();
      }
    } catch (err) {
      showToast(err.message, 'err');
    } finally {
      showLoading(false);
    }
  }

  function renderObrasPedidos() {
    const wrap = $('paneObrasPedidos');
    if (!state.obrasPedidos.length) {
      wrap.innerHTML = '<div class="empty-state">Nenhuma obra/pedido encontrado.</div>';
      return;
    }
    wrap.innerHTML = state.obrasPedidos.map((o) => {
      const pct = Math.max(0, Number(o.porc_medido || 0));
      const fillCls = pct > 105 ? 'fill-red' : (pct >= 90 ? 'fill-green' : 'fill-blue');
      return `
        <div class="item-card">
          <div class="item-head">
            <div>
              <div class="item-title">Prop. ${esc(o.propn || o.codigo)} • ${esc(o.obra || o.cliente)}</div>
              <div class="item-sub">${esc(o.cliente)} ${o.vendedor ? `• Vend.: ${esc(o.vendedor)}` : ''}</div>
            </div>
            <span class="badge badge-primary">${esc(o.posicao_obra || 'OBRA')}</span>
          </div>
          <div class="progress-track"><div class="progress-fill ${fillCls}" style="width:${Math.min(100, pct)}%"></div></div>
          <div class="item-metrics">
            <div class="metric-box"><span>Previsto</span><strong>${fmtNum(o.previsto_m2, 1)} m²</strong></div>
            <div class="metric-box"><span>Medido</span><strong>${fmtNum(o.medido_m2, 1)} m² (${fmtNum(pct, 0)}%)</strong></div>
            <div class="metric-box"><span>Próx. Med.</span><strong>Nº ${o.proximo_med_num}</strong></div>
          </div>
          <div class="item-actions">
            <button type="button" class="btn btn-primary btn-sm btn-block" data-nova-obra="${o.codigo}">+ Lançar Medição</button>
            <button type="button" class="btn btn-outline btn-sm" data-ver-meds="${o.codigo}">Histórico</button>
          </div>
        </div>
      `;
    }).join('');

    wrap.querySelectorAll('[data-nova-obra]').forEach((b) =>
      b.addEventListener('click', () => abrirNovaMedicaoObra(Number(b.dataset.novaObra)))
    );
    wrap.querySelectorAll('[data-ver-meds]').forEach((b) =>
      b.addEventListener('click', async () => {
        const cod = Number(b.dataset.verMeds);
        state.obrasMode = 'historico';
        updateObrasSeg();
        showLoading(true, 'Buscando medições da obra...');
        try {
          const res = await apiFetch(`api/medicoes.php?codproposta=${cod}`);
          state.medicoesHist = res.data || [];
          renderMedicoesHist();
        } catch (err) { showToast(err.message, 'err'); }
        finally { showLoading(false); }
      })
    );
  }

  function renderMedicoesHist() {
    const wrap = $('paneMedicoesHist');
    if (!state.medicoesHist.length) {
      wrap.innerHTML = '<div class="empty-state">Nenhuma medição encontrada.</div>';
      return;
    }
    wrap.innerHTML = state.medicoesHist.map((m) => {
      const fat = String(m.faturada || '').toUpperCase() === 'FATURADA';
      return `
        <div class="item-card" data-edit-med="${m.codigo}" style="cursor:pointer;">
          <div class="item-head">
            <div>
              <div class="item-title">Medição Nº ${esc(m.mednumero ?? m.codigo)} (${esc(m.fatparfinal || 'P')}) • Prop. ${esc(m.propn || m.codproposta)}</div>
              <div class="item-sub">${esc(m.obra || m.cliente)} • ${fmtDate(m.data)}</div>
            </div>
            <span class="badge ${fat ? 'badge-ok' : 'badge-warn'}">${fat ? 'FATURADA' : 'ABERTA'}</span>
          </div>
          <div class="item-metrics">
            <div class="metric-box"><span>Medido</span><strong>${fmtNum(m.quantm2total, 2)} m²</strong></div>
            <div class="metric-box"><span>Acumulado</span><strong>${fmtNum(m.acumtotal, 2)} m²</strong></div>
            <div class="metric-box"><span>Saldo</span><strong>${fmtNum(m.saldototal, 2)} m²</strong></div>
          </div>
        </div>
      `;
    }).join('');
    wrap.querySelectorAll('[data-edit-med]').forEach((el) =>
      el.addEventListener('click', () => abrirMedicaoExistente(Number(el.dataset.editMed)))
    );
  }

  function updateObrasSeg() {
    const isPed = state.obrasMode === 'pedidos';
    $('segObrasPedidos').classList.toggle('active', isPed);
    $('segMedicoesHist').classList.toggle('active', !isPed);
    $('paneObrasPedidos').classList.toggle('hidden', !isPed);
    $('paneMedicoesHist').classList.toggle('hidden', isPed);
  }

  // ======================== ABA 3: PROPOSTAS ===============================
  async function loadPropostas() {
    const q = encodeURIComponent($('txtBuscaPropostas').value.trim());
    showLoading(true, 'Carregando propostas...');
    try {
      const res = await apiFetch(`api/propostas.php?status=${encodeURIComponent(state.propStatus)}&q=${q}`);
      state.propostas = res.data || [];
      renderPropostas();
    } catch (err) {
      showToast(err.message, 'err');
    } finally {
      showLoading(false);
    }
  }

  function renderPropostas() {
    const wrap = $('listaPropostas');
    if (!state.propostas.length) {
      wrap.innerHTML = '<div class="empty-state">Nenhuma proposta encontrada.</div>';
      return;
    }
    wrap.innerHTML = state.propostas.map((p) => {
      const aberta = String(p.fechado || 'NA').toUpperCase() === 'NA';
      return `
        <div class="item-card">
          <div class="item-head">
            <div>
              <div class="item-title">Proposta ${esc(p.propn || p.codigo)} • ${esc(p.cliente)}</div>
              <div class="item-sub">${esc(p.obra || 'Sem endereço da obra')} • ${fmtDate(p.data)}</div>
            </div>
            <span class="badge ${aberta ? 'badge-warn' : 'badge-ok'}">${esc(p.fechado || 'NA')}</span>
          </div>
          <div class="item-metrics">
            <div class="metric-box"><span>m² Proposta</span><strong>${fmtNum(p.total_m2_proposta, 2)} m²</strong></div>
            <div class="metric-box"><span>Medido App</span><strong>${fmtNum(p.medido_app_m2, 2)} m²</strong></div>
            <div class="metric-box"><span>Itens</span><strong>${p.qtd_itens}</strong></div>
          </div>
          <div class="item-actions">
            <button type="button" class="btn btn-accent btn-sm btn-block" data-medir-prop="${p.codigo}">
              📏 ${p.cod_medicao_app ? 'Continuar Medição' : 'Medir Proposta'}
            </button>
            ${p.cod_pedido_obra ? `
              <button type="button" class="btn btn-primary btn-sm" data-medir-obra-from-prop="${p.cod_pedido_obra}">
                Obra #${p.cod_pedido_obra}
              </button>
            ` : ''}
          </div>
        </div>
      `;
    }).join('');

    wrap.querySelectorAll('[data-medir-prop]').forEach((b) =>
      b.addEventListener('click', () => abrirMedicaoProposta(Number(b.dataset.medirProp)))
    );
    wrap.querySelectorAll('[data-medir-obra-from-prop]').forEach((b) =>
      b.addEventListener('click', () => abrirNovaMedicaoObra(Number(b.dataset.medirObraFromProp)))
    );
  }

  // ======================== EDITOR DE MEDIÇÃO ==============================
  async function abrirNovaMedicaoObra(codProposta) {
    showLoading(true, 'Carregando materiais da obra...');
    try {
      const res = await apiFetch(`api/obras.php?codproposta=${codProposta}`);
      const d = res.data;
      state.editor = {
        mode: 'obra',
        codMed: 0,
        codProposta,
        faturada: false,
        cab: d.obra,
        data: new Date().toISOString().slice(0, 10),
        medNumero: d.proximo_med_num || 1,
        tipo: 'P',
        obs: '',
        materiais: d.materiais || [],
        locais: d.locais_sugeridos || [],
        selectedMatIdx: (d.materiais && d.materiais.length) ? 0 : -1,
        detalhes: [],
        resumos: []
      };
      renderEditor();
      openEditorView(`Nova Medição • Prop. ${d.obra.propn || codProposta}`, d.obra.obra || d.obra.cliente);
    } catch (err) {
      showToast(err.message, 'err');
    } finally {
      showLoading(false);
    }
  }

  async function abrirMedicaoExistente(codMed) {
    showLoading(true, 'Carregando medição...');
    try {
      const res = await apiFetch(`api/medicoes.php?id=${codMed}`);
      const d = res.data;
      const m = d.medicao;
      state.editor = {
        mode: 'obra',
        codMed: Number(m.codigo),
        codProposta: Number(m.codproposta),
        faturada: String(m.faturada || '').toUpperCase() === 'FATURADA',
        cab: { propn: m.propn, cliente: m.cliente, obra: m.obra, vendedor: m.vendedor },
        data: (m.data || new Date().toISOString()).slice(0, 10),
        medNumero: m.mednumero || 1,
        tipo: m.fatparfinal || 'P',
        obs: m.obs || '',
        materiais: d.materiais || [],
        locais: d.locais_sugeridos || [],
        selectedMatIdx: (d.materiais && d.materiais.length) ? 0 : -1,
        detalhes: (d.detalhes || []).map((x) => ({
          codproduto: x.codproduto ? Number(x.codproduto) : null,
          nomeproduto: x.nomeproduto || '',
          cor: '',
          faixa: x.faixa || 'N',
          local: x.local || '',
          comp: Number(x.comp || 0),
          altura: Number(x.altura || 0),
          x: Number(x.x || 1),
          totalm2: Number(x.totalm2 || 0),
          obs: x.obs || ''
        })),
        resumos: d.resumos || []
      };
      renderEditor();
      openEditorView(`Medição Nº ${m.mednumero || m.codigo}`, m.obra || m.cliente);
    } catch (err) {
      showToast(err.message, 'err');
    } finally {
      showLoading(false);
    }
  }

  async function abrirMedicaoProposta(codProposta) {
    showLoading(true, 'Carregando proposta...');
    try {
      const res = await apiFetch(`api/propostas.php?id=${codProposta}`);
      const d = res.data;
      const p = d.proposta;
      const m = d.medicao;
      state.editor = {
        mode: 'proposta',
        codMed: m ? Number(m.codigo) : 0,
        codProposta: Number(p.codigo),
        faturada: false,
        cab: { propn: p.propn, cliente: p.cliente, obra: p.obra || p.endereco, vendedor: p.vendedor },
        data: m && m.data ? String(m.data).slice(0, 10) : new Date().toISOString().slice(0, 10),
        medNumero: 1,
        tipo: 'O',
        obs: m ? (m.obs || '') : '',
        materiais: d.materiais || [],
        locais: [],
        selectedMatIdx: (d.materiais && d.materiais.length) ? 0 : -1,
        detalhes: (d.detalhes || []).map((x) => ({
          codproduto: x.codproduto ? Number(x.codproduto) : null,
          nomeproduto: x.nomeproduto || '',
          cor: x.cor || '',
          faixa: x.faixa || 'N',
          local: x.local || '',
          comp: Number(x.comp || 0),
          altura: Number(x.altura || 0),
          x: Number(x.x || 1),
          totalm2: Number(x.totalm2 || 0),
          obs: x.obs || ''
        })),
        resumos: []
      };
      renderEditor();
      openEditorView(`Medir Proposta ${p.propn || p.codigo}`, p.obra || p.cliente);
    } catch (err) {
      showToast(err.message, 'err');
    } finally {
      showLoading(false);
    }
  }

  function renderEditor() {
    const ed = state.editor;
    if (!ed) return;
    const isProp = ed.mode === 'proposta';
    const readonly = ed.faturada;

    $('edModoBadge').textContent = isProp ? 'PROPOSTA (ORÇAMENTO)' : 'OBRA EM ANDAMENTO';
    $('edModoBadge').className = `badge ${isProp ? 'badge-warn' : 'badge-primary'}`;
    $('edFaturadaBadge').textContent = isProp ? 'MEMORIAL DE CAMPO' : (ed.faturada ? 'FATURADA (SOMENTE LEITURA)' : 'NÃO FATURADA');
    $('edFaturadaBadge').className = `badge ${ed.faturada ? 'badge-ok' : 'badge-soft'}`;
    $('edTituloObra').textContent = `Prop. ${ed.cab.propn || ed.codProposta} — ${ed.cab.obra || 'Sem obra'}`;
    $('edSubCliente').textContent = `${ed.cab.cliente || ''}${ed.cab.vendedor ? ` • Vend.: ${ed.cab.vendedor}` : ''}`;

    $('edData').value = ed.data;
    $('edMedNumero').value = ed.medNumero;
    $('edTipo').value = ed.tipo;
    $('edObsGeral').value = ed.obs || '';
    $('wrapEdMedNum').classList.toggle('hidden', isProp);
    $('wrapEdTipo').classList.toggle('hidden', isProp);
    $('btnAddProdExtra').classList.toggle('hidden', !isProp);

    $('edData').disabled = readonly;
    $('edMedNumero').disabled = readonly;
    $('edTipo').disabled = readonly;
    $('edObsGeral').disabled = readonly;
    $('cardFormMedida').classList.toggle('hidden', readonly);

    $('btnSalvarMedicao').classList.toggle('hidden', readonly);
    $('btnSalvarMedicao').textContent = isProp ? 'Salvar Memorial (sem alterar Proposta)' : '✓ Salvar Medição & Atualizar Obra';
    $('btnSalvarEAplicarProp').classList.toggle('hidden', !isProp);
    $('btnExcluirMedicao').classList.toggle('hidden', isProp || readonly || ed.codMed <= 0);

    // Sub-aba inicial: Lançamento
    setEditorSubTab('lanc');
    renderEditorMateriais();
    renderEditorLocais();
    renderEditorDetalhes();
    renderEditorResumos();
    updatePreviaMedida();
  }

  function setEditorSubTab(sub) {
    const isLanc = sub === 'lanc';
    $('edTabLanc').classList.toggle('active', isLanc);
    $('edTabRes').classList.toggle('active', !isLanc);
    $('edPaneLanc').classList.toggle('hidden', !isLanc);
    $('edPaneRes').classList.toggle('hidden', isLanc);
    if (!isLanc) renderEditorResumos();
  }

  function renderEditorMateriais() {
    const ed = state.editor;
    const wrap = $('edMateriaisLista');
    if (!ed.materiais.length) {
      wrap.innerHTML = '<div class="empty-state">Nenhum material vinculado. Clique em "+ Outro Produto" para adicionar.</div>';
      $('edMatInfo').classList.add('hidden');
      return;
    }
    wrap.innerHTML = ed.materiais.map((m, i) => {
      const fx = String(m.faixa || 'N').toUpperCase() === 'S';
      return `
        <div class="mat-opt ${i === ed.selectedMatIdx ? 'selected' : ''}" data-mat-idx="${i}">
          <div class="mat-opt-top">
            <span>${esc(m.material)}</span>
            <span class="badge ${fx ? 'badge-warn' : 'badge-soft'}">${fx ? 'FAIXA (S)' : `${fmtNum(m.metros, 2)} m²`}</span>
          </div>
          <div class="mat-opt-sub">${m.cor ? `Cor: ${esc(m.cor)} • ` : ''}Previsto: ${fmtNum(m.metros, 2)} ${esc(m.unid || 'm²')}</div>
        </div>
      `;
    }).join('');

    wrap.querySelectorAll('[data-mat-idx]').forEach((el) => {
      el.addEventListener('click', () => {
        ed.selectedMatIdx = Number(el.dataset.matIdx);
        renderEditorMateriais();
        updatePreviaMedida();
      });
    });

    const sel = ed.materiais[ed.selectedMatIdx];
    if (sel) {
      const fx = String(sel.faixa || 'N').toUpperCase() === 'S';
      $('edMatInfo').classList.remove('hidden');
      $('edMatInfo').innerHTML = `<strong>Selecionado:</strong> ${esc(sel.material)} ${sel.cor ? `(${esc(sel.cor)})` : ''} • Fórmula: <strong>${fx ? 'Altura × X [Faixa]' : 'Comp × Altura × X'}</strong>`;
      $('edFormulaBadge').textContent = fx ? 'Altura × X (Faixa)' : 'Comp × Alt × X';
    }
  }

  function renderEditorLocais() {
    const ed = state.editor;
    const todos = [...new Set([...(ed.locais || []), ...LOCAIS_PADRAO])].slice(0, 10);
    const wrap = $('edLocaisChips');
    wrap.innerHTML = todos.map((loc) => `<button type="button" class="chip" data-loc="${esc(loc)}">${esc(loc)}</button>`).join('');
    wrap.querySelectorAll('[data-loc]').forEach((b) => {
      b.addEventListener('click', () => {
        $('edLocal').value = b.dataset.loc;
        $('edComp').focus();
      });
    });
  }

  function updatePreviaMedida() {
    const ed = state.editor;
    if (!ed) return;
    const mat = ed.materiais[ed.selectedMatIdx];
    const faixa = mat ? (mat.faixa || 'N') : 'N';
    const comp = parseNum($('edComp').value);
    const alt = parseNum($('edAltura').value);
    const x = parseNum($('edX').value) || 1;
    const tot = calcTotalM2(comp, alt, x, faixa);
    const unid = String(faixa).toUpperCase() === 'S' ? 'M' : 'm²';
    $('edPreviaM2').textContent = `${fmtNum(tot, 4)} ${unid}`;
  }

  function lancarItemMedida() {
    const ed = state.editor;
    if (!ed || ed.faturada) return;
    const mat = ed.materiais[ed.selectedMatIdx];
    if (!mat) {
      showToast('Selecione um material antes de lançar.', 'err');
      return;
    }
    const local = $('edLocal').value.trim();
    if (!local) {
      showToast('Informe o Local Medido (ex.: Fachada frontal).', 'err');
      $('edLocal').focus();
      return;
    }
    const comp = parseNum($('edComp').value);
    const altura = parseNum($('edAltura').value);
    const x = parseNum($('edX').value) || 1;
    const faixa = String(mat.faixa || 'N').toUpperCase() === 'S' ? 'S' : 'N';
    const totalm2 = calcTotalM2(comp, altura, x, faixa);

    if (totalm2 === 0) {
      showToast('Informe as dimensões (Comp / Altura) para calcular a área.', 'err');
      return;
    }

    ed.detalhes.push({
      codproduto: mat.codprod ? Number(mat.codprod) : null,
      nomeproduto: mat.material || '',
      cor: mat.cor || '',
      faixa,
      local,
      comp,
      altura,
      x,
      totalm2,
      obs: $('edObsItem').value.trim()
    });

    if (!ed.locais.includes(local)) {
      ed.locais.unshift(local);
      renderEditorLocais();
    }

    $('edComp').value = '0';
    $('edAltura').value = '0';
    $('edX').value = '1';
    $('edObsItem').value = '';
    updatePreviaMedida();
    renderEditorDetalhes();
    renderEditorResumos();
    showToast(`Lançado: ${fmtNum(totalm2, 4)} m² em ${local}`, 'ok');
  }

  function renderEditorDetalhes() {
    const ed = state.editor;
    const total = ed.detalhes.reduce((acc, d) => acc + Number(d.totalm2 || 0), 0);
    $('edCountLanc').textContent = ed.detalhes.length;
    $('edTotalGeralM2').textContent = `${fmtNum(total, 4)} m²`;

    const wrap = $('edListaDetalhes');
    if (!ed.detalhes.length) {
      wrap.innerHTML = '<div class="empty-state">Nenhum lançamento ainda. Preencha o Local e as medidas acima e toque em "+ Lançar Medição".</div>';
      return;
    }

    wrap.innerHTML = ed.detalhes.map((d, idx) => {
      const fx = String(d.faixa || 'N').toUpperCase() === 'S';
      const neg = Number(d.totalm2) < 0;
      const formula = fx
        ? `Faixa (S): Alt ${fmtNum(d.altura, 2)} × X ${fmtNum(d.x, 2)}`
        : `Normal (N): ${fmtNum(d.comp, 2)} × ${fmtNum(d.altura, 2)} × ${fmtNum(d.x, 2)}`;
      return `
        <div class="det-row ${neg ? 'neg' : ''}">
          <div class="det-main">
            <div class="det-title">${esc(d.local || '(Sem local)')} • ${esc(d.nomeproduto)}</div>
            <div class="det-formula">${formula}</div>
            ${d.obs ? `<div class="det-obs">Obs: ${esc(d.obs)}</div>` : ''}
          </div>
          <div class="det-right">
            <div class="det-m2">${fmtNum(d.totalm2, 3)} ${fx ? 'M' : 'm²'}</div>
            ${!ed.faturada ? `<button type="button" class="link-btn" style="color:#B91C1C;" data-del-det="${idx}">Remover</button>` : ''}
          </div>
        </div>
      `;
    }).join('');

    wrap.querySelectorAll('[data-del-det]').forEach((b) => {
      b.addEventListener('click', () => {
        ed.detalhes.splice(Number(b.dataset.delDet), 1);
        renderEditorDetalhes();
        renderEditorResumos();
      });
    });
  }

  function renderEditorResumos() {
    const ed = state.editor;
    const wrap = $('edListaResumos');
    const grupos = new Map();
    ed.detalhes.forEach((d) => {
      const key = `${d.codproduto || 0}|${d.nomeproduto}`;
      if (!grupos.has(key)) {
        const mat = ed.materiais.find((m) => Number(m.codprod || 0) === Number(d.codproduto || 0));
        grupos.set(key, {
          nome: d.nomeproduto,
          uni: String(d.faixa).toUpperCase() === 'S' ? 'M' : 'm²',
          medido: 0,
          previsao: mat ? Number(mat.metros || 0) : 0
        });
      }
      grupos.get(key).medido += Number(d.totalm2 || 0);
    });

    const arr = Array.from(grupos.values());
    if (!arr.length) {
      wrap.innerHTML = '<div class="empty-state">Lance áreas medidas na aba "Lançamento" para ver o resumo agrupado por material.</div>';
      return;
    }

    wrap.innerHTML = arr.map((r) => {
      const saldo = r.medido - r.previsao;
      const pct = r.previsao > 0 ? (r.medido * 100) / r.previsao : 0;
      return `
        <div class="item-card">
          <div class="item-title">${esc(r.nome)}</div>
          <div class="item-metrics">
            <div class="metric-box"><span>Medido Agora</span><strong>${fmtNum(r.medido, 3)} ${esc(r.uni)}</strong></div>
            <div class="metric-box"><span>Previsto</span><strong>${fmtNum(r.previsao, 2)} ${esc(r.uni)}</strong></div>
            <div class="metric-box"><span>Diferença</span><strong style="color:${saldo > 0 ? '#B91C1C' : '#15803D'}">${fmtNum(saldo, 2)} (${fmtNum(pct, 0)}%)</strong></div>
          </div>
        </div>
      `;
    }).join('');
  }

  async function salvarEditor(aplicarNaProposta = false) {
    const ed = state.editor;
    if (!ed || ed.faturada) return;
    if (!ed.detalhes.length) {
      showToast('Lance ao menos uma medição antes de salvar.', 'err');
      return;
    }

    if (aplicarNaProposta && !confirm('Confirmar gravação do memorial e atualização das metragens (m²) diretamente na Proposta?')) {
      return;
    }

    showLoading(true, 'Salvando no banco MySQL...');
    try {
      if (ed.mode === 'obra') {
        const payload = {
          codigo: ed.codMed,
          codproposta: ed.codProposta,
          data: $('edData').value || ed.data,
          mednumero: Number($('edMedNumero').value || ed.medNumero || 0),
          fatparfinal: $('edTipo').value || 'P',
          obs: $('edObsGeral').value.trim(),
          detalhes: ed.detalhes
        };
        const res = await apiFetch('api/medicoes.php', { method: 'POST', body: payload });
        showToast(res.message || 'Medição salva!', 'ok');
        closeEditor();
      } else {
        const payload = {
          codmed: ed.codMed,
          codproposta: ed.codProposta,
          data: $('edData').value || ed.data,
          obs: $('edObsGeral').value.trim(),
          aplicar_na_proposta: aplicarNaProposta,
          detalhes: ed.detalhes
        };
        const res = await apiFetch('api/propostas.php', { method: 'POST', body: payload });
        showToast(res.message || 'Medição da proposta salva!', 'ok');
        closeEditor();
      }
    } catch (err) {
      showToast(err.message, 'err');
    } finally {
      showLoading(false);
    }
  }

  async function excluirEditor() {
    const ed = state.editor;
    if (!ed || ed.mode !== 'obra' || ed.codMed <= 0) return;
    if (!confirm(`Excluir definitivamente a Medição Nº ${ed.medNumero}?`)) return;
    showLoading(true, 'Excluindo medição...');
    try {
      await apiFetch(`api/medicoes.php?id=${ed.codMed}`, { method: 'DELETE' });
      showToast('Medição excluída.', 'ok');
      closeEditor();
    } catch (err) {
      showToast(err.message, 'err');
    } finally {
      showLoading(false);
    }
  }

  // ======================== MODAL PRODUTO EXTRA ============================
  async function buscarProdutosModal() {
    const q = encodeURIComponent($('txtBuscaProdModal').value.trim());
    const wrap = $('listaProdModal');
    wrap.innerHTML = '<div class="empty-state">Buscando...</div>';
    try {
      const endpoint = state.modalProdTarget === 'cliente'
        ? `api/cliente_obras.php?action=catalogo&q=${q}`
        : `api/produtos.php?q=${q}`;
      const res = await apiFetch(endpoint);
      const list = res.data || [];
      if (!list.length) {
        wrap.innerHTML = '<div class="empty-state">Nenhum produto encontrado.</div>';
        return;
      }
      wrap.innerHTML = list.map((p, i) => `
        <div class="mat-opt" data-pick-prod="${i}">
          <div class="mat-opt-top">
            <span>${esc(p.material)}</span>
            <span class="badge ${String(p.faixa).toUpperCase() === 'S' ? 'badge-warn' : 'badge-soft'}">${String(p.faixa).toUpperCase() === 'S' ? 'FAIXA' : 'm²'}</span>
          </div>
          <div class="mat-opt-sub">${p.cor ? `Cor: ${esc(p.cor)}` : 'Revestimento Tecnocril'}${state.modalProdTarget === 'equipe' && p.preco ? ` • R$ ${fmtNum(p.preco, 2)}` : ''}</div>
        </div>
      `).join('');

      wrap.querySelectorAll('[data-pick-prod]').forEach((el) => {
        el.addEventListener('click', () => {
          const p = list[Number(el.dataset.pickProd)];
          if (state.modalProdTarget === 'cliente') {
            if (state.cliEditor) {
              state.cliEditor.selectedProd = p;
              renderCliMatAtual();
              updateCliPrevia();
            }
            $('modalProduto').classList.add('hidden');
            return;
          }
          const ed = state.editor;
          if (!ed) return;
          const idxExist = ed.materiais.findIndex((m) => Number(m.codprod) === Number(p.codprod));
          if (idxExist >= 0) {
            ed.selectedMatIdx = idxExist;
          } else {
            ed.materiais.push({
              codprod: Number(p.codprod),
              material: p.material,
              cor: p.cor || '',
              metros: 0,
              unid: String(p.faixa).toUpperCase() === 'S' ? 'M' : 'm²',
              faixa: p.faixa || 'N',
              preco: Number(p.preco || 0)
            });
            ed.selectedMatIdx = ed.materiais.length - 1;
          }
          $('modalProduto').classList.add('hidden');
          renderEditorMateriais();
          updatePreviaMedida();
        });
      });
    } catch (err) {
      wrap.innerHTML = `<div class="empty-state">${esc(err.message)}</div>`;
    }
  }

  // ======================== PORTAL DO CLIENTE FINAL (PLAY STORE) ===========
  async function loadCliObras() {
    $('cliBannerNome').textContent = `Olá, ${state.user?.nome || 'Cliente'}!`;
    showLoading(true, 'Carregando suas obras...');
    try {
      const res = await apiFetch('api/cliente_obras.php');
      state.cliObras = res.data || [];
      renderCliObras();
    } catch (err) {
      showToast(err.message, 'err');
    } finally {
      showLoading(false);
    }
  }

  function renderCliObras() {
    const wrap = $('listaCliObras');
    if (!state.cliObras.length) {
      wrap.innerHTML = '<div class="empty-state">Você ainda não cadastrou nenhuma obra.<br/>Toque no botão verde acima para cadastrar sua obra, medir as paredes e solicitar orçamento!</div>';
      return;
    }
    const statusMap = {
      RASCUNHO: ['Rascunho', 'badge-soft'],
      ENVIADA: ['Enviada à Tecnocril', 'badge-warn'],
      ORCADA: ['Orçamento Calculado', 'badge-primary'],
      PROPOSTA_GERADA: ['Proposta Gerada', 'badge-ok']
    };
    wrap.innerHTML = state.cliObras.map((o) => {
      const st = statusMap[String(o.status || 'RASCUNHO').toUpperCase()] || [o.status, 'badge-soft'];
      return `
        <div class="item-card" data-abrir-cli-obra="${o.codigo}" style="cursor:pointer;">
          <div class="item-head">
            <div>
              <div class="item-title">${esc(o.titulo_obra)}</div>
              <div class="item-sub">${esc(o.tipo_imovel)} • ${esc(o.endereco || o.cidade || 'Sem endereço')}</div>
            </div>
            <span class="badge ${st[1]}">${esc(st[0])}</span>
          </div>
          <div class="item-metrics">
            <div class="metric-box"><span>Área Medida</span><strong>${fmtNum(o.total_m2, 2)} m²</strong></div>
            <div class="metric-box"><span>Paredes/Locais</span><strong>${o.qtd_lancamentos || 0}</strong></div>
            <div class="metric-box"><span>Proposta</span><strong>${esc(o.propn_gerada || 'Aguardando')}</strong></div>
          </div>
        </div>
      `;
    }).join('');
    wrap.querySelectorAll('[data-abrir-cli-obra]').forEach((el) =>
      el.addEventListener('click', () => abrirCliObra(Number(el.dataset.abrirCliObra)))
    );
  }

  async function loadCliCatalogo() {
    const q = encodeURIComponent($('txtBuscaCatalogo').value.trim());
    showLoading(true, 'Carregando produtos Tecnocril...');
    try {
      const res = await apiFetch(`api/cliente_obras.php?action=catalogo&q=${q}`);
      state.cliCatalogo = res.data || [];
      const wrap = $('listaCliCatalogo');
      if (!state.cliCatalogo.length) {
        wrap.innerHTML = '<div class="empty-state">Nenhum produto encontrado.</div>';
        return;
      }
      wrap.innerHTML = state.cliCatalogo.map((p) => `
        <div class="item-card">
          <div class="item-head">
            <div>
              <div class="item-title">${esc(p.material)}</div>
              <div class="item-sub">${p.cor ? `Cor ref.: ${esc(p.cor)}` : 'Revestimento / Tinta Tecnocril'} ${p.cartela ? `• ${esc(p.cartela)}` : ''}</div>
            </div>
            <span class="badge ${String(p.faixa).toUpperCase() === 'S' ? 'badge-warn' : 'badge-primary'}">${String(p.faixa).toUpperCase() === 'S' ? 'Faixa (M)' : 'Área (m²)'}</span>
          </div>
        </div>
      `).join('');
    } catch (err) {
      showToast(err.message, 'err');
    } finally {
      showLoading(false);
    }
  }

  function novaCliObra() {
    state.cliEditor = {
      codigo: 0,
      status: 'RASCUNHO',
      titulo_obra: '',
      tipo_imovel: 'Residencial',
      cep: '',
      endereco: '',
      cidade: state.user?.cidade || '',
      uf: state.user?.uf || '',
      obs: '',
      selectedProd: null,
      detalhes: []
    };
    abrirViewCliEditor('Nova Obra & Medição', 'Cadastre e meça sua obra');
  }

  async function abrirCliObra(codigo) {
    showLoading(true, 'Abrindo sua obra...');
    try {
      const res = await apiFetch(`api/cliente_obras.php?id=${codigo}`);
      const o = res.data.obra;
      state.cliEditor = {
        codigo: Number(o.codigo),
        status: String(o.status || 'RASCUNHO').toUpperCase(),
        titulo_obra: o.titulo_obra || '',
        tipo_imovel: o.tipo_imovel || 'Residencial',
        cep: o.cep || '',
        endereco: o.endereco || '',
        cidade: o.cidade || '',
        uf: o.uf || '',
        obs: o.obs || '',
        propn_gerada: o.propn_gerada || '',
        selectedProd: null,
        detalhes: (res.data.detalhes || []).map((d) => ({
          codproduto: d.codproduto ? Number(d.codproduto) : null,
          nomeproduto: d.nomeproduto || '',
          cor: d.cor || '',
          faixa: d.faixa || 'N',
          local: d.local || '',
          comp: Number(d.comp || 0),
          altura: Number(d.altura || 0),
          x: Number(d.x || 1),
          totalm2: Number(d.totalm2 || 0),
          obs: d.obs || ''
        }))
      };
      abrirViewCliEditor(o.titulo_obra || `Obra #${o.codigo}`, o.propn_gerada ? `Proposta ${o.propn_gerada}` : o.status);
    } catch (err) {
      showToast(err.message, 'err');
    } finally {
      showLoading(false);
    }
  }

  function abrirViewCliEditor(title, sub) {
    ['tabDashboard', 'tabObras', 'tabPropostas', 'tabPerfil', 'viewEditorMedicao', 'tabCliObras', 'tabCliCatalogo'].forEach((id) => $(id).classList.add('hidden'));
    $('viewCliEditor').classList.remove('hidden');
    $('btnBack').classList.remove('hidden');
    $('bottomNav').classList.add('hidden');
    $('bottomNavCliente').classList.add('hidden');
    $('topbarTitle').textContent = title;
    $('topbarSub').textContent = sub;

    const ed = state.cliEditor;
    const locked = ed.status === 'PROPOSTA_GERADA';
    $('cliEdStatusBadge').textContent = ed.propn_gerada ? `PROPOSTA ${ed.propn_gerada}` : ed.status;
    $('cliEdTitulo').value = ed.titulo_obra;
    $('cliEdTipo').value = ed.tipo_imovel;
    $('cliEdCep').value = ed.cep;
    $('cliEdEnd').value = ed.endereco;
    $('cliEdCidade').value = ed.cidade;
    $('cliEdUf').value = ed.uf;
    $('cliEdObs').value = ed.obs;

    ['cliEdTitulo', 'cliEdTipo', 'cliEdCep', 'cliEdEnd', 'cliEdCidade', 'cliEdUf', 'cliEdObs'].forEach((id) => $(id).disabled = locked);
    $('cliCardLancar').classList.toggle('hidden', locked);
    $('btnCliEnviarTecnocril').classList.toggle('hidden', locked);
    $('btnCliSalvarRascunho').classList.toggle('hidden', locked);
    $('btnCliExcluirObra').classList.toggle('hidden', locked || ed.codigo <= 0);

    $('cliLocaisChips').innerHTML = LOCAIS_PADRAO.map((l) => `<button type="button" class="chip" data-cloc="${esc(l)}">${esc(l)}</button>`).join('');
    $('cliLocaisChips').querySelectorAll('[data-cloc]').forEach((b) =>
      b.addEventListener('click', () => { $('cliEdLocal').value = b.dataset.cloc; $('cliEdComp').focus(); })
    );

    renderCliMatAtual();
    renderCliDetalhes();
    updateCliPrevia();
    window.scrollTo({ top: 0, behavior: 'instant' });
  }

  function renderCliMatAtual() {
    const p = state.cliEditor?.selectedProd;
    const box = $('cliMatAtualBox');
    if (!p) {
      box.innerHTML = 'Toque em <strong>🎨 Escolher Produto</strong> para selecionar a tinta/revestimento Tecnocril.';
      return;
    }
    const fx = String(p.faixa || 'N').toUpperCase() === 'S';
    box.innerHTML = `<strong>Produto:</strong> ${esc(p.material)} ${p.cor ? `(${esc(p.cor)})` : ''} • <strong>${fx ? 'Faixa (Altura × X)' : 'Comp × Altura × X'}</strong>`;
  }

  function updateCliPrevia() {
    const p = state.cliEditor?.selectedProd;
    const fx = p ? (p.faixa || 'N') : 'N';
    const tot = calcTotalM2(parseNum($('cliEdComp').value), parseNum($('cliEdAlt').value), parseNum($('cliEdX').value) || 1, fx);
    $('cliEdPrevia').textContent = `${fmtNum(tot, 4)} ${String(fx).toUpperCase() === 'S' ? 'M' : 'm²'}`;
  }

  function lancarCliDetalhe() {
    const ed = state.cliEditor;
    if (!ed) return;
    if (!ed.selectedProd) {
      showToast('Escolha primeiro o produto/revestimento Tecnocril.', 'err');
      return;
    }
    const local = $('cliEdLocal').value.trim();
    if (!local) {
      showToast('Informe o Local Medido (ex.: Fachada frontal).', 'err');
      $('cliEdLocal').focus();
      return;
    }
    const comp = parseNum($('cliEdComp').value);
    const alt = parseNum($('cliEdAlt').value);
    const x = parseNum($('cliEdX').value) || 1;
    const fx = String(ed.selectedProd.faixa || 'N').toUpperCase() === 'S' ? 'S' : 'N';
    const tot = calcTotalM2(comp, alt, x, fx);
    if (tot === 0) {
      showToast('Informe Comprimento e Altura para calcular a área.', 'err');
      return;
    }
    ed.detalhes.push({
      codproduto: Number(ed.selectedProd.codprod),
      nomeproduto: ed.selectedProd.material,
      cor: ed.selectedProd.cor || '',
      faixa: fx,
      local,
      comp,
      altura: alt,
      x,
      totalm2: tot,
      obs: $('cliEdObsItem').value.trim()
    });
    $('cliEdComp').value = '0';
    $('cliEdAlt').value = '0';
    $('cliEdX').value = '1';
    $('cliEdObsItem').value = '';
    updateCliPrevia();
    renderCliDetalhes();
    showToast(`Adicionado: ${fmtNum(tot, 3)} m² (${local})`, 'ok');
  }

  function renderCliDetalhes() {
    const ed = state.cliEditor;
    const total = ed.detalhes.reduce((acc, d) => acc + Number(d.totalm2 || 0), 0);
    $('cliCountDets').textContent = ed.detalhes.length;
    $('cliTotalM2').textContent = `${fmtNum(total, 4)} m²`;
    const locked = ed.status === 'PROPOSTA_GERADA';
    const wrap = $('cliListaDets');
    if (!ed.detalhes.length) {
      wrap.innerHTML = '<div class="empty-state">Nenhuma medida adicionada ainda.</div>';
      return;
    }
    wrap.innerHTML = ed.detalhes.map((d, idx) => {
      const fx = String(d.faixa || 'N').toUpperCase() === 'S';
      const neg = Number(d.totalm2) < 0;
      const formula = fx ? `Faixa: Alt ${fmtNum(d.altura, 2)} × ${fmtNum(d.x, 2)}` : `${fmtNum(d.comp, 2)} × ${fmtNum(d.altura, 2)} × ${fmtNum(d.x, 2)}`;
      return `
        <div class="det-row ${neg ? 'neg' : ''}">
          <div class="det-main">
            <div class="det-title">${esc(d.local)} • ${esc(d.nomeproduto)}</div>
            <div class="det-formula">${formula}</div>
            ${d.obs ? `<div class="det-obs">Obs: ${esc(d.obs)}</div>` : ''}
          </div>
          <div class="det-right">
            <div class="det-m2">${fmtNum(d.totalm2, 3)} ${fx ? 'M' : 'm²'}</div>
            ${!locked ? `<button type="button" class="link-btn" style="color:#B91C1C;" data-del-cdet="${idx}">Remover</button>` : ''}
          </div>
        </div>
      `;
    }).join('');
    wrap.querySelectorAll('[data-del-cdet]').forEach((b) =>
      b.addEventListener('click', () => {
        ed.detalhes.splice(Number(b.dataset.delCdet), 1);
        renderCliDetalhes();
      })
    );
  }

  async function salvarCliObra(enviarTecnocril) {
    const ed = state.cliEditor;
    if (!ed) return;
    const titulo = $('cliEdTitulo').value.trim();
    if (!titulo) {
      showToast('Informe o Nome da sua Obra.', 'err');
      $('cliEdTitulo').focus();
      return;
    }
    if (enviarTecnocril && !ed.detalhes.length) {
      showToast('Adicione pelo menos uma medida antes de enviar à Tecnocril.', 'err');
      return;
    }
    if (enviarTecnocril && !confirm('Enviar sua obra e medições para a equipe técnica da Tecnocril calcular o orçamento?')) {
      return;
    }
    showLoading(true, enviarTecnocril ? 'Enviando para a Tecnocril...' : 'Salvando rascunho...');
    try {
      const payload = {
        codigo: ed.codigo,
        titulo_obra: titulo,
        tipo_imovel: $('cliEdTipo').value,
        cep: $('cliEdCep').value.trim(),
        endereco: $('cliEdEnd').value.trim(),
        cidade: $('cliEdCidade').value.trim(),
        uf: $('cliEdUf').value.trim(),
        obs: $('cliEdObs').value.trim(),
        enviar_tecnocril: enviarTecnocril,
        detalhes: ed.detalhes
      };
      const res = await apiFetch('api/cliente_obras.php', { method: 'POST', body: payload });
      showToast(res.message || 'Obra salva!', 'ok');
      switchTab('cli_obras');
    } catch (err) {
      showToast(err.message, 'err');
    } finally {
      showLoading(false);
    }
  }

  async function excluirCliObra() {
    const ed = state.cliEditor;
    if (!ed || ed.codigo <= 0) return;
    if (!confirm(`Excluir a obra "${ed.titulo_obra}"?`)) return;
    showLoading(true, 'Excluindo...');
    try {
      await apiFetch(`api/cliente_obras.php?id=${ed.codigo}`, { method: 'DELETE' });
      showToast('Obra excluída.', 'ok');
      switchTab('cli_obras');
    } catch (err) {
      showToast(err.message, 'err');
    } finally {
      showLoading(false);
    }
  }

  // ======================== ABA 4: PERFIL ==================================
  function renderPerfil() {
    const u = state.user;
    if (!u) return;
    if (isClienteMode()) {
      $('perfilAvatar').textContent = (u.nome || 'C').slice(0, 1).toUpperCase();
      $('perfilNome').textContent = u.nome || 'Cliente';
      $('perfilNivel').textContent = `${u.email || ''}${u.telefone ? ` • ${u.telefone}` : ''}`;
      $('perfilPerms').innerHTML = '<span class="badge badge-ok">✓ Conta Cliente Play Store</span><span class="badge badge-primary">Auto-Medição de Obras</span>';
    } else {
      $('perfilAvatar').textContent = (u.login || 'U').slice(0, 1).toUpperCase();
      $('perfilNome').textContent = u.login;
      $('perfilNivel').textContent = u.perfil || 'Usuário';
      const perms = [];
      if (u.is_master) perms.push('Acesso Total (Master)');
      if (u.permissoes?.proposta) perms.push('✓ Comercial / Propostas');
      if (u.permissoes?.consumo) perms.push('✓ Consumo / Medições');
      if (u.permissoes?.produtividade) perms.push('✓ Fechamento de Obra');
      $('perfilPerms').innerHTML = perms.map((p) => `<span class="badge badge-ok">${esc(p)}</span>`).join('');
    }
    updateServerLabels();
  }

  // ======================== BIND DE EVENTOS ================================
  function bindEvents() {
    // Alternador de Login: Sou Cliente vs Equipe Tecnocril
    $('segLoginCliente').addEventListener('click', () => {
      $('segLoginCliente').classList.add('active');
      $('segLoginEquipe').classList.remove('active');
      $('boxLoginCliente').classList.remove('hidden');
      $('formLogin').classList.add('hidden');
    });
    $('segLoginEquipe').addEventListener('click', () => {
      $('segLoginEquipe').classList.add('active');
      $('segLoginCliente').classList.remove('active');
      $('boxLoginCliente').classList.add('hidden');
      $('formLogin').classList.remove('hidden');
    });
    $('btnIrCadastroCli').addEventListener('click', () => {
      $('formClienteLogin').classList.add('hidden');
      $('formClienteReg').classList.remove('hidden');
    });
    $('btnVoltarLoginCli').addEventListener('click', () => {
      $('formClienteReg').classList.add('hidden');
      $('formClienteLogin').classList.remove('hidden');
    });

    $('formClienteLogin').addEventListener('submit', handleClienteLogin);
    $('formClienteReg').addEventListener('submit', handleClienteRegister);
    $('formLogin').addEventListener('submit', handleLogin);
    $('btnToggleServerLogin').addEventListener('click', () => $('boxServerLogin').classList.toggle('hidden'));

    document.querySelectorAll('[data-preset]').forEach((b) =>
      b.addEventListener('click', () => { $('inpApiUrlLogin').value = b.dataset.preset; })
    );
    document.querySelectorAll('[data-preset-perfil]').forEach((b) =>
      b.addEventListener('click', () => { $('inpApiUrlPerfil').value = b.dataset.presetPerfil; })
    );

    $('btnSalvarServerLogin').addEventListener('click', () => {
      localStorage.setItem(STORAGE_API, normalizeApiBase($('inpApiUrlLogin').value));
      updateServerLabels();
      $('boxServerLogin').classList.add('hidden');
      showToast('URL do servidor salva!', 'ok');
    });

    $('btnSalvarServerPerfil').addEventListener('click', () => {
      localStorage.setItem(STORAGE_API, normalizeApiBase($('inpApiUrlPerfil').value));
      updateServerLabels();
      showToast('Servidor atualizado!', 'ok');
      if (isClienteMode()) loadCliObras();
      else loadDashboard();
    });

    document.querySelectorAll('#bottomNav .nav-item').forEach((btn) =>
      btn.addEventListener('click', () => switchTab(btn.dataset.tab))
    );
    document.querySelectorAll('#bottomNavCliente .nav-item').forEach((btn) =>
      btn.addEventListener('click', () => switchTab(btn.dataset.ctab))
    );

    $('btnBack').addEventListener('click', closeEditor);
    $('btnRefresh').addEventListener('click', () => {
      if (state.cliEditor && state.cliEditor.codigo > 0) abrirCliObra(state.cliEditor.codigo);
      else if (state.editor) {
        if (state.editor.mode === 'proposta') abrirMedicaoProposta(state.editor.codProposta);
        else if (state.editor.codMed > 0) abrirMedicaoExistente(state.editor.codMed);
        else abrirNovaMedicaoObra(state.editor.codProposta);
      } else if (state.activeTab === 'dashboard') loadDashboard();
      else if (state.activeTab === 'obras') loadObrasTab();
      else if (state.activeTab === 'propostas') loadPropostas();
      else if (state.activeTab === 'cli_obras') loadCliObras();
      else if (state.activeTab === 'cli_catalogo') loadCliCatalogo();
    });

    // Portal Cliente Final
    $('btnCliNovaObra').addEventListener('click', novaCliObra);
    $('btnBuscarCatalogo').addEventListener('click', loadCliCatalogo);
    $('txtBuscaCatalogo').addEventListener('keydown', (e) => { if (e.key === 'Enter') loadCliCatalogo(); });
    $('btnCliEscolherProd').addEventListener('click', () => {
      state.modalProdTarget = 'cliente';
      $('modalProduto').classList.remove('hidden');
      $('txtBuscaProdModal').value = '';
      buscarProdutosModal();
    });
    ['cliEdComp', 'cliEdAlt', 'cliEdX'].forEach((id) => $(id).addEventListener('input', updateCliPrevia));
    $('btnCliDesconto').addEventListener('click', () => {
      const fx = state.cliEditor?.selectedProd && String(state.cliEditor.selectedProd.faixa || 'N').toUpperCase() === 'S';
      const target = fx ? $('cliEdAlt') : $('cliEdComp');
      const v = parseNum(target.value);
      target.value = String(v === 0 ? '-' : (-v));
      updateCliPrevia();
    });
    $('btnCliLancar').addEventListener('click', lancarCliDetalhe);
    $('btnCliSalvarRascunho').addEventListener('click', () => salvarCliObra(false));
    $('btnCliEnviarTecnocril').addEventListener('click', () => salvarCliObra(true));
    $('btnCliExcluirObra').addEventListener('click', excluirCliObra);
    $('cliEdCep').addEventListener('blur', async () => {
      const cep = $('cliEdCep').value.replace(/\D/g, '');
      if (cep.length !== 8) return;
      try {
        const r = await fetch(`https://viacep.com.br/ws/${cep}/json/`);
        const j = await r.json();
        if (!j.erro) {
          if (j.logradouro) $('cliEdEnd').value = `${j.logradouro}${j.bairro ? ' - ' + j.bairro : ''}`;
          if (j.localidade) $('cliEdCidade').value = j.localidade;
          if (j.uf) $('cliEdUf').value = j.uf;
        }
      } catch { }
    });

    $('btnQuickMedirObra').addEventListener('click', () => { state.obrasMode = 'pedidos'; updateObrasSeg(); switchTab('obras'); });
    $('btnQuickMedirProp').addEventListener('click', () => switchTab('propostas'));

    $('dashStatusChips').querySelectorAll('.chip').forEach((c) =>
      c.addEventListener('click', () => {
        state.dashStatus = c.dataset.status;
        $('dashStatusChips').querySelectorAll('.chip').forEach((x) => x.classList.toggle('active', x === c));
        loadDashboard();
      })
    );

    let dashTimer = null;
    $('txtBuscaDash').addEventListener('input', () => {
      clearTimeout(dashTimer);
      dashTimer = setTimeout(loadDashboard, 400);
    });

    $('segObrasPedidos').addEventListener('click', () => { state.obrasMode = 'pedidos'; updateObrasSeg(); loadObrasTab(); });
    $('segMedicoesHist').addEventListener('click', () => { state.obrasMode = 'historico'; updateObrasSeg(); loadObrasTab(); });
    $('btnBuscarObras').addEventListener('click', loadObrasTab);
    $('txtBuscaObras').addEventListener('keydown', (e) => { if (e.key === 'Enter') loadObrasTab(); });

    $('propStatusChips').querySelectorAll('.chip').forEach((c) =>
      c.addEventListener('click', () => {
        state.propStatus = c.dataset.pstatus;
        $('propStatusChips').querySelectorAll('.chip').forEach((x) => x.classList.toggle('active', x === c));
        loadPropostas();
      })
    );
    $('btnBuscarPropostas').addEventListener('click', loadPropostas);
    $('txtBuscaPropostas').addEventListener('keydown', (e) => { if (e.key === 'Enter') loadPropostas(); });

    // Editor
    $('edTabLanc').addEventListener('click', () => setEditorSubTab('lanc'));
    $('edTabRes').addEventListener('click', () => setEditorSubTab('res'));
    ['edComp', 'edAltura', 'edX'].forEach((id) => $(id).addEventListener('input', updatePreviaMedida));
    $('btnToggleDesconto').addEventListener('click', () => {
      const ed = state.editor;
      const mat = ed && ed.materiais[ed.selectedMatIdx];
      const ehFaixa = mat && String(mat.faixa || 'N').toUpperCase() === 'S';
      const target = ehFaixa ? $('edAltura') : $('edComp');
      const v = parseNum(target.value);
      target.value = String(v === 0 ? '-' : (-v));
      updatePreviaMedida();
    });
    $('btnLancarItem').addEventListener('click', lancarItemMedida);
    $('btnSalvarMedicao').addEventListener('click', () => salvarEditor(false));
    $('btnSalvarEAplicarProp').addEventListener('click', () => salvarEditor(true));
    $('btnExcluirMedicao').addEventListener('click', excluirEditor);

    $('btnAddProdExtra').addEventListener('click', () => {
      state.modalProdTarget = 'equipe';
      $('modalProduto').classList.remove('hidden');
      $('txtBuscaProdModal').value = '';
      buscarProdutosModal();
    });
    $('btnFecharModalProd').addEventListener('click', () => $('modalProduto').classList.add('hidden'));
    $('btnBuscarProdModal').addEventListener('click', buscarProdutosModal);
    $('txtBuscaProdModal').addEventListener('keydown', (e) => { if (e.key === 'Enter') buscarProdutosModal(); });

    $('btnSair').addEventListener('click', () => {
      if (confirm('Deseja realmente sair do aplicativo?')) doLogout(true);
    });
  }

  // ======================== BOOTSTRAP ======================================
  function init() {
    bindEvents();
    updateServerLabels();

    if ('serviceWorker' in navigator && location.protocol.startsWith('http')) {
      navigator.serviceWorker.register('sw.js').catch(() => {});
    }

    if (state.token && state.user) {
      enterApp();
    }
  }

  document.addEventListener('DOMContentLoaded', init);
})();
