<?php
/**
 * Tela Inicial de Login — Dashboard Gerencial Online Tecnocril
 * Autentica nos mesmos usuários (`sys_usuarios` / `sys_niveis`) e hash PBKDF2-SHA256 do sistema WinForms.
 */

declare(strict_types=1);

require_once __DIR__ . '/app/bootstrap.php';

if (Auth::check()) {
    header('Location: dashboard.php');
    exit;
}

$csrf = csrf_token();
$siteUrl = (string)($config['app']['site_url'] ?? '../');
$basePath = app_base_path();
$apiLoginUrl = ($basePath !== '' ? $basePath : '') . '/api/login.php';
$dashboardUrl = ($basePath !== '' ? $basePath : '') . '/dashboard.php';
?>
<!DOCTYPE html>
<html lang="pt-BR">
<head>
  <meta charset="UTF-8">
  <meta name="viewport" content="width=device-width, initial-scale=1.0">
  <title>Acesso Gerencial — Tecnocril Tintas</title>
  <meta name="robots" content="noindex, nofollow">
  <link rel="preconnect" href="https://fonts.googleapis.com">
  <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
  <link href="https://fonts.googleapis.com/css2?family=Lora:ital,wght@0,500;0,600;0,700;1,500&family=Plus+Jakarta+Sans:wght@400;500;600;700&display=swap" rel="stylesheet">
  <link rel="stylesheet" href="assets/css/dashboard.css">
