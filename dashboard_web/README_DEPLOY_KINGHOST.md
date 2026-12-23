# Guia de Publicação — Dashboard Gerencial Tecnocril (Revenda KingHost)

Este guia descreve como publicar o **Dashboard Online (Diretoria e Gerência Financeira)** na subpasta **`/dashboard`** do domínio `http://www.tecnocrilonline.com.br/dashboard` dentro da hospedagem de revenda **KingHost**.

---

## 1. Requisitos na KingHost

- **PHP:** versão **8.1, 8.2 ou 8.3** (ativar no Painel KingHost → *Configurar PHP*).
- **Extensões PHP nativas (já habilitadas por padrão na KingHost):** `pdo`, `pdo_mysql`, `hash`, `openssl`, `json`, `mbstring`.
- **Banco de Dados:** MySQL 8.0 (ou MariaDB 10.6+) com charset **`utf8mb4`** e collation **`utf8mb4_unicode_ci`** — **mesmo banco utilizado pelo sistema Windows Forms** (ex.: `mysql.tecnocrilonline.com.br`).
- **SSL / HTTPS (Recomendado):** ativar o certificado Let's Encrypt gratuito no Painel KingHost para `www.tecnocrilonline.com.br`.

---

## 2. Estrutura de Pastas no Servidor

Na raiz pública (`www/`) do domínio `tecnocrilonline.com.br`, crie a subpasta `dashboard`:

```text
www/
├── (arquivos do site principal tecnocrilonline.com.br)
└── dashboard/                 # <-- Envie todo o conteúdo de dashboard_web/ para cá
    ├── .htaccess
    ├── config.php             # Criado a partir de config.example.php (NÃO versionar!)
    ├── index.php
    ├── login.php
    ├── dashboard.php
    ├── api/
    │   ├── login.php
    │   ├── logout.php
    │   ├── dashboard.php
    │   └── export_csv.php
    ├── app/
    │   ├── .htaccess
    │   ├── bootstrap.php
    │   ├── Database.php
    │   ├── PasswordHasher.php
    │   ├── Auth.php
    │   └── DashboardService.php
    └── assets/
        ├── css/dashboard.css
        ├── js/dashboard.js
        └── img/logotipo.png
```

> **URL final de acesso:** `http://www.tecnocrilonline.com.br/dashboard/` (ou `https://` após ativar SSL).  
> Todos os caminhos, cookies de sessão (`TECNOCRIL_DASH_SID`) e chamadas REST são **relativos/dinâmicos** — o painel funciona em qualquer subpasta sem alterar uma linha de código.

---

## 3. Passo a Passo de Implantação

1. **Confirmar Banco MySQL da Tecnocril na KingHost:**
   - Utilize o banco já sincronizado com o sistema C# Windows Forms (`database/01_schema_tecnocril.sql` — 84 tabelas em `utf8mb4`).
   - Anote **Host** (`mysql.tecnocrilonline.com.br`), **Nome do Banco**, **Usuário** e **Senha**.
2. **Enviar os Arquivos via FTP/SFTP:**
   - Suba o conteúdo da pasta `dashboard_web/` para `www/dashboard/`.
   - As pastas `docs/` e o PDF de documentação não precisam ir para produção (e `docs/` já fica bloqueada pelo `.htaccess`).
3. **Criar o `config.php`:**
   - Copie `config.example.php` para `config.php` dentro de `www/dashboard/`.
   - Preencha `host`, `database`, `username` e `password` do MySQL da KingHost.
   - Mantenha `'debug' => false` em produção.
4. **Ativar HTTPS (opcional, recomendado):**
   - Com o SSL ativo na KingHost, descomente o bloco `RewriteCond %{HTTPS} !=on` em `www/dashboard/.htaccess`.
5. **Testar Login Unificado:**
   - Acesse `http://www.tecnocrilonline.com.br/dashboard/` no computador, tablet e smartphone.
   - Entre com qualquer usuário ativo do sistema Windows Forms (`sys_usuarios` + `sys_niveis`).
   - Senhas já em `PBKDF2-SHA256` validam diretamente; senhas antigas do Paradox ainda não convertidas são validadas e atualizadas automaticamente para `PBKDF2-SHA256`.

---

## 4. Integração em Tempo Real com o Sistema Windows Forms

Como o sistema desktop WinForms (.NET 4.8) já pode apontar diretamente para o MySQL da KingHost (`mysql.tecnocrilonline.com.br`) ou operar com sincronização programada:

- **Banco Único na KingHost (Cenário Atual):** qualquer proposta aprovada, medição, faturamento, baixa de duplicata, pagamento, lançamento de caixa, fechamento de obra ou ponto confirmado no WinForms reflete **instantaneamente** no Dashboard Online.
- **Auditoria Compartilhada:** todo login, falha de senha e logout realizado no Dashboard Online é gravado automaticamente na tabela `sys_audit_log` (visível tanto na aba *Auditoria* da web quanto na tela `FrmLogs` do WinForms).
