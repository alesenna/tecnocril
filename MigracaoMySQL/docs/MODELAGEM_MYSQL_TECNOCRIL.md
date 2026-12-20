# Modelagem MySQL 8.0 & Estratégia de Migração (`BANCOS` + `Arquivo`) — Tecnocril

## 1. Resumo da Análise da Pasta `Arquivo` nos Fontes Delphi

Foi realizada uma varredura completa em todos os `.pas` e `.dfm` de [tecnocril_fontes_Delphi](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi) procurando referências ao alias `arqtecnocril` e ao `DataModule4`:

- **Sim, a pasta `Arquivo` é ativamente utilizada no sistema**, por meio de:
  - `DATAMOLULE04.dfm` (12 tabelas: `PROPNAP`, `PREPROP`, `faturamento`, `faturProd`, `dupreceber`, `MedicaoTOT`, `MedicaoMed`, `medicaoresumo`, `PREMATPRO`, `materiaOF`, `materiaProdOF`, `MateriaOFProdFab`);
  - As **10 telas `MT_*`** do painel `ARQUIVO` (`MT_PREPORPOSTA`, `mt_ordemserv`, `mt_Unitpedido`, `mt_pedidoconsfinal`, `MT_Faturamento`, `mt_impfat`, `mt_mudarnfat`, `MT_Cadmedicao`, `MT_EntradaTransfe`, `mt_materiaOF`);
  - As telas **`FechaObra.dfm`** (`FechaObra`, `fechaobraNprop`, `fechaObraProd`, `PREPROP`, `PREMATPRO`, `doctransmat`, `CADCONTROLEDEHORAS`, `MedicaoTOT`, `medicaoresumo`, `PROPNAP`) e **`FRELHORA.dfm`** (`CADCONTROLEDEHORAS`).

### Diagnóstico Real de Sobreposição (`BANCOS` vs `Arquivo`)

A leitura binária de 100% dos registros das 27 tabelas de `Arquivo` contra `BANCOS` revelou dois comportamentos distintos:

1. **Particionamento Histórico Real (ZERO ou mínima sobreposição — dados exclusivos em `Arquivo`):**
   - `PREPROP.DB`: `BANCOS` = 9.744 (`7500..18005`) | `Arquivo` = **5.433 (`36..6189`)** — **0 sobreposições**
   - `PREMATPRO.DB`: `BANCOS` = 21.125 | `Arquivo` = **11.882** — **0 sobreposições**
   - `PROPNAP.DB`: `BANCOS` = 5.192 | `Arquivo` = **3.264** — apenas **1 sobreposição** (3.263 exclusivos)
   - `PROPNAPRO.DB`: `BANCOS` = 15.760 | `Arquivo` = **7.740** — apenas **17 sobreposições** (7.723 exclusivos)
   - `FechaObra.DB`: `BANCOS` = 160 | `Arquivo` = **3** — **0 sobreposições**

2. **Sobreposição Parcial (registros já presentes em `BANCOS` + dezenas de registros exclusivos em `Arquivo`):**
   - `CADCONTROLEDEHORAS` (+25 exclusivos), `doctransmat` (+72), `dupreceber` (+32), `faturProd` (+51), `MateriaOFProdFab` (+66), `MedicaoMed` (+17), `medicaoresumo` (+17), `materiaProdOF` (+8), `materiaOF` (+4), `fechaobraNprop` (+4), `MedicaoTOT` (+3), `CADOFORNE` (+2), `MateriaPrima` (+2), `faturamento` (+1).

### Decisão de Unificação no MySQL
Todas as **20 tabelas ativas de `Arquivo`** são **unificadas automaticamente** nas tabelas principais do MySQL com a coluna:
```sql
origem_arquivo TINYINT(1) NOT NULL DEFAULT 0 -- 0 = BANCOS (Producao), 1 = Arquivo (Historico)
```
O migrador importa primeiro `BANCOS` (`origem_arquivo = 0`, preservando sempre a versão mais atual em caso de sobreposição) e em seguida importa `Arquivo` (`origem_arquivo = 1` via `INSERT IGNORE`), trazendo **~28.500 registros históricos exclusivos** sem nenhuma duplicidade e eliminando a necessidade de manter telas `MT_*` duplicadas no C#.

---

## 2. Estrutura do Schema MySQL (`tecnocril` — 84 Tabelas)

- **Charset/Collation:** `utf8mb4` / `utf8mb4_unicode_ci` | **Engine:** `InnoDB`
- **Prefixos por Domínio:**
  - `cad_*` (10 tabelas) — Cadastros Base
  - `com_*` (8 tabelas) — Comercial (Propostas, Pedidos, NF Antiga)
  - `prod_*` (6 tabelas) e `est_*` (4 tabelas) — Indústria, Formulação, OF e Estoque/Transferências
  - `fer_*` (7 tabelas) — Controle de Ferramentas
  - `obra_*` (10 tabelas) — Fornecimentos, Medições, Empreiteiros e Fechamento de Obras
  - `fat_*` (2 tabelas) — Faturamento
  - `fin_*` (17 tabelas) — Contas a Receber/Pagar, Compras, Despesas, Comissões e Fluxo de Caixa
  - `rh_*` (14 tabelas) — Funcionários, Cargos, Controle de Horas e Folha de Pagamento
  - `sys_*` (6 tabelas) — `sys_niveis`, `sys_usuarios`, `sys_configuracoes`, `sys_ftp`, `sys_sequenciadores` *(consolida `tabcodigos.DB` + `codigos.DB`)* e `sys_audit_log` *(substitui o arquivo texto `Set.dll`)*

### Tabelas Paradox Descartadas (11 de 95)
- **4 temporárias/reparo Paradox:** `resttem1.DB`, `resttem2.DB`, `resttem3.DB`, `VERIFY.DB`.
- **7 do emissor NF matricial LPT1 inativo (fora do `TECNOCRIL.dpr`):** `TBNTF_SAIDA.DB`, `TBNTF_SAIDA_ITEM.DB`, `TBNTF_SAIDA_SRV_ITEM.DB`, `TBNAT_OPERACAO.DB`, `TBMODELODOC.DB`, `TBMODELODOC_ITEM.DB`, `NumeroNF.DB`.

---

## 3. Arquivos Gerados

- **Mapeamento fonte única:** `c:\Alessandro\Tecnocril\MigracaoMySQL\table_mapping.json`
- **DDL do Banco (84 tabelas + PKs + Índices):** `c:\Alessandro\Tecnocril\MigracaoMySQL\sql\01_schema_tecnocril.sql`
- **Diagnóstico de Órfãos + Foreign Keys:** `c:\Alessandro\Tecnocril\MigracaoMySQL\sql\02_foreign_keys_tecnocril.sql`
- **Migrador C# (.NET Framework 4.8):** `c:\Alessandro\Tecnocril\MigracaoMySQL\TecnocrilMigrador\`
