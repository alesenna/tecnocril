<?php
/**
 * Dashboard Gerencial Online — Tecnocril Indústria e Comércio de Tintas
 * Diretoria & Gerência Financeira • Responsivo Mobile-First • Compatível com KingHost (/dashboard)
 */

declare(strict_types=1);

require_once __DIR__ . '/app/bootstrap.php';

if (!Auth::check()) {
    header('Location: login.php');
    exit;
}

$user = Auth::user();
$csrf = csrf_token();
$siteUrl = (string)($config['app']['site_url'] ?? '../');
$basePath = app_base_path();
$avatarInitials = function_exists('mb_strtoupper')
    ? mb_strtoupper(mb_substr((string)$user['nome'], 0, 2, 'UTF-8'), 'UTF-8')
    : strtoupper(substr((string)$user['nome'], 0, 2));

$hoje = new DateTimeImmutable('today');
$mesIni = $hoje->modify('first day of this month')->format('Y-m-d');
$mesFim = $hoje->modify('last day of this month')->format('Y-m-d');
$mesIniBr = $hoje->modify('first day of this month')->format('d/m/Y');
$mesFimBr = $hoje->modify('last day of this month')->format('d/m/Y');

$tabs = [];
if (Auth::canAny(['financeiro', 'creceber', 'cpagar', 'produtividade', 'consumo', 'proposta'])) {
    $tabs[] = ['id' => 'executivo', 'label' => 'Visão Executiva', 'short' => 'Executivo', 'subtitle' => 'KPIs consolidados, faturamento, caixa e obras'];
}
if (Auth::canAny(['financeiro', 'creceber', 'cpagar'])) {
    $tabs[] = ['id' => 'financeiro', 'label' => 'Receber & Pagar', 'short' => 'Financeiro', 'subtitle' => 'Aging, inadimplência, despesas fixas e títulos'];
    $tabs[] = ['id' => 'caixa', 'label' => 'Fluxo & Projeção', 'short' => 'Caixa', 'subtitle' => 'Extrato de caixa, fechamentos e projeção 30/60/90/180d'];
}
if (Auth::canAny(['produtividade', 'consumo', 'financeiro', 'creceber'])) {
    $tabs[] = ['id' => 'obras', 'label' => 'Obras & Lucro', 'short' => 'Obras', 'subtitle' => 'Fechamento de obras, DRE, medições e empreiteiros'];
}
if (Auth::canAny(['proposta', 'estoque', 'formulacao', 'folha', 'produtividade', 'financeiro'])) {
    $tabs[] = ['id' => 'operacional', 'label' => 'Comercial, Fábrica & RH', 'short' => 'Operação', 'subtitle' => 'Propostas, vendedores, estoque MP, OFs, ponto e folha'];
}
if (Auth::can('utilitario')) {
    $tabs[] = ['id' => 'auditoria', 'label' => 'Auditoria & Acessos', 'short' => 'Auditoria', 'subtitle' => 'Usuários, níveis de acesso e trilha sys_audit_log'];
}

$defaultTab = $tabs[0]['id'] ?? 'executivo';
?>
<!DOCTYPE html>
<html lang="pt-BR">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Painel Gerencial — Tecnocril Tintas</title>
  <meta name="robots" content="noindex, nofollow">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Lora:ital,wght@0,500;0,600;0,700;1,500&family=Plus+Jakarta+Sans:wght@400;500;600;700&display=swap" rel="stylesheet">
  <link rel="stylesheet" href="assets/css/dashboard.css">
