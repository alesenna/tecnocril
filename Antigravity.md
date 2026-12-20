# Instruções do Projeto — Tecnocril Indústria e Comércio de Tintas (`Antigravity.md`)

Este arquivo define as diretrizes, restrições, convenções de domínio e estado atual do projeto para orientar qualquer agente ou desenvolvedor durante a migração do sistema legado **Tecnocril** (Delphi 7 + Paradox) seguindo **o mesmo padrão arquitetural do projeto Boa Vista**.

---

## 1. Contexto do Sistema

O **Tecnocril** é um ERP administrativo desktop para **Indústria, Comércio e Aplicação de Tintas/Revestimentos em Obras**, cobrindo:
- **Cadastros Base:** Clientes, Fornecedores, Vendedores, Produtos e Produtos Associados (`MATERIALJUNTO`), Cores, Condições de Pagamento, Funcionários (Dependentes, Especialidades, Ocorrências), Cargos/Setores e Guia de CEP.
- **Comercial:** Propostas (`PROPNAP`), Aprovação -> OS / Pedidos / Consumidor Final (`PREPROP`), Fotos e Cláusulas Padrão.
- **Indústria & Estoque:** Matéria-Prima, Formulação (Receita/BOM), Ordens de Fabricação (OF), Estoque de Produtos Prontos, Transferências Diárias para Obras (`doctransmat`) e Controle de Ferramentas.
- **Obras:** Medições ($m^2$), Mão de Obra Terceirizada/Empreiteiros e Fechamento/Lucratividade de Obras.
- **Financeiro:** Faturamento, Contas a Receber, Compras Fornecedor, Contas a Pagar, Despesas Fixas, Comissões de Vendedores e Fluxo de Caixa.
- **RH / Folha:** Apontamento de Horas Normais/Extras (`CADCONTROLEDEHORAS`), Adiantamento Salarial e Folha de Pagamento (`folhapgtofunc`).

---

## 2. Stack de Destino (Padrão Boa Vista)

| Camada | Tecnologia Alvo |
|---|---|
| **Linguagem / UI** | **C# — Windows Forms** (`partial class` + `*.Designer.cs` + `DesignModeHelper`) |
| **Runtime / Framework** | **.NET Framework 4.8** (`net48`, SDK-style compatível com Visual Studio e `dotnet build`) |
| **Banco de Dados** | **MySQL 8.0** (`InnoDB`, `utf8mb4`, `utf8mb4_unicode_ci`) |
| **Acesso a Dados** | **Dapper 2.1.35** + **MySqlConnector 2.6.1** (100% queries parametrizadas, `async/await`) |
| **Configuração** | String de conexão `TecnocrilMySql` em `App.config` (`App.config.example` versionado; `App.config` ignorado no Git) |
| **Relatórios** | **ReportViewer (`Microsoft.ReportingServices.ReportViewerControl.Winforms 150.1652.0` / RDLC)** |
| **Segurança** | Senhas com hash **PBKDF2-SHA256** (upgrade transparente de senhas legadas do Paradox), permissões por módulo (`sys_niveis`) e auditoria em `sys_audit_log` |
| **UX Padrão** | Máscara e validação de CPF/CNPJ no `Leave`, busca de CEP via API **ViaCEP** (fallback BrasilAPI + base local), ordenação clicável no cabeçalho de todos os `DataGridView` (`SortableBindingList<T>`) |
| **Arquitetura** | `src/Tecnocril.sln`: `Tecnocril.Domain`, `Tecnocril.Data`, `Tecnocril.Services`, `Tecnocril.WinForms` e `Tecnocril.ParadoxToMySql` |

---

## 3. Regras Invioláveis

1. **Não alterar nem excluir `tecnocril_fontes_Delphi/`** (fontes Delphi 7, `BANCOS/` e `Arquivo/`).
2. **Proibido SQL concatenado:** toda consulta usa parâmetros Dapper (`@Param`).
3. **Proibido senhas em texto puro ou versionar `App.config` com credenciais reais.**
4. **Unificação de `BANCOS` + `Arquivo`:** as 20 tabelas históricas ativas de `Arquivo` são unificadas na mesma tabela MySQL com coluna `origem_arquivo TINYINT(1) DEFAULT 0`, eliminando as 10 telas duplicadas `MT_*`.
5. **Transações SQL (`BeginTransaction` / `Commit` / `Rollback`)** em operações compostas (aprovação de proposta, baixa de estoque/OF, faturamento + duplicatas, baixa + fluxo de caixa).
6. **Compatibilidade com Visual Studio Designer:** toda tela em `Tecnocril.WinForms` deve possuir `FrmX.cs` + `FrmX.Designer.cs` e guardar código de runtime com `if (DesignModeHelper.IsDesignMode) return;`.
7. **Idioma:** código de domínio, mensagens e documentação sempre em **português (pt-BR)**.

---

## 4. Estado Atual da Migração

