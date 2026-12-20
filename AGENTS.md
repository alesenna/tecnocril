# Instruções Automáticas do Workspace — Tecnocril

Antes de executar qualquer alteração de código, banco de dados ou arquitetura neste projeto, **leia integralmente o arquivo [Antigravity.md](Antigravity.md)** e siga suas diretrizes.

## Documentação do Projeto
- [Antigravity.md](Antigravity.md) — regras invioláveis, glossário oficial (legado → novo domínio), stack de destino e estado atual da migração.
- [README.md](README.md) — visão geral do sistema legado (Delphi 7 / Paradox) e da migração para C# WinForms (.NET 4.8) + MySQL 8.0.
- [docs/BANCO_DE_DADOS.md](docs/BANCO_DE_DADOS.md) — estrutura completa das 95 tabelas Paradox (`.DB`), relacionamentos, sequenciadores e notas de conversão para MySQL 8.0 (`utf8mb4`).
- [docs/MAPEAMENTO_SISTEMA_DELPHI.md](docs/MAPEAMENTO_SISTEMA_DELPHI.md) — mapeamento de telas, menus, DataModules, rotinas e inventário dos 60 relatórios `TQuickRep`.
- [database/MODELAGEM_MYSQL_TECNOCRIL.md](database/MODELAGEM_MYSQL_TECNOCRIL.md) — modelagem MySQL 8.0 e estratégia de unificação `BANCOS` + `Arquivo`.

## Regras Essenciais
- Não alterar nem excluir os fontes Delphi 7 (`tecnocril_fontes_Delphi/`). Todo novo código C# (Windows Forms .NET Framework 4.8 + MySQL 8.0 `utf8mb4`) deve ficar em `src/`.
- Seguir a arquitetura multi-projeto em camadas (`Tecnocril.Domain`, `Tecnocril.Data` com `Dapper` + `MySqlConnector`, `Tecnocril.Services`, `Tecnocril.WinForms` com `*.Designer.cs` + `DesignModeHelper` + `ReportViewer` RDLC, e `Tecnocril.ParadoxToMySql`).
- Sempre usar queries parametrizadas, transações SQL nas operações compostas, `DECIMAL(15,2)`/`decimal` para valores monetários e hash PBKDF2-SHA256 para senhas.
- Responder e documentar sempre em **português (pt-BR)**.
