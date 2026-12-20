# Tecnocril ERP — Migração Delphi 7 (Paradox) -> C# WinForms (.NET Framework 4.8 + MySQL 8.0)

Sistema administrativo para Indústria, Comércio e Aplicação de Tintas/Revestimentos em Obras, estruturado no mesmo padrão arquitetural de camadas do projeto de referência **Boa Vista** (`src/Tecnocril.sln`).

## Estrutura do Repositório

- **`AGENTS.md` / `Antigravity.md`** — Guia de arquitetura, regras de desenvolvimento, convenções WinForms Designer e checklist de etapas.
- **`database/`** — Modelagem, DDL e mapeamento de migração MySQL 8.0 (`utf8mb4` / `InnoDB`):
  - `01_schema_tecnocril.sql` — DDL completo do banco `tecnocril` (84 tabelas).
  - `02_foreign_keys_tecnocril.sql` — Diagnóstico de registros órfãos e constraints `FOREIGN KEY`.
  - `table_mapping.json` — Mapeamento fonte única Paradox (`BANCOS` + `Arquivo`) -> MySQL.
  - `MODELAGEM_MYSQL_TECNOCRIL.md` — Documentação da modelagem e unificação das tabelas da pasta `Arquivo` (`origem_arquivo = 1`).
- **`docs/`** — Documentação técnica gerada a partir dos fontes Delphi 7 e tabelas Paradox 7:
  - `MAPEAMENTO_SISTEMA_DELPHI.md`
  - `BANCO_DE_DADOS.md`
- **`src/Tecnocril.sln`** — Solution Visual Studio com **5 projetos** (`.NET Framework 4.8`):
  1. **`Tecnocril.Domain`** — Entidades (`Entities/`) e enums (`Enums/`), sem dependências externas.
  2. **`Tecnocril.Data`** — Acesso a dados assíncrono com **Dapper 2.1.35 + MySqlConnector 2.6.1** (`DbConnectionFactory` lendo `App.config` + `Repositories/`).
  3. **`Tecnocril.Services`** — Validações (`DocumentoValidator`), integração externa (`ViaCepService` ViaCEP + BrasilAPI) e segurança (`PasswordHasher` PBKDF2-SHA256 + `SessaoAtual`).
  4. **`Tecnocril.WinForms`** — Aplicação Desktop WinForms compatível com o **Visual Studio Form Designer** (`partial class` + `*.Designer.cs` + `DesignModeHelper`), **ReportViewer RDLC** (`Forms/Relatorios/FrmReportViewer.cs`), `App.config.example` e recursos de UX (máscara/validação CPF/CNPJ no `Leave`, busca de CEP via API dos Correios com fallback local e ordenação clicável em todos os `DataGridView`).
  5. **`Tecnocril.ParadoxToMySql`** — Migrador console nativo de Paradox 7 (`.DB` + `.MB`, sem BDE/ODBC) para MySQL 8.0 com unificação automática de `BANCOS` + `Arquivo`.

## Configuração Rápida

1. Copie `src/Tecnocril.WinForms/App.config.example` para `src/Tecnocril.WinForms/App.config` e ajuste usuário/senha da connection string `TecnocrilMySql` (`App.config` está no `.gitignore`).
2. Abra `src/Tecnocril.sln` no Visual Studio ou compile com `dotnet build src/Tecnocril.sln`.

## Progresso das Etapas

