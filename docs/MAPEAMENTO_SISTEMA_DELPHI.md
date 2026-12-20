# Mapeamento do Sistema Administrativo Tecnocril (Delphi 7 + Paradox)

> [!NOTE]
> Este documento consolida o levantamento técnico e funcional do projeto legado localizado em [tecnocril_fontes_Delphi](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi), servindo como base de referência para o planejamento e execução da migração para **C# Windows Forms (.NET Framework 4.8) + MySQL**.

---

## 1. Visão Geral e Métricas do Projeto

A aplicação **TECNOCRIL** ([TECNOCRIL.dpr](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/TECNOCRIL.dpr)) é um ERP desktop voltado para **Indústria, Comércio e Aplicação de Tintas/Revestimentos em Obras**. Além da fabricação (formulação e ordens de fabricação) e venda balcão/comercial, o sistema gerencia todo o ciclo de execução de obras (propostas, OS, transferências de material, controle de ferramentas, medições de área em $m^2$, empreiteiros, controle de ponto/horas por obra, faturamento, financeiro e folha de pagamento).

| Métrica | Quantidade | Detalhes |
| :--- | :---: | :--- |
| **Projeto principal** | 1 | [TECNOCRIL.dpr](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/TECNOCRIL.dpr) (Delphi 7, CodePage 1252) |
| **Units `.pas` ativas no `.dpr`** | 146 | **61.030 linhas** de código Pascal |
| **Units `.pas` órfãs (fora do `.dpr`)** | 12 | **4.300 linhas** (telas antigas, testes e emissor NF matricial inativo) |
| **DataModules** | 5 | 4 ativos (`DataModule1` a `DataModule4`) + 1 experimental InterBase (`DM5`, não instanciado) |
| **Tabelas Paradox (Produção)** | 95 | Localizadas em [BANCOS_ATUAL](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/BANCOS_ATUAL) (snapshot mais recente que `BANCOS`) |
| **Tabelas Paradox (Arquivo Morto)** | 27 | Localizadas em [Arquivo](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Arquivo) (alias BDE `arqtecnocril`) |
| **Relatórios QuickReport** | 60 | 19 units standalone (`TQuickRep`) + 41 relatórios embutidos em formulários |
| **Exportações Excel (COM/OLE)** | 4 | `Adiantsal`, `FechaObraOF`, `Unit2` (Folha), `UnitPesqduprecdata` |
| **Gráficos (TeeChart)** | 1 | `FechaObraOF` |

---

## 2. Fluxo de Negócio de Ponta a Ponta

```mermaid
flowchart LR
    A["Pré-Proposta / Orçamento<br/>(PROPNAP / PROPNAPRO)"] -->|"Aprovação"| B["Proposta Aprovada<br/>(PREPROP / PREMATPRO)"]
    B --> C["Ordem de Serviço (OS)<br/>(CADOFORNE)"]
    B --> D["Pedido / Cons. Final<br/>(PREPROP / PREMATPRO)"]
    D --> E["Ordem de Fabricação (OF)<br/>(materiaOF + Formulação)"]
    E -->|"Baixa Matéria-Prima<br/>Entrada Prod. Pronto"| F["Estoque & Transferências<br/>(MateriaPrima / doctransmat)"]
    C --> G["Execução de Obra<br/>(Horas, Ferramentas, Empreiteiros)"]
    F --> G
    G --> H["Medições de Obra (m²)<br/>(MedicaoTOT / MedicaoMed)"]
    H --> I["Faturamento & Duplicatas<br/>(faturamento / dupreceber)"]
    D --> I
    I --> J["Financeiro<br/>(Contas a Receber/Pagar, Fluxo, Comissões)"]
    G --> K["Folha de Pagamento<br/>(CADCONTROLEDEHORAS -> folhapgtofunc)"]
    G --> L["Fechamento / Lucratividade da Obra<br/>(FechaObra / FechaObraOF)"]
    I --> L
    F --> L
```

---

## 3. Mapeamento dos Módulos Funcionais

A navegação ocorre pelo formulário principal [UnitFORMPRINC.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitFORMPRINC.pas), composto por `MainMenu1` e uma barra lateral com 10 botões de módulo (`BitBtn1`..`BitBtn11`) que alternam painéis (`Panel1`..`Panel12`). O controle de acesso é feito por 11 flags booleanas carregadas da tabela `niveis.DB` no login ([Senha.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Senha.pas)).

