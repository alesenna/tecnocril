# Tecnocril ERP — Migração Delphi 7 (Paradox) -> C# WinForms (.NET Framework 4.8 + MySQL 8.0)

Sistema administrativo para Indústria, Comércio e Aplicação de Tintas/Revestimentos em Obras.

## Estrutura do Repositório

- **`TecnocrilERP/`** — Aplicação principal em **C# Windows Forms (.NET Framework 4.8 + `MySqlConnector`)**
  - **Etapa 1 (Concluída):** Login com hash PBKDF2-SHA256 (compatível com senhas legadas do Paradox), configuração visual de conexão MySQL, Shell principal com menu lateral e controle de permissões por módulo (`sys_niveis`), Dashboard em tempo real, CRUD de Usuários, Níveis de Acesso e Log de Auditoria (`sys_audit_log`).
  - **Etapa 2 (Concluída):** Cadastros Base completos — Clientes, Fornecedores, Vendedores, Produtos (+ Produtos Associados), Cores, Condições de Pagamento, Funcionários (+ Dependentes, Especialidades e Ocorrências), Cargos/Setores e Guia de CEP, com máscara/validação de CPF/CNPJ no `Leave`, busca de CEP via API dos Correios (ViaCEP/BrasilAPI + fallback local) e ordenação clicável em todas as colunas dos grids.
- **`MigracaoMySQL/`** — Modelagem, DDL e ferramenta de migração (ETL)
  - `sql/01_schema_tecnocril.sql` — DDL completo do banco `tecnocril` (84 tabelas `InnoDB` / `utf8mb4`).
  - `sql/02_foreign_keys_tecnocril.sql` — Diagnóstico de registros órfãos e constraints `FOREIGN KEY`.
  - `table_mapping.json` — Mapeamento fonte única Paradox (`BANCOS` + `Arquivo`) -> MySQL.
  - `TecnocrilMigrador/` — Migrador console C# (.NET 4.8) com leitor binário nativo de Paradox 7 (`.DB` + `.MB`, sem BDE/ODBC) e unificação automática da pasta `Arquivo` (`origem_arquivo = 1`).
  - `docs/` — Mapeamento do sistema Delphi legado, documentação completa do banco Paradox e modelagem MySQL.