</head>
<body class="app-body">
  <div class="top-accent-line" aria-hidden="true"></div>

  <!-- Backdrop do Drawer Mobile -->
  <div class="drawer-backdrop" id="drawer-backdrop"></div>

  <div class="app-layout">
    <!-- Sidebar Fixa (Desktop) / Drawer (Mobile) -->
    <aside class="sidebar" id="sidebar" aria-label="Navegação do painel gerencial">
      <div class="sidebar-header">
        <a href="dashboard.php" class="sidebar-brand">
          <img src="assets/img/logotipo.png" alt="Tecnocril Indústria e Comércio de Tintas">
        </a>
        <button type="button" class="icon-btn sidebar-close" id="sidebar-close" aria-label="Fechar menu">
          <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2"><line x1="18" y1="6" x2="6" y2="18"/><line x1="6" y1="6" x2="18" y2="18"/></svg>
        </button>
      </div>

      <div class="sidebar-role-badge">
        <span class="role-pill">Diretoria &amp; Financeiro</span>
      </div>

      <nav class="sidebar-nav" id="sidebar-nav">
        <span class="nav-group-label">Módulos Gerenciais</span>
        <?php foreach ($tabs as $idx => $tab): ?>
        <button type="button"
                class="nav-item<?= $idx === 0 ? ' is-active' : '' ?>"
                data-tab="<?= h($tab['id']) ?>">
          <span class="nav-dot" aria-hidden="true"></span>
          <span><?= h($tab['label']) ?></span>
        </button>
        <?php endforeach; ?>

        <span class="nav-group-label">Ações Rápidas</span>
        <button type="button" class="nav-item" id="btn-print-page">
          <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><polyline points="6 9 6 2 18 2 18 9"/><path d="M6 18H4a2 2 0 0 1-2-2v-5a2 2 0 0 1 2-2h16a2 2 0 0 1 2 2v5a2 2 0 0 1-2 2h-2"/><rect x="6" y="14" width="12" height="8"/></svg>
          <span>Imprimir / Salvar PDF</span>
        </button>
        <a href="<?= h($siteUrl) ?>" class="nav-item" target="_blank" rel="noopener">
          <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M18 13v6a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V8a2 2 0 0 1 2-2h6"/><polyline points="15 3 21 3 21 9"/><line x1="10" y1="14" x2="21" y2="3"/></svg>
          <span>Portal Tecnocril</span>
        </a>
      </nav>

      <div class="sidebar-footer">
        <div class="user-chip">
          <div class="user-avatar" aria-hidden="true"><?= h($avatarInitials) ?></div>
          <div class="user-meta">
            <strong><?= h($user['nome']) ?></strong>
            <span><?= h($user['perfil']) ?></span>
          </div>
        </div>
        <button type="button" class="btn btn-outline-light-sm btn-block" id="btn-logout">
          <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" aria-hidden="true"><path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"/><polyline points="16 17 21 12 16 7"/><line x1="21" y1="12" x2="9" y2="12"/></svg>
          Sair do Painel
        </button>
      </div>
    </aside>

    <!-- Conteúdo Principal -->
    <div class="app-main">
      <!-- Cabeçalho Superior -->
      <header class="app-topbar">
        <div class="topbar-left">
          <button type="button" class="menu-toggle" id="sidebar-open" aria-label="Abrir menu lateral" aria-controls="sidebar">
            <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2"><line x1="3" y1="6" x2="21" y2="6"/><line x1="3" y1="12" x2="21" y2="12"/><line x1="3" y1="18" x2="21" y2="18"/></svg>
            <span>Menu</span>
          </button>
          <div>
            <h1 class="page-title" id="page-title"><?= h($tabs[0]['label'] ?? 'Painel Gerencial') ?></h1>
            <p class="page-subtitle" id="page-subtitle"><?= h($tabs[0]['subtitle'] ?? '') ?></p>
          </div>
        </div>

        <div class="topbar-right">
          <span class="freshness-pill" id="freshness-pill" title="Última movimentação identificada no banco MySQL">
            <span class="pulse-dot" aria-hidden="true"></span>
            <span id="freshness-text">Sincronizando...</span>
          </span>
          <button type="button" class="btn btn-outline btn-sm" id="btn-refresh" title="Atualizar indicadores">
            <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" aria-hidden="true"><polyline points="23 4 23 10 17 10"/><path d="M20.49 15a9 9 0 1 1-2.12-9.36L23 10"/></svg>
            <span class="hide-xs">Atualizar</span>
          </button>
        </div>
      </header>

      <!-- Barra de Filtros Globais -->
      <section class="filter-bar" aria-label="Filtros globais de período e origem">
        <div class="filter-presets" role="group" aria-label="Atalhos de período">
          <button type="button" class="preset-btn is-active" data-preset="mes_atual">Mês Atual</button>
          <button type="button" class="preset-btn" data-preset="mes_anterior">Mês Anterior</button>
          <button type="button" class="preset-btn" data-preset="ultimos_30">30 dias</button>
          <button type="button" class="preset-btn" data-preset="trimestre">Trimestre</button>
          <button type="button" class="preset-btn" data-preset="ano_atual">Ano Atual</button>
          <button type="button" class="preset-btn" data-preset="ultimos_12m">12 Meses</button>
          <button type="button" class="preset-btn" data-preset="ultimo_ano_base" title="Últimos 12 meses até a última data com movimentação na base">Últ. 12m Base</button>
          <button type="button" class="preset-btn" data-preset="todo_periodo">Todo Período</button>
        </div>

        <form id="global-filter-form" class="filter-controls" novalidate>
          <div class="field-inline">
            <label for="filter-ini-br">De</label>
            <div class="br-date-wrap">
              <input type="text" id="filter-ini-br" class="br-date-input" inputmode="numeric" maxlength="10" placeholder="dd/mm/aaaa" value="<?= h($mesIniBr) ?>" autocomplete="off" aria-label="Data inicial (dd/mm/aaaa)">
              <input type="hidden" id="filter-ini" value="<?= h($mesIni) ?>">
              <label class="br-date-btn" title="Abrir calendário (Data inicial)">
                <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><rect x="3" y="4" width="18" height="18" rx="2"/><line x1="16" y1="2" x2="16" y2="6"/><line x1="8" y1="2" x2="8" y2="6"/><line x1="3" y1="10" x2="21" y2="10"/></svg>
                <input type="date" id="filter-ini-picker" class="br-date-native" value="<?= h($mesIni) ?>" min="1990-01-01" max="2099-12-31" tabindex="-1" aria-label="Selecionar data inicial no calendário">
              </label>
            </div>
          </div>

          <div class="field-inline">
            <label for="filter-fim-br">Até</label>
            <div class="br-date-wrap">
              <input type="text" id="filter-fim-br" class="br-date-input" inputmode="numeric" maxlength="10" placeholder="dd/mm/aaaa" value="<?= h($mesFimBr) ?>" autocomplete="off" aria-label="Data final (dd/mm/aaaa)">
              <input type="hidden" id="filter-fim" value="<?= h($mesFim) ?>">
              <label class="br-date-btn" title="Abrir calendário (Data final)">
                <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><rect x="3" y="4" width="18" height="18" rx="2"/><line x1="16" y1="2" x2="16" y2="6"/><line x1="8" y1="2" x2="8" y2="6"/><line x1="3" y1="10" x2="21" y2="10"/></svg>
                <input type="date" id="filter-fim-picker" class="br-date-native" value="<?= h($mesFim) ?>" min="1990-01-01" max="2099-12-31" tabindex="-1" aria-label="Selecionar data final no calendário">
              </label>
            </div>
          </div>

          <label class="field-inline">
            <span>Base</span>
            <select id="filter-origem">
              <option value="PRODUCAO" selected>Produção (Atual)</option>
              <option value="TODAS">Completa (+ Arquivo)</option>
            </select>
          </label>
          <button type="submit" class="btn btn-primary btn-sm">Aplicar</button>
        </form>
      </section>

      <div class="content-wrap">
        <div id="global-alert" class="alert alert-danger" role="alert" hidden></div>

        <!-- =================================================================
             ABA 1: VISÃO EXECUTIVA (DIRETORIA)
             ================================================================= -->
        <section class="tab-view is-active" id="view-executivo" data-view="executivo">
          <div class="kpi-grid">
            <article class="kpi-card kpi-green">
              <div class="kpi-head">
                <span class="kpi-label">Faturamento Líquido</span>
                <span class="kpi-badge" id="kpi-var-fat">—</span>
              </div>
              <div class="kpi-value" id="kpi-faturamento">R$ 0,00</div>
              <div class="kpi-foot" id="kpi-fat-sub">0 faturas • 0 m² faturados</div>
            </article>

            <article class="kpi-card kpi-green">
              <div class="kpi-head">
                <span class="kpi-label">Receita Recebida (Caixa)</span>
                <span class="kpi-badge" id="kpi-var-rec">—</span>
              </div>
              <div class="kpi-value" id="kpi-receita">R$ 0,00</div>
              <div class="kpi-foot" id="kpi-rec-sub">0 baixas • Juros: R$ 0,00</div>
            </article>

            <article class="kpi-card kpi-gold">
              <div class="kpi-head">
                <span class="kpi-label">Saídas Pagas (Pagar + Fixas)</span>
                <span class="kpi-badge badge-gold" id="kpi-qtd-saidas">0 títulos</span>
              </div>
              <div class="kpi-value" id="kpi-saidas">R$ 0,00</div>
              <div class="kpi-foot" id="kpi-saldo-op">Saldo operacional (Rec − Pag): R$ 0,00</div>
            </article>

            <article class="kpi-card">
              <div class="kpi-head">
                <span class="kpi-label">Saldo Atual do Caixa</span>
                <span class="kpi-badge" id="kpi-fluxo-badge">Período</span>
              </div>
              <div class="kpi-value" id="kpi-saldo-caixa">R$ 0,00</div>
              <div class="kpi-foot" id="kpi-fluxo-sub">Entradas: R$ 0,00 • Saídas: R$ 0,00</div>
            </article>

            <article class="kpi-card kpi-urgent">
              <div class="kpi-head">
                <span class="kpi-label">Inadimplência a Receber</span>
                <span class="kpi-badge badge-danger" id="kpi-inad-qtd">0 vencidos</span>
              </div>
              <div class="kpi-value" id="kpi-inad-val">R$ 0,00</div>
              <div class="kpi-foot" id="kpi-inad-sub">0 clientes • A Pagar vencido: R$ 0,00</div>
            </article>

            <article class="kpi-card">
              <div class="kpi-head">
                <span class="kpi-label">Obras &amp; Propostas</span>
                <span class="kpi-badge badge-gold" id="kpi-conv-badge">0% conv.</span>
              </div>
              <div class="kpi-value" id="kpi-obras-and">0 em andamento</div>
              <div class="kpi-foot" id="kpi-obras-sub">0 aprovadas de 0 propostas no período</div>
            </article>
          </div>

          <div class="charts-grid-2">
            <article class="panel-card">
              <header class="panel-head">
                <div>
                  <h2>Receita Recebida × Despesas Pagas (12 Meses)</h2>
                  <p>Comparativo mensal de baixas de Contas a Receber vs. Contas a Pagar + Despesas Fixas</p>
                </div>
              </header>
              <div class="chart-box"><canvas id="chart-rec-pag-12m"></canvas></div>
            </article>

            <article class="panel-card">
              <header class="panel-head">
                <div>
                  <h2>Fluxo de Caixa Mensal (12 Meses)</h2>
                  <p>Evolução de entradas e saídas consolidadas em <code>fin_fluxo_caixa</code></p>
                </div>
              </header>
              <div class="chart-box"><canvas id="chart-fluxo-12m"></canvas></div>
            </article>
          </div>

          <div class="charts-grid-2">
            <article class="panel-card">
              <header class="panel-head">
                <div>
                  <h2>Faturamento Líquido × Propostas Aprovadas (12 Meses)</h2>
                  <p>Ritmo comercial de aprovação (<code>AC/AS</code>) frente ao faturamento efetivo de obras/pedidos</p>
                </div>
              </header>
              <div class="chart-box"><canvas id="chart-fat-prop-12m"></canvas></div>
            </article>

            <article class="panel-card">
              <header class="panel-head">
                <div>
                  <h2>Resultado das Principais Obras (Recebido × Gastos)</h2>
                  <p>Comparativo executivo das obras ativas e maiores contratos em <code>obra_fechamentos</code></p>
                </div>
              </header>
              <div class="chart-box"><canvas id="chart-top-obras"></canvas></div>
            </article>
          </div>
        </section>

        <!-- =================================================================
             ABA 2: FINANCEIRO — CONTAS A RECEBER, PAGAR & DESPESAS FIXAS
             ================================================================= -->
        <section class="tab-view" id="view-financeiro" data-view="financeiro">
          <div class="kpi-grid kpi-grid-4">
            <article class="kpi-card kpi-green">
              <div class="kpi-head">
                <span class="kpi-label">Previsto Receber (Período)</span>
                <span class="kpi-badge" id="fin-taxa-rec">0%</span>
              </div>
              <div class="kpi-value" id="fin-rec-prev">R$ 0,00</div>
              <div class="kpi-foot" id="fin-rec-prev-sub">Pago: R$ 0,00 • Aberto: R$ 0,00</div>
            </article>

            <article class="kpi-card kpi-urgent">
              <div class="kpi-head">
                <span class="kpi-label">Carteira a Receber Aberta</span>
                <span class="kpi-badge badge-danger" id="fin-rec-venc-badge">0 venc.</span>
              </div>
              <div class="kpi-value" id="fin-rec-cart">R$ 0,00</div>
              <div class="kpi-foot" id="fin-rec-cart-sub">Vencido: R$ 0,00</div>
            </article>

            <article class="kpi-card kpi-gold">
              <div class="kpi-head">
                <span class="kpi-label">Carteira a Pagar Aberta</span>
                <span class="kpi-badge badge-gold" id="fin-pag-venc-badge">0 venc.</span>
              </div>
              <div class="kpi-value" id="fin-pag-cart">R$ 0,00</div>
              <div class="kpi-foot" id="fin-pag-cart-sub">Previsto período: R$ 0,00 • Vencido: R$ 0,00</div>
            </article>

            <article class="kpi-card">
              <div class="kpi-head">
                <span class="kpi-label">Despesas Fixas (Período)</span>
                <span class="kpi-badge" id="fin-fix-badge">0 abertas</span>
              </div>
              <div class="kpi-value" id="fin-fix-prev">R$ 0,00</div>
              <div class="kpi-foot" id="fin-fix-sub">Quitadas: R$ 0,00 • Abertas: R$ 0,00</div>
            </article>
          </div>

          <div class="charts-grid-2">
            <article class="panel-card">
              <header class="panel-head">
                <div>
                  <h2>Aging da Carteira (Receber × Pagar)</h2>
                  <p>Distribuição de títulos em aberto por faixa de vencimento e atraso</p>
                </div>
              </header>
              <div class="chart-box chart-box-sm"><canvas id="chart-aging-fin"></canvas></div>
              <div class="table-wrap" style="margin-top: 1rem;">
                <table class="data-table compact">
                  <thead>
                    <tr>
                      <th>Faixa</th>
                      <th class="num">Qtd Rec.</th>
                      <th class="num">A Receber</th>
                      <th class="num">Qtd Pag.</th>
                      <th class="num">A Pagar</th>
                    </tr>
                  </thead>
                  <tbody id="tbl-aging-fin"></tbody>
                </table>
              </div>
            </article>

            <article class="panel-card">
              <header class="panel-head">
                <div>
                  <h2>Recebimentos por Banco / Local de Cobrança</h2>
                  <p>Baixas registradas no período (<code>fin_contas_receber.local</code>), juros e descontos</p>
                </div>
              </header>
              <div class="chart-box chart-box-sm"><canvas id="chart-locais-rec"></canvas></div>
              <div class="table-wrap" style="margin-top: 1rem;">
                <table class="data-table compact">
                  <thead>
                    <tr>
                      <th>Banco / Local</th>
                      <th class="num">Qtd</th>
                      <th class="num">Juros</th>
                      <th class="num">Desconto</th>
                      <th class="num">Total Recebido</th>
                    </tr>
                  </thead>
                  <tbody id="tbl-locais-rec"></tbody>
                </table>
              </div>
            </article>
          </div>

          <div class="charts-grid-2">
            <article class="panel-card">
              <header class="panel-head panel-head-actions">
                <div>
                  <h2>Maiores Inadimplentes (Contas a Receber)</h2>
                  <p>Ranking de clientes com duplicatas vencidas em aberto</p>
                </div>
                <button type="button" class="btn btn-outline btn-sm" data-export="inadimplentes">Exportar CSV</button>
              </header>
              <div class="table-wrap">
                <table class="data-table compact">
                  <thead>
                    <tr>
                      <th>Cliente</th>
                      <th class="num">Títulos</th>
                      <th>Mais Antigo</th>
                      <th class="num">Atraso</th>
                      <th class="num">Valor Vencido</th>
                    </tr>
                  </thead>
                  <tbody id="tbl-inadimplentes"></tbody>
                </table>
              </div>
            </article>

            <article class="panel-card">
              <header class="panel-head panel-head-actions">
                <div>
                  <h2>Despesas Fixas do Período</h2>
                  <p>Acompanhamento de quitação de despesas recorrentes (<code>fin_despesas_fixas</code>)</p>
                </div>
                <button type="button" class="btn btn-outline btn-sm" data-export="despesas_fixas">Exportar CSV</button>
              </header>
              <div class="table-wrap">
                <table class="data-table compact">
                  <thead>
                    <tr>
                      <th>Descrição</th>
                      <th>Mês</th>
                      <th>Vencimento</th>
                      <th class="num">Valor</th>
                      <th>Status</th>
                    </tr>
                  </thead>
                  <tbody id="tbl-desp-fixas"></tbody>
                </table>
              </div>
            </article>
          </div>

          <!-- Consulta Detalhada de Títulos -->
          <div class="panel-card">
            <header class="panel-head panel-head-actions">
              <div>
                <h2>Consulta Detalhada de Títulos (Receber &amp; Pagar)</h2>
                <p>Pesquisa integrada equivalente às telas <code>FrmContasReceber [F7]</code> e <code>FrmContasPagar [F8]</code></p>
              </div>
              <button type="button" class="btn btn-outline btn-sm" data-export="titulos">Exportar CSV</button>
            </header>

            <div class="subfilter-bar">
              <select id="tit-carteira">
                <option value="RECEBER">Contas a Receber</option>
                <option value="PAGAR">Contas a Pagar</option>
              </select>
              <select id="tit-data-modo">
                <option value="0">Por Vencimento</option>
                <option value="1">Por Pagamento</option>
              </select>
              <select id="tit-status">
                <option value="">Todos Status</option>
                <option value="A">Em Aberto</option>
                <option value="VENCIDOS">Vencidos</option>
                <option value="P">Pagos</option>
                <option value="C">Cancelados</option>
              </select>
              <input type="search" id="tit-busca" placeholder="Cliente/Fornecedor, nº duplicata ou banco...">
              <button type="button" class="btn btn-primary btn-sm" id="btn-tit-filtrar">Pesquisar</button>
            </div>

            <div class="table-wrap">
              <table class="data-table">
                <thead>
                  <tr>
                    <th>Duplicata</th>
                    <th>Cliente / Fornecedor</th>
                    <th>Vencimento</th>
                    <th>Pagamento</th>
                    <th class="num">Valor</th>
                    <th class="num">Pago</th>
                    <th class="num">Saldo</th>
                    <th>Status</th>
                    <th>Local / Forma</th>
                  </tr>
                </thead>
                <tbody id="tbl-titulos"></tbody>
              </table>
            </div>
          </div>
        </section>

        <!-- =================================================================
             ABA 3: FLUXO DE CAIXA & PROJEÇÃO FUTURA
             ================================================================= -->
        <section class="tab-view" id="view-caixa" data-view="caixa">
          <div class="kpi-grid kpi-grid-4">
            <article class="kpi-card">
              <span class="kpi-label">Saldo Anterior ao Período</span>
              <div class="kpi-value" id="cx-saldo-ant">R$ 0,00</div>
              <div class="kpi-foot">Acumulado antes da data inicial</div>
            </article>
            <article class="kpi-card kpi-green">
              <span class="kpi-label">Entradas no Período</span>
              <div class="kpi-value" id="cx-entradas">R$ 0,00</div>
              <div class="kpi-foot">Baixas DUPREC + lançamentos manuais</div>
            </article>
            <article class="kpi-card kpi-urgent">
              <span class="kpi-label">Saídas no Período</span>
              <div class="kpi-value" id="cx-saidas">R$ 0,00</div>
              <div class="kpi-foot">Pagamentos DUPPAG, DESPFIX e manuais</div>
            </article>
            <article class="kpi-card kpi-gold">
              <span class="kpi-label">Saldo Final / Atual</span>
              <div class="kpi-value" id="cx-saldo-atual">R$ 0,00</div>
              <div class="kpi-foot" id="cx-saldo-fim-per">Saldo ao fim do período: R$ 0,00</div>
            </article>
          </div>

          <!-- Projeção Futura -->
          <div class="panel-card">
            <header class="panel-head panel-head-actions">
              <div>
                <h2>Projeção de Caixa Futura (Saldo Atual + Receber − Pagar − Desp. Fixas)</h2>
                <p id="proj-resumo-text">Espelho do motor de projeção da tela <code>FrmFluxoCaixa [F9]</code></p>
              </div>
              <div style="display:flex;gap:0.5rem;flex-wrap:wrap;align-items:center;">
                <select id="cx-horizonte" style="padding:0.45rem 0.65rem;border:1px solid var(--border-strong);border-radius:8px;font-size:0.84rem;">
                  <option value="30">Próximos 30 dias</option>
                  <option value="60">Próximos 60 dias</option>
                  <option value="90" selected>Próximos 90 dias</option>
                  <option value="180">Próximos 180 dias</option>
                </select>
                <button type="button" class="btn btn-outline btn-sm" data-export="projecao">Exportar CSV</button>
              </div>
            </header>

            <div id="proj-alerta-neg" class="alert alert-danger" hidden></div>

            <div class="chart-box"><canvas id="chart-projecao"></canvas></div>
          </div>

          <!-- Extrato do Fluxo de Caixa -->
          <div class="panel-card">
            <header class="panel-head panel-head-actions">
              <div>
                <h2>Extrato Analítico do Fluxo de Caixa</h2>
                <p>Saldo acumulado recalculado dinamicamente em ordem cronológica (<code>fin_fluxo_caixa</code>)</p>
              </div>
              <button type="button" class="btn btn-outline btn-sm" data-export="fluxo">Exportar CSV</button>
            </header>

            <div class="subfilter-bar">
              <select id="cx-tipo">
                <option value="">Todas Origens</option>
                <option value="ENTRADAS">Somente Entradas</option>
                <option value="SAIDAS">Somente Saídas</option>
                <option value="DUPREC">DUPREC (Contas a Receber)</option>
                <option value="DUPPAG">DUPPAG (Contas a Pagar)</option>
                <option value="DESPFIX">DESPFIX (Despesas Fixas)</option>
                <option value="MANUAL">MANUAL</option>
              </select>
              <input type="search" id="cx-busca" placeholder="Descrição, observação ou usuário...">
              <button type="button" class="btn btn-primary btn-sm" id="btn-cx-filtrar">Filtrar</button>
            </div>

            <div class="table-wrap">
              <table class="data-table">
                <thead>
                  <tr>
                    <th>Data</th>
                    <th>Origem</th>
                    <th>Descrição</th>
                    <th>Usuário</th>
                    <th class="num">Entrada</th>
                    <th class="num">Saída</th>
                    <th class="num">Saldo Acum.</th>
                  </tr>
                </thead>
                <tbody id="tbl-fluxo"></tbody>
              </table>
            </div>
          </div>

          <div class="charts-grid-2">
            <article class="panel-card">
              <header class="panel-head">
                <div>
                  <h2>Fechamentos Diários (<code>fin_fluxo_fechamentos</code>)</h2>
                  <p>Últimos fechamentos registrados no caixa</p>
                </div>
              </header>
              <div class="table-wrap">
                <table class="data-table compact">
                  <thead>
                    <tr>
                      <th>Data</th>
                      <th>Usuário</th>
                      <th class="num">Entradas</th>
                      <th class="num">Saídas</th>
                      <th class="num">Saldo Final</th>
                    </tr>
                  </thead>
                  <tbody id="tbl-fech-diarios"></tbody>
                </table>
              </div>
            </article>

            <article class="panel-card">
              <header class="panel-head">
                <div>
                  <h2>Consolidação Mensal (<code>fin_fluxo_mensal</code>)</h2>
                  <p>Histórico de fechamentos mensais do fluxo de caixa</p>
                </div>
              </header>
              <div class="table-wrap">
                <table class="data-table compact">
                  <thead>
                    <tr>
                      <th>Período</th>
                      <th class="num">Saldo Ant.</th>
                      <th class="num">Entradas</th>
                      <th class="num">Saídas</th>
                      <th class="num">Saldo Mês</th>
                    </tr>
                  </thead>
                  <tbody id="tbl-fech-mensais"></tbody>
                </table>
              </div>
            </article>
          </div>
        </section>

        <!-- =================================================================
             ABA 4: OBRAS, FECHAMENTO & LUCRATIVIDADE (ETAPA 4 & 6)
             ================================================================= -->
        <section class="tab-view" id="view-obras" data-view="obras">
          <div class="kpi-grid kpi-grid-4">
            <article class="kpi-card">
              <span class="kpi-label">Carteira de Obras</span>
              <div class="kpi-value" id="ob-total">0 obras</div>
              <div class="kpi-foot" id="ob-status-sub">0 andamento • 0 paradas • 0 fechadas</div>
            </article>
            <article class="kpi-card kpi-green">
              <span class="kpi-label">Recebido / Faturado</span>
              <div class="kpi-value" id="ob-recebido">R$ 0,00</div>
              <div class="kpi-foot" id="ob-faturado-sub">Faturado: R$ 0,00 • Previsto: R$ 0,00</div>
            </article>
            <article class="kpi-card kpi-urgent">
              <span class="kpi-label">Gastos Totais de Obras</span>
              <div class="kpi-value" id="ob-gastos">R$ 0,00</div>
              <div class="kpi-foot">Matéria-prima + MO própria + encargos</div>
            </article>
            <article class="kpi-card kpi-gold">
              <div class="kpi-head">
                <span class="kpi-label">Lucro Realizado (Caixa)</span>
                <span class="kpi-badge badge-gold" id="ob-margem">0%</span>
              </div>
              <div class="kpi-value" id="ob-lucro">R$ 0,00</div>
              <div class="kpi-foot" id="ob-diag-sub">0 lucro • 0 a receber • 0 prejuízo</div>
            </article>
          </div>

          <div class="charts-grid-2">
            <article class="panel-card">
              <header class="panel-head">
                <div>
                  <h2>Composição de Custos das Obras</h2>
                  <p>Distribuição entre Matéria-Prima, Salário Base, Encargos e Terceiros</p>
                </div>
              </header>
              <div class="chart-box chart-box-sm"><canvas id="chart-obras-custos"></canvas></div>
            </article>

            <article class="panel-card">
              <header class="panel-head">
                <div>
                  <h2 id="dre-obra-titulo">DRE da Obra Selecionada</h2>
                  <p id="dre-obra-sub">Clique em qualquer obra na tabela abaixo para inspecionar o resultado detalhado</p>
                </div>
              </header>
              <div class="table-wrap">
                <table class="data-table compact">
                  <thead>
                    <tr>
                      <th>Grupo</th>
                      <th>Linha do Resultado (DRE)</th>
                      <th class="num">Valor</th>
                      <th class="num">Ref.</th>
                    </tr>
                  </thead>
                  <tbody id="tbl-dre-obra"></tbody>
                </table>
              </div>
            </article>
          </div>

          <!-- Carteira de Fechamento de Obras -->
          <div class="panel-card">
            <header class="panel-head panel-head-actions">
              <div>
                <h2>Fechamento e Lucratividade de Obras (<code>FrmFechamentoObra [F6]</code>)</h2>
                <p>Diagnóstico automático <code>LUCRO</code> / <code>A RECEBER</code> / <code>PREJUÍZO</code> — clique em uma linha para abrir o DRE acima</p>
              </div>
              <button type="button" class="btn btn-outline btn-sm" data-export="obras">Exportar CSV</button>
            </header>

            <div class="subfilter-bar">
              <select id="ob-posicao">
                <option value="">Todas Posições</option>
                <option value="ANDAMENTO">Em Andamento</option>
                <option value="PARADA">Parada</option>
                <option value="FECHADA">Fechada</option>
              </select>
              <input type="search" id="ob-busca" placeholder="Buscar por nome da obra, endereço ou código...">
              <button type="button" class="btn btn-primary btn-sm" id="btn-ob-filtrar">Filtrar</button>
            </div>

            <div class="table-wrap">
              <table class="data-table">
                <thead>
                  <tr>
                    <th>Obra</th>
                    <th>Posição</th>
                    <th>Diagnóstico</th>
                    <th class="num">Previsto</th>
                    <th class="num">Faturado</th>
                    <th class="num">Recebido</th>
                    <th class="num">Gastos</th>
                    <th class="num">Lucro Caixa</th>
                    <th class="num">Margem</th>
                    <th class="num">% Med.</th>
                  </tr>
                </thead>
                <tbody id="tbl-obras"></tbody>
              </table>
            </div>
          </div>

          <div class="charts-grid-2">
            <article class="panel-card">
              <header class="panel-head">
                <div>
                  <h2>Medições Pendentes de Faturamento</h2>
                  <p>Medições registradas em <code>obra_medicoes</code> aguardando emissão de fatura</p>
                </div>
              </header>
              <div class="table-wrap">
                <table class="data-table compact">
                  <thead>
                    <tr>
                      <th>Data</th>
                      <th>Med.</th>
                      <th>Proposta / Obra</th>
                      <th class="num">Área (m²)</th>
                      <th>Status</th>
                    </tr>
                  </thead>
                  <tbody id="tbl-med-pend"></tbody>
                </table>
              </div>
            </article>

            <article class="panel-card">
              <header class="panel-head">
                <div>
                  <h2>Plano de Faturamento &amp; Empreiteiros (Período)</h2>
                  <p>Parcelas previstas em <code>fin_plano_faturamento</code> no período selecionado</p>
                </div>
              </header>
              <div class="table-wrap">
                <table class="data-table compact">
                  <thead>
                    <tr>
                      <th>Vencimento</th>
                      <th>Documento</th>
                      <th>Cliente / Obra</th>
                      <th class="num">Valor Prev.</th>
                      <th>Posição</th>
                    </tr>
                  </thead>
                  <tbody id="tbl-plano-fat"></tbody>
                </table>
              </div>
            </article>
          </div>
        </section>

        <!-- =================================================================
             ABA 5: COMERCIAL, INDÚSTRIA/ESTOQUE & RH/FOLHA
             ================================================================= -->
        <section class="tab-view" id="view-operacional" data-view="operacional">
          <div class="section-divider">Comercial, Vendedores &amp; Comissões</div>

          <div class="kpi-grid kpi-grid-4">
            <article class="kpi-card">
              <span class="kpi-label">Propostas Emitidas</span>
              <div class="kpi-value" id="op-prop-tot">0</div>
              <div class="kpi-foot" id="op-prop-val">Valor: R$ 0,00</div>
            </article>
            <article class="kpi-card kpi-green">
              <div class="kpi-head">
                <span class="kpi-label">Propostas Aprovadas</span>
                <span class="kpi-badge" id="op-prop-conv">0%</span>
              </div>
              <div class="kpi-value" id="op-prop-aprov">0</div>
              <div class="kpi-foot" id="op-prop-aprov-sub">0 Com NF (AC) • 0 Sem NF (AS)</div>
            </article>
            <article class="kpi-card kpi-gold">
              <span class="kpi-label">Valor Aprovado (OS/Pedidos)</span>
              <div class="kpi-value" id="op-val-aprov">R$ 0,00</div>
              <div class="kpi-foot" id="op-prop-aberto">0 propostas aguardando retorno</div>
            </article>
            <article class="kpi-card">
              <span class="kpi-label">Vendas Consumidor Final</span>
              <div class="kpi-value" id="op-cons-val">R$ 0,00</div>
              <div class="kpi-foot" id="op-cons-qtd">0 vendas balcão no período</div>
            </article>
          </div>

          <div class="charts-grid-2">
            <article class="panel-card">
              <header class="panel-head">
                <div>
                  <h2>Ranking de Vendedores (Período)</h2>
                  <p>Pedidos/OS gerados, valor total contratado e ticket médio</p>
                </div>
              </header>
              <div class="table-wrap">
                <table class="data-table compact">
                  <thead>
                    <tr>
                      <th>Vendedor</th>
                      <th class="num">Pedidos</th>
                      <th class="num">Varejo</th>
                      <th class="num">Valor Total</th>
                      <th class="num">Ticket Médio</th>
                    </tr>
                  </thead>
                  <tbody id="tbl-vendedores"></tbody>
                </table>
              </div>
            </article>

            <article class="panel-card">
              <header class="panel-head">
                <div>
                  <h2>Fechamentos Recentes de Comissões</h2>
                  <p>Apuração mensal em <code>fin_comissao_meses</code> descontadas despesas de vendedores</p>
                </div>
              </header>
              <div class="table-wrap">
                <table class="data-table compact">
                  <thead>
                    <tr>
                      <th>Competência</th>
                      <th>Vendedor</th>
                      <th class="num">Comissão</th>
                      <th class="num">Despesas</th>
                      <th class="num">Líquido</th>
                    </tr>
                  </thead>
                  <tbody id="tbl-comissoes"></tbody>
                </table>
              </div>
            </article>
          </div>

          <div class="section-divider">Indústria, Estoque &amp; Compras a Fornecedores</div>

          <div class="kpi-grid kpi-grid-4">
            <article class="kpi-card kpi-urgent">
              <span class="kpi-label">Alertas Estoque Mínimo MP</span>
              <div class="kpi-value" id="ind-mp-baixo">0 itens</div>
              <div class="kpi-foot" id="ind-mp-tot">De 0 matérias-primas cadastradas</div>
            </article>
            <article class="kpi-card kpi-gold">
              <span class="kpi-label">Capital em Estoque (MP)</span>
              <div class="kpi-value" id="ind-mp-val">R$ 0,00</div>
              <div class="kpi-foot">Avaliação pelo custo total unitário</div>
            </article>
            <article class="kpi-card kpi-green">
              <span class="kpi-label">Produção &amp; Estoque Pronto</span>
              <div class="kpi-value" id="ind-ofs">0 OFs</div>
              <div class="kpi-foot" id="ind-pronto-kg">Produtos prontos: 0 kg em estoque</div>
            </article>
            <article class="kpi-card">
              <span class="kpi-label">Transferências para Obras</span>
              <div class="kpi-value" id="ind-transf-kg">0 kg</div>
              <div class="kpi-foot" id="ind-transf-qtd">0 guias no período (líquido de devol.)</div>
            </article>
          </div>

          <div class="charts-grid-2">
            <article class="panel-card">
              <header class="panel-head panel-head-actions">
                <div>
                  <h2>Matérias-Primas Abaixo do Mínimo</h2>
                  <p>Itens críticos para reposição imediata (<code>prod_materias_primas</code>)</p>
                </div>
                <button type="button" class="btn btn-outline btn-sm" data-export="estoque_mp">Exportar CSV</button>
              </header>
              <div class="table-wrap">
                <table class="data-table compact">
                  <thead>
                    <tr>
                      <th>Matéria-Prima</th>
                      <th>Fornecedor</th>
                      <th class="num">Atual</th>
                      <th class="num">Mínimo</th>
                      <th class="num">Déficit</th>
                    </tr>
                  </thead>
                  <tbody id="tbl-mp-alertas"></tbody>
                </table>
              </div>
            </article>

            <article class="panel-card">
              <header class="panel-head">
                <div>
                  <h2>Compras a Fornecedores (Período)</h2>
                  <p>Fluxo <code>PENDENTE → ENTREGUE → LIBERADO</code> em <code>fin_compras_fornecedor</code></p>
                </div>
              </header>
              <div class="table-wrap">
                <table class="data-table compact">
                  <thead>
                    <tr>
                      <th>Pedido / NF</th>
                      <th>Fornecedor</th>
                      <th>Data</th>
                      <th class="num">Valor Líq.</th>
                      <th>Status</th>
                    </tr>
                  </thead>
                  <tbody id="tbl-compras"></tbody>
                </table>
              </div>
            </article>
          </div>

          <div class="section-divider">RH, Controle de Horas &amp; Folha de Pagamento</div>

          <div class="kpi-grid kpi-grid-4">
            <article class="kpi-card">
              <span class="kpi-label">Quadro de Funcionários</span>
              <div class="kpi-value" id="rh-ativos">0 ativos</div>
              <div class="kpi-foot">Colaboradores sem data de demissão</div>
            </article>
            <article class="kpi-card kpi-green">
              <span class="kpi-label">Horas Apontadas (Período)</span>
              <div class="kpi-value" id="rh-horas-norm">0 h</div>
              <div class="kpi-foot" id="rh-horas-sub">0 h extras • 0 h faltas • 0 pendentes</div>
            </article>
            <article class="kpi-card kpi-gold">
              <span class="kpi-label">Última Folha (Bruto)</span>
              <div class="kpi-value" id="rh-folha-bruto">R$ 0,00</div>
              <div class="kpi-foot" id="rh-folha-comp">Competência: — • FGTS 8%: R$ 0,00</div>
            </article>
            <article class="kpi-card">
              <span class="kpi-label">Última Folha (Líquido)</span>
              <div class="kpi-value" id="rh-folha-liq">R$ 0,00</div>
              <div class="kpi-foot" id="rh-folha-adiant">Adiantamentos: R$ 0,00</div>
            </article>
          </div>

          <div class="panel-card">
            <header class="panel-head">
              <div>
                <h2>Evolução da Folha de Pagamento (Últimas 12 Competências)</h2>
                <p>Comparativo mensal de Total Bruto, Salário Líquido e FGTS 8% (<code>rh_folha_pagamento</code>)</p>
              </div>
            </header>
            <div class="chart-box chart-box-sm"><canvas id="chart-folha-12m"></canvas></div>
          </div>
        </section>

        <!-- =================================================================
             ABA 6: AUDITORIA & CONTROLE DE ACESSOS
             ================================================================= -->
        <?php if (Auth::can('utilitario')): ?>
        <section class="tab-view" id="view-auditoria" data-view="auditoria">
          <div class="panel-card">
            <header class="panel-head">
              <div>
                <h2>Usuários e Níveis de Acesso (<code>sys_usuarios</code> + <code>sys_niveis</code>)</h2>
                <p>Credenciais compartilhadas entre o sistema Windows Forms e o Dashboard Online</p>
              </div>
            </header>
            <div class="table-wrap">
              <table class="data-table compact">
                <thead>
                  <tr>
                    <th>Usuário</th>
                    <th>Perfil / Nível</th>
                    <th>Segurança Senha</th>
                    <th>Módulos Habilitados</th>
                  </tr>
                </thead>
                <tbody id="tbl-usuarios"></tbody>
              </table>
            </div>
          </div>

          <div class="panel-card">
            <header class="panel-head">
              <div>
                <h2>Trilha de Auditoria Unificada (<code>sys_audit_log</code>)</h2>
                <p>Logs consolidados de acessos (Desktop e Web), alterações financeiras e eventos de segurança</p>
              </div>
            </header>
            <div class="subfilter-bar">
              <select id="aud-modulo">
                <option value="">Todos os módulos</option>
              </select>
              <input type="search" id="aud-busca" placeholder="Filtrar por usuário, ação ou detalhe...">
              <button type="button" class="btn btn-primary btn-sm" id="btn-aud-filtrar">Filtrar</button>
            </div>
            <div class="table-wrap">
              <table class="data-table compact">
                <thead>
                  <tr>
                    <th>Data / Hora</th>
                    <th>Usuário</th>
                    <th>Módulo</th>
                    <th>Ação</th>
                    <th>Detalhes</th>
                  </tr>
                </thead>
                <tbody id="tbl-logs"></tbody>
              </table>
            </div>
          </div>
        </section>
        <?php endif; ?>
      </div>

      <!-- Barra de Navegação Inferior (Mobile) -->
      <nav class="mobile-bottom-nav" id="mobile-bottom-nav" aria-label="Atalhos móveis">
        <?php foreach ($tabs as $idx => $tab): ?>
        <button type="button" class="bottom-nav-btn<?= $idx === 0 ? ' is-active' : '' ?>" data-tab="<?= h($tab['id']) ?>">
          <span><?= h($tab['short']) ?></span>
        </button>
        <?php endforeach; ?>
      </nav>
    </div>
  </div>

  <script>
    window.TECNOCRIL_CONFIG = <?= json_encode([
        'basePath' => $basePath,
        'csrfToken' => $csrf,
        'defaultTab' => $defaultTab,
        'tabs' => $tabs,
        'user' => [
            'login' => $user['login'],
            'nome' => $user['nome'],
            'perfil' => $user['perfil'],
        ],
    ], JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES) ?>;
  </script>
  <script src="https://cdn.jsdelivr.net/npm/chart.js@4.4.7/dist/chart.umd.min.js" crossorigin="anonymous"></script>
  <script src="assets/js/dashboard.js"></script>
</body>
</html>