### 3.1. Cadastros Base (`Panel1` / Menu Cadastro)
| Recurso | Unit(s) Principal(is) | Tabelas Envolvidas | Relatórios / Auxiliares |
| :--- | :--- | :--- | :--- |
| **Clientes** | [CadCli.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/CadCli.pas) | `CADCLIENTE`, `FICHACLIENTE` | [Unitpesqrapcli.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Unitpesqrapcli.pas), [UnitFICHACLI.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitFICHACLI.pas), [UnitFICCOMPCLI.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitFICCOMPCLI.pas), [UnitFormAGENDACLI.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitFormAGENDACLI.pas), [UnitFormREFICHCLI.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitFormREFICHCLI.pas), [UnitETIQUETACLI.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitETIQUETACLI.pas) |
| **Fornecedores** | [CadFornec.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/CadFornec.pas) | `CADFORNEC`, `FORNPRODUTO` | [Unitfindfornec.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Unitfindfornec.pas), [UnitAGENFORN.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitAGENFORN.pas), [UnitETIFORM.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitETIFORM.pas), [UnitRELAFICHFOR.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitRELAFICHFOR.pas) |
| **Funcionários** | [CadFunc.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/CadFunc.pas) | `Func`, `dependente`, `Func_especialidade`, `func_ocorrencias` | [PesqFunc.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/PesqFunc.pas) |
| **Vendedores** | [Cadvend.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Cadvend.pas) | `cadvendedor` | — |
| **Produtos para Venda** | [UnitCADPRODUTO.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitCADPRODUTO.pas) | `MATERIAL`, `MATERIALJUNTO` | [UnitPESQRAPPROD.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitPESQRAPPROD.pas), [UnitLISTAPROD.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitLISTAPROD.pas), [RELAPRODTABPREC.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/RELAPRODTABPREC.pas) |
| **Cores (Catálogo/Traço)** | [UnitCOR.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitCOR.pas) | `COR` | [pesqrapcor.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/pesqrapcor.pas), [UnitRELALISTCOR.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitRELALISTCOR.pas) |
| **Condições de Pagamento** | [CadCond.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/CadCond.pas) | `CondPag` (até 6 parcelas/dias) | — |
| **Nota Fiscal Antiga (Legado)** | [UnitPROPOSTA.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitPROPOSTA.pas) | `PROPOSTA`, `PROPMATFICHA` | — |

### 3.2. Comercial: Propostas, OS, Pedidos e Venda Balcão (`Panel2` / Menu Proposta)
Atalhos de teclado globais no `FormPRINC`: `F1` (Proposta), `F2` (OS), `F3` (Pedido), `F4` (Doc. Transferência).

| Recurso | Unit Principal | Funcionalidades-Chave | Tabelas & Relatórios |
| :--- | :--- | :--- | :--- |
| **Cadastro de Propostas** | [PREPORPOSTA.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/PREPORPOSTA.pas) *(2.073 LOC)* | Orçamentos de obras (itens por $m^2$ e $kg/m^2$), cláusulas padrão (`ObsProposta`), anexação de fotos BMP/JPG (`PROPFOTOS`), envio de e-mail via MAPI (`AFQuickMail`), promoção de proposta não aprovada para aprovada | `PROPNAP`, `PROPNAPRO`, `PROPFOTOS`, `ObsProposta`; `pesqrappropNap`, `pesqrapprop`; 7 layouts QuickRep (`RELPROP01`, `01N`, `01EX`, `02`, `02N`, `02SP`, `03`) |
| **Ordem de Serviço (OS)** | [ordemserv.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/ordemserv.pas) | Emissão da OS a partir da proposta aprovada, desdobramento de materiais compostos (`MATERIALJUNTO`), geração de código de fornecimento (`CADOFORNE`) para apropriação de horas | `PREPROP`, `PREMATPRO`, `MATERIALJUNTO`, `CADOFORNE`, `codigos`; `relordverv`, `QRORDSERV2`, `QROS2` |
| **Emissão de Pedido** | [Unitpedido.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Unitpedido.pas) | Controle de pedido de entrega, transportadora, placa, datas, numeração sequencial | `PREPROP`, `PREMATPRO`, `MATERIALJUNTO`; `RELPEDIDO` |
| **Pedido Consumidor Final** | [pedidoconsfinal.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/pedidoconsfinal.pas) *(1.122 LOC)* | Venda direta no balcão/varejo com cálculo de dinheiro/troco e geração de duplicatas | `PREPROP`, `PREMATPRO`, `dupreceber`; `RELPEDIDOCONFI`, `ImpcomsumidorFinal2` |

### 3.3. Formulação e Produção Industrial (`Panel10` / Menu Estoque)
| Recurso | Unit Principal | Funcionalidades-Chave | Tabelas & Relatórios |
| :--- | :--- | :--- | :--- |
| **Formulação de Produtos/Cores** | [materiaFormulacao.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/materiaFormulacao.pas) | Receita/ficha técnica (BOM) por produto ou cor, definição de traço, flag de amostra e cálculo de custo de produção | `MateriaPFormulacao`, `MateriaProdutoForm`, `MateriaPrima` |
| **Ordem de Fabricação (OF)** | [materiaOF.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/materiaOF.pas) *(947 LOC)* | Gera OF a partir dos itens do pedido, explode matérias-primas necessárias, baixa matéria-prima do estoque (ou estorna), e atualiza estoque de produto acabado | `materiaOF`, `materiaProdOF`, `MateriaOFProdFab`, `materiaProdEstoque`, `MateriaPrima`; `materiarelatMatP` (`QRrelOF`) |