- **Etapa 1 (Concluída):** Login com PBKDF2-SHA256 (compatível com senhas legadas Paradox), `FrmPrincipal` com `MenuStrip`, `StatusStrip` (relógio ao vivo) e controle de permissões por módulo (`sys_niveis`), além de `FrmUsuarios`, `FrmPerfis` e `FrmLogs`.
- **Etapa 2 (Concluída):** Cadastros Base completos — `FrmClientes`, `FrmFornecedores`, `FrmVendedores`, `FrmProdutos` (+ Produtos Associados), `FrmCores`, `FrmCondicoesPagamento`, `FrmFuncionarios` (5 abas: Pessoal/Endereço, Profissional/Folha, Dependentes, Especialidades, Ocorrências), `FrmCargosSetores` e `FrmGuiaCep`.
- **Etapa 3 (Concluída):** Fluxo Principal Comercial (**PROPOSTA / NOTA FISCAL**) fiel ao Delphi 7 — `FrmPropostas` `[F1]`, `FrmOrdemServico` `[F2]`, `FrmPedidos` `[F3]` e `FrmConsumidorFinal`, incluindo diálogos rápidos de busca (Clientes, Produtos, Cores, Aprovação de Proposta), desdobramento de `MATERIALJUNTO`, geração de produtividade (`obra_fornecimentos`), geração de duplicatas (`fin_contas_receber`), ordenação nas abas de Pesquisa, máscara/validação CPF/CNPJ, busca de CEP via API dos Correios e **10 relatórios RDLC** validados.
- **Etapa 4 (Concluída):** Módulo **CONSUMO DE OBRA** fiel ao Delphi 7 — `FrmMedicoes` (Cadastrar Medição), `FrmMedicoesObra` (Medições de Obras), `FrmMaoObraTerceirizada` (Mão de Obra Terceirizada), `FrmFaturamento` (Faturar Medição), `FrmFichaObra` (Ficha de Obra) e `FrmTransferenciasObra` (Relação Diária de Materiais Transferidos), com ordenação clicável em todas as abas de Pesquisa/grids, máscara/validação CPF/CNPJ, busca de CEP Correios, correção de bugs legados e **8 novos relatórios RDLC** (+ reuso de Duplicata e Recibo).
- **Etapa 5 (Concluída):** Módulos **ESTOQUE / FERRAMENTAS** e **FORMULAÇÃO** fiéis ao Delphi 7 — `FrmPosicaoEstoque`, `FrmMateriasPrimas`, `FrmEntradaMateriaPrima`, `FrmConferirPedido`, `FrmFormulacao`, `FrmOrdemFabricacao`, `FrmPosicaoFerramentas`, `FrmFerramentas`, `FrmCompraFerramenta`, `FrmFerramentaFunc`, `FrmFerramentasObra`, `FrmRetornoFerramenta` e `FrmPerdaFerramenta` (+ atalhos `Doc. Transferência`, `Cor` e `Fornecedor`), com transações SQL atômicas, correção dos bugs críticos de estoque/arredondamento e **10 novos relatórios RDLC**, totalizando **28 relatórios RDLC validados em PDF**.
- **Etapa 6 (Concluída):** Módulo **FECHAMENTO E RESULTADO DE OBRAS** — `FrmFechamentoObra` `[F6]` (unificando `FechaObraOF`, `FechaObra` e `RelFinalProdFab` com 5 abas principais, KPIs executivos `LUCRO` / `A RECEBER` / `PREJUÍZO` em Regime de Caixa e Competência, DRE, 9 sub-abas detalhadas, parâmetros de encargos/HE/jornada, gráficos comparativos, mobilização de funcionários e plano de faturamento global + CSV) e `FrmPosicaoFinanceiraObra` (migração corrigida de `finalfinanc.pas`), além de **6 novos relatórios RDLC**, totalizando **34 relatórios RDLC validados em PDF**.
- **Etapa 7A (Concluída):** Módulo **FINANCEIRO** — `FrmContasReceber` `[F7]`, `FrmContasPagar` `[F8]` (com **Despesas Fixas Recorrentes** integradas) e `FrmFluxoCaixa` `[F9]` (com **Projeção Financeira 30/60/90/180 dias + Gráfico** e Fechamento Diário), com baixa total/parcial, cálculo de juros sem bugs, integração transacional automática com o Fluxo de Caixa, estorno seguro, resumo de inadimplência por parceiro e **3 novos relatórios RDLC**, totalizando **37 relatórios RDLC validados em PDF**.
- **Etapa 7B (Concluída):** Módulos **COMPRAS FORNECEDOR**, **COMISSÕES DE VENDEDORES** e **RH / PONTO / FOLHA DE PAGAMENTO** — `FrmComprasFornecedor`, `FrmComissoesVendedores`, `FrmControleHoras` `[F10]` e `FrmFolhaPagamento` `[F11]`, corrigindo todos os bugs históricos do legado (listas fixas de 2001/2002/2003, truncamento inteiro de centavos, sobrescrita global de meses anteriores na folha, estouro de horas `<95h`, exclusão de duplicatas pagas e `fkCalculated` não persistido), integrados ao Contas a Pagar em 1 clique e com **5 novos relatórios RDLC**, totalizando **42 relatórios RDLC validados em PDF**.
