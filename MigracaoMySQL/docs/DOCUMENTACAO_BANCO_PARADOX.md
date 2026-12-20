# Documentação Técnica do Banco de Dados Paradox — Sistema Tecnocril (AS-IS)

> [!NOTE]
> Este documento apresenta o mapeamento **exclusivo e exaustivo** do banco de dados legado em **Paradox 7** do sistema Tecnocril, extraído diretamente dos cabeçalhos binários (`.DB`, `.PX`, `.XG*`, `.MB`) de [BANCOS_ATUAL](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/BANCOS_ATUAL) e [Arquivo](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Arquivo) e cruzado com os `DataModules`, `MasterSource`/`MasterFields` e consultas SQL do código-fonte Delphi 7 em [tecnocril_fontes_Delphi](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi).
>
> **Objetivo atual:** Documentação fiel do estado *AS-IS* (tabelas, campos, tipos, chaves, índices, sequenciadores e ligações) para embasar a próxima etapa de **modelagem MySQL + script DDL + ferramenta de migração (ETL)**.

---

## 1. Visão Geral e Volumetria do Banco Paradox

| Característica | Base Principal (`BANCOS_ATUAL`) | Arquivo Morto (`Arquivo`) |
| :--- | :---: | :---: |
| **Alias BDE** | `TECNOCRIL` | `arqtecnocril` |
| **DataModules Associados** | `DataModule1`, `DataModule2`, `DataModule3` | `DataModule4` |
| **Formato / Versão Paradox** | Paradox 7 (`Version = 12`, CodePage 1252) | Paradox 7 (`Version = 12`, CodePage 1252) |
| **Quantidade de Tabelas (`.DB`)** | **95 tabelas** | **27 tabelas** (subconjunto histórico) |
| **Total de Colunas Mapeadas** | **1.353 colunas** | — |
| **Total de Registros** | **463.392 registros** | **110.546 registros** |
| **Tamanho Total dos `.DB` (dados)** | **216,02 MB** | **64,38 MB** |
| **Tamanho Total dos `.MB` (BLOB/Memo)** | **61,41 MB** *(destaque: `PROPNAP.MB` = 51,9 MB)* | **14,08 MB** |

> [!TIP]
> **Pasta `BANCOS` vs `BANCOS_ATUAL`:** Ambas possuem as mesmas 95 tabelas, porém `BANCOS_ATUAL` é o snapshot mais recente (17 tabelas operacionais possuem mais registros em `BANCOS_ATUAL` — ex.: `CADCLIENTE` 6.157 vs 6.100, `doctransmat` 49.158 vs 48.669, `dupreceber` 12.340 vs 12.116, `faturamento` 6.840 vs 6.775). Toda a volumetria deste documento usa `BANCOS_ATUAL`.

---

## 2. Diagramas Entidade-Relacionamento (ER) por Domínio

Como o Paradox não impõe integridade referencial física (`FOREIGN KEY`), todas as ligações abaixo foram **comprovadas diretamente no código Delphi** (propriedades `MasterSource`/`MasterFields`, índices secundários `.XG*`, filtros e cláusulas `JOIN`/`WHERE`).

### 2.1. Domínio Comercial & Cadastros Base
```mermaid
erDiagram
    CADCLIENTE ||--o{ PROPNAP : "CODCLIENTE"
    CADCLIENTE ||--o{ PREPROP : "CODCLIENTE"
    CADCLIENTE ||--o{ FICHACLIENTE : "CODIGO"
    cadvendedor ||--o{ CADCLIENTE : "Codvendedor"
    cadvendedor ||--o{ PROPNAP : "Codvendedor"
    cadvendedor ||--o{ PREPROP : "Codvendedor"
    CondPag ||--o{ PREPROP : "Condpgto"
    PROPNAP ||--o{ PROPNAPRO : "CODIGO = CODPROPOSTA"
    PROPNAP ||--o{ PROPFOTOS : "CODIGO = Codproposta"
    PROPNAP ||--o| PREPROP : "Aprovacao (copia PROPN)"
    PREPROP ||--o{ PREMATPRO : "CODIGO = CODPROPOSTA"
    PREPROP ||--o{ CADOFORNE : "TIPOPED / Nproposta"
    MATERIAL ||--o{ MATERIALJUNTO : "CODIGOMAT = Codprod"
    MATERIAL ||--o{ PREMATPRO : "CODIGOMAT = Codprod"
    COR ||--o{ PREMATPRO : "CODCOR"
    PROPOSTA ||--o{ PROPMATFICHA : "CODIGO = CODPROPOSTA"
```

### 2.2. Domínio Indústria, Formulação, Estoque & Ferramentas
```mermaid
erDiagram
    CADFORNEC ||--o{ MateriaPrima : "Codigo = Codfornecedor"
    CADFORNEC ||--o{ materiaEntrada : "Codigo = CodFornecedor"
    MateriaPFormulacao ||--o{ MateriaProdutoForm : "Codformulacao"
    MateriaPrima ||--o{ MateriaProdutoForm : "Codmateriaprima"
    MATERIAL ||--o| MateriaPFormulacao : "Codformulacao"
    COR ||--o| MateriaPFormulacao : "Codformulacao"
    PREPROP ||--o{ materiaOF : "CODIGO = Codpedido"
    materiaOF ||--o{ materiaProdOF : "CodigoOF = CodOF"
    materiaOF ||--o{ MateriaOFProdFab : "CodigoOF = CodOF"
    MateriaPrima ||--o{ MateriaOFProdFab : "Codmateriaprima"
    materiaEntrada ||--o{ MateriaEntradaProd : "Codigo = Codentrada"
    MateriaPrima ||--o{ MateriaEntradaProd : "Codmateriaprima"
    PREPROP ||--o{ doctransmat : "CODIGO = Codproposta"
    MATERIAL ||--o{ doctransmat : "CODIGOMAT = Codmaterial"
    materiaEntrada ||--o{ FerraEntradaferra : "Codigo = Codentrada"
    ferramenta ||--o{ FerraEntradaferra : "Codferramenta"
    Func ||--o{ FerramentaFunc : "CodFunc = Codfunc"
    PREPROP ||--o{ FerramentaFunc : "CODIGO = Codprop"
    FerramentaFunc ||--o{ ferramentaFuncFerra : "CodFerraFunc"
    ferramenta ||--o{ ferramentaFuncFerra : "Codferramenta"
    FerramentaPerda ||--o{ ferraPerdaFerra : "CodFerraFunc = CodFerraPerda"
    ferramenta ||--o{ ferraPerdaFerra : "Codferramenta"
```

### 2.3. Domínio Obras, Faturamento & Financeiro
```mermaid
erDiagram
    PREPROP ||--o{ MedicaoTOT : "CODIGO = Codproposta"
    MedicaoTOT ||--o{ MedicaoMed : "Codigo = Codmed"
    MedicaoTOT ||--o{ medicaoresumo : "Codigo = Codmed"
    PREPROP ||--o{ levantobraemp : "CODIGO = Codprop"
    levantobraemp ||--o{ levantobraempProd : "Codigo = Codlevant"
    FechaObra ||--o{ fechaobraNprop : "Codigo = Codfechaobra"
    FechaObra ||--o{ fechaObraProd : "Codigo = Codfecha"
    FechaObra ||--o{ fechaObra_func : "Codigo = Codfechaobra"
    FechaObra ||--o{ planofaturamento : "Codigo = Codpedido2"
    PREPROP ||--o{ fechaobraNprop : "CODIGO = CodProp"
    PREPROP ||--o{ faturamento : "CODIGO = Codproposta"
    faturamento ||--o{ faturProd : "Codfatn = Codfat"
    faturamento ||--o{ dupreceber : "Codfatn = Codpedido2"
    CADFORNEC ||--o{ Comprafor : "Codigo = CodFornecedor"
    Comprafor ||--o{ Prodcomprafor : "Codigo = Codpedido1"
    Comprafor ||--o{ dupPAGAR : "Cod2Pedido = Codpedido2"
    cadvendedor ||--o{ comimes : "Codvendedor = Codvend"
    comimes ||--o{ comvendedor : "Codmes"
    comimes ||--o{ despvendedor : "Codmes"
    Tabtotdespres ||--o{ tabtotaldesp : "Codigo = Codres"
    fluxomes ||--o{ fluxo : "Codmesfluxo"
    fluxofecha ||--o{ fluxo : "Data"
```

### 2.4. Domínio RH, Controle de Horas, Folha & Segurança
```mermaid
erDiagram
    niveis ||--o{ acesso : "Codnivel = CODNIVEL"
    Func ||--o{ dependente : "CodFunc = Codfunc"
    Func ||--o{ Func_especialidade : "CodFunc = Codfunc"
    Func ||--o{ func_ocorrencias : "CodFunc = Codfunc"
    Func ||--o{ CADCONTROLEDEHORAS : "CodFunc = Codfun"
    Func ||--o{ folhapgtofunc : "CodFunc = Codfunc"
    Func ||--o{ fechaObra_func : "CodFunc = Codfunc"
    CADOFORNE ||--o{ CADCONTROLEDEHORAS : "Codfornecimento = Codforne"
    CADATIV ||--o{ CADOFORNE : "Codatividade"
    CADATIV ||--o{ CADCONTROLEDEHORAS : "Codatividade"
```

---

## 3. Matriz Consolidada de Relacionamentos (Ligações)

| # | Tabela Pai | Coluna Pai | Tabela Filha | Coluna Filha | Origem Comprovada | Observação / Tipo |
| :-: | :--- | :--- | :--- | :--- | :--- | :--- |
| 1 | `niveis` | `Codnivel` | `acesso` | `CODNIVEL` | `Senha.pas` (Filter) | `Number(8)` -> `Number(8)` |
| 2 | `CADCLIENTE` | `Codigo` | `PROPNAP` | `CODCLIENTE` | `PREPORPOSTA.pas` | `AutoInc(4)` -> `Number(8)` |
| 3 | `CADCLIENTE` | `Codigo` | `PREPROP` | `CODCLIENTE` | `ordemserv` / `Unitpedido` | `AutoInc(4)` -> `Number(8)` |
| 4 | `CADCLIENTE` | `Codigo` | `faturamento` | `Codcliente` | `Faturamento.pas` | `AutoInc(4)` -> `Number(8)` |
| 5 | `CADCLIENTE` | `Codigo` | `dupreceber` | `Codcliente` | `Faturamento` / `pedidoconsfinal` | `AutoInc(4)` -> `Number(8)` |
| 6 | `CADCLIENTE` | `Codigo` | `FICHACLIENTE` | `CODIGO` | `UnitFICHACLI.pas` | `AutoInc(4)` -> `Number(8)` |
| 7 | `cadvendedor` | `Codvendedor` | `CADCLIENTE` | `Codvendedor` | `CadCli.pas` | `Number(8)` -> `Number(8)` |
| 8 | `cadvendedor` | `Codvendedor` | `PROPNAP` / `PREPROP` | `Codvendedor` | `PREPORPOSTA` / `ordemserv` | `Number(8)` -> `Number(8)` |
| 9 | `cadvendedor` | `Codvendedor` | `comimes` | `Codvend` | `Fichavend.pas` | `Number(8)` -> `Number(8)` |
| 10 | `comimes` | `Codmes` | `comvendedor` | `Codmes` | `DATAMOLULE02.dfm` (M-D) | `Alpha(20)` -> `Alpha(20)` |
| 11 | `comimes` | `Codmes` | `despvendedor` | `Codmes` | `Fichavend.dfm` (M-D) | ⚠️ `Alpha(20)` -> `Alpha(15)` |
| 12 | `PROPNAP` | `CODIGO` | `PROPNAPRO` | `CODPROPOSTA` | `DATAMOLULE02.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 13 | `PROPNAP` | `CODIGO` | `PROPFOTOS` | `Codproposta` | `PREPORPOSTA.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 14 | `PREPROP` | `CODIGO` | `PREMATPRO` | `CODPROPOSTA` | `DATAMOLULE02/03/04.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 15 | `PREPROP` | `CODIGO` | `doctransmat` | `Codproposta` | `FechaObra` / `RelFinalProdFab` (M-D) | `Number(8)` -> `Number(8)` |
| 16 | `PREPROP` | `CODIGO` | `MedicaoTOT` | `Codproposta` | `MedicaoObra` / `fichaobra` (M-D) | `Number(8)` -> `Number(8)` |
| 17 | `PREPROP` | `CODIGO` | `faturamento` | `Codproposta` | `fichaobra` / `FechaObraOF` (M-D) | `Number(8)` -> `Number(8)` |
| 18 | `PREPROP` | `CODIGO` | `dupreceber` | `Codpedido2` / `Codigopedido` | `pedidoconsfinal.dfm` (M-D) | ⚠️ `Number(8)` -> `Alpha(10)` (Cons. Final!) |
| 19 | `PREPROP` | `CODIGO` | `materiaOF` | `Codpedido` | `materiaOF.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 20 | `PREPROP` | `CODIGO` | `materiaProdOF` | `CodProposta` | `EntradaTransfe` / `RelFinalProdFab` | `Number(8)` -> `Number(8)` |
| 21 | `PREPROP` | `CODIGO` | `levantobraemp` | `Codprop` | `finalfinanc.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 22 | `PREPROP` | `CODIGO` | `FerramentaFunc` | `Codprop` | `ferraObra.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 23 | `PREPROP` | `TIPOPED` | `CADCONTROLEDEHORAS` | `Codforne` | `FechaObra.dfm` / `FechaObraOF.pas` (M-D + SQL) | ⚠️ `Alpha(15)` -> `Alpha(10)` (via código OS/Fornecimento) |
| 24 | `MATERIAL` | `CODIGOMAT` | `MATERIALJUNTO` | `Codprod` | `Unit1.dfm` / `ordemserv.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 25 | `MATERIAL` | `CODIGOMAT` | `PREMATPRO` / `PROPNAPRO` | `Codprod` | `PREPORPOSTA` / `ordemserv` | `Number(8)` -> `Number(8)` |
| 26 | `MATERIAL` | `CODIGOMAT` | `doctransmat` | `Codmaterial` | `PosicaoEstoque` / `UnitDocTrans` | `Number(8)` -> `Number(8)` |
| 27 | `MateriaPFormulacao` | `Codformulacao` | `MateriaProdutoForm` | `Codformulacao` | `materiaFormulacao.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 28 | `MateriaPrima` | `Codmateriaprima` | `MateriaProdutoForm` | `Codmateriaprima` | `materiaFormulacao.pas` | `Number(8)` -> `Number(8)` |
| 29 | `MateriaPrima` | `Codmateriaprima` | `MateriaOFProdFab` | `Codmateriaprima` | `PosicaoEstoque.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 30 | `MateriaPrima` | `Codmateriaprima` | `MateriaEntradaProd` | `Codmateriaprima` | `PosicaoEstoque.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 31 | `MateriaPrima` | `Codmateriaprima` | `Prodcomprafor` | `Produto` | `PosicaoEstoque.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 32 | `materiaOF` | `CodigoOF` | `materiaProdOF` | `CodOF` | `DATAMOLULE03/04.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 33 | `materiaOF` | `CodigoOF` | `MateriaOFProdFab` | `CodOF` | `DATAMOLULE03/04.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 34 | `materiaEntrada` | `Codigo` | `MateriaEntradaProd` | `Codentrada` | `DATAMOLULE03.dfm` (M-D) | `Number(8)` -> `Number(8)` (quando `MatePouFerra='M'`) |
| 35 | `materiaEntrada` | `Codigo` | `FerraEntradaferra` | `Codentrada` | `DATAMOLULE03.dfm` (M-D) | `Number(8)` -> `Number(8)` (quando `MatePouFerra='F'`) |
| 36 | `ferramenta` | `Codferramenta` | `FerraEntradaferra` | `CodFERRAMENTA` | `PosicaoFerramenta.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 37 | `ferramenta` | `Codferramenta` | `ferramentaFuncFerra` | `Codferramenta` | `PosicaoFerramenta.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 38 | `ferramenta` | `Codferramenta` | `ferraPerdaFerra` | `Codferramenta` | `PosicaoFerramenta.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 39 | `FerramentaFunc` | `CodFerraFunc` | `ferramentaFuncFerra` | `CodFerraFunc` | `DATAMOLULE03.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 40 | `FerramentaPerda` | `CodFerraFunc` | `ferraPerdaFerra` | `CodFerraPerda` | `DATAMOLULE03.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 41 | `MedicaoTOT` | `Codigo` | `MedicaoMed` | `Codmed` | `DATAMOLULE03/04.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 42 | `MedicaoTOT` | `Codigo` | `medicaoresumo` | `Codmed` | `DATAMOLULE03/04.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 43 | `levantobraemp` | `Codigo` | `levantobraempProd` | `Codlevant` | `DATAMOLULE02.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 44 | `FechaObra` | `Codigo` | `fechaobraNprop` | `Codfechaobra` | `FechaObra` / `FechaObraOF` (M-D) | `Number(8)` -> `Number(8)` |
| 45 | `FechaObra` | `Codigo` | `fechaObraProd` | `Codfecha` | `FechaObra` / `FechaObraOF` (M-D) | `Number(8)` -> `Number(8)` |
| 46 | `FechaObra` | `Codigo` | `fechaObra_func` | `Codfechaobra` | `FechaObraOF.dfm` (M-D + SQL) | `Number(8)` -> `Number(8)` |
| 47 | `FechaObra` | `Codigo` | `planofaturamento` | `Codpedido2` | `FechaObraOF.dfm` (M-D) | ⚠️ `Number(8)` -> `Alpha(10)` |
| 48 | `fechaobraNprop` | `CodProp` | `PREPROP` | `CODIGO` | `FechaObraOF.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 49 | `fechaobraNprop` | `NProposta` | `PROPNAP` | `PROPN` | `FechaObraOF.dfm` (M-D) | ⚠️ `Alpha(10)` -> `Alpha(15)` |
| 50 | `faturamento` | `Codfatn` | `faturProd` | `Codfat` | `DATAMOLULE02/04.dfm` (M-D) | ⚠️ `Alpha(15)` -> `Alpha(10)` |
| 51 | `faturamento` | `Codfatn` | `dupreceber` | `Codpedido2` | `DATAMOLULE02/04.dfm` + SQL JOIN | ⚠️ `Alpha(15)` -> `Alpha(10)` (e `Codproposta = Codigopedido`) |
| 52 | `CADFORNEC` | `Codigo` | `Comprafor` | `CodFornecedor` | `Formpedidofor.pas` | `AutoInc(4)` -> `Number(8)` |
| 53 | `Comprafor` | `Codigo` | `Prodcomprafor` | `Codpedido1` | `Formpedidofor` / `CONFPEDIDO` (M-D) | `Number(8)` -> `Number(8)` |
| 54 | `Comprafor` | `Cod2Pedido` | `dupPAGAR` | `Codpedido2` | `Formpedidofor` / `Formcomprafor` (M-D) | ⚠️ `Alpha(15)` -> `Alpha(10)` |
| 55 | `Tabtotdespres` | `Codigo` | `tabtotaldesp` | `Codres` | `RelFinaltotalfixa.dfm` (M-D) | `AutoInc(4)` -> `Number(8)` |
| 56 | `fluxomes` | `Codmesfluxo` | `fluxo` | `Codmesfluxo` | `FluxoMes.dfm` (M-D) | `Number(8)` -> `Number(8)` |
| 57 | `fluxofecha` | `Data` | `fluxo` | `Data` | `FluxoMov.dfm` (M-D) | `Date(4)` -> `Date(4)` |
| 58 | `Func` | `CodFunc` | `dependente` | `Codfunc` | `CadFunc.dfm` (M-D) | `AutoInc(4)` -> `Number(8)` |
| 59 | `Func` | `CodFunc` | `Func_especialidade` | `Codfunc` | `CadFunc.dfm` (M-D + SQL) | `AutoInc(4)` -> `Number(8)` |
| 60 | `Func` | `CodFunc` | `func_ocorrencias` | `Codfunc` | `CadFunc.dfm` (M-D) | `AutoInc(4)` -> `Number(8)` |
| 61 | `Func` | `CodFunc` | `CADCONTROLEDEHORAS` | `Codfun` | `FechaObraOF.pas` (SQL) / `fconfirma` | `AutoInc(4)` -> `Number(8)` |
| 62 | `Func` | `CodFunc` | `folhapgtofunc` | `Codfunc` | `Unit2.pas` / `Adiantsal.pas` (SQL) | `AutoInc(4)` -> `Number(8)` |
| 63 | `Func` | `CodFunc` | `fechaObra_func` | `Codfunc` | `FechaObraOF.pas` (SQL) | `AutoInc(4)` -> `Number(8)` |
| 64 | `CADOFORNE` | `Codfornecimento` | `CADCONTROLEDEHORAS` | `Codforne` | `ffornecimento.pas` (SQL) | `Alpha(10)` -> `Alpha(10)` |
| 65 | `CADATIV` | `Codatividade` | `CADOFORNE` / `CADCONTROLEDEHORAS` | `Codatividade` | `FHORAS.pas` / `FResumo.pas` | `Alpha(6)` -> `Alpha(6)` |
| 66 | `PROPOSTA` | `CODIGO` | `PROPMATFICHA` | `CODPROPOSTA` | `UnitPROPOSTA.pas` | `AutoInc(4)` -> `Number(8)` |
| 67 | `TBNTF_SAIDA` | `NUMNTF` | `TBNTF_SAIDA_ITEM` / `SRV_ITEM` | `NUMNTF` | `mt_nf_novo.pas` *(OFF)* | `LongInt(4)` -> `LongInt(4)` |
| 68 | `TBMODELODOC` | `MODDOC` | `TBMODELODOC_ITEM` | `MODDOC` | `mt_nf_novo.pas` *(OFF)* | `Alpha(5)` -> `Alpha(5)` |