### 3.4. Estoque, Transferências e Ferramentas (`Panel8` / Menu Estoque)
| Recurso | Unit Principal | Funcionalidades-Chave | Tabelas & Relatórios |
| :--- | :--- | :--- | :--- |
| **Matéria-Prima** | [MateriaPrimacad.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/MateriaPrimacad.pas) | Cadastro de insumos com fornecedor, preço, IPI, ICMS, frete, estoque atual, estoque mínimo e laudo técnico | `MateriaPrima` |
| **Entrada / Saída Matéria-Prima** | [materiaEntradaP.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/materiaEntradaP.pas) | Movimentação de entrada/saída de insumos com atualização automática de saldo | `materiaEntrada`, `MateriaEntradaProd`, `MateriaPrima` |
| **Doc. de Transferência para Obra** | [EntradaTransfe.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/EntradaTransfe.pas) *(1.737 LOC)* e [UnitDocTrans.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitDocTrans.pas) *(933 LOC)* | Controle diário de saída e devolução de tintas/materiais (kg) para obras, veículo, responsável e saldo restante por proposta | `doctransmat`, `PREMATPRO`, `MATERIAL`, `materiaProdOF` |
| **Posição de Estoque** | [PosicaoEstoque.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/PosicaoEstoque.pas) | Consulta consolidada de estoque (entradas, OFs, transferências, pedidos de compra) | `MateriaPrima`, `MateriaOFProdFab`, `MateriaEntradaProd`, `doctransmat`, `materiaProdOF`, `Prodcomprafor` |
| **Conferir Pedido / Recebimento** | [CONFPEDIDO.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/CONFPEDIDO.pas) | Conferência física de itens recebidos de pedidos de compra | `Comprafor`, `Prodcomprafor` |
| **Gestão de Ferramentas** | [ferramentaCAD.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/ferramentaCAD.pas), [compraferra.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/compraferra.pas), [ferramentaFunc.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/ferramentaFunc.pas), [ferraObra.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/ferraObra.pas), [FerraRetorno.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/FerraRetorno.pas), [ferramentaPerda.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/ferramentaPerda.pas), [PosicaoFerramenta.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/PosicaoFerramenta.pas), [entregaferra.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/entregaferra.pas) | Ciclo completo: cadastro, compra, entrega ao funcionário com **Termo de Compromisso** (`reltermoComp`), controle em obras (`RelatorioOperario`), devolução, registro de perdas e saldo em estoque | `ferramenta`, `FerraEntradaferra`, `FerramentaFunc`, `ferramentaFuncFerra`, `ferraFuncFerraDetal`, `FerramentaPerda`, `ferraPerdaFerra` |

### 3.5. Consumo, Medições e Empreiteiros (`Panel7` / Menu Consumo Obra)
| Recurso | Unit Principal | Funcionalidades-Chave | Tabelas |
| :--- | :--- | :--- | :--- |
| **Cadastro de Medição** | [Cadmedicao.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Cadmedicao.pas) | Levantamento de áreas por local ($\text{Comp} \times \text{Altura} \times X = \text{Total } m^2$), resumo acumulado vs previsto vs saldo | `MedicaoTOT`, `MedicaoMed`, `medicaoresumo`, `PREMATPRO` |
| **Medições de Obras** | [MedicaoObra.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/MedicaoObra.pas) | Consulta e impressão consolidada das medições de uma obra | `MedicaoTOT`, `MedicaoMed`, `medicaoresumo` |
| **Ficha de Obra** | [fichaobra.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/fichaobra.pas) | Visão rápida de medições, faturamentos e duplicatas da obra | `MedicaoTOT`, `medicaoresumo`, `faturamento`, `dupreceber` |
| **Mão de Obra Terceirizada** | [levantaemp.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/levantaemp.pas) | Levantamento e pagamento de serviços executados por empreiteiros na obra | `levantobraemp`, `levantobraempProd` |

