# Tecnocril Medições — App Android (Propostas, Medições de Obras & Dashboard)

Este projeto implementa o **App Android de Campo da Tecnocril**, integrado em tempo real à **mesma base MySQL** e às **mesmas regras de negócio** do sistema Windows Forms (`FrmMedicoes`, `FrmPropostas` e `FrmFechamentoObra`).

---

## 1. Estrutura do Projeto (`app_medicoes/`)

```text
app_medicoes/
├── backend/                     # API REST PHP 8 + Interface Mobile PWA (subir na KingHost em /medicoes/)
│   ├── index.html               # App Mobile (Material 3 Android)
│   ├── manifest.webmanifest     # Manifesto PWA (instalável no Android em 1 toque)
│   ├── sw.js                    # Service Worker
│   ├── config.example.php       # Modelo de configuração (copiar para config.php no servidor)
│   ├── .htaccess                # Proteção + header Authorization para KingHost
│   ├── api/                     # Endpoints REST: login, me, dashboard, obras, medicoes, propostas, produtos
│   ├── app/                     # Database, PasswordHasher (PBKDF2), TokenAuth (JWT), MedicaoService
│   └── assets/                  # CSS, JS e logotipo/ícones oficiais Tecnocril
├── local_server/                # Servidor Localhost C# (.NET 4.8) — dispensa instalar PHP/XAMPP!
│   ├── Tecnocril.MedicoesLocalServer.csproj
│   ├── Program.cs               # Mesmos endpoints /api/*.php lendo seu src/Tecnocril.WinForms/App.config
│   └── IniciarEmuladorLocal.ps1 # Sobe em http://localhost:5188 e http://10.0.2.2:5188
└── android/                     # Projeto Android Nativo (Gradle + Kotlin) que gera o .APK
    ├── app/src/main/java/br/com/tecnocril/medicoes/MainActivity.kt
    └── app/src/main/assets/www/ # Interface empacotada dentro do APK
```

---

## 2. Como Subir o Emulador Localhost no Windows (AGORA, sem instalar PHP!)

### Passo A — Subir o Servidor Localhost (porta 5188)
No PowerShell, na raiz `c:\Alessandro\Tecnocril`, execute:

```powershell
.\app_medicoes\local_server\IniciarEmuladorLocal.ps1
```

Ele lê automaticamente a string de conexão `TecnocrilMySql` do seu `src\Tecnocril.WinForms\App.config` e inicia em:
- **Testar imediatamente no navegador do PC (modo celular F12):** `http://localhost:5188/`
- **Endereço para o Emulador Android acessar o seu PC:** `http://10.0.2.2:5188`

### Passo B — Rodar no Emulador Android (Android Studio)
1. Instale o **Android Studio** (caso ainda não tenha instalado no PC) e crie um dispositivo virtual no **Device Manager** (ex.: *Pixel 7 — Android 14 / API 34*).
2. Abra a pasta `c:\Alessandro\Tecnocril\app_medicoes\android` no Android Studio.
3. Com o `IniciarEmuladorLocal.ps1` rodando no PowerShell, clique em **Run ▶** no Android Studio.
4. O APK já vem configurado por padrão para falar com **`http://10.0.2.2:5188`** (o `localhost` do seu PC dentro do emulador Android!).
5. Entre com qualquer usuário do ERP que tenha permissão em **Comercial / Propostas** (como o perfil `22 - MEDIÇÃO`), **Consumo / Medições** ou **NÍVEL TOTAL**.

---

## 3. Como Gerar o `.APK` para Instalar no seu Celular Android

Você tem **2 formas fáceis** de gerar o arquivo `TecnocrilMedicoes-v1.0.0.apk`:

### Opção 1 — Gerar o APK Automaticamente no GitHub (SEM instalar Android Studio!)
Já criamos o workflow **`.github/workflows/build-android-apk.yml`**!
1. Faça `git push` para o repositório `https://github.com/alesenna/tecnocril.git`.
2. Abra no navegador: **GitHub → aba `Actions` → `Build Android APK (Tecnocril Medicoes)`**.
3. Clique na execução concluída e baixe o artefato **`TecnocrilMedicoes-v1.0.0-APK`** (`app-debug.apk`).
4. Transfira o `.apk` para o seu celular Android e instale (habilitando *"Instalar apps desconhecidos"* se solicitado).
5. Na tela de login do App, toque em **⚙ Configurar servidor da API** e selecione **Produção KingHost** (`https://www.tecnocrilonline.com.br/medicoes`) — ou digite o IP do seu PC na rede Wi-Fi se estiver testando local.

### Opção 2 — Gerar o APK Localmente no Android Studio
1. Abra `c:\Alessandro\Tecnocril\app_medicoes\android` no Android Studio.
2. No menu superior, clique em **`Build → Build Bundle(s) / APK(s) → Build APK(s)`**.
3. O APK será salvo em `app_medicoes\android\app\build\outputs\apk\debug\app-debug.apk`.

---

## 4. Como Publicar na KingHost (Produção p/ Medidores e Clientes na Rua)

1. Envie todo o conteúdo de **`app_medicoes/backend/`** via FTP para `www/medicoes/` no domínio `www.tecnocrilonline.com.br`.
2. Copie `config.example.php` para `config.php` em `www/medicoes/` e preencha host (`mysql.tecnocrilonline.com.br`), banco, usuário, senha e uma chave forte em `token_secret`.
3. Acesse no celular: `https://www.tecnocrilonline.com.br/medicoes/` — além do APK/Play Store, o app também funciona como PWA instalável!

---

## 5. Fluxo Google Play Store (Cliente Final → Custo & Formulação no ERP)

1. **Cliente baixa o App na Play Store** (`br.com.tecnocril.medicoes`) → na aba **🏠 Sou Cliente**, cria conta grátis (e-mail + senha PBKDF2 em `app_clientes_externos`, 100% isolada de `sys_usuarios`).
2. **Cliente cadastra sua obra** (com busca automática de CEP), escolhe os produtos Tecnocril do catálogo oficial (`cad_produtos`), mede cada parede/fachada/vão e toca em **🚀 Enviar Medição p/ Orçamento Tecnocril**.
3. **Equipe Tecnocril no ERP Windows Forms:** abre **`Comercial → Medições de Clientes (App Play Store)`** (`FrmSolicitacoesApp`):
   - Visualiza o memorial enviado pelo cliente.
   - O sistema **explode automaticamente o custo real pela Formulação (`prod_formulacoes` + `prod_formulacao_itens` + `prod_materias_primas`)**, mostra a necessidade e saldo em estoque de cada matéria-prima, calcula Mão de Obra (`diahomem`), Encargos, Despesas Extras, Venda Tabela vs Venda por Margem Alvo e Lucro Estimado.
   - Com 1 clique em **Gerar Proposta Oficial**, cadastra/vincula o cliente em `cad_clientes`, cria a Proposta (`com_propostas` + `com_proposta_itens`) e atualiza o status no App do cliente em tempo real!
4. **Publicação na Google Play Console:**
   - Antes de subir o `.aab` na Play Store, altere `DEFAULT_ANDROID_API` em `assets/js/app.js` para `https://www.tecnocrilonline.com.br/medicoes`, gere uma chave de assinatura (`keystore.jks`) no Android Studio (*Build → Generate Signed Bundle / APK → Android App Bundle*) e envie o `.aab` assinado no Google Play Console.