---

## 4. Mapeamento das Tabelas de Sequência Manual (`tabcodigos.DB` e `codigos.DB`)

No Paradox, o sistema controla manualmente a geração de chaves primárias e números de documentos por meio de **duas tabelas de registro único** (`tabcodigos.DB` com 46 campos e `codigos.DB` com 10 campos).

### 4.1. `tabcodigos.DB` (46 contadores — usado em `DataModule1` e `DataModule2`)

| Campo em `tabcodigos.DB` | Tabela Destino | Coluna Destino | Finalidade |
| :--- | :--- | :--- | :--- |
| `Codpreprop` | `PREPROP` | `CODIGO` | PK de Proposta Aprovada / OS / Pedido |
| `Codproposta` | `PROPOSTA` | `CODIGO` | Legado (NF Antiga) |
| `Codnproposta` | `PROPNAP` | `PROPN` | Numeração comercial visível da Proposta |
| `Codpedido` | `PREPROP` | `PEDIDON` | Numeração oficial de Pedido (Tipo 1) |
| `CodpedidoSN` | `PREPROP` | `PEDIDON` | Numeração alternativa de Pedido (Tipo 2 / S/N) |
| `Codnfantiga` | `PROPOSTA` | `NFNUMERO` | Numeração de NF Antiga |
| `Codprematpro` | `PREMATPRO` | `CODIGOMAT` | PK dos itens de Proposta Aprovada/Pedido |
| `CodpropNap` | `PROPNAP` | `CODIGO` | PK da Pré-Proposta / Proposta Não Aprovada |
| `CodPropNAPpro` | `PROPNAPRO` | `CODIGOMAT` | PK dos itens de Pré-Proposta |
| `Codfaturamento` | `faturamento` | `Codigo` | PK do Faturamento |
| `Codprodfaturamento` | `faturProd` | `Codprodfat` | PK dos itens de Faturamento |
| `Codprod` | `MATERIAL` | `CODIGOMAT` | PK do Cadastro de Produtos |
| `CodMateExtra` | `MATERIALJUNTO` | `Codigo` | PK de Materiais Associados |
| `Codcor` | `COR` | `CODCOR` | PK do Cadastro de Cores |
| `Codcomprafor` | `Comprafor` | `Codigo` | PK de Pedido/Compra Fornecedor |
| `Codprodcompfor` | `Prodcomprafor` | `Codigoprodped` | PK de Itens de Compra Fornecedor |
| `Codfluxo` | `fluxo` | `Codfluxo` | PK de Lançamento no Fluxo de Caixa |
| `Codfluxofecha` | `fluxofecha` | `Codfechacaixa` | PK de Fechamento Diário do Caixa |
| `Codmesfluxo` | `fluxomes` | `Codmesfluxo` | PK de Fechamento Mensal do Caixa |
| `Coddespfixa` | `caddespfixa` | `Coddespfixa` | PK de Despesa Fixa |
| `Codcondpgto` | `CondPag` | `CodCondPag` | Contador auxiliar de Cond. Pgto (`CondPag` usa `AutoInc`) |
| `Codcadfunc` | `cadvendedor` | `Codvendedor` | PK de Vendedores (`Cadvend.pas`) |
| `Codacesso` | `acesso` | `Codacesso` | PK de Usuários |
| `Codnivel` | `niveis` | `Codnivel` | PK de Níveis de Acesso |
| `Codmedtot` | `MedicaoTOT` | `Codigo` | PK de Medição de Obra |
| `Codmedmed` | `MedicaoMed` | `Codigo` | PK de Detalhe de Medição |
| `Codmedresumo` | `medicaoresumo` | `Codigo` | PK de Resumo de Medição |
| `Codmateriaprima` | `MateriaPrima` | `Codmateriaprima` | PK de Matéria-Prima |
| `Codformulacao` | `MateriaPFormulacao` | `Codformulacao` | PK de Formulação |
| `Codprodformulacao` | `MateriaProdutoForm` | `Codprodform` | PK de Itens de Formulação |
| `CodOF` | `materiaOF` | `CodigoOF` | PK de Ordem de Fabricação |
| `CodProdOF` | `materiaProdOF` | `Codprodof` | PK de Produtos da OF |
| `CodmateriaOF` | `MateriaOFProdFab` | `Codprodform` | PK de Matérias-Primas da OF |
| `CodEntMerc` | `materiaEntrada` | `Codigo` | PK de Entrada de Mercadoria/Ferramenta |
| `CodEntMercProd` | `MateriaEntradaProd` | `Codigo` | PK de Itens de Entrada de Matéria-Prima |
| `Codferramenta` | `ferramenta` | `Codferramenta` | PK de Ferramentas |
| `Codferrafunc` | `FerramentaFunc` | `CodFerraFunc` | PK de Entrega de Ferramenta ao Funcionário |
| `Codferraprod` | `ferramentaFuncFerra` | `Codigo` | PK de Itens de Ferramenta Entregue |
| `CodEntFerra` | `FerraEntradaferra` | `Codigo` | PK de Itens de Compra de Ferramenta |
| `CodPerda` | `FerramentaPerda` | `CodFerraFunc` | PK de Perda de Ferramentas |
| `CodPerdaFerra` | `ferraPerdaFerra` | `Codigo` | PK de Itens de Perda de Ferramentas |
| `CodFechaObra` | `FechaObra` | `Codigo` | PK de Fechamento de Obra |
| `CodFechaObraProd` | `fechaObraProd` | `Codigo` | PK de Produtos no Fechamento de Obra |
| `CodFechaObraNProp` | `fechaobraNprop` | `Codigo` | PK de Propostas Vinculadas ao Fechamento |
| `Codlevemp` | `levantobraemp` | `Codigo` | PK de Levantamento de Empreiteiro |
| `Codlevempprod` | `levantobraempProd` | `Codigo` | PK de Itens de Empreiteiro |

### 4.2. `codigos.DB` (10 contadores — usado no módulo de Horas/Cargos/OS)

| Campo em `codigos.DB` | Tabela Destino | Coluna Destino | Unit(s) |
| :--- | :--- | :--- | :--- |
| `Codacesso` | `acesso` | *(legado módulo produtividade)* | — |
| `Codcadativi` | `CADATIV` | `Cod` | `fatividade.pas` *(OFF)* |
| `Codconthoras` / `Codcadhoras` | `CADCONTROLEDEHORAS` | `COD` | `FHORAS.pas`, `FHORASEXTRA.pas` |
| `Codcadforne` | `CADOFORNE` | `Cod` | `ordemserv.pas`, `ffornecimento.pas` |
| `Codcadfunc` | `Func` | *(legado — hoje usa `AutoInc`)* | — |
| `Codcadsetor` | `SETOR` | `Codsetor` | — |
| `Codcadfuncao` | `FUNCAO` | `CodFUNCAO` | `cadastrofuncao.pas` |
| `CODOSDEOF` | `OSdeOF` | `CodOSdeOF` | `ffornecimento.pas` |
| `Codpedidosn` | — | *(auxiliar)* | — |

---

## 5. Diferenças entre `BANCOS_ATUAL` e `Arquivo` (Arquivo Morto)

A pasta [Arquivo](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Arquivo) armazena 27 tabelas históricas acessadas via `DataModule4` (`arqtecnocril`). **Atenção na futura carga ETL:** 3 tabelas evoluíram em `BANCOS_ATUAL` e possuem colunas extras inexistentes em `Arquivo`:

| Tabela | Registros `BANCOS_ATUAL` | Registros `Arquivo` | Colunas existentes SOMENTE em `BANCOS_ATUAL` |
| :--- | :---: | :---: | :--- |
| `CADCONTROLEDEHORAS.DB` | 97.885 | 44.949 | `He: Alpha(1)` *(flag de Hora Extra)* |
| `FechaObra.DB` | 160 | 3 | `ValorTotalPrevisto: Currency(8)`, `PorcMedido: Number(8)`, `PorcFaturado: Number(8)`, `PorcPago: Number(8)` |
| `PROPNAP.DB` | 5.294 | 3.264 | `Tratamento: Alpha(10)`, `Apilido: Alpha(100)`, `Posidep: Alpha(1)` |

Demais 24 tabelas presentes em `Arquivo` têm estrutura idêntica à `BANCOS_ATUAL`: `CADOFORNE` (825), `doctransmat` (13.511), `dupreceber` (2.399), `faturamento` (2.211), `faturProd` (4.434), `fechaobraNprop` (7), `fechaObraProd` (0), `materiaOF` (15), `MateriaOFProdFab` (215), `MateriaPrima` (138), `materiaProdOF` (131), `MedicaoMed` (8.565), `medicaoresumo` (1.551), `MedicaoTOT` (610), `NumeroNF` (1), `PREMATPRO` (11.882), `PREPROP` (5.433), `PROPNAPRO` (7.740), `TBMODELODOC` (1), `TBMODELODOC_ITEM` (70), `TBNAT_OPERACAO` (10), `TBNTF_SAIDA` (977), `TBNTF_SAIDA_ITEM` (1.604), `TBNTF_SAIDA_SRV_ITEM` (0).

---

## 6. Anomalias Estruturais e Pontos de Atenção do Paradox

> [!WARNING]
> Achados críticos que deverão ser tratados na modelagem MySQL e no script/programa migrador:

1. **Tabelas sem Chave Primária (`PK = 0`):** `Cep.DB`, `codigos.DB`, `config.DB`, `duplicataforn.DB`, `FICHACLIENTE.DB`, `ftp.DB`, `resttem3.DB`, `SCANNERNFFORN.DB`, `tabcodigos.DB`, `TBNTF_SAIDA.DB`, `TBNTF_SAIDA_ITEM.DB`, `TBNTF_SAIDA_SRV_ITEM.DB`, `VERIFY.DB`.
2. **Tipagem `Number(8)` (IEEE Double 64-bit) para IDs e Valores Monetários:** O Paradox armazena quase todos os códigos manuais (`CODIGO`, `Codproposta`, `Codfunc`) e vários campos financeiros (`Valor`, `Totalpago`, `ValorBruto`) como `Number(8)` (`double`), enquanto outras tabelas usam `AutoInc(4)` ou `Currency(8)`. Na migração, IDs devem ser convertidos para `INT`/`BIGINT` e valores monetários para `DECIMAL(15,2)`/`DECIMAL(15,4)`.
3. **Divergências de Tipo/Tamanho entre Chaves Pai e Filha:**
   - `faturamento.Codfatn` (`Alpha(15)`) -> `faturProd.Codfat` (`Alpha(10)`) e `dupreceber.Codpedido2` (`Alpha(10)`)
   - `Comprafor.Cod2Pedido` (`Alpha(15)`) -> `dupPAGAR.Codpedido2` (`Alpha(10)`)
   - `PREPROP.CODIGO` (`Number(8)`) -> `dupreceber.Codpedido2` (`Alpha(10)`) em vendas de Consumidor Final
   - `PREPROP.TIPOPED` (`Alpha(15)`) -> `CADCONTROLEDEHORAS.Codforne` (`Alpha(10)`)
   - `cadvendedor.Codvendedor` (`Number(8)`) -> `dupreceber.Codvendedor` (`Alpha(20)`) e `comvendedor.Codvendedor` (`Alpha(15)`)
   - `comimes.Codmes` (`Alpha(20)`) -> `despvendedor.Codmes` (`Alpha(15)`)
   - `fechaobraNprop.NProposta` (`Alpha(10)`) -> `PROPNAP.PROPN` (`Alpha(15)`)
4. **Nomes de Colunas com Acentos, Espaços ou Caracteres Especiais:** `cadvendedor.Endereço`, `COMPRAFORNECEDOR.NºDANF`, `COMPRAFORNECEDOR.VALOR DA NOTA`, `fluxo.Período`, `MATERIALJUNTO.Kgr/m2`, além de erros de grafia herdados (`Apilido`, `Comfirmado`, `Silga`, `Entrege`, `Entadoretirada`, `Excedou`, `Qudematotal`, `Salario_famiia_vpg1`).
5. **Campos Binários / BLOB (`.MB`):**
   - **Memos de Texto (`MemoBlob`):** Presentes em 27 tabelas — maior volume em `PROPNAP.MB` (**51,9 MB**), `PREPROP.MB` (2,6 MB) e `ObsProposta.MB` (416 KB).
   - **Imagens/OLE (`Graphic` / `OLE`):** `PROPFOTOS.DB` (`Imagem`, `Imagemole` — 880 KB, 3 registros) e `SCANNERNFFORN.DB` (`SCANNERNF` — 4 KB, 3 registros).
6. **Possível Colisão de PKs ao Unificar `BANCOS_ATUAL` + `Arquivo`:** Se os dados históricos de `Arquivo` forem importados junto com `BANCOS_ATUAL` para uma base unificada MySQL, será obrigatório verificar sobreposição de IDs (principalmente em `PREPROP`, `PROPNAP`, `faturamento`, `dupreceber`, `MedicaoTOT`, `CADCONTROLEDEHORAS`, `doctransmat`).

---

## 7. Dicionário Completo de Tabelas e Campos (`BANCOS_ATUAL` — 95 Tabelas)

**Legenda de Tipos Paradox:** `Alpha(n)` = Texto ANSI (CodePage 1252) até `n` bytes | `AutoInc(4)` = Inteiro auto-incremento 32-bit | `LongInt(4)` = Inteiro 32-bit | `ShortInt(2)` = Inteiro 16-bit | `Number(8)` = Ponto flutuante 64-bit (usado tanto para IDs quanto para decimais/quantidades) | `Currency(8)` = Valor monetário 64-bit | `Date(4)` = Data | `Time(4)` = Hora | `Timestamp(8)` = Data+Hora | `Logical(1)` = Booleano | `MemoBlob` / `Graphic` / `OLE` = BLOB armazenado em arquivo `.MB`.

### 1. Cadastros Base