### 3.6. Acompanhamento e Fechamento de Obras (`Panel12` / Menu Relatórios Finais)
| Recurso | Unit Principal | Funcionalidades-Chave | Tabelas |
| :--- | :--- | :--- | :--- |
| **Acompanhamento de Obra** | [FechaObraOF.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/FechaObraOF.pas) *(2.820 LOC — maior unit do sistema)* | Painel gerencial completo: integra propostas, pedidos, transferências, horas trabalhadas + encargos, medições, faturamentos, **mobilização/reserva de funcionários** (`fechaObra_func`), **plano de faturamento** (`planofaturamento`), **gráficos TeeChart**, 5 relatórios QuickRep e **exportação para Excel** | `FechaObra`, `fechaobraNprop`, `fechaObraProd`, `fechaObra_func`, `planofaturamento`, `PREPROP`, `PROPNAP`, `doctransmat`, `CADCONTROLEDEHORAS`, `MedicaoTOT`, `faturamento`, `dupreceber` |
| **Fechamento Final de Obra** | [FechaObra.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/FechaObra.pas) *(1.193 LOC)* | Consolidação de custo de materiais, horas-homem, produtividade ($m^2/\text{hora}$ e $m^2/\text{dia}$), receitas e lucro final da obra | `FechaObra`, `fechaobraNprop`, `fechaObraProd`, `PREPROP`, `doctransmat`, `CADCONTROLEDEHORAS`, `MedicaoTOT` |
| **Posição Financeira de Obra** | [finalfinanc.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/finalfinanc.pas) | Comparativo financeiro incluindo empreiteiros (`levantobraemp`) | `MedicaoTOT`, `faturamento`, `dupreceber`, `levantobraemp`, `levantobraempProd` |
| **Gastos de Materiais com Obra** | [RelFinalProdFab.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/RelFinalProdFab.pas) | Relatório de produtos fabricados/transferidos por obra *(menu oculto `Visible = False`)* | `PREMATPRO`, `materiaProdOF`, `MateriaOFProdFab`, `doctransmat` |
| **Totalizador de Despesas** | [RelFinaltotalfixa.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/RelFinaltotalfixa.pas) | Análise percentual de despesas vs faturamento por período | `tabtotaldesp`, `Tabtotdespres` |

### 3.7. Faturamento e Contas a Receber (`Panel3` / Menu Contas Receber)
| Recurso | Unit(s) | Funcionalidades-Chave | Tabelas |
| :--- | :--- | :--- | :--- |
| **Faturamento (NF / Medição)** | [Faturamento.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Faturamento.pas) *(1.347 LOC)*, [PRODFATURADO.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/PRODFATURADO.pas), [PRODFATURADO1.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/PRODFATURADO1.pas), [MudarNFat.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/MudarNFat.pas), [impfatura.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/impfatura.pas), [impduplicataFat.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/impduplicataFat.pas), [Unitqrnf.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Unitqrnf.pas), [Unittiponf.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Unittiponf.pas) | Fatura pedidos ou medições; suporta até 6 descontos e 4 acréscimos; cálculo de **Seguridade/INSS (11% sobre 50% do bruto)**; gera duplicatas automáticas (`dupreceber`) conforme `CondPag`; imprime fatura e duplicatas | `faturamento`, `faturProd`, `dupreceber`, `PREMATPRO`, `CondPag` |
| **Listagem Contas a Receber** | [UnitPesqduprecdata.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitPesqduprecdata.pas), [UnitIMPDUPRECVENC.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitIMPDUPRECVENC.pas) | Filtros por vencimento/status/cliente, impressão de títulos e **exportação para Excel** | `dupreceber`, `faturamento`, `PREPROP` |
| **Baixa e Gerenciador de Duplicatas** | [Unitpagtodup.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Unitpagtodup.pas), [UnitBXDUPDET.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitBXDUPDET.pas), [gerentdup.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/gerentdup.pas), [UnitFormAtuDup.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitFormAtuDup.pas) | Baixa total ou parcial com juros/desconto, manutenção e recálculo de títulos | `dupreceber` |

### 3.8. Compras, Comissões e Contas a Pagar (`Panel4` / Menu Contas Pagar)
| Recurso | Unit(s) | Funcionalidades-Chave | Tabelas |
| :--- | :--- | :--- | :--- |
| **Pedido & Confirmação de Compra** | [Formpedidofor.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Formpedidofor.pas), [Formcomprafor.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Formcomprafor.pas) | Emissão de pedido de compra a fornecedor, confirmação financeira com descontos/IPI/frete e geração de duplicatas a pagar | `Comprafor`, `Prodcomprafor`, `dupPAGAR` |
| **Contas a Pagar** | [UnitPesqdupPAGdata.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitPesqdupPAGdata.pas), [UnitpagtodupPAGAR.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitpagtodupPAGAR.pas), [UnitBXDUPPAGAR.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitBXDUPPAGAR.pas), [UnitIMPDUPPAGVENC.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitIMPDUPPAGVENC.pas) | Listagem por datas, baixa individual/parcial com juros/desconto e forma de pagamento | `dupPAGAR` |
| **Despesas Fixas** | [CadDespFixa.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/CadDespFixa.pas) | Cadastro e quitação de despesas recorrentes mensais | `caddespfixa` |
| **Comissões e Despesas de Vendedores** | [Fichavend.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Fichavend.pas), [caddespvend.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/caddespvend.pas), [Descfretevend.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Descfretevend.pas), [Impcomvendfrete.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Impcomvendfrete.pas), [Relcomvend.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Relcomvend.pas) | Apuração mensal de comissão sobre vendas liquidadas com abatimento de frete e despesas do vendedor | `comimes`, `comvendedor`, `despvendedor` |