| Etapa | Status | Detalhes |
|---|---|---|
| Mapeamento Delphi 7 & Documentação Paradox (95 tabelas) | **Concluído** | `docs/MAPEAMENTO_SISTEMA_DELPHI.md` e `docs/BANCO_DE_DADOS.md` |
| Modelagem MySQL 8.0 + DDL + Migrador `BANCOS` + `Arquivo` | **Concluído** | `database/01_schema_tecnocril.sql` (84 tabelas), `02_foreign_keys_tecnocril.sql` e `src/Tecnocril.ParadoxToMySql` (434.349 registros validados, zero perda) |
| **Etapa 1:** Arquitetura 5 projetos + Login + Principal + Usuários/Perfis/Logs + ReportViewer | **Concluído** | Padrão idêntico ao Boa Vista (`src/Tecnocril.sln`, `Dapper`, `App.config`, `*.Designer.cs`) |
| **Etapa 2:** Cadastros Base (Clientes, Fornecedores, Vendedores, Produtos+Associados, Cores, Cond. Pgto, Funcionários+Subtabelas, Cargos/Setores, Guia CEP) | **Concluído** | Com máscara/validação CPF/CNPJ no `Leave`, ViaCEP API e ordenação clicável em todos os grids |
| **Etapa 3:** Comercial (Propostas `[F1]`, Ordem de Serviço `[F2]`, Pedidos `[F3]`, Consumidor Final) + 10 RDLCs | **Concluído** | Fluxo fiel ao Delphi 7 (abas, `MATERIALJUNTO`, `obra_fornecimentos`, duplicatas `fin_contas_receber`, ordenação na Pesquisa, CPF/CNPJ, CEP Correios e 10 relatórios RDLC validados em PDF) |
| **Etapa 4:** Consumo de Obra (`Cadastrar Medição`, `Medições de Obras`, `Mão de Obra Terceirizada`, `Faturar Medição`, `Ficha de Obra`, `Relação Diária de Materiais Transferidos`) + 8 RDLCs | **Concluído** | 6 telas completas com abas e regras fiéis ao Delphi 7, correções de bugs legados, ordenação clicável em todos os grids, CPF/CNPJ e CEP Correios, e 8 novos relatórios RDLC (+ reuso de Duplicata e Recibo) — 18/18 PDFs validados |
| **Etapa 5:** Estoque, Ferramentas & Formulação (`Posição do Estoque`, `Matéria-Prima`, `Entrada/Saída MP`, `Doc. Transferência`, `Conferir Pedido`, `Formulação`, `Ordem de Fabricação`, + 7 telas de Ferramentas) + 10 RDLCs | **Concluído** | 13 novas telas (+ 3 atalhos), 5 repositórios transacionais, correção de todos os bugs legados (estornos atômicos, 4 casas decimais em pigmentos, permissão `NIVEL 1`, expansão em memória p/ operários) e 28/28 relatórios RDLC validados em PDF |
| **Etapa 6:** Fechamento e Resultado de Obras (`Fechamento / Resultado de Obra [F6]`, `Posição Financeira da Obra`, DRE, Gráficos, Mobilização e Plano de Faturamento) + 6 RDLCs | **Concluído** | Motor SQL agregado sem N+1, diagnóstico automático `LUCRO` / `A RECEBER` / `PREJUÍZO` (Caixa e Competência), correção dos 11 bugs críticos do legado (`FechaObraOF`, `FechaObra`, `finalfinanc`, `RelFinalProdFab`), encargos/HE/jornada parametrizáveis, gráficos nativos e **34/34 relatórios RDLC** validados em PDF |
| **Etapa 7A:** Financeiro (`Contas a Receber [F7]`, `Contas a Pagar & Despesas Fixas [F8]`, `Fluxo de Caixa & Projeção [F9]`) + 3 RDLCs | **Concluído** | Baixa total/parcial com juros/desconto (sem juros negativos), integração transacional automática com Fluxo de Caixa, estorno seguro, recorrência de despesas fixas, inadimplência por parceiro, projeção 30/60/90/180d com gráfico e **37/37 relatórios RDLC** validados em PDF |
| **Etapa 7B:** Compras de Fornecedor, Comissões e Despesas de Vendedores, Controle de Horas / Ponto `[F10]` e Folha de Pagamento / Adiantamento `[F11]` + 5 RDLCs | **Concluído** | Fluxo unificado `PENDENTE → ENTREGUE → LIBERADO` com geração atômica de duplicatas no Contas a Pagar; comissões com período dinâmico `MM/yyyy`, precisão decimal, títulos efetivamente pagos, frete editável e envio em 1 clique para Contas a Pagar; ponto com soma exata `TIME_TO_SEC/3600` (sem estouro `<95h`), confirmação em lote e CSV; folha + adiantamento com parâmetros editáveis, atualização segura por `codfolha`, Salário-Família, FGTS 8%, integração Contas a Pagar e **42/42 relatórios RDLC** validados em PDF |