#### `CADCLIENTE.DB`
- **Descrição:** Cadastro principal de clientes (construtoras, empresas e consumidores finais).
- **Volumetria:** 6.157 registros (`6186 KB` + `.MB` 28 KB) | **Campos:** 20
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Codigo); XG1(RazaoSocial, Codigo); XG2(NomeFantasia, Codigo); XG3(CGC, Codigo); XG4(Bairro, Codigo); XG5(Cidade, Codigo); XG6(Estado, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | AutoInc | 4 | **PK** |
| 2 | `RazaoSocial` | Alpha | 60 |  |
| 3 | `NomeFantasia` | Alpha | 50 |  |
| 4 | `Endereco` | Alpha | 70 |  |
| 5 | `Numero` | Alpha | 10 |  |
| 6 | `Complemento` | Alpha | 10 |  |
| 7 | `Bairro` | Alpha | 50 |  |
| 8 | `Cidade` | Alpha | 30 |  |
| 9 | `Estado` | Alpha | 2 |  |
| 10 | `Telefone` | Alpha | 41 |  |
| 11 | `Fax` | Alpha | 20 |  |
| 12 | `Contato` | Alpha | 30 |  |
| 13 | `CGC` | Alpha | 20 |  |
| 14 | `INSC` | Alpha | 20 |  |
| 15 | `CEP` | Alpha | 10 |  |
| 16 | `Email` | Alpha | 50 |  |
| 17 | `DataCadastro` | Date | 4 |  |
| 18 | `Obs` | MemoBlob | 250 |  |
| 19 | `Vendedor` | Alpha | 100 |  |
| 20 | `Codvendedor` | Number | 8 |  |

#### `FICHACLIENTE.DB`
- **Descrição:** Histórico resumido legado de obras por cliente (uso mínimo — 4 registros).
- **Volumetria:** 4 registros (`4 KB`) | **Campos:** 10
- **Chave Primária (PK):** *Sem PK definida (`PK=0`)*
- **Índices Secundários (`.XG*`):** XG0(ENDOBRA); XG1(CODIGO)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CODIGO` | Number | 8 |  |
| 2 | `DATAINIOBRA` | Date | 4 |  |
| 3 | `DATAFIMOBRA` | Date | 4 |  |
| 4 | `ENDOBRA` | Alpha | 150 |  |
| 5 | `PRECO` | Number | 8 |  |
| 6 | `SALARIO` | Currency | 8 |  |
| 7 | `OBS` | Alpha | 100 |  |
| 8 | `PROPOSTA` | Alpha | 15 |  |
| 9 | `ORDEMCOMPRA` | Alpha | 15 |  |
| 10 | `VENDEDOR` | Alpha | 20 |  |

#### `CADFORNEC.DB`
- **Descrição:** Cadastro principal de fornecedores de matérias-primas, ferramentas e serviços.
- **Volumetria:** 716 registros (`578 KB` + `.MB` 8 KB) | **Campos:** 18
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Cgc, Codigo); XG1(NomeFantasia, Codigo); XG2(RazaoSocial, Codigo); XG3(Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | AutoInc | 4 | **PK** |
| 2 | `RazaoSocial` | Alpha | 60 |  |
| 3 | `NomeFantasia` | Alpha | 50 |  |
| 4 | `Endereco` | Alpha | 70 |  |
| 5 | `Numero` | Alpha | 10 |  |
| 6 | `Complemento` | Alpha | 10 |  |
| 7 | `Bairro` | Alpha | 50 |  |
| 8 | `Cidade` | Alpha | 30 |  |
| 9 | `Estado` | Alpha | 2 |  |
| 10 | `CEP` | Alpha | 10 |  |
| 11 | `Telefone` | Alpha | 20 |  |
| 12 | `Fax` | Alpha | 20 |  |
| 13 | `Contato` | Alpha | 30 |  |
| 14 | `Cgc` | Alpha | 20 |  |
| 15 | `INSC` | Alpha | 20 |  |
| 16 | `Email` | Alpha | 50 |  |
| 17 | `DataCadastro` | Date | 4 |  |
| 18 | `Obs` | MemoBlob | 250 |  |

#### `FORNPRODUTO.DB`
- **Descrição:** Relação legada de produtos por fornecedor (3 registros).
- **Volumetria:** 3 registros (`4 KB`) | **Campos:** 8
- **Chave Primária (PK):** `CODPROD`
- **Índices Secundários (`.XG*`):** XG0(CODIGOFOR, CODPROD); XG1(PRODUTO, CODPROD); XG2(NUMERONF, CODPROD)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CODPROD` | Alpha | 10 | **PK** |
| 2 | `CODIGOFOR` | Number | 8 |  |
| 3 | `PRODUTO` | Alpha | 100 |  |
| 4 | `EMBALAGEM` | Number | 8 |  |
| 5 | `PRECO` | Currency | 8 |  |
| 6 | `DOLAR` | Number | 8 |  |
| 7 | `QUANTIDADE` | Number | 8 |  |
| 8 | `NUMERONF` | Alpha | 15 |  |

#### `cadvendedor.DB`
- **Descrição:** Cadastro de vendedores internos/externos, comissão padrão e sigla.
- **Volumetria:** 9 registros (`8 KB`) | **Campos:** 23
- **Chave Primária (PK):** `Codvendedor`
- **Índices Secundários (`.XG*`):** XG0(Cartident, Codvendedor); XG1(Cpf, Codvendedor); XG2(Celular, Codvendedor); XG3(Tel, Codvendedor); XG4(Codvendedor); XG5(Sobrenome, Codvendedor); XG6(Nomevendedor, Codvendedor)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codvendedor` | Number | 8 | **PK** |
| 2 | `Nomevendedor` | Alpha | 15 |  |
| 3 | `Sobrenome` | Alpha | 50 |  |
| 4 | `Endereço` | Alpha | 50 |  |
| 5 | `Cidade` | Alpha | 20 |  |
| 6 | `Estado` | Alpha | 2 |  |
| 7 | `Cpf` | Alpha | 25 |  |
| 8 | `Cartident` | Alpha | 25 |  |
| 9 | `Comissao` | Number | 8 |  |
| 10 | `Dataadmissao` | Date | 4 |  |
| 11 | `Datademissao` | Date | 4 |  |
| 12 | `Obs` | Alpha | 250 |  |
| 13 | `Orgaoemissor` | Alpha | 5 |  |
| 14 | `Dataemissao` | Date | 4 |  |
| 15 | `Ufemissor` | Alpha | 2 |  |
| 16 | `Numero` | Alpha | 10 |  |
| 17 | `Bairro` | Alpha | 30 |  |
| 18 | `Cep` | Alpha | 20 |  |
| 19 | `Email` | Alpha | 50 |  |
| 20 | `Tel` | Alpha | 20 |  |
| 21 | `Celular` | Alpha | 20 |  |
| 22 | `Ativo` | Alpha | 5 |  |
| 23 | `Silga` | Alpha | 10 |  |

#### `MATERIAL.DB`
- **Descrição:** Catálogo de produtos acabados / revestimentos vendidos pela Tecnocril (preço/m², rendimento kg/m², dia-homem, formulação).
- **Volumetria:** 208 registros (`62 KB`) | **Campos:** 13
- **Chave Primária (PK):** `CODIGOMAT`
- **Índices Secundários (`.XG*`):** XG0(MATERIAL, CODIGOMAT); XG1(CODIGOMAT)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CODIGOMAT` | Number | 8 | **PK** |
| 2 | `CODCOR` | Alpha | 20 |  |
| 3 | `MATERIAL` | Alpha | 100 |  |
| 4 | `METROS` | Number | 8 |  |
| 5 | `COR` | Alpha | 50 |  |
| 6 | `CARTELA` | Alpha | 15 |  |
| 7 | `PRECO` | Currency | 8 |  |
| 8 | `KGRM2` | Number | 8 |  |
| 9 | `DIAHOMEM` | Number | 8 |  |
| 10 | `BOLTECNICO` | Alpha | 30 |  |
| 11 | `Faixa` | Alpha | 1 |  |
| 12 | `Codformulacao` | Number | 8 |  |
| 13 | `Ativo` | Alpha | 3 |  |

#### `MATERIALJUNTO.DB`
- **Descrição:** Materiais complementares/associados que acompanham automaticamente um produto principal em OS e Pedidos.
- **Volumetria:** 74 registros (`6 KB`) | **Campos:** 4
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Codprod, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | Number | 8 | **PK** |
| 2 | `Kgr/m2` | Number | 8 |  |
| 3 | `Codmaterial` | Number | 8 |  |
| 4 | `Codprod` | Number | 8 |  |

#### `COR.DB`
- **Descrição:** Catálogo de cores personalizadas/cartela, obra/construtora de referência, traço e vínculo com formulação.
- **Volumetria:** 736 registros (`594 KB` + `.MB` 36 KB) | **Campos:** 9
- **Chave Primária (PK):** `CODCOR`
- **Índices Secundários (`.XG*`):** XG0(CONSTRU, CODCOR); XG1(NOME, CODCOR); XG2(ENDREFERE, CODCOR); XG3(CODCOR)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CODCOR` | Number | 8 | **PK** |
| 2 | `NOME` | Alpha | 100 |  |
| 3 | `CONSTRU` | Alpha | 50 |  |
| 4 | `ENDREFERE` | Alpha | 100 |  |
| 5 | `FORMULA` | MemoBlob | 250 |  |
| 6 | `DESC` | MemoBlob | 250 |  |
| 7 | `Traco` | Number | 8 |  |
| 8 | `CODTEC` | Alpha | 20 |  |
| 9 | `Codformulacao` | Number | 8 |  |

#### `CondPag.DB`
- **Descrição:** Condições de pagamento (quantidade de parcelas e prazos em dias de Dias1 a Dias6).
- **Volumetria:** 122 registros (`16 KB`) | **Campos:** 9
- **Chave Primária (PK):** `CodCondPag`
- **Índices Secundários (`.XG*`):** XG0(CodCondPag); XG1(Descricao, CodCondPag)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CodCondPag` | AutoInc | 4 | **PK** |
| 2 | `Descricao` | Alpha | 50 |  |
| 3 | `Nparcelas` | Number | 8 |  |
| 4 | `Dias1` | Number | 8 |  |
| 5 | `Dias2` | Number | 8 |  |
| 6 | `Dias3` | Number | 8 |  |
| 7 | `Dias4` | Number | 8 |  |
| 8 | `Dias5` | Number | 8 |  |
| 9 | `Dias6` | Number | 8 |  |

#### `Cep.DB`
- **Descrição:** Base local de CEPs e logradouros para preenchimento de endereços (sem PK).
- **Volumetria:** 41.727 registros (`7590 KB`) | **Campos:** 7
- **Chave Primária (PK):** *Sem PK definida (`PK=0`)*
- **Índices Secundários (`.XG*`):** XG0(CIDADE); XG1(CEP); XG2(BAIRRO)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `REGCONTA` | Number | 8 |  |
| 2 | `TIPOLOG` | Alpha | 10 |  |
| 3 | `LOGRADOURO` | Alpha | 60 |  |
| 4 | `CIDADE` | Alpha | 60 |  |
| 5 | `BAIRRO` | Alpha | 30 |  |
| 6 | `CEP` | Alpha | 8 |  |
| 7 | `UF` | Alpha | 2 |  |

### 2. Comercial (Propostas, OS, Pedidos e NF Antiga)

#### `PROPNAP.DB`
- **Descrição:** Cabeçalho de **Propostas Não Aprovadas / Orçamentos** (com textos contratuais, observações, e-mail e anexos; possui .MB de 51,9 MB).
- **Volumetria:** 5.294 registros (`28244 KB` + `.MB` 53168 KB) | **Arquivo Morto:** 3.264 reg. | **Campos:** 57
- **Chave Primária (PK):** `CODIGO`
- **Índices Secundários (`.XG*`):** XG0(Codvendedor, CODIGO); XG1(OBRA, CODIGO); XG2(VENDEDOR, CODIGO); XG3(PEDIDON, CODIGO); XG4(RAZAOSOCIAL, CODIGO); XG5(PROPN, CODIGO); XG6(NFNUMERO, CODIGO)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CODIGO` | Number | 8 | **PK** |
| 2 | `DATA` | Date | 4 |  |
| 3 | `PROPN` | Alpha | 15 |  |
| 4 | `VENDEDOR` | Alpha | 100 |  |
| 5 | `OBRA` | Alpha | 100 |  |
| 6 | `RAZAOSOCIAL` | Alpha | 150 |  |
| 7 | `ENDERECO` | Alpha | 200 |  |
| 8 | `CGC` | Alpha | 50 |  |
| 9 | `INSC` | Alpha | 50 |  |
| 10 | `CEP` | Alpha | 15 |  |
| 11 | `TELEFONE` | Alpha | 41 |  |
| 12 | `CONTATO` | Alpha | 100 |  |
| 13 | `OUTROS` | Alpha | 100 |  |
| 14 | `TIPOPED` | Alpha | 15 |  |
| 15 | `VALORBRUTO` | Number | 8 |  |
| 16 | `NFNUMERO` | Alpha | 10 |  |
| 17 | `CODCLIENTE` | Number | 8 |  |
| 18 | `FECHADO` | Alpha | 2 |  |
| 19 | `ENGENHEIRO` | Alpha | 30 |  |
| 20 | `TELENGE` | Alpha | 20 |  |
| 21 | `CELULAR` | Alpha | 20 |  |
| 22 | `INICIOOBRA` | Date | 4 |  |
| 23 | `OBSSERVICO` | MemoBlob | 250 |  |
| 24 | `EMISSOR` | Alpha | 20 |  |
| 25 | `VALORLIQUIDO` | Number | 8 |  |
| 26 | `PEDIDON` | Number | 8 |  |
| 27 | `TRANSPOR` | Alpha | 50 |  |
| 28 | `PLACATRANSPN` | Alpha | 10 |  |
| 29 | `DATASAIDAPED` | Date | 4 |  |
| 30 | `OBSPEDIDO` | MemoBlob | 250 |  |
| 31 | `DATAEMIPEDIDO` | Date | 4 |  |
| 32 | `Condpgto` | Number | 8 |  |
| 33 | `Desccond` | Alpha | 50 |  |
| 34 | `SALOFICIAL` | Currency | 8 |  |
| 35 | `OUTROSPED` | MemoBlob | 250 |  |
| 36 | `Consfinal` | Logical | 1 |  |
| 37 | `VALORBRUTOKGR` | Currency | 8 |  |
| 38 | `VALORLIQUIDOKGR` | Currency | 8 |  |
| 39 | `Codvendedor` | Number | 8 |  |
| 40 | `NordemComp` | Alpha | 20 |  |
| 41 | `ValorDinheiro` | Currency | 8 |  |
| 42 | `Troco` | Currency | 8 |  |
| 43 | `Condicao` | Alpha | 1 |  |
| 44 | `Obsprop1` | MemoBlob | 250 |  |
| 45 | `Obsprop2` | MemoBlob | 250 |  |
| 46 | `Obsprop3` | MemoBlob | 250 |  |
| 47 | `Email` | Alpha | 100 |  |
| 48 | `Copiaemail` | Alpha | 100 |  |
| 49 | `Titulo` | Alpha | 100 |  |
| 50 | `Texto` | MemoBlob | 250 |  |
| 51 | `Anexos` | MemoBlob | 250 |  |
| 52 | `Obsprop5` | MemoBlob | 250 |  |
| 53 | `Obsprop6` | MemoBlob | 250 |  |
| 54 | `Obsprop7` | MemoBlob | 250 |  |
| 55 | `Tratamento` | Alpha | 10 |  |
| 56 | `Apilido` | Alpha | 100 |  |
| 57 | `Posidep` | Alpha | 1 |  |

#### `PROPNAPRO.DB`
- **Descrição:** Itens (produtos/cores/metragens/kg) das propostas não aprovadas (`PROPNAP`).
- **Volumetria:** 16.078 registros (`5364 KB`) | **Arquivo Morto:** 7.740 reg. | **Campos:** 21
- **Chave Primária (PK):** `CODIGOMAT`
- **Índices Secundários (`.XG*`):** XG0(CODIGOMAT); XG1(CODPROPOSTA, CODIGOMAT)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CODIGOMAT` | Number | 8 | **PK** |
| 2 | `CODPROPOSTA` | Number | 8 |  |
| 3 | `CODCOR` | Alpha | 20 |  |
| 4 | `MATERIAL` | Alpha | 100 |  |
| 5 | `METROS` | Number | 8 |  |
| 6 | `COR` | Alpha | 50 |  |
| 7 | `CARTELA` | Alpha | 15 |  |
| 8 | `PRECO` | Currency | 8 |  |
| 9 | `KGRM2` | Number | 8 |  |
| 10 | `TOTALPROD` | Currency | 8 |  |
| 11 | `ENTREGUE` | Alpha | 1 |  |
| 12 | `PARCIAL` | Alpha | 1 |  |
| 13 | `VALORIPI` | Currency | 8 |  |
| 14 | `VALORLIQPRO` | Currency | 8 |  |
| 15 | `Totalkilos` | Number | 8 |  |
| 16 | `Valorunikilo` | Currency | 8 |  |
| 17 | `KilosTransf` | Number | 8 |  |
| 18 | `KilosRest` | Number | 8 |  |
| 19 | `Codprod` | Number | 8 |  |
| 20 | `Unid` | Alpha | 3 |  |
| 21 | `UnidPedido` | Alpha | 3 |  |

#### `PROPFOTOS.DB`
- **Descrição:** Fotos técnicas (BMP/JPG/OLE) anexadas à proposta (`PROPNAP`).
- **Volumetria:** 3 registros (`4 KB` + `.MB` 880 KB) | **Campos:** 5
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Codproposta, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | AutoInc | 4 | **PK** |
| 2 | `Codproposta` | Number | 8 |  |
| 3 | `Imagem` | Graphic | 10 |  |
| 4 | `Imagemole` | OLE | 10 |  |
| 5 | `Obs` | Alpha | 255 |  |

#### `ObsProposta.DB`
- **Descrição:** Modelos de cláusulas e observações padrão (Item1..Item7) reutilizadas na montagem de propostas.
- **Volumetria:** 59 registros (`98 KB` + `.MB` 416 KB) | **Campos:** 7
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** Nenhum

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | AutoInc | 4 | **PK** |
| 2 | `Item1` | MemoBlob | 250 |  |
| 3 | `Item2` | MemoBlob | 250 |  |
| 4 | `Item4` | MemoBlob | 250 |  |
| 5 | `Item5` | MemoBlob | 250 |  |
| 6 | `Item6` | MemoBlob | 250 |  |
| 7 | `Item7` | MemoBlob | 250 |  |

#### `PREPROP.DB`
- **Descrição:** Cabeçalho central de **Propostas Aprovadas / Ordens de Serviço / Pedidos / Vendas Consumidor Final** (núcleo operacional do sistema).
- **Volumetria:** 9.989 registros (`22850 KB` + `.MB` 2668 KB) | **Arquivo Morto:** 5.433 reg. | **Campos:** 45
- **Chave Primária (PK):** `CODIGO`
- **Índices Secundários (`.XG*`):** XG0(NFNUMERO, CODIGO); XG1(VENDEDOR, CODIGO); XG2(RAZAOSOCIAL, CODIGO); XG3(PEDIDON, CODIGO); XG4(OBRA, CODIGO); XG5(PROPN, CODIGO); XG6(Codvendedor, CODIGO)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CODIGO` | Number | 8 | **PK** |
| 2 | `DATA` | Date | 4 |  |
| 3 | `PROPN` | Alpha | 15 |  |
| 4 | `VENDEDOR` | Alpha | 100 |  |
| 5 | `OBRA` | Alpha | 100 |  |
| 6 | `RAZAOSOCIAL` | Alpha | 150 |  |
| 7 | `ENDERECO` | Alpha | 200 |  |
| 8 | `CGC` | Alpha | 50 |  |
| 9 | `INSC` | Alpha | 50 |  |
| 10 | `CEP` | Alpha | 15 |  |
| 11 | `TELEFONE` | Alpha | 41 |  |
| 12 | `CONTATO` | Alpha | 100 |  |
| 13 | `OUTROS` | Alpha | 100 |  |
| 14 | `TIPOPED` | Alpha | 15 |  |
| 15 | `VALORBRUTO` | Number | 8 |  |
| 16 | `NFNUMERO` | Alpha | 10 |  |
| 17 | `CODCLIENTE` | Number | 8 |  |
| 18 | `FECHADO` | Alpha | 2 |  |
| 19 | `ENGENHEIRO` | Alpha | 30 |  |
| 20 | `TELENGE` | Alpha | 20 |  |
| 21 | `CELULAR` | Alpha | 20 |  |
| 22 | `INICIOOBRA` | Date | 4 |  |
| 23 | `OBSSERVICO` | MemoBlob | 250 |  |
| 24 | `EMISSOR` | Alpha | 20 |  |
| 25 | `VALORLIQUIDO` | Number | 8 |  |
| 26 | `PEDIDON` | Number | 8 |  |
| 27 | `TRANSPOR` | Alpha | 50 |  |
| 28 | `PLACATRANSPN` | Alpha | 10 |  |
| 29 | `DATASAIDAPED` | Date | 4 |  |
| 30 | `OBSPEDIDO` | MemoBlob | 250 |  |
| 31 | `DATAEMIPEDIDO` | Date | 4 |  |
| 32 | `Condpgto` | Number | 8 |  |
| 33 | `Desccond` | Alpha | 50 |  |
| 34 | `SALOFICIAL` | Currency | 8 |  |
| 35 | `OUTROSPED` | MemoBlob | 250 |  |
| 36 | `Consfinal` | Logical | 1 |  |
| 37 | `VALORBRUTOKGR` | Currency | 8 |  |
| 38 | `VALORLIQUIDOKGR` | Currency | 8 |  |
| 39 | `Codvendedor` | Number | 8 |  |
| 40 | `NordemComp` | Alpha | 20 |  |
| 41 | `ValorDinheiro` | Currency | 8 |  |
| 42 | `Troco` | Currency | 8 |  |
| 43 | `Condicao` | Alpha | 1 |  |
| 44 | `Apilido` | Alpha | 100 |  |
| 45 | `Posidep` | Alpha | 1 |  |

#### `PREMATPRO.DB`
- **Descrição:** Itens de produtos/materiais das propostas aprovadas, OS e pedidos (`PREPROP`), controlando kg totais, transferidos e restantes.
- **Volumetria:** 21.646 registros (`7220 KB`) | **Arquivo Morto:** 11.882 reg. | **Campos:** 23
- **Chave Primária (PK):** `CODIGOMAT`
- **Índices Secundários (`.XG*`):** XG0(CODPROPOSTA, CODIGOMAT); XG1(CODIGOMAT)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CODIGOMAT` | Number | 8 | **PK** |
| 2 | `CODPROPOSTA` | Number | 8 |  |
| 3 | `CODCOR` | Alpha | 20 |  |
| 4 | `MATERIAL` | Alpha | 100 |  |
| 5 | `METROS` | Number | 8 |  |
| 6 | `COR` | Alpha | 50 |  |
| 7 | `CARTELA` | Alpha | 15 |  |
| 8 | `PRECO` | Currency | 8 |  |
| 9 | `KGRM2` | Number | 8 |  |
| 10 | `TOTALPROD` | Currency | 8 |  |
| 11 | `ENTREGUE` | Alpha | 1 |  |
| 12 | `PARCIAL` | Alpha | 1 |  |
| 13 | `VALORIPI` | Currency | 8 |  |
| 14 | `VALORLIQPRO` | Currency | 8 |  |
| 15 | `Totalkilos` | Number | 8 |  |
| 16 | `Valorunikilo` | Currency | 8 |  |
| 17 | `KilosTransf` | Number | 8 |  |
| 18 | `KilosRest` | Number | 8 |  |
| 19 | `Codprod` | Number | 8 |  |
| 20 | `Unid` | Alpha | 3 |  |
| 21 | `UnidPedido` | Alpha | 3 |  |
| 22 | `OK` | Alpha | 1 |  |
| 23 | `NF` | Alpha | 1 |  |

#### `CADOFORNE.DB`
- **Descrição:** Códigos de fornecimento/obra gerados na OS para apropriação de horas trabalhadas em `CADCONTROLEDEHORAS`.
- **Volumetria:** 4.871 registros (`890 KB`) | **Arquivo Morto:** 825 reg. | **Campos:** 7
- **Chave Primária (PK):** `Cod`
- **Índices Secundários (`.XG*`):** XG0(Descricao, Cod); XG1(Codatividade, Cod); XG2(Codfornecimento, Cod)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Cod` | Number | 8 | **PK** |
| 2 | `Codfornecimento` | Alpha | 10 |  |
| 3 | `Descricao` | Alpha | 100 |  |
| 4 | `Codatividade` | Alpha | 6 |  |
| 5 | `Codos` | Number | 8 |  |
| 6 | `Npedido` | Alpha | 20 |  |
| 7 | `Nproposta` | Alpha | 20 |  |

#### `PROPOSTA.DB`
- **Descrição:** Registro legado de Notas Fiscais Antigas (`UnitPROPOSTA`).
- **Volumetria:** 3.179 registros (`3182 KB`) | **Campos:** 17
- **Chave Primária (PK):** `CODIGO`
- **Índices Secundários (`.XG*`):** XG0(RAZAOSOCIAL, CODIGO); XG1(OBRA, CODIGO); XG2(PROPN, CODIGO); XG3(NFNUMERO, CODIGO)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CODIGO` | AutoInc | 4 | **PK** |
| 2 | `DATA` | Date | 4 |  |
| 3 | `PROPN` | Number | 8 |  |
| 4 | `VENDEDOR` | Alpha | 100 |  |
| 5 | `OBRA` | Alpha | 100 |  |
| 6 | `RAZAOSOCIAL` | Alpha | 150 |  |
| 7 | `ENDERECO` | Alpha | 200 |  |
| 8 | `CGC` | Alpha | 50 |  |
| 9 | `INSC` | Alpha | 50 |  |
| 10 | `CEP` | Alpha | 15 |  |
| 11 | `TELEFONE` | Alpha | 15 |  |
| 12 | `CONTATO` | Alpha | 100 |  |
| 13 | `OUTROS` | Alpha | 100 |  |
| 14 | `TIPOPED` | Alpha | 15 |  |
| 15 | `VALORBRUTO` | Number | 8 |  |
| 16 | `NFNUMERO` | Alpha | 10 |  |
| 17 | `CODCLIENTE` | Number | 8 |  |

#### `PROPMATFICHA.DB`
- **Descrição:** Itens do registro legado de Notas Fiscais Antigas (`PROPOSTA`).
- **Volumetria:** 1 registros (`4 KB`) | **Campos:** 10
- **Chave Primária (PK):** `CODIGOMAT`
- **Índices Secundários (`.XG*`):** XG0(CODPROPOSTA, CODIGOMAT); XG1(COR, CODIGOMAT)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CODIGOMAT` | AutoInc | 4 | **PK** |
| 2 | `CODPROPOSTA` | Number | 8 |  |
| 3 | `CODCOR` | Alpha | 20 |  |
| 4 | `MATERIAL` | Alpha | 100 |  |
| 5 | `METROS` | Number | 8 |  |
| 6 | `COR` | Alpha | 50 |  |
| 7 | `CARTELA` | Alpha | 15 |  |
| 8 | `PRECO` | Currency | 8 |  |
| 9 | `KGRM2` | Number | 8 |  |
| 10 | `TOTALPROD` | Number | 8 |  |

### 3. Produção Industrial, Formulação e Estoque

#### `MateriaPrima.DB`
- **Descrição:** Cadastro de matérias-primas (insumos químicos, pigmentos, embalagens), estoque atual/mínimo, impostos e custo total.
- **Volumetria:** 495 registros (`332 KB` + `.MB` 4 KB) | **Arquivo Morto:** 138 reg. | **Campos:** 16
- **Chave Primária (PK):** `Codmateriaprima`
- **Índices Secundários (`.XG*`):** XG0(Nomefornecedor, Codmateriaprima); XG1(Codfornecedor, Codmateriaprima); XG2(Descricao, Codmateriaprima)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codmateriaprima` | Number | 8 | **PK** |
| 2 | `Descricao` | Alpha | 100 |  |
| 3 | `Codfornecedor` | Number | 8 |  |
| 4 | `Nomefornecedor` | Alpha | 100 |  |
| 5 | `Preco` | Currency | 8 |  |
| 6 | `CondPgto` | Alpha | 30 |  |
| 7 | `Laudotecnico` | MemoBlob | 250 |  |
| 8 | `Unidade` | Alpha | 10 |  |
| 9 | `Estoque` | Number | 8 |  |
| 10 | `Estoqueminimo` | Number | 8 |  |
| 11 | `Valoripi` | Currency | 8 |  |
| 12 | `Ipi` | Number | 8 |  |
| 13 | `Valorfrete` | Currency | 8 |  |
| 14 | `Valoricms` | Currency | 8 |  |
| 15 | `Valortotalproduto` | Currency | 8 |  |
| 16 | `Icms` | Number | 8 |  |

#### `MateriaPFormulacao.DB`
- **Descrição:** Cabeçalho de **Formulação (Receita / BOM)** de produtos ou cores (`Prodoucor`), traço e custo calculado.
- **Volumetria:** 2.730 registros (`1094 KB` + `.MB` 16 KB) | **Campos:** 9
- **Chave Primária (PK):** `Codformulacao`
- **Índices Secundários (`.XG*`):** XG0(Traco, Codformulacao); XG1(Prodoucor, Codformulacao); XG2(Amostra, Codformulacao); XG3(Descricaoproduto, Codformulacao); XG4(Codproduto, Codformulacao)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codformulacao` | Number | 8 | **PK** |
| 2 | `Elaborada` | Alpha | 20 |  |
| 3 | `Codproduto` | Number | 8 |  |
| 4 | `Descricaoproduto` | Alpha | 100 |  |
| 5 | `Obs` | MemoBlob | 250 |  |
| 6 | `Traco` | Number | 8 |  |
| 7 | `Amostra` | Alpha | 1 |  |
| 8 | `Valorcustoprod` | Currency | 8 |  |
| 9 | `Prodoucor` | Alpha | 1 |  |

#### `MateriaProdutoForm.DB`
- **Descrição:** Composição de matérias-primas de cada formulação (`MateriaPFormulacao`).
- **Volumetria:** 10.922 registros (`1684 KB`) | **Campos:** 7
- **Chave Primária (PK):** `Codprodform`
- **Índices Secundários (`.XG*`):** XG0(Codmateriaprima, Codprodform); XG1(Codformulacao, Codprodform)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codprodform` | Number | 8 | **PK** |
| 2 | `Codmateriaprima` | Number | 8 |  |
| 3 | `NomemateriaP` | Alpha | 100 |  |
| 4 | `Unidade` | Alpha | 10 |  |
| 5 | `Quantidade` | Number | 8 |  |
| 6 | `Quantidadetotalfab` | Number | 8 |  |
| 7 | `Codformulacao` | Number | 8 |  |

#### `materiaOF.DB`
- **Descrição:** Cabeçalho de **Ordem de Fabricação (OF)** vinculada a um pedido/proposta (`PREPROP`).
- **Volumetria:** 103 registros (`72 KB` + `.MB` 4 KB) | **Arquivo Morto:** 15 reg. | **Campos:** 9
- **Chave Primária (PK):** `CodigoOF`
- **Índices Secundários (`.XG*`):** XG0(Codpedido, CodigoOF); XG1(Obra, CodigoOF); XG2(PedidoN, CodigoOF); XG3(PropN, CodigoOF); XG4(RazaoCliente, CodigoOF)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CodigoOF` | Number | 8 | **PK** |
| 2 | `Data` | Date | 4 |  |
| 3 | `Codpedido` | Number | 8 |  |
| 4 | `Lancado` | Alpha | 50 |  |
| 5 | `Obs` | MemoBlob | 250 |  |
| 6 | `RazaoCliente` | Alpha | 150 |  |
| 7 | `PropN` | Alpha | 15 |  |
| 8 | `Obra` | Alpha | 100 |  |
| 9 | `PedidoN` | Alpha | 10 |  |

#### `materiaProdOF.DB`
- **Descrição:** Produtos acabados a fabricar dentro de uma Ordem de Fabricação (`materiaOF`).
- **Volumetria:** 234 registros (`62 KB`) | **Arquivo Morto:** 131 reg. | **Campos:** 10
- **Chave Primária (PK):** `Codprodof`
- **Índices Secundários (`.XG*`):** XG0(CodProposta, Codprodof); XG1(CodOF, Codprodof); XG2(Codcor, Codprodof); XG3(Descricao, Codprodof); XG4(Codmaterial, Codprodof)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codprodof` | Number | 8 | **PK** |
| 2 | `Codmaterial` | Number | 8 |  |
| 3 | `Descricao` | Alpha | 100 |  |
| 4 | `Qude` | Number | 8 |  |
| 5 | `Unidade` | Alpha | 3 |  |
| 6 | `Codcor` | Number | 8 |  |
| 7 | `Cor` | Alpha | 100 |  |
| 8 | `CodOF` | Number | 8 |  |
| 9 | `Atualizado` | Alpha | 1 |  |
| 10 | `CodProposta` | Number | 8 |  |

#### `MateriaOFProdFab.DB`
- **Descrição:** Explosão de matérias-primas consumidas em cada Ordem de Fabricação (usada para baixa/estorno de `MateriaPrima`).
- **Volumetria:** 1.427 registros (`288 KB`) | **Arquivo Morto:** 215 reg. | **Campos:** 13
- **Chave Primária (PK):** `Codprodform`
- **Índices Secundários (`.XG*`):** XG0(CodOF, Codprodform); XG1(Codmateriaprima, Codprodform); XG2(Codprop, Codprodform); XG3(Codprodof, Codprodform)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codprodform` | Number | 8 | **PK** |
| 2 | `Codmateriaprima` | Number | 8 |  |
| 3 | `NomemateriaP` | Alpha | 100 |  |
| 4 | `Unidade` | Alpha | 10 |  |
| 5 | `Quantidade` | Number | 8 |  |
| 6 | `QuantidadePedido` | Number | 8 |  |
| 7 | `Quantidadetotalfab` | Number | 8 |  |
| 8 | `Traco` | Number | 8 |  |
| 9 | `CodOF` | Number | 8 |  |
| 10 | `Codprodof` | Number | 8 |  |
| 11 | `Atualizado` | Alpha | 1 |  |
| 12 | `Codprop` | Number | 8 |  |
| 13 | `Codprodoffab` | Number | 8 |  |

#### `materiaProdEstoque.DB`
- **Descrição:** Saldo em estoque de produtos acabados/prontos por material e cor.
- **Volumetria:** 41 registros (`14 KB`) | **Campos:** 7
- **Chave Primária (PK):** `CodEstoque`
- **Índices Secundários (`.XG*`):** XG0(Codcor, CodEstoque); XG1(Descricao, CodEstoque); XG2(Codmaterial, CodEstoque); XG3(Cor, CodEstoque)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CodEstoque` | AutoInc | 4 | **PK** |
| 2 | `Codmaterial` | Number | 8 |  |
| 3 | `Descricao` | Alpha | 100 |  |
| 4 | `Estoque` | Number | 8 |  |
| 5 | `Unidade` | Alpha | 3 |  |
| 6 | `Codcor` | Number | 8 |  |
| 7 | `Cor` | Alpha | 100 |  |

#### `materiaEntrada.DB`
- **Descrição:** Cabeçalho de movimentação de entrada/saída de matéria-prima (`MatePouFerra='M'`) ou compra de ferramentas (`'F'`).
- **Volumetria:** 2.222 registros (`1114 KB` + `.MB` 8 KB) | **Campos:** 8
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Data, Codigo); XG1(CodFornecedor, Codigo); XG2(NomeFornecedor, Codigo); XG3(PedidoN, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | Number | 8 | **PK** |
| 2 | `Data` | Date | 4 |  |
| 3 | `Responsavel` | Alpha | 100 |  |
| 4 | `CodFornecedor` | Number | 8 |  |
| 5 | `Obs` | MemoBlob | 250 |  |
| 6 | `MatePouFerra` | Alpha | 1 |  |
| 7 | `NomeFornecedor` | Alpha | 100 |  |
| 8 | `PedidoN` | Alpha | 20 |  |

#### `MateriaEntradaProd.DB`
- **Descrição:** Itens de matéria-prima movimentados em `materiaEntrada`.
- **Volumetria:** 2.433 registros (`378 KB`) | **Campos:** 8
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Codmateriaprima, Codigo); XG1(Codentrada, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | Number | 8 | **PK** |
| 2 | `Codmateriaprima` | Number | 8 |  |
| 3 | `Descricao` | Alpha | 100 |  |
| 4 | `Unidade` | Alpha | 10 |  |
| 5 | `QDE` | Number | 8 |  |
| 6 | `Codentrada` | Number | 8 |  |
| 7 | `Atualizado` | Alpha | 1 |  |
| 8 | `Preco` | Currency | 8 |  |

#### `doctransmat.DB`
- **Descrição:** Documentos diários de transferência e devolução de materiais (kg) para obras (49.158 registros ativos + 13.511 no Arquivo).
- **Volumetria:** 49.158 registros (`24682 KB`) | **Arquivo Morto:** 13.511 reg. | **Campos:** 17
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(PedidoNU, Codigo); XG1(Codmaterial, Data, Codigo); XG2(Data, Codmaterial, Codigo); XG3(Data, Codigo); XG4(PropN, Codigo); XG5(Obra, Codigo); XG6(Apilido, Codigo); XG7(Codproposta, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | AutoInc | 4 | **PK** |
| 2 | `Codmaterial` | Number | 8 |  |
| 3 | `Codproposta` | Number | 8 |  |
| 4 | `Qudematotal` | Number | 8 |  |
| 5 | `Qudematentregue` | Number | 8 |  |
| 6 | `Qudefalta` | Number | 8 |  |
| 7 | `Data` | Date | 4 |  |
| 8 | `PrecoKgr` | Currency | 8 |  |
| 9 | `Qudematdevol` | Number | 8 |  |
| 10 | `Obra` | Alpha | 100 |  |
| 11 | `PropN` | Alpha | 15 |  |
| 12 | `Tipo` | Alpha | 1 |  |
| 13 | `Veiculo` | Alpha | 15 |  |
| 14 | `Responsavel` | Alpha | 100 |  |
| 15 | `Apilido` | Alpha | 100 |  |
| 16 | `PedidoNU` | Number | 8 |  |
| 17 | `CODCOR` | Number | 8 |  |

### 4. Controle de Ferramentas

#### `ferramenta.DB`
- **Descrição:** Cadastro de ferramentas e equipamentos de obra com estoque atual e valor.
- **Volumetria:** 33 registros (`20 KB` + `.MB` 4 KB) | **Campos:** 10
- **Chave Primária (PK):** `Codferramenta`
- **Índices Secundários (`.XG*`):** XG0(Descricao, Codferramenta); XG1(Marca, Codferramenta); XG2(Modelo, Codferramenta); XG3(Obra, Codferramenta)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codferramenta` | Number | 8 | **PK** |
| 2 | `Descricao` | Alpha | 100 |  |
| 3 | `Marca` | Alpha | 50 |  |
| 4 | `Modelo` | Alpha | 50 |  |
| 5 | `Obs` | MemoBlob | 250 |  |
| 6 | `Datacompra` | Date | 4 |  |
| 7 | `DataEstragou` | Date | 4 |  |
| 8 | `Obra` | Alpha | 1 |  |
| 9 | `Estoque` | Number | 8 |  |
| 10 | `Valor` | Currency | 8 |  |

#### `FerraEntradaferra.DB`
- **Descrição:** Itens de entrada/compra de ferramentas vinculados a `materiaEntrada`.
- **Volumetria:** 1.316 registros (`332 KB`) | **Campos:** 8
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(CodFERRAMENTA, Codigo); XG1(Codentrada, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | Number | 8 | **PK** |
| 2 | `CodFERRAMENTA` | Number | 8 |  |
| 3 | `Descricao` | Alpha | 100 |  |
| 4 | `MARCA` | Alpha | 50 |  |
| 5 | `QDE` | Number | 8 |  |
| 6 | `Codentrada` | Number | 8 |  |
| 7 | `Atualizado` | Alpha | 1 |  |
| 8 | `MODELO` | Alpha | 50 |  |

#### `FerramentaFunc.DB`
- **Descrição:** Cabeçalho de entrega/cautela de ferramentas a funcionários para obras (gera Termo de Compromisso).
- **Volumetria:** 5.087 registros (`2546 KB` + `.MB` 4 KB) | **Campos:** 9
- **Chave Primária (PK):** `CodFerraFunc`
- **Índices Secundários (`.XG*`):** XG0(Data, CodFerraFunc); XG1(Codcliente, CodFerraFunc); XG2(Codfunc, CodFerraFunc); XG3(Codprop, CodFerraFunc); XG4(Endobra, CodFerraFunc); XG5(Nomefunc, CodFerraFunc)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CodFerraFunc` | Number | 8 | **PK** |
| 2 | `Codfunc` | Number | 8 |  |
| 3 | `Codprop` | Number | 8 |  |
| 4 | `Endobra` | Alpha | 100 |  |
| 5 | `Codcliente` | Number | 8 |  |
| 6 | `Data` | Date | 4 |  |
| 7 | `Dataentrega` | Date | 4 |  |
| 8 | `Obs` | MemoBlob | 250 |  |
| 9 | `Nomefunc` | Alpha | 50 |  |

#### `ferramentaFuncFerra.DB`
- **Descrição:** Itens de ferramentas entregues a funcionários em `FerramentaFunc` (controle de devolução `Entrege`).
- **Volumetria:** 13.980 registros (`2798 KB`) | **Campos:** 10
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(CodFerraFunc, Codigo); XG1(Codferramenta, Codigo); XG2(Descricao, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | Number | 8 | **PK** |
| 2 | `CodFerraFunc` | Number | 8 |  |
| 3 | `Codferramenta` | Number | 8 |  |
| 4 | `Descricao` | Alpha | 100 |  |
| 5 | `Modelo` | Alpha | 50 |  |
| 6 | `DataLimite` | Date | 4 |  |
| 7 | `Atualizado` | Alpha | 1 |  |
| 8 | `Entrege` | Alpha | 1 |  |
| 9 | `Qde` | Number | 8 |  |
| 10 | `Codfunc` | Number | 8 |  |

#### `ferraFuncFerraDetal.DB`
- **Descrição:** Tabela auxiliar de detalhamento de entrega de ferramentas (praticamente sem uso — 1 registro).
- **Volumetria:** 1 registros (`4 KB`) | **Campos:** 8
- **Chave Primária (PK):** `CodFerraProd`
- **Índices Secundários (`.XG*`):** Nenhum

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CodFerraProd` | AutoInc | 4 | **PK** |
| 2 | `CodFerraFunc` | Number | 8 |  |
| 3 | `Codferramenta` | Number | 8 |  |
| 4 | `Descricao` | Alpha | 100 |  |
| 5 | `Modelo` | Alpha | 50 |  |
| 6 | `DataLimite` | Date | 4 |  |
| 7 | `Atualizado` | Alpha | 1 |  |
| 8 | `Entrege` | Alpha | 1 |  |

#### `FerramentaPerda.DB`
- **Descrição:** Cabeçalho de registro de perda/extravio de ferramentas por funcionário/obra.
- **Volumetria:** 8 registros (`6 KB` + `.MB` 4 KB) | **Campos:** 8
- **Chave Primária (PK):** `CodFerraFunc`
- **Índices Secundários (`.XG*`):** XG0(Nomefunc, CodFerraFunc); XG1(Codcliente, CodFerraFunc); XG2(Endobra, CodFerraFunc); XG3(Codprop, CodFerraFunc); XG4(Codfunc, CodFerraFunc)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CodFerraFunc` | Number | 8 | **PK** |
| 2 | `Codfunc` | Number | 8 |  |
| 3 | `Codprop` | Number | 8 |  |
| 4 | `Endobra` | Alpha | 100 |  |
| 5 | `Codcliente` | Number | 8 |  |
| 6 | `DataPerda` | Date | 4 |  |
| 7 | `Obs` | MemoBlob | 250 |  |
| 8 | `Nomefunc` | Alpha | 50 |  |

#### `ferraPerdaFerra.DB`
- **Descrição:** Itens de ferramentas perdidas vinculados a `FerramentaPerda`.
- **Volumetria:** 41 registros (`14 KB`) | **Campos:** 9
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(CodFerraPerda, Codigo); XG1(Descricao, Codigo); XG2(Codferramenta, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | Number | 8 | **PK** |
| 2 | `CodFerraPerda` | Number | 8 |  |
| 3 | `Codferramenta` | Number | 8 |  |
| 4 | `Descricao` | Alpha | 100 |  |
| 5 | `Modelo` | Alpha | 50 |  |
| 6 | `DataPerda` | Date | 4 |  |
| 7 | `Atualizado` | Alpha | 1 |  |
| 8 | `Obs` | Alpha | 50 |  |
| 9 | `Qde` | Number | 8 |  |

### 5. Obras, Medições, Empreiteiros e Fechamento

#### `MedicaoTOT.DB`
- **Descrição:** Cabeçalho de **Medição de Obra** (parcial ou final), totais medidos/acumulados/saldo e status de faturamento.
- **Volumetria:** 685 registros (`232 KB` + `.MB` 4 KB) | **Arquivo Morto:** 610 reg. | **Campos:** 11
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Mednumero, Codigo); XG1(Codproposta, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | Number | 8 | **PK** |
| 2 | `Data` | Date | 4 |  |
| 3 | `Fatparfinal` | Alpha | 1 |  |
| 4 | `Codproposta` | Number | 8 |  |
| 5 | `Mednumero` | Number | 8 |  |
| 6 | `Quantm2total` | Number | 8 |  |
| 7 | `AcumTotal` | Number | 8 |  |
| 8 | `PrevTotal` | Number | 8 |  |
| 9 | `SaldoTotal` | Number | 8 |  |
| 10 | `Obs` | MemoBlob | 250 |  |
| 11 | `FATURADA` | Alpha | 15 |  |

#### `MedicaoMed.DB`
- **Descrição:** Memória de cálculo detalhada da medição (`Comp * Altura * X = Totalm2`) por ambiente/local.
- **Volumetria:** 10.907 registros (`1820 KB`) | **Arquivo Morto:** 8.565 reg. | **Campos:** 10
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Local, Codigo); XG1(Codproduto, Codigo); XG2(Codprop, Codigo); XG3(Codmed, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | Number | 8 | **PK** |
| 2 | `Codmed` | Number | 8 |  |
| 3 | `Codproduto` | Number | 8 |  |
| 4 | `Comp` | Number | 8 |  |
| 5 | `Altura` | Number | 8 |  |
| 6 | `X` | Number | 8 |  |
| 7 | `Totalm2` | Number | 8 |  |
| 8 | `Obs` | Alpha | 50 |  |
| 9 | `Local` | Alpha | 50 |  |
| 10 | `Codprop` | Number | 8 |  |

#### `medicaoresumo.DB`
- **Descrição:** Resumo consolidado por produto dentro de cada medição (`MedicaoTOT`).
- **Volumetria:** 1.689 registros (`284 KB`) | **Arquivo Morto:** 1.551 reg. | **Campos:** 9
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Codmed, Codigo); XG1(Codprod, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | Number | 8 | **PK** |
| 2 | `Codmed` | Number | 8 |  |
| 3 | `Codprod` | Number | 8 |  |
| 4 | `Quantm2` | Number | 8 |  |
| 5 | `Uni` | Alpha | 5 |  |
| 6 | `Descricao` | Alpha | 100 |  |
| 7 | `Acumulado` | Number | 8 |  |
| 8 | `Previsao` | Number | 8 |  |
| 9 | `Saldo` | Number | 8 |  |

#### `levantobraemp.DB`
- **Descrição:** Cabeçalho de levantamento de **Mão de Obra Terceirizada / Empreiteiros** por obra/proposta.
- **Volumetria:** 11.912 registros (`4864 KB`) | **Campos:** 9
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Empresa, Codigo); XG1(RazaoSocial, Codigo); XG2(Obra, Codigo); XG3(Codprop, Codigo); XG4(PropostaN, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | Number | 8 | **PK** |
| 2 | `PropostaN` | Alpha | 20 |  |
| 3 | `Codprop` | Number | 8 |  |
| 4 | `PedidoN` | Alpha | 20 |  |
| 5 | `Obra` | Alpha | 100 |  |
| 6 | `RazaoSocial` | Alpha | 100 |  |
| 7 | `ValorTotalGeral` | Currency | 8 |  |
| 8 | `Empresa` | Alpha | 100 |  |
| 9 | `Data` | Date | 4 |  |

#### `levantobraempProd.DB`
- **Descrição:** Itens/serviços executados por empreiteiros vinculados a `levantobraemp`.
- **Volumetria:** 32.739 registros (`3376 KB`) | **Campos:** 8
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Codprop, Codigo); XG1(Codlevant, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | Number | 8 | **PK** |
| 2 | `Codlevant` | Number | 8 |  |
| 3 | `Codprop` | Number | 8 |  |
| 4 | `Qude` | Number | 8 |  |
| 5 | `Descricao` | Alpha | 50 |  |
| 6 | `Unid` | Alpha | 3 |  |
| 7 | `Precounit` | Currency | 8 |  |
| 8 | `ValorTot` | Currency | 8 |  |

#### `FechaObra.DB`
- **Descrição:** Consolidação gerencial e fechamento financeiro/produtividade da obra (previsto vs realizado, horas, custos e lucro).
- **Volumetria:** 160 registros (`66 KB`) | **Arquivo Morto:** 3 reg. | **Campos:** 28
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Obra, Codigo); XG1(Endereco, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | Number | 8 | **PK** |
| 2 | `Obra` | Alpha | 50 |  |
| 3 | `Endereco` | Alpha | 100 |  |
| 4 | `DataInicio` | Date | 4 |  |
| 5 | `DataTermino` | Date | 4 |  |
| 6 | `ConsumoMat` | Number | 8 |  |
| 7 | `Metragemfinal` | Number | 8 |  |
| 8 | `Kgrm2` | Number | 8 |  |
| 9 | `TotalHorasHomem` | Number | 8 |  |
| 10 | `Prodm2hora` | Number | 8 |  |
| 11 | `Prodm2dia` | Number | 8 |  |
| 12 | `TotalFaturado` | Currency | 8 |  |
| 13 | `Totalpago` | Currency | 8 |  |
| 14 | `TotalGastoMatPrima` | Currency | 8 |  |
| 15 | `SalarioBase` | Currency | 8 |  |
| 16 | `SalarioEncargos` | Currency | 8 |  |
| 17 | `TotalHorasRS` | Currency | 8 |  |
| 18 | `GastosTotais` | Currency | 8 |  |
| 19 | `RecebTotais` | Currency | 8 |  |
| 20 | `LucroObra` | Currency | 8 |  |
| 21 | `Tipo` | Alpha | 3 |  |
| 22 | `Previsao` | Number | 8 |  |
| 23 | `Posicao` | Alpha | 20 |  |
| 24 | `PrevisaoKg` | Number | 8 |  |
| 25 | `ValorTotalPrevisto` | Currency | 8 |  |
| 26 | `PorcMedido` | Number | 8 |  |
| 27 | `PorcFaturado` | Number | 8 |  |
| 28 | `PorcPago` | Number | 8 |  |

#### `fechaobraNprop.DB`
- **Descrição:** Tabela de ligação N:N associando uma ou mais propostas (`PREPROP`/`PROPNAP`) a um fechamento de obra (`FechaObra`).
- **Volumetria:** 332 registros (`14 KB`) | **Arquivo Morto:** 7 reg. | **Campos:** 4
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Codfechaobra, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | Number | 8 | **PK** |
| 2 | `CodProp` | Number | 8 |  |
| 3 | `NProposta` | Alpha | 10 |  |
| 4 | `Codfechaobra` | Number | 8 |  |

#### `fechaObraProd.DB`
- **Descrição:** Detalhamento de previsto vs realizado por produto no fechamento de obra (0 registros atuais).
- **Volumetria:** 0 registros (`4 KB`) | **Arquivo Morto:** 0 reg. | **Campos:** 13
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Codfecha, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | Number | 8 | **PK** |
| 2 | `Codfecha` | Number | 8 |  |
| 3 | `Previsao` | Number | 8 |  |
| 4 | `Codmat` | Number | 8 |  |
| 5 | `Material` | Alpha | 100 |  |
| 6 | `Codcor` | Number | 8 |  |
| 7 | `Cor` | Alpha | 50 |  |
| 8 | `Realizado` | Number | 8 |  |
| 9 | `Valorm2` | Currency | 8 |  |
| 10 | `Faturado` | Number | 8 |  |
| 11 | `Excedou` | Number | 8 |  |
| 12 | `Consumo` | Number | 8 |  |
| 13 | `Totalkgrm2` | Number | 8 |  |

#### `fechaObra_func.DB`
- **Descrição:** Mobilização e reserva de funcionários alocados em cada obra (`FechaObra`).
- **Volumetria:** 17 registros (`8 KB`) | **Campos:** 8
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Codfunc, Codigo); XG1(Codfechaobra, Codigo); XG2(Codproposta, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | AutoInc | 4 | **PK** |
| 2 | `Codfunc` | Number | 8 |  |
| 3 | `Codfechaobra` | Number | 8 |  |
| 4 | `Codproposta` | Number | 8 |  |
| 5 | `DataSaida` | Date | 4 |  |
| 6 | `Obs` | Alpha | 240 |  |
| 7 | `DataEntrada` | Date | 4 |  |
| 8 | `Reserva` | Alpha | 1 |  |

### 6. Faturamento e Contas a Receber

#### `faturamento.DB`
- **Descrição:** Cabeçalho de faturamento (proveniente de pedidos ou medições), com até 6 descontos, 4 acréscimos, INSS/seguridade e dados fiscais.
- **Volumetria:** 6.840 registros (`18306 KB` + `.MB` 88 KB) | **Arquivo Morto:** 2.211 reg. | **Campos:** 47
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Codproposta, Codigo); XG1(Codcliente, Codigo); XG2(Fatnum, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | Number | 8 | **PK** |
| 2 | `Codfatn` | Alpha | 15 |  |
| 3 | `Codproposta` | Number | 8 |  |
| 4 | `Codcliente` | Number | 8 |  |
| 5 | `Fatnum` | Number | 8 |  |
| 6 | `Desc1` | Currency | 8 |  |
| 7 | `Desc2` | Currency | 8 |  |
| 8 | `Desc3` | Currency | 8 |  |
| 9 | `Desc4` | Currency | 8 |  |
| 10 | `Desc5` | Currency | 8 |  |
| 11 | `Desc6` | Currency | 8 |  |
| 12 | `Descdesc1` | Alpha | 100 |  |
| 13 | `Descdesc2` | Alpha | 100 |  |
| 14 | `Descdesc3` | Alpha | 100 |  |
| 15 | `Descdesc4` | Alpha | 100 |  |
| 16 | `Descdesc5` | Alpha | 100 |  |
| 17 | `Descdesc6` | Alpha | 100 |  |
| 18 | `Acres1` | Currency | 8 |  |
| 19 | `Acres2` | Currency | 8 |  |
| 20 | `Acres3` | Currency | 8 |  |
| 21 | `Acres4` | Currency | 8 |  |
| 22 | `Descacres1` | Alpha | 100 |  |
| 23 | `Descacres2` | Alpha | 100 |  |
| 24 | `Descacres3` | Alpha | 100 |  |
| 25 | `Descacres4` | Alpha | 100 |  |
| 26 | `Totalbruto` | Currency | 8 |  |
| 27 | `Totalacres` | Currency | 8 |  |
| 28 | `Totaldesc` | Currency | 8 |  |
| 29 | `Totalliquido` | Currency | 8 |  |
| 30 | `Obsfat` | MemoBlob | 250 |  |
| 31 | `Metragemtotal` | Number | 8 |  |
| 32 | `Razaofat` | Alpha | 100 |  |
| 33 | `Endfat` | Alpha | 100 |  |
| 34 | `Cidfat` | Alpha | 50 |  |
| 35 | `Cepfat` | Alpha | 15 |  |
| 36 | `Estfat` | Alpha | 4 |  |
| 37 | `Inscfat` | Alpha | 30 |  |
| 38 | `Cnpjfat` | Alpha | 30 |  |
| 39 | `Datafaturamento` | Date | 4 |  |
| 40 | `Codcondfat` | Number | 8 |  |
| 41 | `LOCAL` | Alpha | 50 |  |
| 42 | `MEDICAON` | Number | 8 |  |
| 43 | `MEDICAOCOD` | Number | 8 |  |
| 44 | `DescServ` | MemoBlob | 250 |  |
| 45 | `OBSDESC1` | Alpha | 100 |  |
| 46 | `OBSDESC2` | Alpha | 100 |  |
| 47 | `OBSDESC3` | Alpha | 100 |  |

#### `faturProd.DB`
- **Descrição:** Itens/produtos faturados em cada documento de `faturamento`.
- **Volumetria:** 15.695 registros (`1754 KB`) | **Arquivo Morto:** 4.434 reg. | **Campos:** 9
- **Chave Primária (PK):** `Codprodfat`
- **Índices Secundários (`.XG*`):** XG0(Codfat, Codprodfat); XG1(Codproposta, Codprodfat); XG2(Codprod, Codprodfat)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codprodfat` | Number | 8 | **PK** |
| 2 | `Codfat` | Alpha | 10 |  |
| 3 | `Codproposta` | Number | 8 |  |
| 4 | `Qtde` | Number | 8 |  |
| 5 | `Unid` | Alpha | 5 |  |
| 6 | `Unitario` | Currency | 8 |  |
| 7 | `Total` | Currency | 8 |  |
| 8 | `Codprod` | Number | 8 |  |
| 9 | `Descprod` | Alpha | 50 |  |

#### `dupreceber.DB`
- **Descrição:** Títulos/duplicatas de **Contas a Receber** gerados pelo faturamento ou venda consumidor final (12.340 registros).
- **Volumetria:** 12.340 registros (`4974 KB`) | **Arquivo Morto:** 2.399 reg. | **Campos:** 21
- **Chave Primária (PK):** `Codigodup`
- **Índices Secundários (`.XG*`):** XG0(DUPNUMERO, Codigodup); XG1(Vencimento, Codigodup); XG2(RazaoSocial, Codigodup); XG3(Codpedido2, Codigodup)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigodup` | AutoInc | 4 | **PK** |
| 2 | `Codigopedido` | Number | 8 |  |
| 3 | `Codpedido2` | Alpha | 10 |  |
| 4 | `Codcliente` | Number | 8 |  |
| 5 | `RazaoSocial` | Alpha | 100 |  |
| 6 | `Codvendedor` | Alpha | 20 |  |
| 7 | `Dataemissaoped` | Date | 4 |  |
| 8 | `Condpagto` | Number | 8 |  |
| 9 | `Parcelamento` | Number | 8 |  |
| 10 | `Vencimento` | Date | 4 |  |
| 11 | `Valor` | Number | 8 |  |
| 12 | `Obs` | Alpha | 100 |  |
| 13 | `DUPNUMERO` | Alpha | 10 |  |
| 14 | `Datapgto` | Date | 4 |  |
| 15 | `Local` | Alpha | 20 |  |
| 16 | `Posicao` | Alpha | 1 |  |
| 17 | `Ultima` | Alpha | 1 |  |
| 18 | `Juros` | Number | 8 |  |
| 19 | `Desconto` | Number | 8 |  |
| 20 | `Totalpago` | Number | 8 |  |
| 21 | `Faltapagar` | Number | 8 |  |

#### `planofaturamento.DB`
- **Descrição:** Previsão/plano de faturamento vinculado a `FechaObra` (mesma estrutura de `dupreceber`, 0 registros).
- **Volumetria:** 0 registros (`4 KB`) | **Campos:** 21
- **Chave Primária (PK):** `Codigodup`
- **Índices Secundários (`.XG*`):** XG0(Codpedido2, Codigodup); XG1(RazaoSocial, Codigodup); XG2(Vencimento, Codigodup); XG3(DUPNUMERO, Codigodup)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigodup` | AutoInc | 4 | **PK** |
| 2 | `Codigopedido` | Number | 8 |  |
| 3 | `Codpedido2` | Alpha | 10 |  |
| 4 | `Codcliente` | Number | 8 |  |
| 5 | `RazaoSocial` | Alpha | 100 |  |
| 6 | `Codvendedor` | Alpha | 20 |  |
| 7 | `Dataemissaoped` | Date | 4 |  |
| 8 | `Condpagto` | Number | 8 |  |
| 9 | `Parcelamento` | Number | 8 |  |
| 10 | `Vencimento` | Date | 4 |  |
| 11 | `Valor` | Number | 8 |  |
| 12 | `Obs` | Alpha | 100 |  |
| 13 | `DUPNUMERO` | Alpha | 10 |  |
| 14 | `Datapgto` | Date | 4 |  |
| 15 | `Local` | Alpha | 20 |  |
| 16 | `Posicao` | Alpha | 1 |  |
| 17 | `Ultima` | Alpha | 1 |  |
| 18 | `Juros` | Number | 8 |  |
| 19 | `Desconto` | Number | 8 |  |
| 20 | `Totalpago` | Number | 8 |  |
| 21 | `Faltapagar` | Number | 8 |  |

### 7. Compras, Contas a Pagar, Despesas e Comissões

#### `Comprafor.DB`
- **Descrição:** Cabeçalho de **Pedidos e Compras de Fornecedores** (confirmação financeira, descontos, IPI, frete, retirada).
- **Volumetria:** 4.256 registros (`13748 KB` + `.MB` 4 KB) | **Campos:** 64
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(PedidoN, Codigo); XG1(Razaoclinota, Codigo); XG2(DataSaida, Codigo); XG3(Nomevendped, Codigo); XG4(NomeFornecedor, Codigo); XG5(Nomeclienteped, Codigo); XG6(CodCliente, Codigo); XG7(Cod2Pedido, Codigo); XG8(CodVendedor, Codigo); XG9(CodFornecedor, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | Number | 8 | **PK** |
| 2 | `Cod2Pedido` | Alpha | 15 |  |
| 3 | `CodCliente` | Number | 8 |  |
| 4 | `CodFornecedor` | Number | 8 |  |
| 5 | `CodVendedor` | Number | 8 |  |
| 6 | `CodCondPag` | Number | 8 |  |
| 7 | `CodTransporte` | Number | 8 |  |
| 8 | `CodPrazo` | Number | 8 |  |
| 9 | `TxIcms` | Alpha | 80 |  |
| 10 | `Frete` | Number | 8 |  |
| 11 | `ObsCliente1` | MemoBlob | 250 |  |
| 12 | `ObsFornecedor` | MemoBlob | 250 |  |
| 13 | `ObsDemonstra` | MemoBlob | 250 |  |
| 14 | `TabelaCliente` | Alpha | 1 |  |
| 15 | `ValorDesc1` | Number | 8 |  |
| 16 | `ValorDesc2` | Number | 8 |  |
| 17 | `ValorDesc3` | Number | 8 |  |
| 18 | `ValorDesc4` | Number | 8 |  |
| 19 | `ValorDesc5` | Number | 8 |  |
| 20 | `DescDesc1` | Alpha | 100 |  |
| 21 | `DescDesc2` | Alpha | 100 |  |
| 22 | `DescDesc3` | Alpha | 100 |  |
| 23 | `DescDesc4` | Alpha | 100 |  |
| 24 | `DescDesc5` | Alpha | 100 |  |
| 25 | `TotalDesconto` | Number | 8 |  |
| 26 | `DataSaida` | Date | 4 |  |
| 27 | `PrevDescarga` | Date | 4 |  |
| 28 | `DataVencimento` | Date | 4 |  |
| 29 | `ValorBruto` | Number | 8 |  |
| 30 | `ValorLiquido` | Number | 8 |  |
| 31 | `Razaoclinota` | Alpha | 100 |  |
| 32 | `Endereconota` | Alpha | 200 |  |
| 33 | `Cgcinscnota` | Alpha | 100 |  |
| 34 | `Ipi` | Number | 8 |  |
| 35 | `Acrescimo1` | Number | 8 |  |
| 36 | `Acrescimo2` | Number | 8 |  |
| 37 | `Descipi` | Alpha | 20 |  |
| 38 | `Descacres1` | Alpha | 20 |  |
| 39 | `Descacres2` | Alpha | 20 |  |
| 40 | `Totalacrescimo` | Number | 8 |  |
| 41 | `Endretirada` | Alpha | 100 |  |
| 42 | `Cidaderetirada` | Alpha | 50 |  |
| 43 | `Entadoretirada` | Alpha | 50 |  |
| 44 | `Cepretirada` | Alpha | 25 |  |
| 45 | `Incluirretirada` | Alpha | 1 |  |
| 46 | `Totalfornecedor` | Number | 8 |  |
| 47 | `Liquidado` | Alpha | 1 |  |
| 48 | `Nomeclienteped` | Alpha | 100 |  |
| 49 | `Nomevendped` | Alpha | 100 |  |
| 50 | `Nomecondpagto` | Alpha | 50 |  |
| 51 | `Nometrans` | Alpha | 50 |  |
| 52 | `NomePrazo` | Alpha | 50 |  |
| 53 | `NomeFornecedor` | Alpha | 100 |  |
| 54 | `PgtoForn` | Alpha | 30 |  |
| 55 | `PrazoentForn` | Alpha | 30 |  |
| 56 | `Nomeforretirada` | Alpha | 100 |  |
| 57 | `Datafechamento` | Date | 4 |  |
| 58 | `Comissaomad` | Number | 8 |  |
| 59 | `Valordesc6` | Number | 8 |  |
| 60 | `Descdesc6` | Alpha | 20 |  |
| 61 | `Nffornecedor` | Alpha | 20 |  |
| 62 | `PedidoN` | Alpha | 10 |  |
| 63 | `Datapedido` | Date | 4 |  |
| 64 | `Nomefornf` | Alpha | 30 |  |

#### `Prodcomprafor.DB`
- **Descrição:** Itens comprados em cada pedido a fornecedor (`Comprafor`), conferidos no recebimento (`CONFPEDIDO`).
- **Volumetria:** 6.932 registros (`2002 KB`) | **Campos:** 13
- **Chave Primária (PK):** `Codigoprodped`
- **Índices Secundários (`.XG*`):** XG0(Codpedido1, Codigoprodped); XG1(Produto, Codigoprodped); XG2(Cod2Pedido, Codigoprodped)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigoprodped` | Number | 8 | **PK** |
| 2 | `Codpedido1` | Number | 8 |  |
| 3 | `Cod2Pedido` | Alpha | 15 |  |
| 4 | `Produto` | Number | 8 |  |
| 5 | `Quant` | Number | 8 |  |
| 6 | `ValorFor` | Number | 8 |  |
| 7 | `Totalfor` | Number | 8 |  |
| 8 | `Obsproduto` | Alpha | 100 |  |
| 9 | `Comp` | Alpha | 1 |  |
| 10 | `Valorcli` | Number | 8 |  |
| 11 | `Totalcli` | Number | 8 |  |
| 12 | `Descprod` | Alpha | 100 |  |
| 13 | `Dataentrada` | Date | 4 |  |

#### `dupPAGAR.DB`
- **Descrição:** Títulos/duplicatas de **Contas a Pagar** gerados a partir de compras a fornecedores ou lançamentos diretos.
- **Volumetria:** 4.215 registros (`1714 KB`) | **Campos:** 22
- **Chave Primária (PK):** `Codigodup`
- **Índices Secundários (`.XG*`):** XG0(RazaoSocial, Codigodup); XG1(Codpedido2, Codigodup); XG2(Vencimento, Codigodup); XG3(DUPNUMERO, Codigodup)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigodup` | AutoInc | 4 | **PK** |
| 2 | `Codigopedido` | Number | 8 |  |
| 3 | `Codpedido2` | Alpha | 10 |  |
| 4 | `Codcliente` | Number | 8 |  |
| 5 | `RazaoSocial` | Alpha | 100 |  |
| 6 | `Codvendedor` | Number | 8 |  |
| 7 | `Dataemissaoped` | Date | 4 |  |
| 8 | `Condpagto` | Number | 8 |  |
| 9 | `Parcelamento` | Number | 8 |  |
| 10 | `Vencimento` | Date | 4 |  |
| 11 | `Valor` | Number | 8 |  |
| 12 | `Obs` | Alpha | 100 |  |
| 13 | `DUPNUMERO` | Alpha | 10 |  |
| 14 | `Datapgto` | Date | 4 |  |
| 15 | `Local` | Alpha | 20 |  |
| 16 | `Posicao` | Alpha | 1 |  |
| 17 | `Ultima` | Alpha | 1 |  |
| 18 | `Juros` | Number | 8 |  |
| 19 | `Desconto` | Number | 8 |  |
| 20 | `Totalpago` | Number | 8 |  |
| 21 | `Faltapagar` | Number | 8 |  |
| 22 | `Formapgto` | Alpha | 30 |  |

#### `caddespfixa.DB`
- **Descrição:** Cadastro e controle de pagamento de despesas fixas mensais.
- **Volumetria:** 2 registros (`4 KB` + `.MB` 4 KB) | **Campos:** 11
- **Chave Primária (PK):** `Coddespfixa`
- **Índices Secundários (`.XG*`):** XG0(Descricao, Coddespfixa); XG1(Mes, Coddespfixa); XG2(Vencimento, Coddespfixa)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Coddespfixa` | Number | 8 | **PK** |
| 2 | `Descricao` | Alpha | 100 |  |
| 3 | `Mes` | Alpha | 20 |  |
| 4 | `Valor` | Currency | 8 |  |
| 5 | `Obs` | MemoBlob | 250 |  |
| 6 | `Posicao` | Alpha | 1 |  |
| 7 | `Valorpago` | Currency | 8 |  |
| 8 | `Juros` | Currency | 8 |  |
| 9 | `Desconto` | Currency | 8 |  |
| 10 | `Vencimento` | Date | 4 |  |
| 11 | `Datapagamento` | Date | 4 |  |

#### `Tabtotdespres.DB`
- **Descrição:** Cabeçalho de resumo gerencial comparando faturamento total x despesas no período.
- **Volumetria:** 5 registros (`4 KB` + `.MB` 4 KB) | **Campos:** 13
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** Nenhum

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | AutoInc | 4 | **PK** |
| 2 | `Dataini` | Date | 4 |  |
| 3 | `Datafim` | Date | 4 |  |
| 4 | `Totrecibos` | Currency | 8 |  |
| 5 | `TotFat` | Currency | 8 |  |
| 6 | `TotVenda` | Currency | 8 |  |
| 7 | `TotGeral` | Currency | 8 |  |
| 8 | `TotDesp` | Currency | 8 |  |
| 9 | `OutDesp` | Currency | 8 |  |
| 10 | `MedFat` | Currency | 8 |  |
| 11 | `MedDesp` | Currency | 8 |  |
| 12 | `PorcDesp` | Number | 8 |  |
| 13 | `Obs` | MemoBlob | 250 |  |

#### `tabtotaldesp.DB`
- **Descrição:** Itens de despesas agrupados no totalizador gerencial (`Tabtotdespres`).
- **Volumetria:** 5 registros (`4 KB`) | **Campos:** 8
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Despesa, Codigo); XG1(Codres, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | AutoInc | 4 | **PK** |
| 2 | `Dataini` | Date | 4 |  |
| 3 | `Datafim` | Date | 4 |  |
| 4 | `Nmes` | Number | 8 |  |
| 5 | `Despesa` | Alpha | 100 |  |
| 6 | `TotalDesp` | Currency | 8 |  |
| 7 | `Porc` | Number | 8 |  |
| 8 | `Codres` | Number | 8 |  |

#### `comimes.DB`
- **Descrição:** Cabeçalho mensal de fechamento de comissões por vendedor.
- **Volumetria:** 10 registros (`6 KB` + `.MB` 4 KB) | **Campos:** 4
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Codmes, Codigo); XG1(Codvend, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | AutoInc | 4 | **PK** |
| 2 | `Codmes` | Alpha | 20 |  |
| 3 | `Obs` | MemoBlob | 250 |  |
| 4 | `Codvend` | Number | 8 |  |

#### `comvendedor.DB`
- **Descrição:** Itens de comissão por pedido liquidado vinculados a `comimes`.
- **Volumetria:** 16 registros (`6 KB`) | **Campos:** 14
- **Chave Primária (PK):** `Codigofichavendedor`
- **Índices Secundários (`.XG*`):** XG0(Codmes, Codigofichavendedor)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigofichavendedor` | AutoInc | 4 | **PK** |
| 2 | `Codmes` | Alpha | 20 |  |
| 3 | `Codvendedor` | Alpha | 15 |  |
| 4 | `NomeVendedor` | Alpha | 50 |  |
| 5 | `Codpedido` | Alpha | 20 |  |
| 6 | `Codprod` | Number | 8 |  |
| 7 | `Totalcomissao` | Number | 8 |  |
| 8 | `Datasaidaprod` | Date | 4 |  |
| 9 | `Dataliquidado` | Date | 4 |  |
| 10 | `Comissao` | Number | 8 |  |
| 11 | `Cod2pedido` | Number | 8 |  |
| 12 | `Frete` | Number | 8 |  |
| 13 | `Totalpedido` | Number | 8 |  |
| 14 | `Liquido` | Number | 8 |  |

#### `despvendedor.DB`
- **Descrição:** Despesas descontadas/lançadas para vendedores no mês (`comimes`).
- **Volumetria:** 1 registros (`4 KB`) | **Campos:** 8
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Codmes, Codigo); XG1(Codigovendedor, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | AutoInc | 4 | **PK** |
| 2 | `Codigovendedor` | Number | 8 |  |
| 3 | `Data` | Date | 4 |  |
| 4 | `Descricao` | Alpha | 100 |  |
| 5 | `Valor` | Number | 8 |  |
| 6 | `Pago` | Alpha | 1 |  |
| 7 | `Codmes` | Alpha | 15 |  |
| 8 | `Mes` | Alpha | 10 |  |

#### `COMPRAFORNECEDOR.DB`
- **Descrição:** Tabela legada antiga de compras de fornecedor (substituída por `Comprafor.DB` — apenas 8 registros).
- **Volumetria:** 8 registros (`10 KB`) | **Campos:** 19
- **Chave Primária (PK):** `CODIGO`
- **Índices Secundários (`.XG*`):** XG0(RAZAOSOCIAL, CODIGO); XG1(NºDANF, CODIGO); XG2(PEDIDO, CODIGO); XG3(CODFORN, CODIGO)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CODIGO` | AutoInc | 4 | **PK** |
| 2 | `DATA` | Date | 4 |  |
| 3 | `PEDIDO` | Number | 8 |  |
| 4 | `VENDEDOR` | Alpha | 100 |  |
| 5 | `NºDANF` | Alpha | 10 |  |
| 6 | `CODFORN` | Number | 8 |  |
| 7 | `RAZAOSOCIAL` | Alpha | 150 |  |
| 8 | `ENDERECO` | Alpha | 200 |  |
| 9 | `CGC` | Alpha | 50 |  |
| 10 | `INSC` | Alpha | 50 |  |
| 11 | `CEP` | Alpha | 15 |  |
| 12 | `TELEFONE` | Alpha | 15 |  |
| 13 | `CONTATO` | Alpha | 100 |  |
| 14 | `OUTROS` | Alpha | 100 |  |
| 15 | `VALOR DA NOTA` | Currency | 8 |  |
| 16 | `CONDPAGAMENTO` | Alpha | 20 |  |
| 17 | `NDEDUPLICATAS` | Number | 8 |  |
| 18 | `Frete` | Currency | 8 |  |
| 19 | `Transportadora` | Alpha | 20 |  |

#### `duplicataforn.DB`
- **Descrição:** Tabela legada antiga de duplicatas de fornecedor (substituída por `dupPAGAR.DB` — apenas 2 registros).
- **Volumetria:** 2 registros (`4 KB`) | **Campos:** 10
- **Chave Primária (PK):** *Sem PK definida (`PK=0`)*
- **Índices Secundários (`.XG*`):** XG0(Nnotafiscal)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codfornecedor` | Alpha | 10 |  |
| 2 | `Nnotafiscal` | Alpha | 15 |  |
| 3 | `Duplicatanum` | Alpha | 15 |  |
| 4 | `Dataemissao` | Date | 4 |  |
| 5 | `Datavencimento` | Date | 4 |  |
| 6 | `Valor` | Currency | 8 |  |
| 7 | `Juros` | Currency | 8 |  |
| 8 | `OBS` | Alpha | 50 |  |
| 9 | `Datapagamento` | Date | 4 |  |
| 10 | `Pg` | Alpha | 1 |  |

#### `SCANNERNFFORN.DB`
- **Descrição:** Armazenamento legado de imagens escaneadas de NFs de fornecedor (`Graphic` BLOB — 3 registros).
- **Volumetria:** 3 registros (`4 KB` + `.MB` 4 KB) | **Campos:** 2
- **Chave Primária (PK):** *Sem PK definida (`PK=0`)*
- **Índices Secundários (`.XG*`):** Nenhum

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `NUMERONF` | Alpha | 15 |  |
| 2 | `SCANNERNF` | Graphic | 10 |  |

### 8. Fluxo de Caixa

#### `fluxo.DB`
- **Descrição:** Movimentações diárias de entradas e saídas do Fluxo de Caixa.
- **Volumetria:** 58 registros (`42 KB` + `.MB` 4 KB) | **Campos:** 13
- **Chave Primária (PK):** `Codfluxo`
- **Índices Secundários (`.XG*`):** XG0(Descricao, Codfluxo); XG1(Codfunc, Codfluxo); XG2(Data, Codfluxo); XG3(Codfluxo); XG4(Período, Codfluxo); XG5(Codmesfluxo, Codfluxo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codfluxo` | Number | 8 | **PK** |
| 2 | `Data` | Date | 4 |  |
| 3 | `Período` | Alpha | 20 |  |
| 4 | `Descricao` | Alpha | 100 |  |
| 5 | `Codfunc` | Alpha | 100 |  |
| 6 | `Entrada` | Currency | 8 |  |
| 7 | `Saida` | Currency | 8 |  |
| 8 | `SaldoAnterior` | Currency | 8 |  |
| 9 | `SaldoPosterior` | Currency | 8 |  |
| 10 | `Obs` | MemoBlob | 250 |  |
| 11 | `Codmesfluxo` | Number | 8 |  |
| 12 | `Codcontrole` | Number | 8 |  |
| 13 | `Tipocontrole` | Alpha | 10 |  |

#### `fluxofecha.DB`
- **Descrição:** Fechamentos diários de saldo do Fluxo de Caixa.
- **Volumetria:** 3 registros (`4 KB` + `.MB` 4 KB) | **Campos:** 8
- **Chave Primária (PK):** `Codfechacaixa`
- **Índices Secundários (`.XG*`):** XG0(Codfechacaixa); XG1(Codusuario, Codfechacaixa); XG2(Data, Codfechacaixa)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codfechacaixa` | Number | 8 | **PK** |
| 2 | `Data` | Date | 4 |  |
| 3 | `Saldoanterior` | Currency | 8 |  |
| 4 | `Entradas` | Currency | 8 |  |
| 5 | `Saidas` | Currency | 8 |  |
| 6 | `Saldoposterior` | Currency | 8 |  |
| 7 | `Obs` | MemoBlob | 250 |  |
| 8 | `Codusuario` | Alpha | 20 |  |

#### `fluxomes.DB`
- **Descrição:** Consolidação mensal do Fluxo de Caixa (0 registros).
- **Volumetria:** 0 registros (`4 KB` + `.MB` 4 KB) | **Campos:** 8
- **Chave Primária (PK):** `Codmesfluxo`
- **Índices Secundários (`.XG*`):** XG0(Codmesfluxo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codmesfluxo` | Number | 8 | **PK** |
| 2 | `Datainicial` | Date | 4 |  |
| 3 | `Datafinal` | Date | 4 |  |
| 4 | `Saldomesanterior` | Currency | 8 |  |
| 5 | `Saldomes` | Currency | 8 |  |
| 6 | `Entradas` | Currency | 8 |  |
| 7 | `Saidas` | Currency | 8 |  |
| 8 | `Obs` | MemoBlob | 250 |  |

### 9. RH, Controle de Horas e Folha de Pagamento

#### `Func.DB`
- **Descrição:** Cadastro completo de funcionários (dados pessoais, CTPS, PIS, chapa, setor, função, salário-hora, sindicato, VT, contas).
- **Volumetria:** 906 registros (`1826 KB`) | **Campos:** 46
- **Chave Primária (PK):** `CodFunc`
- **Índices Secundários (`.XG*`):** XG0(Chapa, CodFunc); XG1(CodFunc); XG2(Nome, CodFunc); XG3(Cpf, CodFunc); XG4(Rg, CodFunc); XG5(Tel, CodFunc); XG6(Celular, CodFunc); XG7(NumCTPS, CodFunc); XG8(NumPIS, CodFunc)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CodFunc` | AutoInc | 4 | **PK** |
| 2 | `Nome` | Alpha | 80 |  |
| 3 | `Cpf` | Alpha | 12 |  |
| 4 | `Rg` | Alpha | 15 |  |
| 5 | `OrgaoEmissor` | Alpha | 10 |  |
| 6 | `DataEmissao` | Date | 4 |  |
| 7 | `UfEmissor` | Alpha | 2 |  |
| 8 | `TipoLogradouro` | Alpha | 5 |  |
| 9 | `EndResid` | Alpha | 50 |  |
| 10 | `Numero` | Alpha | 10 |  |
| 11 | `Comp` | Alpha | 15 |  |
| 12 | `Bairro` | Alpha | 50 |  |
| 13 | `Cep` | Alpha | 9 |  |
| 14 | `Cidade` | Alpha | 30 |  |
| 15 | `UF` | Alpha | 2 |  |
| 16 | `Email` | Alpha | 30 |  |
| 17 | `Tel` | Alpha | 15 |  |
| 18 | `Celular` | Alpha | 15 |  |
| 19 | `DataAdmissao` | Date | 4 |  |
| 20 | `TipoFunc` | Alpha | 30 |  |
| 21 | `Comissionado` | Alpha | 3 |  |
| 22 | `Comissao` | Number | 8 |  |
| 23 | `NumCTPS` | Alpha | 10 |  |
| 24 | `SerieCTPS` | Alpha | 10 |  |
| 25 | `NumPIS` | Alpha | 15 |  |
| 26 | `ObsFunc` | Alpha | 240 |  |
| 27 | `Setor` | Alpha | 30 |  |
| 28 | `Funcao` | Alpha | 50 |  |
| 29 | `Atividade` | Alpha | 30 |  |
| 30 | `Horastrabalhadas` | Alpha | 30 |  |
| 31 | `Salhora` | Currency | 8 |  |
| 32 | `Chapa` | Alpha | 5 |  |
| 33 | `Ativo` | Alpha | 20 |  |
| 34 | `Datademissao` | Date | 4 |  |
| 35 | `Posicao` | Alpha | 15 |  |
| 36 | `Salfamilia` | Number | 8 |  |
| 37 | `Conta01` | Alpha | 200 |  |
| 38 | `Conta02` | Alpha | 200 |  |
| 39 | `Valetransporte` | Alpha | 1 |  |
| 40 | `FiliadoSindicato` | Alpha | 1 |  |
| 41 | `Valor_sindicato` | Currency | 8 |  |
| 42 | `Status` | Alpha | 20 |  |
| 43 | `Filhode` | Alpha | 200 |  |
| 44 | `Nacionalidade` | Alpha | 200 |  |
| 45 | `Data_nascimento` | Date | 4 |  |
| 46 | `Grauescolaridade` | Alpha | 200 |  |

#### `dependente.DB`
- **Descrição:** Dependentes dos funcionários (`Func`) para salário-família e cadastro RH.
- **Volumetria:** 217 registros (`58 KB`) | **Campos:** 5
- **Chave Primária (PK):** `Coddependente`
- **Índices Secundários (`.XG*`):** XG0(Codfunc, Coddependente)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Coddependente` | AutoInc | 4 | **PK** |
| 2 | `Codfunc` | Number | 8 |  |
| 3 | `Datanasc` | Date | 4 |  |
| 4 | `Sexo` | Alpha | 20 |  |
| 5 | `Nome` | Alpha | 200 |  |

#### `Func_especialidade.DB`
- **Descrição:** Especialidades técnicas atribuídas aos funcionários (`Func`).
- **Volumetria:** 2 registros (`4 KB`) | **Campos:** 3
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Codfunc, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | AutoInc | 4 | **PK** |
| 2 | `Codfunc` | Number | 8 |  |
| 3 | `Descricao` | Alpha | 200 |  |

#### `func_ocorrencias.DB`
- **Descrição:** Histórico de ocorrências disciplinares/administrativas dos funcionários (`Func`).
- **Volumetria:** 31 registros (`14 KB`) | **Campos:** 5
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** XG0(Codfunc, Codigo)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | AutoInc | 4 | **PK** |
| 2 | `Data` | Date | 4 |  |
| 3 | `Codfunc` | Number | 8 |  |
| 4 | `Descricao` | Alpha | 250 |  |
| 5 | `Tipo` | Alpha | 50 |  |

#### `FUNCAO.DB`
- **Descrição:** Cadastro de cargos/funções e valor-hora base.
- **Volumetria:** 29 registros (`12 KB` + `.MB` 8 KB) | **Campos:** 5
- **Chave Primária (PK):** `CodFUNCAO`
- **Índices Secundários (`.XG*`):** XG0(DESCRICAO, CodFUNCAO); XG1(CODIGOFUNCAO, CodFUNCAO)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CodFUNCAO` | Number | 8 | **PK** |
| 2 | `CODIGOFUNCAO` | Alpha | 10 |  |
| 3 | `DESCRICAO` | Alpha | 50 |  |
| 4 | `OBS` | MemoBlob | 250 |  |
| 5 | `VALORHORA` | Currency | 8 |  |

#### `SETOR.DB`
- **Descrição:** Cadastro de setores da empresa/fábrica.
- **Volumetria:** 4 registros (`4 KB` + `.MB` 4 KB) | **Campos:** 4
- **Chave Primária (PK):** `Codsetor`
- **Índices Secundários (`.XG*`):** XG0(CODIGOSETOR, Codsetor); XG1(DESCRICAO, Codsetor)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codsetor` | Number | 8 | **PK** |
| 2 | `CODIGOSETOR` | Alpha | 10 |  |
| 3 | `DESCRICAO` | Alpha | 50 |  |
| 4 | `OBS` | MemoBlob | 250 |  |

#### `CADATIV.DB`
- **Descrição:** Cadastro de atividades produtivas/improdutivas usadas no apontamento de horas.
- **Volumetria:** 20 registros (`6 KB`) | **Campos:** 5
- **Chave Primária (PK):** `Cod`
- **Índices Secundários (`.XG*`):** XG0(Descricao, Cod); XG1(Codatividade, Cod)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Cod` | Number | 8 | **PK** |
| 2 | `Codatividade` | Alpha | 6 |  |
| 3 | `Descricao` | Alpha | 100 |  |
| 4 | `Datalimite` | Date | 4 |  |
| 5 | `Apropriada` | Logical | 1 |  |

#### `OSdeOF.DB`
- **Descrição:** Vínculo auxiliar de OS/Fornecimento com Atividade e OF (2 registros).
- **Volumetria:** 2 registros (`4 KB`) | **Campos:** 5
- **Chave Primária (PK):** `CodOSdeOF`
- **Índices Secundários (`.XG*`):** XG0(CODOF, CodOSdeOF); XG1(CodAtividade, CodOSdeOF); XG2(Codfornecimento, CodOSdeOF)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CodOSdeOF` | Number | 8 | **PK** |
| 2 | `Codfornecimento` | Alpha | 10 |  |
| 3 | `CodAtividade` | Alpha | 6 |  |
| 4 | `Descricaoatividade` | Alpha | 50 |  |
| 5 | `CODOF` | Number | 8 |  |

#### `CADCONTROLEDEHORAS.DB`
- **Descrição:** Apontamento diário de horas trabalhadas e horas extras por funcionário e obra/fornecimento (**maior tabela do banco**: 97.885 reg. + 44.949 no Arquivo).
- **Volumetria:** 97.885 registros (`19580 KB`) | **Arquivo Morto:** 44.949 reg. | **Campos:** 14
- **Chave Primária (PK):** `COD`
- **Índices Secundários (`.XG*`):** XG0(Codforne, COD); XG1(Codfun, COD)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `COD` | Number | 8 | **PK** |
| 2 | `Codfun` | Number | 8 |  |
| 3 | `NOME` | Alpha | 50 |  |
| 4 | `SETOR` | Alpha | 30 |  |
| 5 | `FUNCAO` | Alpha | 30 |  |
| 6 | `Horainicial` | Time | 4 |  |
| 7 | `Horafinal` | Time | 4 |  |
| 8 | `Dia` | Date | 4 |  |
| 9 | `Horastotal1` | Time | 4 |  |
| 10 | `Codatividade` | Alpha | 6 |  |
| 11 | `Codforne` | Alpha | 10 |  |
| 12 | `Comfirmado` | Alpha | 10 |  |
| 13 | `Setorfuncfis` | Alpha | 30 |  |
| 14 | `He` | Alpha | 1 |  |

#### `cadhoras.DB`
- **Descrição:** Tabela auxiliar/legada de horas por chapa (0 registros).
- **Volumetria:** 0 registros (`4 KB`) | **Campos:** 9
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** Nenhum

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | AutoInc | 4 | **PK** |
| 2 | `Chapa` | Number | 8 |  |
| 3 | `Data` | Date | 4 |  |
| 4 | `Nome` | Alpha | 50 |  |
| 5 | `Setor` | Alpha | 30 |  |
| 6 | `Funcao` | Alpha | 30 |  |
| 7 | `Atividade` | Alpha | 30 |  |
| 8 | `Horas` | Number | 8 |  |
| 9 | `CODPRO` | Number | 8 |  |

#### `totalhoraschapa.DB`
- **Descrição:** Tabela temporária/auxiliar de totalização de horas por chapa no relatório `FResumo` (0 registros).
- **Volumetria:** 0 registros (`6 KB`) | **Campos:** 7
- **Chave Primária (PK):** `Codtotalfunc`
- **Índices Secundários (`.XG*`):** XG0(Datafim, Codtotalfunc); XG1(Codchapa, Codtotalfunc); XG2(Dataini, Codtotalfunc)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codtotalfunc` | AutoInc | 4 | **PK** |
| 2 | `Dataini` | Date | 4 |  |
| 3 | `Datafim` | Date | 4 |  |
| 4 | `Totalhorasprod` | Alpha | 20 |  |
| 5 | `Totalhorasimpro` | Alpha | 20 |  |
| 6 | `Totalhoraextra` | Alpha | 20 |  |
| 7 | `Codchapa` | Alpha | 6 |  |

#### `totalsetoratividade.DB`
- **Descrição:** Tabela auxiliar de totalização de horas por setor/atividade (1 registro).
- **Volumetria:** 1 registros (`4 KB`) | **Campos:** 9
- **Chave Primária (PK):** `Codtot`
- **Índices Secundários (`.XG*`):** XG0(Codativi, Codtot)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codtot` | AutoInc | 4 | **PK** |
| 2 | `Codativi` | Alpha | 6 |  |
| 3 | `Codof` | Alpha | 4 |  |
| 4 | `Codsetor` | Number | 8 |  |
| 5 | `Nomesetor` | Alpha | 50 |  |
| 6 | `Horasprodutivas` | Alpha | 15 |  |
| 7 | `Horasimprodutivas` | Alpha | 15 |  |
| 8 | `Horastotais` | Alpha | 15 |  |
| 9 | `Horasextras` | Alpha | 15 |  |

#### `folhapgtofunc.DB`
- **Descrição:** Cálculo mensal completo da **Folha de Pagamento e Adiantamentos** por funcionário (46 colunas: HN, HE, RSR, INSS, VT, cesta, sindicato, líquido).
- **Volumetria:** 806 registros (`540 KB` + `.MB` 4 KB) | **Campos:** 46
- **Chave Primária (PK):** `Codfolha`
- **Índices Secundários (`.XG*`):** XG0(Salario_hora, Codfolha); XG1(Tipoent, Codfolha)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codfolha` | AutoInc | 4 | **PK** |
| 2 | `Codfunc` | Number | 8 |  |
| 3 | `Mes` | Number | 8 |  |
| 4 | `Ano` | Number | 8 |  |
| 5 | `Tipoent` | Alpha | 5 |  |
| 6 | `HN` | Number | 8 |  |
| 7 | `Salario_hora` | Currency | 8 |  |
| 8 | `Subtotal_salario_hora` | Currency | 8 |  |
| 9 | `RSR` | Currency | 8 |  |
| 10 | `Insalubridade` | Currency | 8 |  |
| 11 | `Reembolso_faltas` | Currency | 8 |  |
| 12 | `Faltas` | Currency | 8 |  |
| 13 | `Faltas_hora` | Number | 8 |  |
| 14 | `Falta_dsr` | Number | 8 |  |
| 15 | `Total_bruto` | Currency | 8 |  |
| 16 | `Inss` | Currency | 8 |  |
| 17 | `Adiant_sal` | Currency | 8 |  |
| 18 | `Vale_trans` | Currency | 8 |  |
| 19 | `Cesta_basica` | Currency | 8 |  |
| 20 | `Cafe_manha` | Currency | 8 |  |
| 21 | `Credito_mes_ant` | Currency | 8 |  |
| 22 | `Cont_sindical` | Currency | 8 |  |
| 23 | `Plano_sindic` | Currency | 8 |  |
| 24 | `Cont_confede` | Currency | 8 |  |
| 25 | `Tot_desconto` | Currency | 8 |  |
| 26 | `Sal_familia` | Currency | 8 |  |
| 27 | `Qtde_filho_sal_fam` | Number | 8 |  |
| 28 | `Credito_prox_mes` | Currency | 8 |  |
| 29 | `Salario_liquido` | Currency | 8 |  |
| 30 | `Vale` | Currency | 8 |  |
| 31 | `Totalareceber` | Currency | 8 |  |
| 32 | `Total_HE` | Number | 8 |  |
| 33 | `Valor_HE` | Currency | 8 |  |
| 34 | `Outros` | Currency | 8 |  |
| 35 | `Total_receber_f` | Currency | 8 |  |
| 36 | `Obs` | MemoBlob | 250 |  |
| 37 | `Dsr` | Number | 8 |  |
| 38 | `Horasmes` | Number | 8 |  |
| 39 | `Funcfabrica` | Alpha | 1 |  |
| 40 | `Valetransporte` | Alpha | 1 |  |
| 41 | `Valor_Cestabasica` | Currency | 8 |  |
| 42 | `Valor_SalarioMinimo` | Currency | 8 |  |
| 43 | `Valor_SalarioServente` | Currency | 8 |  |
| 44 | `Data_adm` | Date | 4 |  |
| 45 | `Pis` | Currency | 8 |  |
| 46 | `HR` | Number | 8 |  |

#### `Parametro_Folha.DB`
- **Descrição:** Parâmetros globais da folha de pagamento (salário mínimo, servente, cesta básica, VT, café, insalubridade, faixas INSS e salário-família).
- **Volumetria:** 1 registros (`4 KB`) | **Campos:** 17
- **Chave Primária (PK):** `Codigo`
- **Índices Secundários (`.XG*`):** Nenhum

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | AutoInc | 4 | **PK** |
| 2 | `Cesta_basica` | Currency | 8 |  |
| 3 | `Salario_servente` | Currency | 8 |  |
| 4 | `Salario_minimo` | Currency | 8 |  |
| 5 | `Contrib_confederativa` | Currency | 8 |  |
| 6 | `Vale_transporte` | Currency | 8 |  |
| 7 | `Cafedamanha` | Currency | 8 |  |
| 8 | `Insalubridade` | Currency | 8 |  |
| 9 | `Salario_familia_v1` | Currency | 8 |  |
| 10 | `Salario_familia_v2` | Currency | 8 |  |
| 11 | `Salario_famiia_vpg1` | Currency | 8 |  |
| 12 | `Salario_familia_vpg2` | Currency | 8 |  |
| 13 | `Regra_inss_menor` | Currency | 8 |  |
| 14 | `Regra_inss_acima` | Currency | 8 |  |
| 15 | `Regra_inss_v1` | Currency | 8 |  |
| 16 | `Regra_inss_v2` | Currency | 8 |  |
| 17 | `Regra_inss_v3` | Currency | 8 |  |

### 10. Sistema, Segurança e Sequências

#### `acesso.DB`
- **Descrição:** Usuários do sistema, senhas (**texto puro**, 5 chars) e vínculo ao nível de acesso.
- **Volumetria:** 16 registros (`4 KB`) | **Campos:** 5
- **Chave Primária (PK):** `Codacesso`
- **Índices Secundários (`.XG*`):** XG0(Codacesso); XG1(Nivel, Codacesso); XG2(Usuario, Codacesso)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codacesso` | Number | 8 | **PK** |
| 2 | `Usuario` | Alpha | 50 |  |
| 3 | `Senha` | Alpha | 5 |  |
| 4 | `Nivel` | Alpha | 50 |  |
| 5 | `CODNIVEL` | Number | 8 |  |

#### `niveis.DB`
- **Descrição:** Perfis/níveis de acesso com 11 flags booleanas (uma por módulo do sistema).
- **Volumetria:** 11 registros (`4 KB`) | **Campos:** 13
- **Chave Primária (PK):** `Codnivel`
- **Índices Secundários (`.XG*`):** Nenhum

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codnivel` | Number | 8 | **PK** |
| 2 | `Descricao` | Alpha | 20 |  |
| 3 | `Cadastro` | Logical | 1 |  |
| 4 | `Proposta` | Logical | 1 |  |
| 5 | `Creceber` | Logical | 1 |  |
| 6 | `Cpagar` | Logical | 1 |  |
| 7 | `Utilitario` | Logical | 1 |  |
| 8 | `Produtividade` | Logical | 1 |  |
| 9 | `Estoque` | Logical | 1 |  |
| 10 | `Consumo` | Logical | 1 |  |
| 11 | `Formulacao` | Logical | 1 |  |
| 12 | `Financeiro` | Logical | 1 |  |
| 13 | `Folha` | Logical | 1 |  |

#### `tabcodigos.DB`
- **Descrição:** Tabela central de **46 sequenciadores manuais** (1 único registro) usada pelo Delphi para gerar PKs e numerações de documentos.
- **Volumetria:** 1 registros (`4 KB`) | **Campos:** 46
- **Chave Primária (PK):** *Sem PK definida (`PK=0`)*
- **Índices Secundários (`.XG*`):** Nenhum

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codpreprop` | Number | 8 |  |
| 2 | `Codproposta` | Number | 8 |  |
| 3 | `Codnproposta` | Number | 8 |  |
| 4 | `Codpedido` | Number | 8 |  |
| 5 | `Codnfantiga` | Number | 8 |  |
| 6 | `Codprematpro` | Number | 8 |  |
| 7 | `Codfaturamento` | Number | 8 |  |
| 8 | `Codprodfaturamento` | Number | 8 |  |
| 9 | `Codprod` | Number | 8 |  |
| 10 | `Codcor` | Number | 8 |  |
| 11 | `Codcomprafor` | Number | 8 |  |
| 12 | `Codprodcompfor` | Number | 8 |  |
| 13 | `Codfluxo` | Number | 8 |  |
| 14 | `Codfluxofecha` | Number | 8 |  |
| 15 | `Codmesfluxo` | Number | 8 |  |
| 16 | `Coddespfixa` | Number | 8 |  |
| 17 | `Codcondpgto` | Number | 8 |  |
| 18 | `Codcadfunc` | Number | 8 |  |
| 19 | `Codacesso` | Number | 8 |  |
| 20 | `Codnivel` | Number | 8 |  |
| 21 | `Codmedtot` | Number | 8 |  |
| 22 | `Codmedmed` | Number | 8 |  |
| 23 | `Codmedresumo` | Number | 8 |  |
| 24 | `Codmateriaprima` | Number | 8 |  |
| 25 | `Codformulacao` | Number | 8 |  |
| 26 | `Codprodformulacao` | Number | 8 |  |
| 27 | `CodOF` | Number | 8 |  |
| 28 | `CodProdOF` | Number | 8 |  |
| 29 | `CodmateriaOF` | Number | 8 |  |
| 30 | `CodEntMerc` | Number | 8 |  |
| 31 | `CodEntMercProd` | Number | 8 |  |
| 32 | `Codferramenta` | Number | 8 |  |
| 33 | `Codferrafunc` | Number | 8 |  |
| 34 | `Codferraprod` | Number | 8 |  |
| 35 | `CodEntFerra` | Number | 8 |  |
| 36 | `CodMateExtra` | Number | 8 |  |
| 37 | `CodPerda` | Number | 8 |  |
| 38 | `CodPerdaFerra` | Number | 8 |  |
| 39 | `CodpropNap` | Number | 8 |  |
| 40 | `CodPropNAPpro` | Number | 8 |  |
| 41 | `CodFechaObra` | Number | 8 |  |
| 42 | `CodFechaObraProd` | Number | 8 |  |
| 43 | `CodFechaObraNProp` | Number | 8 |  |
| 44 | `Codlevemp` | Number | 8 |  |
| 45 | `Codlevempprod` | Number | 8 |  |
| 46 | `CodpedidoSN` | Number | 8 |  |

#### `codigos.DB`
- **Descrição:** Tabela secundária de **10 sequenciadores manuais** (1 único registro) usada pelo módulo de Horas/Cargos/Fornecimento.
- **Volumetria:** 1 registros (`4 KB`) | **Campos:** 10
- **Chave Primária (PK):** *Sem PK definida (`PK=0`)*
- **Índices Secundários (`.XG*`):** Nenhum

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codacesso` | Number | 8 |  |
| 2 | `Codcadativi` | Number | 8 |  |
| 3 | `Codconthoras` | Number | 8 |  |
| 4 | `Codcadforne` | Number | 8 |  |
| 5 | `Codcadhoras` | Number | 8 |  |
| 6 | `Codcadfunc` | Number | 8 |  |
| 7 | `Codcadsetor` | Number | 8 |  |
| 8 | `Codcadfuncao` | Number | 8 |  |
| 9 | `CODOSDEOF` | Number | 8 |  |
| 10 | `Codpedidosn` | Number | 8 |  |

#### `config.DB`
- **Descrição:** Configuração do diretório central de rede (`Diretorio_arquivo` / `Computador_rede`).
- **Volumetria:** 1 registros (`4 KB`) | **Campos:** 3
- **Chave Primária (PK):** *Sem PK definida (`PK=0`)*
- **Índices Secundários (`.XG*`):** Nenhum

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Codigo` | Number | 8 |  |
| 2 | `Diretorio_arquivo` | Alpha | 200 |  |
| 3 | `Computador_rede` | Alpha | 200 |  |

#### `ftp.DB`
- **Descrição:** Credenciais e diretório de servidor FTP legado (1 registro).
- **Volumetria:** 1 registros (`4 KB`) | **Campos:** 6
- **Chave Primária (PK):** *Sem PK definida (`PK=0`)*
- **Índices Secundários (`.XG*`):** Nenhum

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Ftp` | Alpha | 30 |  |
| 2 | `Username` | Alpha | 30 |  |
| 3 | `Senha` | Alpha | 30 |  |
| 4 | `Porta` | Alpha | 10 |  |
| 5 | `DiretorioRaiz` | Alpha | 50 |  |
| 6 | `Pasta` | Alpha | 50 |  |

### 11. Emissor de NF Matricial Antigo (Inativo no DPR)

#### `TBNTF_SAIDA.DB`
- **Descrição:** Cabeçalho do antigo emissor de Nota Fiscal de saída matricial LPT1 (69 colunas, sem PK; telas fora do `.dpr`).
- **Volumetria:** 1.634 registros (`5236 KB` + `.MB` 8 KB) | **Arquivo Morto:** 977 reg. | **Campos:** 69
- **Chave Primária (PK):** *Sem PK definida (`PK=0`)*
- **Índices Secundários (`.XG*`):** Nenhum

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `NUMNTF` | LongInt | 4 |  |
| 2 | `DATEMI` | Timestamp | 8 |  |
| 3 | `DATSAI` | Timestamp | 8 |  |
| 4 | `BASCALICM` | Number | 8 |  |
| 5 | `VALICM` | Number | 8 |  |
| 6 | `BASCALICMSUB` | Number | 8 |  |
| 7 | `VALICMSUB` | Number | 8 |  |
| 8 | `VALTOTPRD` | Number | 8 |  |
| 9 | `VALTOTFRT` | Number | 8 |  |
| 10 | `VALTOTSEG` | Number | 8 |  |
| 11 | `OUTDESACE` | Number | 8 |  |
| 12 | `VALTOTNTF` | Number | 8 |  |
| 13 | `DATCAN` | Timestamp | 8 |  |
| 14 | `CODMOTCAN` | Alpha | 255 |  |
| 15 | `CODLOJ` | LongInt | 4 |  |
| 16 | `CODPESCLI` | Number | 8 |  |
| 17 | `CODPESCAN` | Alpha | 50 |  |
| 18 | `NOMPES` | Alpha | 100 |  |
| 19 | `NUMRTG` | Alpha | 20 |  |
| 20 | `NUMIE0` | Alpha | 20 |  |
| 21 | `ENDPES` | Alpha | 80 |  |
| 22 | `CEPEND` | Alpha | 30 |  |
| 23 | `BAIEND` | Alpha | 50 |  |
| 24 | `NUMDDDTEL` | Number | 8 |  |
| 25 | `DATIMP` | Timestamp | 8 |  |
| 26 | `DATINC` | Timestamp | 8 |  |
| 27 | `DATALT` | Timestamp | 8 |  |
| 28 | `OBS001` | Alpha | 255 |  |
| 29 | `NUMCAR` | Number | 8 |  |
| 30 | `CODFISOPEINT` | Alpha | 6 |  |
| 31 | `NUMTEL` | Alpha | 30 |  |
| 32 | `CODCIDTRA` | Alpha | 10 |  |
| 33 | `CODCID` | Alpha | 10 |  |
| 34 | `PSOBRU` | Alpha | 30 |  |
| 35 | `PSOLIQ` | Alpha | 30 |  |
| 36 | `TIPFRT` | Alpha | 1 |  |
| 37 | `NOMPESTRA` | Alpha | 50 |  |
| 38 | `PLCVEI` | Alpha | 7 |  |
| 39 | `CODVEI` | Number | 8 |  |
| 40 | `UFVEI` | Alpha | 50 |  |
| 41 | `NUMRTGTRA` | Alpha | 14 |  |
| 42 | `NUMIE0TRA` | Alpha | 13 |  |
| 43 | `ENDPESTRA` | Alpha | 50 |  |
| 44 | `NOMLOJ` | Alpha | 50 |  |
| 45 | `NOMCID` | Alpha | 50 |  |
| 46 | `NOMCIDTRA` | Alpha | 50 |  |
| 47 | `UF` | Alpha | 50 |  |
| 48 | `UFTRA` | Alpha | 50 |  |
| 49 | `CODPESTRA` | Number | 8 |  |
| 50 | `NUMPEDVDA` | Number | 8 |  |
| 51 | `NTFLIB` | Alpha | 1 |  |
| 52 | `QTDVOL` | Alpha | 20 |  |
| 53 | `NUMEND` | Alpha | 6 |  |
| 54 | `VALTOTIPI` | Number | 8 |  |
| 55 | `END_COBRANCA` | Alpha | 255 |  |
| 56 | `VENDEDOR` | Alpha | 60 |  |
| 57 | `NAT_OPERACAO` | Alpha | 60 |  |
| 58 | `TRANS_ESPECIE` | Alpha | 60 |  |
| 59 | `TRANS_MARCA` | Alpha | 60 |  |
| 60 | `TRANS_NUMERO` | Alpha | 60 |  |
| 61 | `ALIQ_ISSQN` | Number | 8 |  |
| 62 | `VALOR_ISSQN` | Number | 8 |  |
| 63 | `VALOR_SERVICO` | Number | 8 |  |
| 64 | `VALOR_IRRF` | Number | 8 |  |
| 65 | `VALOR_TOT_SERVICO` | Number | 8 |  |
| 66 | `EXTENSO` | Alpha | 255 |  |
| 67 | `DATFATURA` | Date | 4 |  |
| 68 | `VALFATURA` | Alpha | 15 |  |
| 69 | `OBSNOTA` | MemoBlob | 250 |  |

#### `TBNTF_SAIDA_ITEM.DB`
- **Descrição:** Itens de produtos da antiga NF matricial (`TBNTF_SAIDA`, sem PK).
- **Volumetria:** 2.797 registros (`624 KB`) | **Arquivo Morto:** 1.604 reg. | **Campos:** 20
- **Chave Primária (PK):** *Sem PK definida (`PK=0`)*
- **Índices Secundários (`.XG*`):** Nenhum

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `NUMNTF` | LongInt | 4 |  |
| 2 | `CODPRD` | Number | 8 |  |
| 3 | `CODLOJ` | LongInt | 4 |  |
| 4 | `NOMPRD` | Alpha | 50 |  |
| 5 | `NOMEMB` | Alpha | 50 |  |
| 6 | `QTDPRD` | Number | 8 |  |
| 7 | `VALUNT` | Number | 8 |  |
| 8 | `VALTOT` | Number | 8 |  |
| 9 | `ALQICM` | Number | 8 |  |
| 10 | `NUMORD` | LongInt | 4 |  |
| 11 | `TIPTRB` | Alpha | 1 |  |
| 12 | `VALICM` | Number | 8 |  |
| 13 | `NOMUNI` | Alpha | 2 |  |
| 14 | `NUMCST` | Number | 8 |  |
| 15 | `PSOBRU` | Number | 8 |  |
| 16 | `PSOLIQ` | Number | 8 |  |
| 17 | `PRCSUB` | Number | 8 |  |
| 18 | `VALSUB` | Number | 8 |  |
| 19 | `ALIQ_IPI` | Number | 8 |  |
| 20 | `VALOR_IPI` | Number | 8 |  |

#### `TBNTF_SAIDA_SRV_ITEM.DB`
- **Descrição:** Itens de serviços da antiga NF matricial (`TBNTF_SAIDA`, 0 registros, sem PK).
- **Volumetria:** 0 registros (`2 KB`) | **Arquivo Morto:** 0 reg. | **Campos:** 7
- **Chave Primária (PK):** *Sem PK definida (`PK=0`)*
- **Índices Secundários (`.XG*`):** Nenhum

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `NUMNTF` | LongInt | 4 |  |
| 2 | `CODSRV` | LongInt | 4 |  |
| 3 | `NOMSRV` | Alpha | 50 |  |
| 4 | `QTDSRV` | Number | 8 |  |
| 5 | `VALUNT` | Number | 8 |  |
| 6 | `VALTOT` | Number | 8 |  |
| 7 | `ID_ITEM` | LongInt | 4 |  |

#### `TBNAT_OPERACAO.DB`
- **Descrição:** Tabela de CFOP / Naturezas de Operação da antiga NF matricial.
- **Volumetria:** 12 registros (`4 KB`) | **Arquivo Morto:** 10 reg. | **Campos:** 3
- **Chave Primária (PK):** `CODFISOPEINT`
- **Índices Secundários (`.XG*`):** XG0(CODFISOPEINT)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CODFISOPEINT` | Alpha | 6 | **PK** |
| 2 | `CODFISOPE` | Alpha | 6 |  |
| 3 | `DESNATOPE` | Alpha | 50 |  |

#### `TBMODELODOC.DB`
- **Descrição:** Definição de layout de formulário contínuo (linhas/colunas) para impressão matricial.
- **Volumetria:** 1 registros (`4 KB`) | **Arquivo Morto:** 1 reg. | **Campos:** 6
- **Chave Primária (PK):** `MODDOC`
- **Índices Secundários (`.XG*`):** XG0(MODDOC)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `MODDOC` | Alpha | 5 | **PK** |
| 2 | `NOMMOD` | Alpha | 50 |  |
| 3 | `NUMLIN` | LongInt | 4 |  |
| 4 | `NUMCOL` | LongInt | 4 |  |
| 5 | `TIPDOC` | Alpha | 1 |  |
| 6 | `LINPPL` | Alpha | 4 |  |

#### `TBMODELODOC_ITEM.DB`
- **Descrição:** Coordenadas (linha/coluna/tamanho) de cada campo no formulário contínuo matricial.
- **Volumetria:** 70 registros (`26 KB`) | **Arquivo Morto:** 70 reg. | **Campos:** 10
- **Chave Primária (PK):** `MODDOC`, `NUMLIN`, `NUMCOL`, `TIPBDA`
- **Índices Secundários (`.XG*`):** Nenhum

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `MODDOC` | Alpha | 5 | **PK** |
| 2 | `NUMLIN` | LongInt | 4 | **PK** |
| 3 | `NUMCOL` | LongInt | 4 | **PK** |
| 4 | `TIPBDA` | Alpha | 1 | **PK** |
| 5 | `TIPCMP` | Alpha | 1 |  |
| 6 | `TAMCMP` | Number | 8 |  |
| 7 | `VALDEF` | Alpha | 255 |  |
| 8 | `NUMCASDEC` | Number | 8 |  |
| 9 | `TAMFNT` | Alpha | 9 |  |
| 10 | `CARESQ` | Alpha | 1 |  |

#### `NumeroNF.DB`
- **Descrição:** Último número de NF emitido pelo módulo matricial antigo.
- **Volumetria:** 1 registros (`4 KB`) | **Arquivo Morto:** 1 reg. | **Campos:** 1
- **Chave Primária (PK):** `NF`
- **Índices Secundários (`.XG*`):** Nenhum

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `NF` | LongInt | 4 | **PK** |

### 12. Tabelas Temporárias e Utilitários Paradox (Não Migrar)

#### `resttem1.DB`
- **Descrição:** Cópia temporária de restauração (`PROPMATFICHA`) — **não migrar**.
- **Volumetria:** 4.871 registros (`1220 KB`) | **Campos:** 10
- **Chave Primária (PK):** `CODIGOMAT`
- **Índices Secundários (`.XG*`):** XG0(COR, CODIGOMAT)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CODIGOMAT` | AutoInc | 4 | **PK** |
| 2 | `CODPROPOSTA` | Number | 8 |  |
| 3 | `CODCOR` | Alpha | 20 |  |
| 4 | `MATERIAL` | Alpha | 100 |  |
| 5 | `METROS` | Number | 8 |  |
| 6 | `COR` | Alpha | 50 |  |
| 7 | `CARTELA` | Alpha | 15 |  |
| 8 | `PRECO` | Currency | 8 |  |
| 9 | `KGRM2` | Number | 8 |  |
| 10 | `TOTALPROD` | Number | 8 |  |

#### `resttem2.DB`
- **Descrição:** Cópia temporária de restauração (`PROPNAP`) — **não migrar**.
- **Volumetria:** 2.396 registros (`12788 KB` + `.MB` 5492 KB) | **Campos:** 54
- **Chave Primária (PK):** `CODIGO`
- **Índices Secundários (`.XG*`):** XG0(VENDEDOR, CODIGO); XG1(OBRA, CODIGO); XG2(Codvendedor, CODIGO)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `CODIGO` | Number | 8 | **PK** |
| 2 | `DATA` | Date | 4 |  |
| 3 | `PROPN` | Alpha | 15 |  |
| 4 | `VENDEDOR` | Alpha | 100 |  |
| 5 | `OBRA` | Alpha | 100 |  |
| 6 | `RAZAOSOCIAL` | Alpha | 150 |  |
| 7 | `ENDERECO` | Alpha | 200 |  |
| 8 | `CGC` | Alpha | 50 |  |
| 9 | `INSC` | Alpha | 50 |  |
| 10 | `CEP` | Alpha | 15 |  |
| 11 | `TELEFONE` | Alpha | 41 |  |
| 12 | `CONTATO` | Alpha | 100 |  |
| 13 | `OUTROS` | Alpha | 100 |  |
| 14 | `TIPOPED` | Alpha | 15 |  |
| 15 | `VALORBRUTO` | Number | 8 |  |
| 16 | `NFNUMERO` | Alpha | 10 |  |
| 17 | `CODCLIENTE` | Number | 8 |  |
| 18 | `FECHADO` | Alpha | 2 |  |
| 19 | `ENGENHEIRO` | Alpha | 30 |  |
| 20 | `TELENGE` | Alpha | 20 |  |
| 21 | `CELULAR` | Alpha | 20 |  |
| 22 | `INICIOOBRA` | Date | 4 |  |
| 23 | `OBSSERVICO` | MemoBlob | 250 |  |
| 24 | `EMISSOR` | Alpha | 20 |  |
| 25 | `VALORLIQUIDO` | Number | 8 |  |
| 26 | `PEDIDON` | Number | 8 |  |
| 27 | `TRANSPOR` | Alpha | 50 |  |
| 28 | `PLACATRANSPN` | Alpha | 10 |  |
| 29 | `DATASAIDAPED` | Date | 4 |  |
| 30 | `OBSPEDIDO` | MemoBlob | 250 |  |
| 31 | `DATAEMIPEDIDO` | Date | 4 |  |
| 32 | `Condpgto` | Number | 8 |  |
| 33 | `Desccond` | Alpha | 50 |  |
| 34 | `SALOFICIAL` | Currency | 8 |  |
| 35 | `OUTROSPED` | MemoBlob | 250 |  |
| 36 | `Consfinal` | Logical | 1 |  |
| 37 | `VALORBRUTOKGR` | Currency | 8 |  |
| 38 | `VALORLIQUIDOKGR` | Currency | 8 |  |
| 39 | `Codvendedor` | Number | 8 |  |
| 40 | `NordemComp` | Alpha | 20 |  |
| 41 | `ValorDinheiro` | Currency | 8 |  |
| 42 | `Troco` | Currency | 8 |  |
| 43 | `Condicao` | Alpha | 1 |  |
| 44 | `Obsprop1` | MemoBlob | 250 |  |
| 45 | `Obsprop2` | MemoBlob | 250 |  |
| 46 | `Obsprop3` | MemoBlob | 250 |  |
| 47 | `Email` | Alpha | 100 |  |
| 48 | `Copiaemail` | Alpha | 100 |  |
| 49 | `Titulo` | Alpha | 100 |  |
| 50 | `Texto` | MemoBlob | 250 |  |
| 51 | `Anexos` | MemoBlob | 250 |  |
| 52 | `Obsprop5` | MemoBlob | 250 |  |
| 53 | `Obsprop6` | MemoBlob | 250 |  |
| 54 | `Obsprop7` | MemoBlob | 250 |  |

#### `resttem3.DB`
- **Descrição:** Cópia temporária de restauração (`Cep`) — **não migrar**.
- **Volumetria:** 41.727 registros (`7590 KB`) | **Campos:** 7
- **Chave Primária (PK):** *Sem PK definida (`PK=0`)*
- **Índices Secundários (`.XG*`):** XG0(BAIRRO); XG1(CEP); XG2(CIDADE)

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `REGCONTA` | Number | 8 |  |
| 2 | `TIPOLOG` | Alpha | 10 |  |
| 3 | `LOGRADOURO` | Alpha | 60 |  |
| 4 | `CIDADE` | Alpha | 60 |  |
| 5 | `BAIRRO` | Alpha | 30 |  |
| 6 | `CEP` | Alpha | 8 |  |
| 7 | `UF` | Alpha | 2 |  |

#### `VERIFY.DB`
- **Descrição:** Log de erros gerado automaticamente pelo utilitário Paradox `PDXRBLD.exe` — **não migrar**.
- **Volumetria:** 9 registros (`8 KB`) | **Campos:** 9
- **Chave Primária (PK):** *Sem PK definida (`PK=0`)*
- **Índices Secundários (`.XG*`):** Nenhum

| # | Campo | Tipo Paradox | Tam. | Chave |
| :-: | :--- | :--- | :-: | :-: |
| 1 | `Drive` | Alpha | 2 |  |
| 2 | `Directory` | Alpha | 255 |  |
| 3 | `Table Name` | Alpha | 255 |  |
| 4 | `Extension` | Alpha | 4 |  |
| 5 | `Error Code` | ShortInt | 2 |  |
| 6 | `Error Level` | ShortInt | 2 |  |
| 7 | `Error Message` | Alpha | 150 |  |
| 8 | `Date` | Date | 4 |  |
| 9 | `Time` | Time | 4 |  |