### 3.9. Fluxo de Caixa (integrado em `Panel3` e `Panel4`)
| Recurso | Unit(s) | Tabelas |
| :--- | :--- | :--- |
| **Entradas / Saídas** | [FluxoEntrada.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/FluxoEntrada.pas), [Pesqfluxo.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Pesqfluxo.pas) | `fluxo` |
| **Movimento Diário / Fechamento** | [FluxoMov.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/FluxoMov.pas), [FluxoRelatoriodia.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/FluxoRelatoriodia.pas) | `fluxo`, `fluxofecha` |
| **Fluxo Mensal** | [FluxoMes.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/FluxoMes.pas) | `fluxo`, `fluxomes` |

### 3.10. Folha de Pagamento, Ponto e Produtividade (`Panel11`)
| Recurso | Unit(s) | Funcionalidades-Chave | Tabelas |
| :--- | :--- | :--- | :--- |
| **Cadastro de Cargos/Funções** | [cadastrofuncao.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/cadastrofuncao.pas) | Funções e valor-hora base | `FUNCAO`, `codigos` |
| **Lançamento de Horas Normais / Extras** | [FHORAS.PAS](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/FHORAS.PAS), [FHORASEXTRA.PAS](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/FHORASEXTRA.PAS) | Apontamento diário de horas por funcionário, atividade e obra/fornecimento (`CADOFORNE`) | `CADCONTROLEDEHORAS` *(97.885 reg.)*, `Func`, `CADOFORNE`, `CADATIV` |
| **Liberação de Lançamentos** | [fconfirma.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/fconfirma.pas) | Confirmação/aprovação de apontamentos pendentes | `CADCONTROLEDEHORAS`, `Func` |
| **Consulta de Ponto & Relatórios de Horas** | [UnitPonto.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UnitPonto.pas), [FResumo.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/FResumo.pas), [FRELHORA.PAS](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/FRELHORA.PAS), [RELCONTRHORA.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/RELCONTRHORA.pas), [Reltotal1.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Reltotal1.pas), [ffornecimento.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/ffornecimento.pas) | Relação de ponto, horas produtivas/improdutivas/extras por chapa, setor e obra | `CADCONTROLEDEHORAS`, `totalhoraschapa`, `totalsetoratividade`, `CADOFORNE`, `CADATIV` |
| **Adiantamento Salarial** | [Adiantsal.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Adiantsal.pas) *(1.447 LOC)* | Geração de vales/adiantamentos mensais com **exportação Excel** | `folhapgtofunc`, `Parametro_Folha` |
| **Fechamento da Folha de Pagamento** | [Unit2.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Unit2.pas) *(1.682 LOC)*, [imprecibo.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/imprecibo.pas), [Prefecha.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Prefecha.pas) | Cálculo completo: salário-hora, RSR/DSR, insalubridade, HE, faltas/feriados, faixas de INSS, salário-família, VT, cesta básica, café da manhã, sindicato, impressão de **contracheque/recibo** e **exportação Excel** | `folhapgtofunc`, `Parametro_Folha`, `Func`, `CADCONTROLEDEHORAS` |

### 3.11. Arquivo Morto (`Panel9` — Telas `MT_*`)
Acessado por botão oculto (`SpeedButton52`) mediante senha fixa (`Tecnocril220`). Replica **10 telas operacionais** conectadas ao `DataModule4` (alias BDE `arqtecnocril` -> pasta [Arquivo](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Arquivo)):
- [MT_PREPORPOSTA.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/MT_PREPORPOSTA.pas), [mt_ordemserv.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/mt_ordemserv.pas), [mt_Unitpedido.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/mt_Unitpedido.pas), [mt_pedidoconsfinal.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/mt_pedidoconsfinal.pas), [MT_Faturamento.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/MT_Faturamento.pas), [mt_mudarnfat.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/mt_mudarnfat.pas), [mt_impfat.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/mt_impfat.pas), [MT_Cadmedicao.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/MT_Cadmedicao.pas), [MT_EntradaTransfe.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/MT_EntradaTransfe.pas), [mt_materiaOF.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/mt_materiaOF.pas).