</head>
<body class="login-body">
  <div class="top-accent-line" aria-hidden="true"></div>

  <main class="login-shell">
    <!-- Coluna Institucional (Desktop/Tablet) -->
    <section class="login-hero" aria-label="Identidade Tecnocril Indústria e Comércio de Tintas">
      <div class="login-hero-pattern" aria-hidden="true"></div>
      <div class="login-hero-content">
        <span class="hero-kicker">Acesso Restrito • Diretoria &amp; Gerência Financeira</span>
        <h1>Painel Gerencial Online</h1>
        <p>
          Acompanhe em tempo real o faturamento, contas a receber e a pagar, fluxo de caixa
          com projeção 30/60/90/180 dias, lucratividade e DRE de obras, vendas, estoque de
          matéria-prima e folha de pagamento diretamente do celular, tablet ou computador.
        </p>

        <ul class="login-features">
          <li>
            <span class="feat-dot" aria-hidden="true"></span>
            <span>Login unificado com os mesmos usuários e níveis do sistema Windows Forms (<code>sys_usuarios</code> / <code>PBKDF2-SHA256</code>)</span>
          </li>
          <li>
            <span class="feat-dot" aria-hidden="true"></span>
            <span>Controle de permissões por perfil (<code>sys_niveis</code>) e trilha de auditoria em <code>sys_audit_log</code></span>
          </li>
          <li>
            <span class="feat-dot" aria-hidden="true"></span>
            <span>Gráficos executivos, DRE de obras, alertas de inadimplência/estoque e exportação CSV para Excel</span>
          </li>
        </ul>

        <a href="<?= h($siteUrl) ?>" class="login-back-link">
          <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" aria-hidden="true"><line x1="19" y1="12" x2="5" y2="12"/><polyline points="12 19 5 12 12 5"/></svg>
          Voltar para tecnocrilonline.com.br
        </a>
      </div>
    </section>

    <!-- Coluna do Formulário -->
    <section class="login-panel" aria-label="Formulário de autenticação">
      <div class="login-card">
        <div class="login-brand">
          <img src="assets/img/logotipo.png" alt="Tecnocril Indústria e Comércio de Tintas" class="login-logo">
          <p class="login-subtitle">Diretoria &amp; Gerência Financeira</p>
        </div>

        <?php if ($configMissing): ?>
        <div class="alert alert-warning" role="alert">
          <strong>Configuração pendente:</strong> copie <code>config.example.php</code> para <code>config.php</code> e informe os dados de conexão MySQL da KingHost.
        </div>
        <?php endif; ?>

        <div id="login-alert" class="alert" role="alert" hidden></div>

        <form id="login-form" class="login-form" method="post" action="api/login.php" novalidate>
          <input type="hidden" name="csrf_token" id="csrf_token" value="<?= h($csrf) ?>">

          <div class="form-group">
            <label for="login">Usuário do sistema</label>
            <div class="input-icon-wrap">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M20 21v-2a4 4 0 0 0-4-4H8a4 4 0 0 0-4 4v2"/><circle cx="12" cy="7" r="4"/></svg>
              <input type="text" id="login" name="login" autocomplete="username" placeholder="Digite seu usuário" required autofocus>
            </div>
          </div>

          <div class="form-group">
            <label for="senha" id="label-senha">Senha</label>
            <div class="input-icon-wrap">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><rect x="3" y="11" width="18" height="11" rx="2" ry="2"/><path d="M7 11V7a5 5 0 0 1 10 0v4"/></svg>
              <input type="password" id="senha" name="senha" autocomplete="current-password" placeholder="Digite sua senha" required>
              <button type="button" class="toggle-pass" id="toggle-pass" aria-label="Mostrar ou ocultar senha">
                <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M1 12s4-8 11-8 11 8 11 8-4 8-11 8-11-8-11-8z"/><circle cx="12" cy="12" r="3"/></svg>
              </button>
            </div>
          </div>

          <!-- Exibido caso o usuário ainda não tenha senha cadastrada -->
          <div class="form-group" id="confirm-group" hidden>
            <label for="confirmar_senha">Confirmar nova senha (Primeiro Acesso)</label>
            <div class="input-icon-wrap">
              <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z"/></svg>
              <input type="password" id="confirmar_senha" name="confirmar_senha" autocomplete="new-password" placeholder="Repita a nova senha">
            </div>
          </div>

          <button type="submit" class="btn btn-primary btn-block" id="btn-submit">
            <span class="btn-label">Entrar no Painel</span>
            <span class="spinner" id="btn-spinner" hidden></span>
          </button>
        </form>

        <div class="login-footer-note">
          <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><rect x="3" y="11" width="18" height="11" rx="2"/><path d="M7 11V7a5 5 0 0 1 10 0v4"/></svg>
          <span>Conexão protegida • Limite de 3 tentativas</span>
        </div>

        <a href="<?= h($siteUrl) ?>" class="login-mobile-back">← Voltar ao site Tecnocril</a>
      </div>

      <p class="login-copyright">
        Tecnocril Indústria e Comércio de Tintas<br>
        ERP Windows Forms &amp; Painel Gerencial Online
      </p>
    </section>
  </main>

  <script>
    (function () {
      const form = document.getElementById('login-form');
      const alertBox = document.getElementById('login-alert');
      const btnSubmit = document.getElementById('btn-submit');
      const btnLabel = btnSubmit.querySelector('.btn-label');
      const btnSpinner = document.getElementById('btn-spinner');
      const csrfInput = document.getElementById('csrf_token');
      const passInput = document.getElementById('senha');
      const labelSenha = document.getElementById('label-senha');
      const confirmGroup = document.getElementById('confirm-group');
      const confirmInput = document.getElementById('confirmar_senha');
      const togglePass = document.getElementById('toggle-pass');

      togglePass.addEventListener('click', function () {
        const isPwd = passInput.type === 'password';
        passInput.type = isPwd ? 'text' : 'password';
        if (!confirmGroup.hidden) {
          confirmInput.type = isPwd ? 'text' : 'password';
        }
      });

      function showAlert(type, message) {
        alertBox.className = 'alert alert-' + type;
        alertBox.textContent = message;
        alertBox.hidden = false;
      }

      form.addEventListener('submit', async function (e) {
        e.preventDefault();
        alertBox.hidden = true;

        const payload = {
          login: document.getElementById('login').value.trim(),
          senha: passInput.value,
          confirmar_senha: confirmGroup.hidden ? '' : confirmInput.value,
          csrf_token: csrfInput.value
        };

        if (!payload.login || !payload.senha) {
          showAlert('warning', 'Informe seu usuário e senha para acessar o painel.');
          return;
        }

        btnSubmit.disabled = true;
        btnSpinner.hidden = false;

        try {
          const formBody = new URLSearchParams({
            login: payload.login,
            senha: payload.senha,
            confirmar_senha: payload.confirmar_senha,
            csrf_token: payload.csrf_token
          });

          const resp = await fetch(<?= json_encode($apiLoginUrl, JSON_UNESCAPED_SLASHES) ?>, {
            method: 'POST',
            credentials: 'same-origin',
            headers: {
              'Content-Type': 'application/x-www-form-urlencoded; charset=UTF-8',
              'X-CSRF-Token': csrfInput.value,
              'Accept': 'application/json'
            },
            body: formBody.toString()
          });

          const rawText = await resp.text();
          let data;
          try {
            data = JSON.parse(rawText);
          } catch (parseErr) {
            const snippet = rawText.replace(/<[^>]+>/g, ' ').replace(/\s+/g, ' ').trim().slice(0, 140);
            showAlert('danger', 'Resposta inválida do servidor (HTTP ' + resp.status + '). ' + (snippet || 'Verifique a versão do PHP (>= 7.4/8.1) e o log de erros da KingHost.'));
            return;
          }

          if (data.csrf_token) {
            csrfInput.value = data.csrf_token;
          }

          if (data.ok) {
            btnLabel.textContent = 'Acessando painel...';
            window.location.href = <?= json_encode($dashboardUrl, JSON_UNESCAPED_SLASHES) ?>;
            return;
          }

          if (data.code === 'FIRST_ACCESS') {
            confirmGroup.hidden = false;
            confirmInput.required = true;
            labelSenha.textContent = 'Nova senha (Primeiro Acesso)';
            passInput.setAttribute('autocomplete', 'new-password');
            showAlert('info', data.message);
            confirmInput.focus();
          } else {
            showAlert(data.code === 'LOCKED' || data.code === 'DB_ERROR' || data.code === 'FATAL_ERROR' ? 'danger' : 'warning', data.message || 'Não foi possível autenticar.');
            passInput.select();
          }
        } catch (err) {
          showAlert('danger', 'Falha de rede ao acessar api/login.php (' + (err && err.message ? err.message : 'sem resposta') + '). Verifique sua conexão ou se o servidor PHP está ativo.');
        } finally {
          btnSubmit.disabled = false;
          btnSpinner.hidden = true;
        }
      });
    })();
  </script>
</body>
</html>