### 3.12. Segurança, Utilitários e Administração (`Panel6` / Menu Utilitários)
| Recurso | Unit(s) | Observações Técnicas |
| :--- | :--- | :--- |
| **Login, Usuários e Níveis** | [Senha.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Senha.pas), [Fcadusuario.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Fcadusuario.pas), [Cadniveis1.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Cadniveis1.pas) | Senha armazenada em **texto puro** (`Alpha(5)`) em `acesso.DB`; 11 permissões booleanas em `niveis.DB` |
| **Log de Auditoria** | [VisLog.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/VisLog.pas) | Lê arquivo texto disfarçado como `Set.dll` gravado por `FormPRINC.Log` |
| **Guia de CEP** | [CadCep.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/CadCep.pas) | Base local `Cep.DB` com 41.727 logradouros |
| **Backup / Restore / Compactador / Reparador** | [UCopia.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/UCopia.pas), [FRestore.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/FRestore.pas), [compreserv.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/compreserv.pas), [reorganiza.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/reorganiza.pas) | Específicos para arquivos Paradox (`ZLibArchive`, `DBIDoRestructure` pack, e chamada externa a `C:\tecnocril\PDXRBLD.exe`) |
| **Diretório Central / Rede** | [CadDiretorioCentral.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/CadDiretorioCentral.pas), [Diretorio.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Diretorio.pas) | Configura caminho UNC em `config.DB` |
| **Console SQL Administrativo** | [Unitsql.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Unitsql.pas) | Botão oculto (`SpeedButton85`), restrito via código ao usuário `ALE` |
| **Utilitários Diversos** | [Consertaprod.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Consertaprod.pas), [help.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/help.pas) | `HELP.PAS` usa ActiveX Flash (`ShockwaveFlash`); botão `Módulo Web` abre `http://tecnocril.dyndns.org:85/tecnocril/index.asp`; `Produtividade` chama `C:\TECNOCRIL\Produtividade\Produtivo.exe` |

---

## 4. Mapeamento do Banco de Dados Paradox

### 4.1. DataModules e Aliases BDE
- **[Unit1.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Unit1.pas) (`DataModule1`)**: Alias `TECNOCRIL` — Cadastros base (clientes, fornecedores, vendedores, produtos, cores, funcionários, CEP), compras, contas a pagar, fluxo de caixa, segurança (`acesso`, `niveis`) e `config`. *(DFM em formato binário).*
- **[DATAMOLULE02.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/DATAMOLULE02.pas) (`DataModule2`)**: Alias `TECNOCRIL` — Comercial e Faturamento (`PROPNAP`, `PREPROP`, `PREMATPRO`, `doctransmat`, `faturamento`, `dupreceber`, `CondPag`, `comvendedor`, `levantobraemp`, `tabcodigos`).
- **[DATAMOLULE03.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/DATAMOLULE03.pas) (`DataModule3`)**: Alias `TECNOCRIL` — Medições, Matéria-Prima, Formulação, OF, Estoque e Ferramentas.
- **[DATAMOLULE04.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/DATAMOLULE04.pas) (`DataModule4`)**: Alias `arqtecnocril` — Espelho de 12 tabelas no diretório [Arquivo](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/Arquivo) (Arquivo Morto).
- **[DATAMODULE5.pas](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/DATAMODULE5.pas) (`DM5`)**: Experimento abandonado em InterBase (`TIBDatabase`, `Table1LIXO`) — **não utilizado**.

> [!IMPORTANT]
> **Padrão Crítico de Geração de Chaves (`tabcodigos.DB` e `codigos.DB`):**
> Grande parte das tabelas **não usa `AutoInc`**. Em vez disso, a aplicação abre uma tabela de 1 único registro ([tabcodigos.DB](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/BANCOS_ATUAL/tabcodigos.DB) com **46 contadores** e [codigos.DB](file:///c:/Alessandro/Tecnocril/tecnocril_fontes_Delphi/BANCOS_ATUAL/codigos.DB) com **10 contadores**), incrementa manualmente o campo, dá `Post` e chama `DbiSaveChanges` (presente em 50 units!). Na migração para MySQL, isso deverá ser convertido para `AUTO_INCREMENT` (mantendo o último valor atual para não colidir com IDs históricos) ou para uma rotina transacional dedicada para numerações de negócio (como número de proposta/pedido/fatura).

### 4.2. Inventário das 95 Tabelas (`BANCOS_ATUAL`) por Domínio

> [!TIP]
> A comparação entre `BANCOS` e `BANCOS_ATUAL` confirmou que **`BANCOS_ATUAL` é a base mais atualizada** (com crescimento ativo em Clientes, Fornecedores, Propostas, Pedidos, Transferências, Compras, Faturamento, Duplicatas a Pagar/Receber e Empreiteiros).

| Domínio | Tabelas e Volume Real de Registros (`BANCOS_ATUAL`) |
| :--- | :--- |
| **Cadastros Base (10)** | `CADCLIENTE` (6.157), `CADFORNEC` (716), `cadvendedor` (9), `MATERIAL` (208), `MATERIALJUNTO` (74), `COR` (736), `CondPag` (122), `Cep` (41.727), `FICHACLIENTE` (4), `FORNPRODUTO` (3) |
| **Comercial / Propostas / OS / Pedidos (9)** | `PROPNAP` (5.294), `PROPNAPRO` (16.078), `PREPROP` (9.989), `PREMATPRO` (21.646), `ObsProposta` (59), `PROPFOTOS` (3), `CADOFORNE` (4.871), `PROPOSTA` (3.179 — *NF Antiga*), `PROPMATFICHA` (1) |
| **Produção / Formulação / Estoque (10)** | `MateriaPrima` (495), `MateriaPFormulacao` (2.730), `MateriaProdutoForm` (10.922), `materiaOF` (103), `materiaProdOF` (234), `MateriaOFProdFab` (1.427), `materiaProdEstoque` (41), `materiaEntrada` (2.222), `MateriaEntradaProd` (2.433), `doctransmat` (49.158) |
| **Ferramentas (7)** | `ferramenta` (33), `FerraEntradaferra` (1.316), `FerramentaFunc` (5.087), `ferramentaFuncFerra` (13.980), `ferraFuncFerraDetal` (1), `FerramentaPerda` (8), `ferraPerdaFerra` (41) |
| **Obras / Medições / Fechamento (9)** | `MedicaoTOT` (685), `MedicaoMed` (10.907), `medicaoresumo` (1.689), `levantobraemp` (11.912), `levantobraempProd` (32.739), `FechaObra` (160), `fechaobraNprop` (332), `fechaObraProd` (0), `fechaObra_func` (17) |
| **Faturamento & Contas a Receber (4)** | `faturamento` (6.840), `faturProd` (15.695), `dupreceber` (12.340), `planofaturamento` (0) |
| **Compras, Pagar, Despesas & Comissões (12)** | `Comprafor` (4.256), `Prodcomprafor` (6.932), `dupPAGAR` (4.215), `caddespfixa` (2), `tabtotaldesp` (5), `Tabtotdespres` (5), `comimes` (10), `comvendedor` (16), `despvendedor` (1), `COMPRAFORNECEDOR` (8 — *legado*), `duplicataforn` (2 — *legado*), `SCANNERNFFORN` (3) |
| **Fluxo de Caixa (3)** | `fluxo` (58), `fluxofecha` (3), `fluxomes` (0) |
| **RH, Horas & Folha de Pagamento (13)** | `Func` (906), `dependente` (217), `Func_especialidade` (2), `func_ocorrencias` (31), `FUNCAO` (29), `SETOR` (4), `CADATIV` (20), `CADCONTROLEDEHORAS` (97.885), `folhapgtofunc` (806), `Parametro_Folha` (1), `OSdeOF` (2), `cadhoras` (0), `totalhoraschapa` (0), `totalsetoratividade` (1) |
| **Sistema / Segurança / Sequências (6)** | `acesso` (16), `niveis` (11), `tabcodigos` (1), `codigos` (1), `config` (1), `ftp` (1) |
| **NF Matricial Antiga — Inativa (7)** | `TBNTF_SAIDA` (1.634), `TBNTF_SAIDA_ITEM` (2.797), `TBNTF_SAIDA_SRV_ITEM` (0), `TBNAT_OPERACAO` (12), `TBMODELODOC` (1), `TBMODELODOC_ITEM` (70), `NumeroNF` (1) |
| **Temporárias / Utilitários Paradox (4)** | `resttem1` (4.871), `resttem2` (2.396), `resttem3` (41.727), `VERIFY` (9 — log do `PDXRBLD`) — **não migrar** |

*(Observação: a pasta `Arquivo` contém 27 dessas mesmas tabelas com registros históricos adicionais, como `CADCONTROLEDEHORAS` com 44.949 reg., `doctransmat` com 13.511 reg., `PREPROP` com 5.433 reg., `faturamento` com 2.211 reg., etc.)*

---

## 5. Arquivos Órfãos (Fora do `TECNOCRIL.dpr`)

As 12 units abaixo existem na pasta dos fontes, mas **não estão vinculadas ao projeto compilado** e podem ser desconsideradas na migração (salvo confirmação sua de que alguma deva ser resgatada):
- **Emissão NF matricial LPT1 antiga**: `mt_nf_novo.pas`, `mt_nf_novo1.pas` *(únicas que usam `extensos`, `sdksfloat`, `tooledit`, `u_global`, `uoperacao`, `uprintonlinefrm`)*
- **Cadastros/telas substituídas**: `UnitCADCLIENTE.pas`, `UnitCADFORN.pas`, `UnitCADVEND.pas`, `UnitCOMPFORDET.pas`, `UnitFICHAFOR.pas`, `UnitQRDOCTRANS.pas`, `PREPORPOSTAteste.pas`, `fatividade.pas`
- **Auxiliares de projeto/e-mail**: `AddArquivosProjeto.pas` (fora do DPR), `AFQuickMail.pas` *(usada indiretamente via `uses` em `PREPORPOSTA.pas`)*

---

## 6. Pontos Críticos e Recomendações para a Migração (C# WinForms 4.8 + MySQL)

> [!WARNING]
> Antes de iniciar a codificação, vale alinhar as decisões estruturais abaixo — elas evitam carregar dívidas técnicas do Paradox para o MySQL:

1. **Unificação do Arquivo Morto (`MT_*` / `Arquivo`)**:
   - No Delphi existem 10 formulários duplicados (`MT_*`) apontando para um segundo banco Paradox. No MySQL, o ideal é **unificar os dados** em uma única base com uma coluna `arquivado TINYINT(1)` (ou `ano_exercicio`), eliminando a manutenção duplicada de 10 telas (~10.000 linhas de código!).
2. **Normalização e Tipos de Dados no MySQL**:
   - Converter `Currency`/`Number(8)` monetário para `DECIMAL(15,2)` (ou `DECIMAL(15,4)` para custos/preços unitários e quantidades $kg/m^2$).
   - Substituir `tabcodigos`/`codigos` por `AUTO_INCREMENT` nas PKs técnicas e manter sequenciadores transacionais apenas para números de documento visíveis ao usuário (`PROPN`, `PEDIDON`, `Fatnum`).
   - Padronizar nomes de colunas sem acentos/espaços (ex.: `Endereço`, `NºDANF`, `VALOR DA NOTA`, `Período`, `Kgr/m2`) e adicionar chaves estrangeiras (`FK`) e índices adequados (especialmente em `CADCONTROLEDEHORAS`, `doctransmat`, `PREMATPRO`, `levantobraempProd`).
3. **Segurança e Boas Práticas**:
   - Substituir senhas texto puro (`Alpha(5)`) por hash (`PBKDF2`/`BCrypt`), remover senhas/usuários hardcoded (`Tecnocril220`, `ALE`), e substituir toda concatenação de SQL por **queries parametrizadas** (Dapper, EF6 ou `MySqlConnector`/`MySql.Data`).
   - Migrar o log de auditoria de `Set.dll` (arquivo texto) para uma tabela `audit_log` no MySQL.
4. **Substituição de Componentes Delphi -> .NET 4.8**:
   - **60 relatórios QuickReport** -> **ReportViewer (RDLC)**, FastReport .NET, Crystal Reports ou geração direta em PDF (QuestPDF/iTextSharp).
   - **4 exportações Excel via COM** -> **ClosedXML** ou **EPPlus** (não exige Excel instalado na máquina).
   - **Gráfico TeeChart (`FechaObraOF`)** -> `System.Windows.Forms.DataVisualization.Charting` (nativo do .NET 4.8).
   - **E-mail MAPI (`PREPORPOSTA`)** -> `System.Net.Mail.SmtpClient` ou MailKit (SMTP autenticado/TLS).
   - **Backup/Reparo Paradox (`UCopia`, `FRestore`, `reorganiza`, `PDXRBLD`)** -> Substituídos por backup nativo do MySQL (`mysqldump`).
5. **Estratégia Sugerida em Ondas (Migração Incremental)**:
   - **Onda 0 (Fundação)**: Modelagem do schema MySQL + ferramenta de carga/ETL Paradox -> MySQL + arquitetura C# WinForms (Login, Permissões, Menu Principal, Camada de Dados).
   - **Onda 1 (Cadastros Base)**: Clientes, Fornecedores, Vendedores, Produtos, Cores, Condições de Pagamento, Funcionários, Cargos, CEP.
   - **Onda 2 (Comercial & Faturamento)**: Propostas, OS, Pedidos, Consumidor Final, Faturamento, Contas a Receber e Comissões.
   - **Onda 3 (Indústria, Estoque & Ferramentas)**: Matéria-Prima, Formulação, OF, Entrada/Saída, Transferências para Obra, Ferramentas.
   - **Onda 4 (Compras, Pagar & Fluxo de Caixa)**: Pedidos/Compras Fornecedor, Contas a Pagar, Despesas Fixas, Fluxo de Caixa.
   - **Onda 5 (Obras, Horas & Folha)**: Medições, Empreiteiros, Controle de Horas, Folha de Pagamento, Adiantamentos e Fechamento de Obra (`FechaObraOF`).
