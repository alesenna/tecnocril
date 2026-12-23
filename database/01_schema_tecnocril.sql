-- ============================================================================
-- SISTEMA TECNOCRIL - SCRIPT DDL MYSQL 8.0 (SCHEMA NORMALIZADO)
-- Gerado a partir do mapeamento exato de:
--   - BANCOS (base principal Paradox 7)
--   - Arquivo (base historica/arquivo morto unificada via origem_arquivo)
-- Engine: InnoDB | Charset: utf8mb4 | Collation: utf8mb4_unicode_ci
-- ============================================================================

CREATE DATABASE IF NOT EXISTS `tecnocril`
  DEFAULT CHARACTER SET utf8mb4
  DEFAULT COLLATE utf8mb4_unicode_ci;

USE `tecnocril`;

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------------------------------------------------------
-- Tabela: cad_clientes (Origem Paradox: CADCLIENTE.DB)
-- Domínio: Cadastros Base | Cadastro principal de clientes
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `cad_clientes` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [AutoInc(4)]',
  `razaosocial` VARCHAR(60) NULL COMMENT 'Paradox: RazaoSocial [Alpha(60)]',
  `nomefantasia` VARCHAR(50) NULL COMMENT 'Paradox: NomeFantasia [Alpha(50)]',
  `endereco` VARCHAR(70) NULL COMMENT 'Paradox: Endereco [Alpha(70)]',
  `numero` VARCHAR(10) NULL COMMENT 'Paradox: Numero [Alpha(10)]',
  `complemento` VARCHAR(10) NULL COMMENT 'Paradox: Complemento [Alpha(10)]',
  `bairro` VARCHAR(50) NULL COMMENT 'Paradox: Bairro [Alpha(50)]',
  `cidade` VARCHAR(30) NULL COMMENT 'Paradox: Cidade [Alpha(30)]',
  `estado` VARCHAR(2) NULL COMMENT 'Paradox: Estado [Alpha(2)]',
  `telefone` VARCHAR(41) NULL COMMENT 'Paradox: Telefone [Alpha(41)]',
  `fax` VARCHAR(20) NULL COMMENT 'Paradox: Fax [Alpha(20)]',
  `contato` VARCHAR(30) NULL COMMENT 'Paradox: Contato [Alpha(30)]',
  `cgc` VARCHAR(20) NULL COMMENT 'Paradox: CGC [Alpha(20)]',
  `insc` VARCHAR(20) NULL COMMENT 'Paradox: INSC [Alpha(20)]',
  `cep` VARCHAR(10) NULL COMMENT 'Paradox: CEP [Alpha(10)]',
  `email` VARCHAR(50) NULL COMMENT 'Paradox: Email [Alpha(50)]',
  `datacadastro` DATE NULL COMMENT 'Paradox: DataCadastro [Date(4)]',
  `obs` LONGTEXT NULL COMMENT 'Paradox: Obs [MemoBlob(250)]',
  `vendedor` VARCHAR(100) NULL COMMENT 'Paradox: Vendedor [Alpha(100)]',
  `codvendedor` INT NULL COMMENT 'Paradox: Codvendedor [Number(8)]',
  PRIMARY KEY (`codigo`),
  KEY `idx_cad_clientes_1` (`razaosocial`, `codigo`),
  KEY `idx_cad_clientes_2` (`nomefantasia`, `codigo`),
  KEY `idx_cad_clientes_3` (`cgc`, `codigo`),
  KEY `idx_cad_clientes_4` (`bairro`, `codigo`),
  KEY `idx_cad_clientes_5` (`cidade`, `codigo`),
  KEY `idx_cad_clientes_6` (`estado`, `codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Cadastro principal de clientes';

-- ----------------------------------------------------------------------------
-- Tabela: cad_cliente_fichas (Origem Paradox: FICHACLIENTE.DB)
-- Domínio: Cadastros Base | Histórico resumido legado de obras por cliente
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `cad_cliente_fichas` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `codigo` INT NULL COMMENT 'Paradox: CODIGO [Number(8)]',
  `datainiobra` DATE NULL COMMENT 'Paradox: DATAINIOBRA [Date(4)]',
  `datafimobra` DATE NULL COMMENT 'Paradox: DATAFIMOBRA [Date(4)]',
  `endobra` VARCHAR(150) NULL COMMENT 'Paradox: ENDOBRA [Alpha(150)]',
  `preco` DECIMAL(15,2) NULL COMMENT 'Paradox: PRECO [Number(8)]',
  `salario` DECIMAL(15,2) NULL COMMENT 'Paradox: SALARIO [Currency(8)]',
  `obs` VARCHAR(100) NULL COMMENT 'Paradox: OBS [Alpha(100)]',
  `proposta` VARCHAR(15) NULL COMMENT 'Paradox: PROPOSTA [Alpha(15)]',
  `ordemcompra` VARCHAR(15) NULL COMMENT 'Paradox: ORDEMCOMPRA [Alpha(15)]',
  `vendedor` VARCHAR(20) NULL COMMENT 'Paradox: VENDEDOR [Alpha(20)]',
  PRIMARY KEY (`id`),
  KEY `idx_cad_cliente_fichas_1` (`endobra`),
  KEY `idx_cad_cliente_fichas_2` (`codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Histórico resumido legado de obras por cliente';

-- ----------------------------------------------------------------------------
-- Tabela: cad_fornecedores (Origem Paradox: CADFORNEC.DB)
-- Domínio: Cadastros Base | Cadastro principal de fornecedores
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `cad_fornecedores` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [AutoInc(4)]',
  `razaosocial` VARCHAR(60) NULL COMMENT 'Paradox: RazaoSocial [Alpha(60)]',
  `nomefantasia` VARCHAR(50) NULL COMMENT 'Paradox: NomeFantasia [Alpha(50)]',
  `endereco` VARCHAR(70) NULL COMMENT 'Paradox: Endereco [Alpha(70)]',
  `numero` VARCHAR(10) NULL COMMENT 'Paradox: Numero [Alpha(10)]',
  `complemento` VARCHAR(10) NULL COMMENT 'Paradox: Complemento [Alpha(10)]',
  `bairro` VARCHAR(50) NULL COMMENT 'Paradox: Bairro [Alpha(50)]',
  `cidade` VARCHAR(30) NULL COMMENT 'Paradox: Cidade [Alpha(30)]',
  `estado` VARCHAR(2) NULL COMMENT 'Paradox: Estado [Alpha(2)]',
  `cep` VARCHAR(10) NULL COMMENT 'Paradox: CEP [Alpha(10)]',
  `telefone` VARCHAR(20) NULL COMMENT 'Paradox: Telefone [Alpha(20)]',
  `fax` VARCHAR(20) NULL COMMENT 'Paradox: Fax [Alpha(20)]',
  `contato` VARCHAR(30) NULL COMMENT 'Paradox: Contato [Alpha(30)]',
  `cgc` VARCHAR(20) NULL COMMENT 'Paradox: Cgc [Alpha(20)]',
  `insc` VARCHAR(20) NULL COMMENT 'Paradox: INSC [Alpha(20)]',
  `email` VARCHAR(50) NULL COMMENT 'Paradox: Email [Alpha(50)]',
  `datacadastro` DATE NULL COMMENT 'Paradox: DataCadastro [Date(4)]',
  `obs` LONGTEXT NULL COMMENT 'Paradox: Obs [MemoBlob(250)]',
  PRIMARY KEY (`codigo`),
  KEY `idx_cad_fornecedores_1` (`cgc`, `codigo`),
  KEY `idx_cad_fornecedores_2` (`nomefantasia`, `codigo`),
  KEY `idx_cad_fornecedores_3` (`razaosocial`, `codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Cadastro principal de fornecedores';

-- ----------------------------------------------------------------------------
-- Tabela: cad_fornecedor_produtos (Origem Paradox: FORNPRODUTO.DB)
-- Domínio: Cadastros Base | Relação legada de produtos por fornecedor
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `cad_fornecedor_produtos` (
  `codprod` VARCHAR(10) NOT NULL COMMENT 'Paradox: CODPROD [Alpha(10)]',
  `codigofor` INT NULL COMMENT 'Paradox: CODIGOFOR [Number(8)]',
  `produto` VARCHAR(100) NULL COMMENT 'Paradox: PRODUTO [Alpha(100)]',
  `embalagem` DECIMAL(15,4) NULL COMMENT 'Paradox: EMBALAGEM [Number(8)]',
  `preco` DECIMAL(15,2) NULL COMMENT 'Paradox: PRECO [Currency(8)]',
  `dolar` DECIMAL(15,4) NULL COMMENT 'Paradox: DOLAR [Number(8)]',
  `quantidade` DECIMAL(15,4) NULL COMMENT 'Paradox: QUANTIDADE [Number(8)]',
  `numeronf` VARCHAR(15) NULL COMMENT 'Paradox: NUMERONF [Alpha(15)]',
  PRIMARY KEY (`codprod`),
  KEY `idx_cad_fornecedor_produtos_1` (`codigofor`, `codprod`),
  KEY `idx_cad_fornecedor_produtos_2` (`produto`, `codprod`),
  KEY `idx_cad_fornecedor_produtos_3` (`numeronf`, `codprod`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Relação legada de produtos por fornecedor';

-- ----------------------------------------------------------------------------
-- Tabela: cad_vendedores (Origem Paradox: cadvendedor.DB)
-- Domínio: Cadastros Base | Cadastro de vendedores e comissão padrão
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `cad_vendedores` (
  `codvendedor` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codvendedor [Number(8)]',
  `nomevendedor` VARCHAR(15) NULL COMMENT 'Paradox: Nomevendedor [Alpha(15)]',
  `sobrenome` VARCHAR(50) NULL COMMENT 'Paradox: Sobrenome [Alpha(50)]',
  `endereco` VARCHAR(50) NULL COMMENT 'Paradox: Endereço [Alpha(50)]',
  `cidade` VARCHAR(20) NULL COMMENT 'Paradox: Cidade [Alpha(20)]',
  `estado` VARCHAR(2) NULL COMMENT 'Paradox: Estado [Alpha(2)]',
  `cpf` VARCHAR(25) NULL COMMENT 'Paradox: Cpf [Alpha(25)]',
  `cartident` VARCHAR(25) NULL COMMENT 'Paradox: Cartident [Alpha(25)]',
  `comissao` DECIMAL(15,2) NULL COMMENT 'Paradox: Comissao [Number(8)]',
  `dataadmissao` DATE NULL COMMENT 'Paradox: Dataadmissao [Date(4)]',
  `datademissao` DATE NULL COMMENT 'Paradox: Datademissao [Date(4)]',
  `obs` VARCHAR(250) NULL COMMENT 'Paradox: Obs [Alpha(250)]',
  `orgaoemissor` VARCHAR(5) NULL COMMENT 'Paradox: Orgaoemissor [Alpha(5)]',
  `dataemissao` DATE NULL COMMENT 'Paradox: Dataemissao [Date(4)]',
  `ufemissor` VARCHAR(2) NULL COMMENT 'Paradox: Ufemissor [Alpha(2)]',
  `numero` VARCHAR(10) NULL COMMENT 'Paradox: Numero [Alpha(10)]',
  `bairro` VARCHAR(30) NULL COMMENT 'Paradox: Bairro [Alpha(30)]',
  `cep` VARCHAR(20) NULL COMMENT 'Paradox: Cep [Alpha(20)]',
  `email` VARCHAR(50) NULL COMMENT 'Paradox: Email [Alpha(50)]',
  `tel` VARCHAR(20) NULL COMMENT 'Paradox: Tel [Alpha(20)]',
  `celular` VARCHAR(20) NULL COMMENT 'Paradox: Celular [Alpha(20)]',
  `ativo` VARCHAR(5) NULL COMMENT 'Paradox: Ativo [Alpha(5)]',
  `silga` VARCHAR(10) NULL COMMENT 'Paradox: Silga [Alpha(10)]',
  PRIMARY KEY (`codvendedor`),
  KEY `idx_cad_vendedores_1` (`cartident`, `codvendedor`),
  KEY `idx_cad_vendedores_2` (`cpf`, `codvendedor`),
  KEY `idx_cad_vendedores_3` (`celular`, `codvendedor`),
  KEY `idx_cad_vendedores_4` (`tel`, `codvendedor`),
  KEY `idx_cad_vendedores_5` (`sobrenome`, `codvendedor`),
  KEY `idx_cad_vendedores_6` (`nomevendedor`, `codvendedor`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Cadastro de vendedores e comissão padrão';

-- ----------------------------------------------------------------------------
-- Tabela: cad_produtos (Origem Paradox: MATERIAL.DB)
-- Domínio: Cadastros Base | Catálogo de produtos/revestimentos para venda
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `cad_produtos` (
  `codigomat` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: CODIGOMAT [Number(8)]',
  `codcor` VARCHAR(20) NULL COMMENT 'Paradox: CODCOR [Alpha(20)]',
  `material` VARCHAR(100) NULL COMMENT 'Paradox: MATERIAL [Alpha(100)]',
  `metros` DECIMAL(15,4) NULL COMMENT 'Paradox: METROS [Number(8)]',
  `cor` VARCHAR(50) NULL COMMENT 'Paradox: COR [Alpha(50)]',
  `cartela` VARCHAR(15) NULL COMMENT 'Paradox: CARTELA [Alpha(15)]',
  `preco` DECIMAL(15,2) NULL COMMENT 'Paradox: PRECO [Currency(8)]',
  `kgrm2` DECIMAL(15,4) NULL COMMENT 'Paradox: KGRM2 [Number(8)]',
  `diahomem` DECIMAL(15,4) NULL COMMENT 'Paradox: DIAHOMEM [Number(8)]',
  `boltecnico` VARCHAR(30) NULL COMMENT 'Paradox: BOLTECNICO [Alpha(30)]',
  `faixa` VARCHAR(1) NULL COMMENT 'Paradox: Faixa [Alpha(1)]',
  `codformulacao` INT NULL COMMENT 'Paradox: Codformulacao [Number(8)]',
  `ativo` VARCHAR(3) NULL COMMENT 'Paradox: Ativo [Alpha(3)]',
  PRIMARY KEY (`codigomat`),
  KEY `idx_cad_produtos_1` (`material`, `codigomat`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Catálogo de produtos/revestimentos para venda';

-- ----------------------------------------------------------------------------
-- Tabela: cad_produto_associados (Origem Paradox: MATERIALJUNTO.DB)
-- Domínio: Cadastros Base | Produtos complementares vinculados ao produto principal
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `cad_produto_associados` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [Number(8)]',
  `kgr_m2` DECIMAL(15,4) NULL COMMENT 'Paradox: Kgr/m2 [Number(8)]',
  `codmaterial` INT NULL COMMENT 'Paradox: Codmaterial [Number(8)]',
  `codprod` INT NULL COMMENT 'Paradox: Codprod [Number(8)]',
  PRIMARY KEY (`codigo`),
  KEY `idx_cad_produto_associados_1` (`codprod`, `codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Produtos complementares vinculados ao produto principal';

-- ----------------------------------------------------------------------------
-- Tabela: cad_cores (Origem Paradox: COR.DB)
-- Domínio: Cadastros Base | Catálogo de cores personalizadas e traços
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `cad_cores` (
  `codcor` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: CODCOR [Number(8)]',
  `nome` VARCHAR(100) NULL COMMENT 'Paradox: NOME [Alpha(100)]',
  `constru` VARCHAR(50) NULL COMMENT 'Paradox: CONSTRU [Alpha(50)]',
  `endrefere` VARCHAR(100) NULL COMMENT 'Paradox: ENDREFERE [Alpha(100)]',
  `formula` LONGTEXT NULL COMMENT 'Paradox: FORMULA [MemoBlob(250)]',
  `desc` LONGTEXT NULL COMMENT 'Paradox: DESC [MemoBlob(250)]',
  `traco` DECIMAL(15,4) NULL COMMENT 'Paradox: Traco [Number(8)]',
  `codtec` VARCHAR(20) NULL COMMENT 'Paradox: CODTEC [Alpha(20)]',
  `codformulacao` INT NULL COMMENT 'Paradox: Codformulacao [Number(8)]',
  PRIMARY KEY (`codcor`),
  KEY `idx_cad_cores_1` (`constru`, `codcor`),
  KEY `idx_cad_cores_2` (`nome`, `codcor`),
  KEY `idx_cad_cores_3` (`endrefere`, `codcor`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Catálogo de cores personalizadas e traços';

-- ----------------------------------------------------------------------------
-- Tabela: cad_condicoes_pagamento (Origem Paradox: CondPag.DB)
-- Domínio: Cadastros Base | Condições de pagamento (até 6 parcelas)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `cad_condicoes_pagamento` (
  `codcondpag` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: CodCondPag [AutoInc(4)]',
  `descricao` VARCHAR(50) NULL COMMENT 'Paradox: Descricao [Alpha(50)]',
  `nparcelas` INT NULL COMMENT 'Paradox: Nparcelas [Number(8)]',
  `dias1` INT NULL COMMENT 'Paradox: Dias1 [Number(8)]',
  `dias2` INT NULL COMMENT 'Paradox: Dias2 [Number(8)]',
  `dias3` INT NULL COMMENT 'Paradox: Dias3 [Number(8)]',
  `dias4` INT NULL COMMENT 'Paradox: Dias4 [Number(8)]',
  `dias5` INT NULL COMMENT 'Paradox: Dias5 [Number(8)]',
  `dias6` INT NULL COMMENT 'Paradox: Dias6 [Number(8)]',
  PRIMARY KEY (`codcondpag`),
  KEY `idx_cad_condicoes_pagamento_1` (`descricao`, `codcondpag`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Condições de pagamento (até 6 parcelas)';

-- ----------------------------------------------------------------------------
-- Tabela: cad_ceps (Origem Paradox: Cep.DB)
-- Domínio: Cadastros Base | Base local de CEPs e logradouros
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `cad_ceps` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `regconta` INT NULL COMMENT 'Paradox: REGCONTA [Number(8)]',
  `tipolog` VARCHAR(10) NULL COMMENT 'Paradox: TIPOLOG [Alpha(10)]',
  `logradouro` VARCHAR(60) NULL COMMENT 'Paradox: LOGRADOURO [Alpha(60)]',
  `cidade` VARCHAR(60) NULL COMMENT 'Paradox: CIDADE [Alpha(60)]',
  `bairro` VARCHAR(30) NULL COMMENT 'Paradox: BAIRRO [Alpha(30)]',
  `cep` VARCHAR(8) NULL COMMENT 'Paradox: CEP [Alpha(8)]',
  `uf` VARCHAR(2) NULL COMMENT 'Paradox: UF [Alpha(2)]',
  PRIMARY KEY (`id`),
  KEY `idx_cad_ceps_1` (`cidade`),
  KEY `idx_cad_ceps_2` (`cep`),
  KEY `idx_cad_ceps_3` (`bairro`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Base local de CEPs e logradouros';

-- ----------------------------------------------------------------------------
-- Tabela: com_propostas (Origem Paradox: PROPNAP.DB + Arquivo\PROPNAP.DB)
-- Domínio: Comercial | Propostas comerciais / orçamentos (BANCOS + Arquivo)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `com_propostas` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: CODIGO [Number(8)]',
  `data` DATE NULL COMMENT 'Paradox: DATA [Date(4)]',
  `propn` VARCHAR(15) NULL COMMENT 'Paradox: PROPN [Alpha(15)]',
  `vendedor` VARCHAR(100) NULL COMMENT 'Paradox: VENDEDOR [Alpha(100)]',
  `obra` VARCHAR(100) NULL COMMENT 'Paradox: OBRA [Alpha(100)]',
  `razaosocial` VARCHAR(150) NULL COMMENT 'Paradox: RAZAOSOCIAL [Alpha(150)]',
  `endereco` VARCHAR(200) NULL COMMENT 'Paradox: ENDERECO [Alpha(200)]',
  `cgc` VARCHAR(50) NULL COMMENT 'Paradox: CGC [Alpha(50)]',
  `insc` VARCHAR(50) NULL COMMENT 'Paradox: INSC [Alpha(50)]',
  `cep` VARCHAR(15) NULL COMMENT 'Paradox: CEP [Alpha(15)]',
  `telefone` VARCHAR(41) NULL COMMENT 'Paradox: TELEFONE [Alpha(41)]',
  `contato` VARCHAR(100) NULL COMMENT 'Paradox: CONTATO [Alpha(100)]',
  `outros` VARCHAR(100) NULL COMMENT 'Paradox: OUTROS [Alpha(100)]',
  `tipoped` VARCHAR(15) NULL COMMENT 'Paradox: TIPOPED [Alpha(15)]',
  `valorbruto` DECIMAL(15,2) NULL COMMENT 'Paradox: VALORBRUTO [Number(8)]',
  `nfnumero` VARCHAR(10) NULL COMMENT 'Paradox: NFNUMERO [Alpha(10)]',
  `codcliente` INT NULL COMMENT 'Paradox: CODCLIENTE [Number(8)]',
  `fechado` VARCHAR(2) NULL COMMENT 'Paradox: FECHADO [Alpha(2)]',
  `engenheiro` VARCHAR(30) NULL COMMENT 'Paradox: ENGENHEIRO [Alpha(30)]',
  `telenge` VARCHAR(20) NULL COMMENT 'Paradox: TELENGE [Alpha(20)]',
  `celular` VARCHAR(20) NULL COMMENT 'Paradox: CELULAR [Alpha(20)]',
  `inicioobra` DATE NULL COMMENT 'Paradox: INICIOOBRA [Date(4)]',
  `obsservico` LONGTEXT NULL COMMENT 'Paradox: OBSSERVICO [MemoBlob(250)]',
  `emissor` VARCHAR(20) NULL COMMENT 'Paradox: EMISSOR [Alpha(20)]',
  `valorliquido` DECIMAL(15,2) NULL COMMENT 'Paradox: VALORLIQUIDO [Number(8)]',
  `pedidon` INT NULL COMMENT 'Paradox: PEDIDON [Number(8)]',
  `transpor` VARCHAR(50) NULL COMMENT 'Paradox: TRANSPOR [Alpha(50)]',
  `placatranspn` VARCHAR(10) NULL COMMENT 'Paradox: PLACATRANSPN [Alpha(10)]',
  `datasaidaped` DATE NULL COMMENT 'Paradox: DATASAIDAPED [Date(4)]',
  `obspedido` LONGTEXT NULL COMMENT 'Paradox: OBSPEDIDO [MemoBlob(250)]',
  `dataemipedido` DATE NULL COMMENT 'Paradox: DATAEMIPEDIDO [Date(4)]',
  `condpgto` DECIMAL(15,4) NULL COMMENT 'Paradox: Condpgto [Number(8)]',
  `desccond` VARCHAR(50) NULL COMMENT 'Paradox: Desccond [Alpha(50)]',
  `saloficial` DECIMAL(15,2) NULL COMMENT 'Paradox: SALOFICIAL [Currency(8)]',
  `outrosped` LONGTEXT NULL COMMENT 'Paradox: OUTROSPED [MemoBlob(250)]',
  `consfinal` TINYINT(1) NULL COMMENT 'Paradox: Consfinal [Logical(1)]',
  `valorbrutokgr` DECIMAL(15,2) NULL COMMENT 'Paradox: VALORBRUTOKGR [Currency(8)]',
  `valorliquidokgr` DECIMAL(15,2) NULL COMMENT 'Paradox: VALORLIQUIDOKGR [Currency(8)]',
  `codvendedor` INT NULL COMMENT 'Paradox: Codvendedor [Number(8)]',
  `nordemcomp` VARCHAR(20) NULL COMMENT 'Paradox: NordemComp [Alpha(20)]',
  `valordinheiro` DECIMAL(15,2) NULL COMMENT 'Paradox: ValorDinheiro [Currency(8)]',
  `troco` DECIMAL(15,2) NULL COMMENT 'Paradox: Troco [Currency(8)]',
  `condicao` VARCHAR(1) NULL COMMENT 'Paradox: Condicao [Alpha(1)]',
  `obsprop1` LONGTEXT NULL COMMENT 'Paradox: Obsprop1 [MemoBlob(250)]',
  `obsprop2` LONGTEXT NULL COMMENT 'Paradox: Obsprop2 [MemoBlob(250)]',
  `obsprop3` LONGTEXT NULL COMMENT 'Paradox: Obsprop3 [MemoBlob(250)]',
  `email` VARCHAR(100) NULL COMMENT 'Paradox: Email [Alpha(100)]',
  `copiaemail` VARCHAR(100) NULL COMMENT 'Paradox: Copiaemail [Alpha(100)]',
  `titulo` VARCHAR(100) NULL COMMENT 'Paradox: Titulo [Alpha(100)]',
  `texto` LONGTEXT NULL COMMENT 'Paradox: Texto [MemoBlob(250)]',
  `anexos` LONGTEXT NULL COMMENT 'Paradox: Anexos [MemoBlob(250)]',
  `obsprop5` LONGTEXT NULL COMMENT 'Paradox: Obsprop5 [MemoBlob(250)]',
  `obsprop6` LONGTEXT NULL COMMENT 'Paradox: Obsprop6 [MemoBlob(250)]',
  `obsprop7` LONGTEXT NULL COMMENT 'Paradox: Obsprop7 [MemoBlob(250)]',
  `tratamento` VARCHAR(10) NULL COMMENT 'Paradox: Tratamento [Alpha(10)]',
  `apilido` VARCHAR(100) NULL COMMENT 'Paradox: Apilido [Alpha(100)]',
  `posidep` VARCHAR(1) NULL COMMENT 'Paradox: Posidep [Alpha(1)]',
  `origem_arquivo` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0=BANCOS (Producao), 1=Arquivo (Historico)',
  PRIMARY KEY (`codigo`),
  KEY `idx_com_propostas_1` (`nfnumero`, `codigo`),
  KEY `idx_com_propostas_2` (`propn`, `codigo`),
  KEY `idx_com_propostas_3` (`razaosocial`, `codigo`),
  KEY `idx_com_propostas_4` (`pedidon`, `codigo`),
  KEY `idx_com_propostas_5` (`vendedor`, `codigo`),
  KEY `idx_com_propostas_6` (`obra`, `codigo`),
  KEY `idx_com_propostas_7` (`codvendedor`, `codigo`),
  KEY `idx_com_propostas_origem` (`origem_arquivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Propostas comerciais / orçamentos (BANCOS + Arquivo)';

-- ----------------------------------------------------------------------------
-- Tabela: com_proposta_itens (Origem Paradox: PROPNAPRO.DB + Arquivo\PROPNAPRO.DB)
-- Domínio: Comercial | Itens das propostas comerciais (BANCOS + Arquivo)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `com_proposta_itens` (
  `codigomat` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: CODIGOMAT [Number(8)]',
  `codproposta` INT NULL COMMENT 'Paradox: CODPROPOSTA [Number(8)]',
  `codcor` VARCHAR(20) NULL COMMENT 'Paradox: CODCOR [Alpha(20)]',
  `material` VARCHAR(100) NULL COMMENT 'Paradox: MATERIAL [Alpha(100)]',
  `metros` DECIMAL(15,4) NULL COMMENT 'Paradox: METROS [Number(8)]',
  `cor` VARCHAR(50) NULL COMMENT 'Paradox: COR [Alpha(50)]',
  `cartela` VARCHAR(15) NULL COMMENT 'Paradox: CARTELA [Alpha(15)]',
  `preco` DECIMAL(15,2) NULL COMMENT 'Paradox: PRECO [Currency(8)]',
  `kgrm2` DECIMAL(15,4) NULL COMMENT 'Paradox: KGRM2 [Number(8)]',
  `totalprod` DECIMAL(15,2) NULL COMMENT 'Paradox: TOTALPROD [Currency(8)]',
  `entregue` VARCHAR(1) NULL COMMENT 'Paradox: ENTREGUE [Alpha(1)]',
  `parcial` VARCHAR(1) NULL COMMENT 'Paradox: PARCIAL [Alpha(1)]',
  `valoripi` DECIMAL(15,2) NULL COMMENT 'Paradox: VALORIPI [Currency(8)]',
  `valorliqpro` DECIMAL(15,2) NULL COMMENT 'Paradox: VALORLIQPRO [Currency(8)]',
  `totalkilos` DECIMAL(15,4) NULL COMMENT 'Paradox: Totalkilos [Number(8)]',
  `valorunikilo` DECIMAL(15,2) NULL COMMENT 'Paradox: Valorunikilo [Currency(8)]',
  `kilostransf` DECIMAL(15,4) NULL COMMENT 'Paradox: KilosTransf [Number(8)]',
  `kilosrest` DECIMAL(15,4) NULL COMMENT 'Paradox: KilosRest [Number(8)]',
  `codprod` INT NULL COMMENT 'Paradox: Codprod [Number(8)]',
  `unid` VARCHAR(3) NULL COMMENT 'Paradox: Unid [Alpha(3)]',
  `unidpedido` VARCHAR(3) NULL COMMENT 'Paradox: UnidPedido [Alpha(3)]',
  `origem_arquivo` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0=BANCOS (Producao), 1=Arquivo (Historico)',
  PRIMARY KEY (`codigomat`),
  KEY `idx_com_proposta_itens_1` (`codproposta`, `codigomat`),
  KEY `idx_com_proposta_itens_origem` (`origem_arquivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Itens das propostas comerciais (BANCOS + Arquivo)';

-- ----------------------------------------------------------------------------
-- Tabela: com_proposta_fotos (Origem Paradox: PROPFOTOS.DB)
-- Domínio: Comercial | Fotos técnicas anexadas às propostas
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `com_proposta_fotos` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [AutoInc(4)]',
  `codproposta` INT NULL COMMENT 'Paradox: Codproposta [Number(8)]',
  `imagem` LONGBLOB NULL COMMENT 'Paradox: Imagem [Graphic(10)]',
  `imagemole` LONGBLOB NULL COMMENT 'Paradox: Imagemole [OLE(10)]',
  `obs` VARCHAR(255) NULL COMMENT 'Paradox: Obs [Alpha(255)]',
  PRIMARY KEY (`codigo`),
  KEY `idx_com_proposta_fotos_1` (`codproposta`, `codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Fotos técnicas anexadas às propostas';

-- ----------------------------------------------------------------------------
-- Tabela: com_proposta_obs_padrao (Origem Paradox: ObsProposta.DB)
-- Domínio: Comercial | Cláusulas e observações padrão de propostas
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `com_proposta_obs_padrao` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [AutoInc(4)]',
  `item1` LONGTEXT NULL COMMENT 'Paradox: Item1 [MemoBlob(250)]',
  `item2` LONGTEXT NULL COMMENT 'Paradox: Item2 [MemoBlob(250)]',
  `item4` LONGTEXT NULL COMMENT 'Paradox: Item4 [MemoBlob(250)]',
  `item5` LONGTEXT NULL COMMENT 'Paradox: Item5 [MemoBlob(250)]',
  `item6` LONGTEXT NULL COMMENT 'Paradox: Item6 [MemoBlob(250)]',
  `item7` LONGTEXT NULL COMMENT 'Paradox: Item7 [MemoBlob(250)]',
  PRIMARY KEY (`codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Cláusulas e observações padrão de propostas';

-- ----------------------------------------------------------------------------
-- Tabela: com_pedidos (Origem Paradox: PREPROP.DB + Arquivo\PREPROP.DB)
-- Domínio: Comercial | Propostas aprovadas, OS, Pedidos e Venda Consumidor Final (BANCOS + Arquivo)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `com_pedidos` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: CODIGO [Number(8)]',
  `data` DATE NULL COMMENT 'Paradox: DATA [Date(4)]',
  `propn` VARCHAR(15) NULL COMMENT 'Paradox: PROPN [Alpha(15)]',
  `vendedor` VARCHAR(100) NULL COMMENT 'Paradox: VENDEDOR [Alpha(100)]',
  `obra` VARCHAR(100) NULL COMMENT 'Paradox: OBRA [Alpha(100)]',
  `razaosocial` VARCHAR(150) NULL COMMENT 'Paradox: RAZAOSOCIAL [Alpha(150)]',
  `endereco` VARCHAR(200) NULL COMMENT 'Paradox: ENDERECO [Alpha(200)]',
  `cgc` VARCHAR(50) NULL COMMENT 'Paradox: CGC [Alpha(50)]',
  `insc` VARCHAR(50) NULL COMMENT 'Paradox: INSC [Alpha(50)]',
  `cep` VARCHAR(15) NULL COMMENT 'Paradox: CEP [Alpha(15)]',
  `telefone` VARCHAR(41) NULL COMMENT 'Paradox: TELEFONE [Alpha(41)]',
  `contato` VARCHAR(100) NULL COMMENT 'Paradox: CONTATO [Alpha(100)]',
  `outros` VARCHAR(100) NULL COMMENT 'Paradox: OUTROS [Alpha(100)]',
  `tipoped` VARCHAR(15) NULL COMMENT 'Paradox: TIPOPED [Alpha(15)]',
  `valorbruto` DECIMAL(15,2) NULL COMMENT 'Paradox: VALORBRUTO [Number(8)]',
  `nfnumero` VARCHAR(10) NULL COMMENT 'Paradox: NFNUMERO [Alpha(10)]',
  `codcliente` INT NULL COMMENT 'Paradox: CODCLIENTE [Number(8)]',
  `fechado` VARCHAR(2) NULL COMMENT 'Paradox: FECHADO [Alpha(2)]',
  `engenheiro` VARCHAR(30) NULL COMMENT 'Paradox: ENGENHEIRO [Alpha(30)]',
  `telenge` VARCHAR(20) NULL COMMENT 'Paradox: TELENGE [Alpha(20)]',
  `celular` VARCHAR(20) NULL COMMENT 'Paradox: CELULAR [Alpha(20)]',
  `inicioobra` DATE NULL COMMENT 'Paradox: INICIOOBRA [Date(4)]',
  `obsservico` LONGTEXT NULL COMMENT 'Paradox: OBSSERVICO [MemoBlob(250)]',
  `emissor` VARCHAR(20) NULL COMMENT 'Paradox: EMISSOR [Alpha(20)]',
  `valorliquido` DECIMAL(15,2) NULL COMMENT 'Paradox: VALORLIQUIDO [Number(8)]',
  `pedidon` INT NULL COMMENT 'Paradox: PEDIDON [Number(8)]',
  `transpor` VARCHAR(50) NULL COMMENT 'Paradox: TRANSPOR [Alpha(50)]',
  `placatranspn` VARCHAR(10) NULL COMMENT 'Paradox: PLACATRANSPN [Alpha(10)]',
  `datasaidaped` DATE NULL COMMENT 'Paradox: DATASAIDAPED [Date(4)]',
  `obspedido` LONGTEXT NULL COMMENT 'Paradox: OBSPEDIDO [MemoBlob(250)]',
  `dataemipedido` DATE NULL COMMENT 'Paradox: DATAEMIPEDIDO [Date(4)]',
  `condpgto` DECIMAL(15,4) NULL COMMENT 'Paradox: Condpgto [Number(8)]',
  `desccond` VARCHAR(50) NULL COMMENT 'Paradox: Desccond [Alpha(50)]',
  `saloficial` DECIMAL(15,2) NULL COMMENT 'Paradox: SALOFICIAL [Currency(8)]',
  `outrosped` LONGTEXT NULL COMMENT 'Paradox: OUTROSPED [MemoBlob(250)]',
  `consfinal` TINYINT(1) NULL COMMENT 'Paradox: Consfinal [Logical(1)]',
  `valorbrutokgr` DECIMAL(15,2) NULL COMMENT 'Paradox: VALORBRUTOKGR [Currency(8)]',
  `valorliquidokgr` DECIMAL(15,2) NULL COMMENT 'Paradox: VALORLIQUIDOKGR [Currency(8)]',
  `codvendedor` INT NULL COMMENT 'Paradox: Codvendedor [Number(8)]',
  `nordemcomp` VARCHAR(20) NULL COMMENT 'Paradox: NordemComp [Alpha(20)]',
  `valordinheiro` DECIMAL(15,2) NULL COMMENT 'Paradox: ValorDinheiro [Currency(8)]',
  `troco` DECIMAL(15,2) NULL COMMENT 'Paradox: Troco [Currency(8)]',
  `condicao` VARCHAR(1) NULL COMMENT 'Paradox: Condicao [Alpha(1)]',
  `apilido` VARCHAR(100) NULL COMMENT 'Paradox: Apilido [Alpha(100)]',
  `posidep` VARCHAR(1) NULL COMMENT 'Paradox: Posidep [Alpha(1)]',
  `origem_arquivo` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0=BANCOS (Producao), 1=Arquivo (Historico)',
  PRIMARY KEY (`codigo`),
  KEY `idx_com_pedidos_1` (`propn`, `codigo`),
  KEY `idx_com_pedidos_2` (`obra`, `codigo`),
  KEY `idx_com_pedidos_3` (`razaosocial`, `codigo`),
  KEY `idx_com_pedidos_4` (`vendedor`, `codigo`),
  KEY `idx_com_pedidos_5` (`codvendedor`, `codigo`),
  KEY `idx_com_pedidos_6` (`pedidon`, `codigo`),
  KEY `idx_com_pedidos_7` (`nfnumero`, `codigo`),
  KEY `idx_com_pedidos_origem` (`origem_arquivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Propostas aprovadas, OS, Pedidos e Venda Consumidor Final (BANCOS + Arquivo)';

-- ----------------------------------------------------------------------------
-- Tabela: com_pedido_itens (Origem Paradox: PREMATPRO.DB + Arquivo\PREMATPRO.DB)
-- Domínio: Comercial | Itens das propostas aprovadas/pedidos (BANCOS + Arquivo)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `com_pedido_itens` (
  `codigomat` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: CODIGOMAT [Number(8)]',
  `codproposta` INT NULL COMMENT 'Paradox: CODPROPOSTA [Number(8)]',
  `codcor` VARCHAR(20) NULL COMMENT 'Paradox: CODCOR [Alpha(20)]',
  `material` VARCHAR(100) NULL COMMENT 'Paradox: MATERIAL [Alpha(100)]',
  `metros` DECIMAL(15,4) NULL COMMENT 'Paradox: METROS [Number(8)]',
  `cor` VARCHAR(50) NULL COMMENT 'Paradox: COR [Alpha(50)]',
  `cartela` VARCHAR(15) NULL COMMENT 'Paradox: CARTELA [Alpha(15)]',
  `preco` DECIMAL(15,2) NULL COMMENT 'Paradox: PRECO [Currency(8)]',
  `kgrm2` DECIMAL(15,4) NULL COMMENT 'Paradox: KGRM2 [Number(8)]',
  `totalprod` DECIMAL(15,2) NULL COMMENT 'Paradox: TOTALPROD [Currency(8)]',
  `entregue` VARCHAR(1) NULL COMMENT 'Paradox: ENTREGUE [Alpha(1)]',
  `parcial` VARCHAR(1) NULL COMMENT 'Paradox: PARCIAL [Alpha(1)]',
  `valoripi` DECIMAL(15,2) NULL COMMENT 'Paradox: VALORIPI [Currency(8)]',
  `valorliqpro` DECIMAL(15,2) NULL COMMENT 'Paradox: VALORLIQPRO [Currency(8)]',
  `totalkilos` DECIMAL(15,4) NULL COMMENT 'Paradox: Totalkilos [Number(8)]',
  `valorunikilo` DECIMAL(15,2) NULL COMMENT 'Paradox: Valorunikilo [Currency(8)]',
  `kilostransf` DECIMAL(15,4) NULL COMMENT 'Paradox: KilosTransf [Number(8)]',
  `kilosrest` DECIMAL(15,4) NULL COMMENT 'Paradox: KilosRest [Number(8)]',
  `codprod` INT NULL COMMENT 'Paradox: Codprod [Number(8)]',
  `unid` VARCHAR(3) NULL COMMENT 'Paradox: Unid [Alpha(3)]',
  `unidpedido` VARCHAR(3) NULL COMMENT 'Paradox: UnidPedido [Alpha(3)]',
  `ok` VARCHAR(1) NULL COMMENT 'Paradox: OK [Alpha(1)]',
  `nf` VARCHAR(1) NULL COMMENT 'Paradox: NF [Alpha(1)]',
  `origem_arquivo` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0=BANCOS (Producao), 1=Arquivo (Historico)',
  PRIMARY KEY (`codigomat`),
  KEY `idx_com_pedido_itens_1` (`codproposta`, `codigomat`),
  KEY `idx_com_pedido_itens_origem` (`origem_arquivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Itens das propostas aprovadas/pedidos (BANCOS + Arquivo)';

-- ----------------------------------------------------------------------------
-- Tabela: obra_fornecimentos (Origem Paradox: CADOFORNE.DB + Arquivo\CADOFORNE.DB)
-- Domínio: Comercial/Obras | Códigos de fornecimento/OS para apropriação de horas (BANCOS + Arquivo)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `obra_fornecimentos` (
  `cod` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Cod [Number(8)]',
  `codfornecimento` VARCHAR(10) NULL COMMENT 'Paradox: Codfornecimento [Alpha(10)]',
  `descricao` VARCHAR(100) NULL COMMENT 'Paradox: Descricao [Alpha(100)]',
  `codatividade` VARCHAR(6) NULL COMMENT 'Paradox: Codatividade [Alpha(6)]',
  `codos` INT NULL COMMENT 'Paradox: Codos [Number(8)]',
  `npedido` VARCHAR(20) NULL COMMENT 'Paradox: Npedido [Alpha(20)]',
  `nproposta` VARCHAR(20) NULL COMMENT 'Paradox: Nproposta [Alpha(20)]',
  `origem_arquivo` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0=BANCOS (Producao), 1=Arquivo (Historico)',
  PRIMARY KEY (`cod`),
  KEY `idx_obra_fornecimentos_1` (`descricao`, `cod`),
  KEY `idx_obra_fornecimentos_2` (`codatividade`, `cod`),
  KEY `idx_obra_fornecimentos_3` (`codfornecimento`, `cod`),
  KEY `idx_obra_fornecimentos_origem` (`origem_arquivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Códigos de fornecimento/OS para apropriação de horas (BANCOS + Arquivo)';

-- ----------------------------------------------------------------------------
-- Tabela: com_nf_antigas (Origem Paradox: PROPOSTA.DB)
-- Domínio: Comercial | Registro legado de Notas Fiscais Antigas
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `com_nf_antigas` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: CODIGO [AutoInc(4)]',
  `data` DATE NULL COMMENT 'Paradox: DATA [Date(4)]',
  `propn` INT NULL COMMENT 'Paradox: PROPN [Number(8)]',
  `vendedor` VARCHAR(100) NULL COMMENT 'Paradox: VENDEDOR [Alpha(100)]',
  `obra` VARCHAR(100) NULL COMMENT 'Paradox: OBRA [Alpha(100)]',
  `razaosocial` VARCHAR(150) NULL COMMENT 'Paradox: RAZAOSOCIAL [Alpha(150)]',
  `endereco` VARCHAR(200) NULL COMMENT 'Paradox: ENDERECO [Alpha(200)]',
  `cgc` VARCHAR(50) NULL COMMENT 'Paradox: CGC [Alpha(50)]',
  `insc` VARCHAR(50) NULL COMMENT 'Paradox: INSC [Alpha(50)]',
  `cep` VARCHAR(15) NULL COMMENT 'Paradox: CEP [Alpha(15)]',
  `telefone` VARCHAR(15) NULL COMMENT 'Paradox: TELEFONE [Alpha(15)]',
  `contato` VARCHAR(100) NULL COMMENT 'Paradox: CONTATO [Alpha(100)]',
  `outros` VARCHAR(100) NULL COMMENT 'Paradox: OUTROS [Alpha(100)]',
  `tipoped` VARCHAR(15) NULL COMMENT 'Paradox: TIPOPED [Alpha(15)]',
  `valorbruto` DECIMAL(15,2) NULL COMMENT 'Paradox: VALORBRUTO [Number(8)]',
  `nfnumero` VARCHAR(10) NULL COMMENT 'Paradox: NFNUMERO [Alpha(10)]',
  `codcliente` INT NULL COMMENT 'Paradox: CODCLIENTE [Number(8)]',
  PRIMARY KEY (`codigo`),
  KEY `idx_com_nf_antigas_1` (`razaosocial`, `codigo`),
  KEY `idx_com_nf_antigas_2` (`obra`, `codigo`),
  KEY `idx_com_nf_antigas_3` (`propn`, `codigo`),
  KEY `idx_com_nf_antigas_4` (`nfnumero`, `codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Registro legado de Notas Fiscais Antigas';

-- ----------------------------------------------------------------------------
-- Tabela: com_nf_antiga_itens (Origem Paradox: PROPMATFICHA.DB)
-- Domínio: Comercial | Itens do registro legado de Notas Fiscais Antigas
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `com_nf_antiga_itens` (
  `codigomat` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: CODIGOMAT [AutoInc(4)]',
  `codproposta` INT NULL COMMENT 'Paradox: CODPROPOSTA [Number(8)]',
  `codcor` VARCHAR(20) NULL COMMENT 'Paradox: CODCOR [Alpha(20)]',
  `material` VARCHAR(100) NULL COMMENT 'Paradox: MATERIAL [Alpha(100)]',
  `metros` DECIMAL(15,4) NULL COMMENT 'Paradox: METROS [Number(8)]',
  `cor` VARCHAR(50) NULL COMMENT 'Paradox: COR [Alpha(50)]',
  `cartela` VARCHAR(15) NULL COMMENT 'Paradox: CARTELA [Alpha(15)]',
  `preco` DECIMAL(15,2) NULL COMMENT 'Paradox: PRECO [Currency(8)]',
  `kgrm2` DECIMAL(15,4) NULL COMMENT 'Paradox: KGRM2 [Number(8)]',
  `totalprod` DECIMAL(15,4) NULL COMMENT 'Paradox: TOTALPROD [Number(8)]',
  PRIMARY KEY (`codigomat`),
  KEY `idx_com_nf_antiga_itens_1` (`codproposta`, `codigomat`),
  KEY `idx_com_nf_antiga_itens_2` (`cor`, `codigomat`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Itens do registro legado de Notas Fiscais Antigas';

-- ----------------------------------------------------------------------------
-- Tabela: prod_materias_primas (Origem Paradox: MateriaPrima.DB + Arquivo\MateriaPrima.DB)
-- Domínio: Produção/Estoque | Cadastro e estoque de matérias-primas (BANCOS + Arquivo)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `prod_materias_primas` (
  `codmateriaprima` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codmateriaprima [Number(8)]',
  `descricao` VARCHAR(100) NULL COMMENT 'Paradox: Descricao [Alpha(100)]',
  `codfornecedor` INT NULL COMMENT 'Paradox: Codfornecedor [Number(8)]',
  `nomefornecedor` VARCHAR(100) NULL COMMENT 'Paradox: Nomefornecedor [Alpha(100)]',
  `preco` DECIMAL(15,2) NULL COMMENT 'Paradox: Preco [Currency(8)]',
  `condpgto` VARCHAR(30) NULL COMMENT 'Paradox: CondPgto [Alpha(30)]',
  `laudotecnico` LONGTEXT NULL COMMENT 'Paradox: Laudotecnico [MemoBlob(250)]',
  `unidade` VARCHAR(10) NULL COMMENT 'Paradox: Unidade [Alpha(10)]',
  `estoque` DECIMAL(15,4) NULL COMMENT 'Paradox: Estoque [Number(8)]',
  `estoqueminimo` DECIMAL(15,4) NULL COMMENT 'Paradox: Estoqueminimo [Number(8)]',
  `valoripi` DECIMAL(15,2) NULL COMMENT 'Paradox: Valoripi [Currency(8)]',
  `ipi` DECIMAL(15,2) NULL COMMENT 'Paradox: Ipi [Number(8)]',
  `valorfrete` DECIMAL(15,2) NULL COMMENT 'Paradox: Valorfrete [Currency(8)]',
  `valoricms` DECIMAL(15,2) NULL COMMENT 'Paradox: Valoricms [Currency(8)]',
  `valortotalproduto` DECIMAL(15,2) NULL COMMENT 'Paradox: Valortotalproduto [Currency(8)]',
  `icms` DECIMAL(15,4) NULL COMMENT 'Paradox: Icms [Number(8)]',
  `origem_arquivo` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0=BANCOS (Producao), 1=Arquivo (Historico)',
  PRIMARY KEY (`codmateriaprima`),
  KEY `idx_prod_materias_primas_1` (`nomefornecedor`, `codmateriaprima`),
  KEY `idx_prod_materias_primas_2` (`codfornecedor`, `codmateriaprima`),
  KEY `idx_prod_materias_primas_3` (`descricao`, `codmateriaprima`),
  KEY `idx_prod_materias_primas_origem` (`origem_arquivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Cadastro e estoque de matérias-primas (BANCOS + Arquivo)';

-- ----------------------------------------------------------------------------
-- Tabela: prod_formulacoes (Origem Paradox: MateriaPFormulacao.DB)
-- Domínio: Produção/Estoque | Cabeçalho de formulações/receitas de produtos e cores
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `prod_formulacoes` (
  `codformulacao` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codformulacao [Number(8)]',
  `elaborada` VARCHAR(20) NULL COMMENT 'Paradox: Elaborada [Alpha(20)]',
  `codproduto` INT NULL COMMENT 'Paradox: Codproduto [Number(8)]',
  `descricaoproduto` VARCHAR(100) NULL COMMENT 'Paradox: Descricaoproduto [Alpha(100)]',
  `obs` LONGTEXT NULL COMMENT 'Paradox: Obs [MemoBlob(250)]',
  `traco` DECIMAL(15,4) NULL COMMENT 'Paradox: Traco [Number(8)]',
  `amostra` VARCHAR(1) NULL COMMENT 'Paradox: Amostra [Alpha(1)]',
  `valorcustoprod` DECIMAL(15,2) NULL COMMENT 'Paradox: Valorcustoprod [Currency(8)]',
  `prodoucor` VARCHAR(1) NULL COMMENT 'Paradox: Prodoucor [Alpha(1)]',
  PRIMARY KEY (`codformulacao`),
  KEY `idx_prod_formulacoes_1` (`traco`, `codformulacao`),
  KEY `idx_prod_formulacoes_2` (`prodoucor`, `codformulacao`),
  KEY `idx_prod_formulacoes_3` (`amostra`, `codformulacao`),
  KEY `idx_prod_formulacoes_4` (`descricaoproduto`, `codformulacao`),
  KEY `idx_prod_formulacoes_5` (`codproduto`, `codformulacao`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Cabeçalho de formulações/receitas de produtos e cores';

-- ----------------------------------------------------------------------------
-- Tabela: prod_formulacao_itens (Origem Paradox: MateriaProdutoForm.DB)
-- Domínio: Produção/Estoque | Composição de matérias-primas por formulação
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `prod_formulacao_itens` (
  `codprodform` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codprodform [Number(8)]',
  `codmateriaprima` INT NULL COMMENT 'Paradox: Codmateriaprima [Number(8)]',
  `nomemateriap` VARCHAR(100) NULL COMMENT 'Paradox: NomemateriaP [Alpha(100)]',
  `unidade` VARCHAR(10) NULL COMMENT 'Paradox: Unidade [Alpha(10)]',
  `quantidade` DECIMAL(15,4) NULL COMMENT 'Paradox: Quantidade [Number(8)]',
  `quantidadetotalfab` DECIMAL(15,4) NULL COMMENT 'Paradox: Quantidadetotalfab [Number(8)]',
  `codformulacao` INT NULL COMMENT 'Paradox: Codformulacao [Number(8)]',
  PRIMARY KEY (`codprodform`),
  KEY `idx_prod_formulacao_itens_1` (`codmateriaprima`, `codprodform`),
  KEY `idx_prod_formulacao_itens_2` (`codformulacao`, `codprodform`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Composição de matérias-primas por formulação';

-- ----------------------------------------------------------------------------
-- Tabela: prod_ordens_fabricacao (Origem Paradox: materiaOF.DB + Arquivo\materiaOF.DB)
-- Domínio: Produção/Estoque | Ordens de Fabricação - OF (BANCOS + Arquivo)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `prod_ordens_fabricacao` (
  `codigoof` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: CodigoOF [Number(8)]',
  `data` DATE NULL COMMENT 'Paradox: Data [Date(4)]',
  `codpedido` INT NULL COMMENT 'Paradox: Codpedido [Number(8)]',
  `lancado` VARCHAR(50) NULL COMMENT 'Paradox: Lancado [Alpha(50)]',
  `obs` LONGTEXT NULL COMMENT 'Paradox: Obs [MemoBlob(250)]',
  `razaocliente` VARCHAR(150) NULL COMMENT 'Paradox: RazaoCliente [Alpha(150)]',
  `propn` VARCHAR(15) NULL COMMENT 'Paradox: PropN [Alpha(15)]',
  `obra` VARCHAR(100) NULL COMMENT 'Paradox: Obra [Alpha(100)]',
  `pedidon` VARCHAR(10) NULL COMMENT 'Paradox: PedidoN [Alpha(10)]',
  `origem_arquivo` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0=BANCOS (Producao), 1=Arquivo (Historico)',
  PRIMARY KEY (`codigoof`),
  KEY `idx_prod_ordens_fabricacao_1` (`codpedido`, `codigoof`),
  KEY `idx_prod_ordens_fabricacao_2` (`obra`, `codigoof`),
  KEY `idx_prod_ordens_fabricacao_3` (`pedidon`, `codigoof`),
  KEY `idx_prod_ordens_fabricacao_4` (`propn`, `codigoof`),
  KEY `idx_prod_ordens_fabricacao_5` (`razaocliente`, `codigoof`),
  KEY `idx_prod_ordens_fabricacao_origem` (`origem_arquivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Ordens de Fabricação - OF (BANCOS + Arquivo)';

-- ----------------------------------------------------------------------------
-- Tabela: prod_of_produtos (Origem Paradox: materiaProdOF.DB + Arquivo\materiaProdOF.DB)
-- Domínio: Produção/Estoque | Produtos acabados a fabricar na OF (BANCOS + Arquivo)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `prod_of_produtos` (
  `codprodof` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codprodof [Number(8)]',
  `codmaterial` INT NULL COMMENT 'Paradox: Codmaterial [Number(8)]',
  `descricao` VARCHAR(100) NULL COMMENT 'Paradox: Descricao [Alpha(100)]',
  `qude` DECIMAL(15,4) NULL COMMENT 'Paradox: Qude [Number(8)]',
  `unidade` VARCHAR(3) NULL COMMENT 'Paradox: Unidade [Alpha(3)]',
  `codcor` INT NULL COMMENT 'Paradox: Codcor [Number(8)]',
  `cor` VARCHAR(100) NULL COMMENT 'Paradox: Cor [Alpha(100)]',
  `codof` INT NULL COMMENT 'Paradox: CodOF [Number(8)]',
  `atualizado` VARCHAR(1) NULL COMMENT 'Paradox: Atualizado [Alpha(1)]',
  `codproposta` INT NULL COMMENT 'Paradox: CodProposta [Number(8)]',
  `origem_arquivo` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0=BANCOS (Producao), 1=Arquivo (Historico)',
  PRIMARY KEY (`codprodof`),
  KEY `idx_prod_of_produtos_1` (`codproposta`, `codprodof`),
  KEY `idx_prod_of_produtos_2` (`codof`, `codprodof`),
  KEY `idx_prod_of_produtos_3` (`codcor`, `codprodof`),
  KEY `idx_prod_of_produtos_4` (`descricao`, `codprodof`),
  KEY `idx_prod_of_produtos_5` (`codmaterial`, `codprodof`),
  KEY `idx_prod_of_produtos_origem` (`origem_arquivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Produtos acabados a fabricar na OF (BANCOS + Arquivo)';

-- ----------------------------------------------------------------------------
-- Tabela: prod_of_materias_primas (Origem Paradox: MateriaOFProdFab.DB + Arquivo\MateriaOFProdFab.DB)
-- Domínio: Produção/Estoque | Matérias-primas explodidas/consumidas na OF (BANCOS + Arquivo)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `prod_of_materias_primas` (
  `codprodform` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codprodform [Number(8)]',
  `codmateriaprima` INT NULL COMMENT 'Paradox: Codmateriaprima [Number(8)]',
  `nomemateriap` VARCHAR(100) NULL COMMENT 'Paradox: NomemateriaP [Alpha(100)]',
  `unidade` VARCHAR(10) NULL COMMENT 'Paradox: Unidade [Alpha(10)]',
  `quantidade` DECIMAL(15,4) NULL COMMENT 'Paradox: Quantidade [Number(8)]',
  `quantidadepedido` DECIMAL(15,4) NULL COMMENT 'Paradox: QuantidadePedido [Number(8)]',
  `quantidadetotalfab` DECIMAL(15,4) NULL COMMENT 'Paradox: Quantidadetotalfab [Number(8)]',
  `traco` DECIMAL(15,4) NULL COMMENT 'Paradox: Traco [Number(8)]',
  `codof` INT NULL COMMENT 'Paradox: CodOF [Number(8)]',
  `codprodof` INT NULL COMMENT 'Paradox: Codprodof [Number(8)]',
  `atualizado` VARCHAR(1) NULL COMMENT 'Paradox: Atualizado [Alpha(1)]',
  `codprop` INT NULL COMMENT 'Paradox: Codprop [Number(8)]',
  `codprodoffab` INT NULL COMMENT 'Paradox: Codprodoffab [Number(8)]',
  `origem_arquivo` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0=BANCOS (Producao), 1=Arquivo (Historico)',
  PRIMARY KEY (`codprodform`),
  KEY `idx_prod_of_materias_primas_1` (`codof`, `codprodform`),
  KEY `idx_prod_of_materias_primas_2` (`codmateriaprima`, `codprodform`),
  KEY `idx_prod_of_materias_primas_3` (`codprop`, `codprodform`),
  KEY `idx_prod_of_materias_primas_4` (`codprodof`, `codprodform`),
  KEY `idx_prod_of_materias_primas_origem` (`origem_arquivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Matérias-primas explodidas/consumidas na OF (BANCOS + Arquivo)';

-- ----------------------------------------------------------------------------
-- Tabela: est_produtos_prontos (Origem Paradox: materiaProdEstoque.DB)
-- Domínio: Produção/Estoque | Estoque de produtos acabados prontos por cor
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `est_produtos_prontos` (
  `codestoque` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: CodEstoque [AutoInc(4)]',
  `codmaterial` INT NULL COMMENT 'Paradox: Codmaterial [Number(8)]',
  `descricao` VARCHAR(100) NULL COMMENT 'Paradox: Descricao [Alpha(100)]',
  `estoque` DECIMAL(15,4) NULL COMMENT 'Paradox: Estoque [Number(8)]',
  `unidade` VARCHAR(3) NULL COMMENT 'Paradox: Unidade [Alpha(3)]',
  `codcor` INT NULL COMMENT 'Paradox: Codcor [Number(8)]',
  `cor` VARCHAR(100) NULL COMMENT 'Paradox: Cor [Alpha(100)]',
  PRIMARY KEY (`codestoque`),
  KEY `idx_est_produtos_prontos_1` (`codcor`, `codestoque`),
  KEY `idx_est_produtos_prontos_2` (`descricao`, `codestoque`),
  KEY `idx_est_produtos_prontos_3` (`codmaterial`, `codestoque`),
  KEY `idx_est_produtos_prontos_4` (`cor`, `codestoque`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Estoque de produtos acabados prontos por cor';

-- ----------------------------------------------------------------------------
-- Tabela: est_entradas (Origem Paradox: materiaEntrada.DB)
-- Domínio: Produção/Estoque | Cabeçalho de movimentações de entrada/saída de matéria-prima e compras de ferramentas
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `est_entradas` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [Number(8)]',
  `data` DATE NULL COMMENT 'Paradox: Data [Date(4)]',
  `responsavel` VARCHAR(100) NULL COMMENT 'Paradox: Responsavel [Alpha(100)]',
  `codfornecedor` INT NULL COMMENT 'Paradox: CodFornecedor [Number(8)]',
  `obs` LONGTEXT NULL COMMENT 'Paradox: Obs [MemoBlob(250)]',
  `matepouferra` VARCHAR(1) NULL COMMENT 'Paradox: MatePouFerra [Alpha(1)]',
  `nomefornecedor` VARCHAR(100) NULL COMMENT 'Paradox: NomeFornecedor [Alpha(100)]',
  `pedidon` VARCHAR(20) NULL COMMENT 'Paradox: PedidoN [Alpha(20)]',
  PRIMARY KEY (`codigo`),
  KEY `idx_est_entradas_1` (`data`, `codigo`),
  KEY `idx_est_entradas_2` (`codfornecedor`, `codigo`),
  KEY `idx_est_entradas_3` (`nomefornecedor`, `codigo`),
  KEY `idx_est_entradas_4` (`pedidon`, `codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Cabeçalho de movimentações de entrada/saída de matéria-prima e compras de ferramentas';

-- ----------------------------------------------------------------------------
-- Tabela: est_entrada_materias_primas (Origem Paradox: MateriaEntradaProd.DB)
-- Domínio: Produção/Estoque | Itens de matéria-prima movimentados em est_entradas
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `est_entrada_materias_primas` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [Number(8)]',
  `codmateriaprima` INT NULL COMMENT 'Paradox: Codmateriaprima [Number(8)]',
  `descricao` VARCHAR(100) NULL COMMENT 'Paradox: Descricao [Alpha(100)]',
  `unidade` VARCHAR(10) NULL COMMENT 'Paradox: Unidade [Alpha(10)]',
  `qde` DECIMAL(15,4) NULL COMMENT 'Paradox: QDE [Number(8)]',
  `codentrada` INT NULL COMMENT 'Paradox: Codentrada [Number(8)]',
  `atualizado` VARCHAR(1) NULL COMMENT 'Paradox: Atualizado [Alpha(1)]',
  `preco` DECIMAL(15,2) NULL COMMENT 'Paradox: Preco [Currency(8)]',
  PRIMARY KEY (`codigo`),
  KEY `idx_est_entrada_materias_primas_1` (`codmateriaprima`, `codigo`),
  KEY `idx_est_entrada_materias_primas_2` (`codentrada`, `codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Itens de matéria-prima movimentados em est_entradas';

-- ----------------------------------------------------------------------------
-- Tabela: est_transferencias_obra (Origem Paradox: doctransmat.DB + Arquivo\doctransmat.DB)
-- Domínio: Produção/Estoque | Documentos diários de transferência/devolução de materiais para obras (BANCOS + Arquivo)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `est_transferencias_obra` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [AutoInc(4)]',
  `codmaterial` INT NULL COMMENT 'Paradox: Codmaterial [Number(8)]',
  `codproposta` INT NULL COMMENT 'Paradox: Codproposta [Number(8)]',
  `qudematotal` DECIMAL(15,4) NULL COMMENT 'Paradox: Qudematotal [Number(8)]',
  `qudematentregue` DECIMAL(15,4) NULL COMMENT 'Paradox: Qudematentregue [Number(8)]',
  `qudefalta` DECIMAL(15,4) NULL COMMENT 'Paradox: Qudefalta [Number(8)]',
  `data` DATE NULL COMMENT 'Paradox: Data [Date(4)]',
  `precokgr` DECIMAL(15,2) NULL COMMENT 'Paradox: PrecoKgr [Currency(8)]',
  `qudematdevol` DECIMAL(15,4) NULL COMMENT 'Paradox: Qudematdevol [Number(8)]',
  `obra` VARCHAR(100) NULL COMMENT 'Paradox: Obra [Alpha(100)]',
  `propn` VARCHAR(15) NULL COMMENT 'Paradox: PropN [Alpha(15)]',
  `tipo` VARCHAR(1) NULL COMMENT 'Paradox: Tipo [Alpha(1)]',
  `veiculo` VARCHAR(15) NULL COMMENT 'Paradox: Veiculo [Alpha(15)]',
  `responsavel` VARCHAR(100) NULL COMMENT 'Paradox: Responsavel [Alpha(100)]',
  `apilido` VARCHAR(100) NULL COMMENT 'Paradox: Apilido [Alpha(100)]',
  `pedidonu` INT NULL COMMENT 'Paradox: PedidoNU [Number(8)]',
  `codcor` INT NULL COMMENT 'Paradox: CODCOR [Number(8)]',
  `origem_arquivo` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0=BANCOS (Producao), 1=Arquivo (Historico)',
  PRIMARY KEY (`codigo`),
  KEY `idx_est_transferencias_obra_1` (`pedidonu`, `codigo`),
  KEY `idx_est_transferencias_obra_2` (`codmaterial`, `data`, `codigo`),
  KEY `idx_est_transferencias_obra_3` (`data`, `codmaterial`, `codigo`),
  KEY `idx_est_transferencias_obra_4` (`data`, `codigo`),
  KEY `idx_est_transferencias_obra_5` (`propn`, `codigo`),
  KEY `idx_est_transferencias_obra_6` (`obra`, `codigo`),
  KEY `idx_est_transferencias_obra_7` (`apilido`, `codigo`),
  KEY `idx_est_transferencias_obra_8` (`codproposta`, `codigo`),
  KEY `idx_est_transferencias_obra_origem` (`origem_arquivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Documentos diários de transferência/devolução de materiais para obras (BANCOS + Arquivo)';

-- ----------------------------------------------------------------------------
-- Tabela: fer_ferramentas (Origem Paradox: ferramenta.DB)
-- Domínio: Ferramentas | Cadastro e saldo de ferramentas
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fer_ferramentas` (
  `codferramenta` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codferramenta [Number(8)]',
  `descricao` VARCHAR(100) NULL COMMENT 'Paradox: Descricao [Alpha(100)]',
  `marca` VARCHAR(50) NULL COMMENT 'Paradox: Marca [Alpha(50)]',
  `modelo` VARCHAR(50) NULL COMMENT 'Paradox: Modelo [Alpha(50)]',
  `obs` LONGTEXT NULL COMMENT 'Paradox: Obs [MemoBlob(250)]',
  `datacompra` DATE NULL COMMENT 'Paradox: Datacompra [Date(4)]',
  `dataestragou` DATE NULL COMMENT 'Paradox: DataEstragou [Date(4)]',
  `obra` VARCHAR(1) NULL COMMENT 'Paradox: Obra [Alpha(1)]',
  `estoque` DECIMAL(15,4) NULL COMMENT 'Paradox: Estoque [Number(8)]',
  `valor` DECIMAL(15,2) NULL COMMENT 'Paradox: Valor [Currency(8)]',
  PRIMARY KEY (`codferramenta`),
  KEY `idx_fer_ferramentas_1` (`descricao`, `codferramenta`),
  KEY `idx_fer_ferramentas_2` (`marca`, `codferramenta`),
  KEY `idx_fer_ferramentas_3` (`modelo`, `codferramenta`),
  KEY `idx_fer_ferramentas_4` (`obra`, `codferramenta`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Cadastro e saldo de ferramentas';

-- ----------------------------------------------------------------------------
-- Tabela: fer_entradas (Origem Paradox: FerraEntradaferra.DB)
-- Domínio: Ferramentas | Itens de entrada/compra de ferramentas
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fer_entradas` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [Number(8)]',
  `codferramenta` INT NULL COMMENT 'Paradox: CodFERRAMENTA [Number(8)]',
  `descricao` VARCHAR(100) NULL COMMENT 'Paradox: Descricao [Alpha(100)]',
  `marca` VARCHAR(50) NULL COMMENT 'Paradox: MARCA [Alpha(50)]',
  `qde` DECIMAL(15,4) NULL COMMENT 'Paradox: QDE [Number(8)]',
  `codentrada` INT NULL COMMENT 'Paradox: Codentrada [Number(8)]',
  `atualizado` VARCHAR(1) NULL COMMENT 'Paradox: Atualizado [Alpha(1)]',
  `modelo` VARCHAR(50) NULL COMMENT 'Paradox: MODELO [Alpha(50)]',
  PRIMARY KEY (`codigo`),
  KEY `idx_fer_entradas_1` (`codferramenta`, `codigo`),
  KEY `idx_fer_entradas_2` (`codentrada`, `codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Itens de entrada/compra de ferramentas';

-- ----------------------------------------------------------------------------
-- Tabela: fer_entregas (Origem Paradox: FerramentaFunc.DB)
-- Domínio: Ferramentas | Cabeçalho de entrega/cautela de ferramentas a funcionários
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fer_entregas` (
  `codferrafunc` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: CodFerraFunc [Number(8)]',
  `codfunc` INT NULL COMMENT 'Paradox: Codfunc [Number(8)]',
  `codprop` INT NULL COMMENT 'Paradox: Codprop [Number(8)]',
  `endobra` VARCHAR(100) NULL COMMENT 'Paradox: Endobra [Alpha(100)]',
  `codcliente` INT NULL COMMENT 'Paradox: Codcliente [Number(8)]',
  `data` DATE NULL COMMENT 'Paradox: Data [Date(4)]',
  `dataentrega` DATE NULL COMMENT 'Paradox: Dataentrega [Date(4)]',
  `obs` LONGTEXT NULL COMMENT 'Paradox: Obs [MemoBlob(250)]',
  `nomefunc` VARCHAR(50) NULL COMMENT 'Paradox: Nomefunc [Alpha(50)]',
  PRIMARY KEY (`codferrafunc`),
  KEY `idx_fer_entregas_1` (`data`, `codferrafunc`),
  KEY `idx_fer_entregas_2` (`codcliente`, `codferrafunc`),
  KEY `idx_fer_entregas_3` (`codfunc`, `codferrafunc`),
  KEY `idx_fer_entregas_4` (`codprop`, `codferrafunc`),
  KEY `idx_fer_entregas_5` (`endobra`, `codferrafunc`),
  KEY `idx_fer_entregas_6` (`nomefunc`, `codferrafunc`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Cabeçalho de entrega/cautela de ferramentas a funcionários';

-- ----------------------------------------------------------------------------
-- Tabela: fer_entrega_itens (Origem Paradox: ferramentaFuncFerra.DB)
-- Domínio: Ferramentas | Itens de ferramentas entregues a funcionários
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fer_entrega_itens` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [Number(8)]',
  `codferrafunc` INT NULL COMMENT 'Paradox: CodFerraFunc [Number(8)]',
  `codferramenta` INT NULL COMMENT 'Paradox: Codferramenta [Number(8)]',
  `descricao` VARCHAR(100) NULL COMMENT 'Paradox: Descricao [Alpha(100)]',
  `modelo` VARCHAR(50) NULL COMMENT 'Paradox: Modelo [Alpha(50)]',
  `datalimite` DATE NULL COMMENT 'Paradox: DataLimite [Date(4)]',
  `atualizado` VARCHAR(1) NULL COMMENT 'Paradox: Atualizado [Alpha(1)]',
  `entrege` VARCHAR(1) NULL COMMENT 'Paradox: Entrege [Alpha(1)]',
  `qde` DECIMAL(15,4) NULL COMMENT 'Paradox: Qde [Number(8)]',
  `codfunc` INT NULL COMMENT 'Paradox: Codfunc [Number(8)]',
  PRIMARY KEY (`codigo`),
  KEY `idx_fer_entrega_itens_1` (`codferrafunc`, `codigo`),
  KEY `idx_fer_entrega_itens_2` (`codferramenta`, `codigo`),
  KEY `idx_fer_entrega_itens_3` (`descricao`, `codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Itens de ferramentas entregues a funcionários';

-- ----------------------------------------------------------------------------
-- Tabela: fer_entrega_detalhes (Origem Paradox: ferraFuncFerraDetal.DB)
-- Domínio: Ferramentas | Detalhamento auxiliar de entrega de ferramentas
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fer_entrega_detalhes` (
  `codferraprod` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: CodFerraProd [AutoInc(4)]',
  `codferrafunc` INT NULL COMMENT 'Paradox: CodFerraFunc [Number(8)]',
  `codferramenta` INT NULL COMMENT 'Paradox: Codferramenta [Number(8)]',
  `descricao` VARCHAR(100) NULL COMMENT 'Paradox: Descricao [Alpha(100)]',
  `modelo` VARCHAR(50) NULL COMMENT 'Paradox: Modelo [Alpha(50)]',
  `datalimite` DATE NULL COMMENT 'Paradox: DataLimite [Date(4)]',
  `atualizado` VARCHAR(1) NULL COMMENT 'Paradox: Atualizado [Alpha(1)]',
  `entrege` VARCHAR(1) NULL COMMENT 'Paradox: Entrege [Alpha(1)]',
  PRIMARY KEY (`codferraprod`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Detalhamento auxiliar de entrega de ferramentas';

-- ----------------------------------------------------------------------------
-- Tabela: fer_perdas (Origem Paradox: FerramentaPerda.DB)
-- Domínio: Ferramentas | Cabeçalho de perdas/extravios de ferramentas
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fer_perdas` (
  `codferrafunc` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: CodFerraFunc [Number(8)]',
  `codfunc` INT NULL COMMENT 'Paradox: Codfunc [Number(8)]',
  `codprop` INT NULL COMMENT 'Paradox: Codprop [Number(8)]',
  `endobra` VARCHAR(100) NULL COMMENT 'Paradox: Endobra [Alpha(100)]',
  `codcliente` INT NULL COMMENT 'Paradox: Codcliente [Number(8)]',
  `dataperda` DATE NULL COMMENT 'Paradox: DataPerda [Date(4)]',
  `obs` LONGTEXT NULL COMMENT 'Paradox: Obs [MemoBlob(250)]',
  `nomefunc` VARCHAR(50) NULL COMMENT 'Paradox: Nomefunc [Alpha(50)]',
  PRIMARY KEY (`codferrafunc`),
  KEY `idx_fer_perdas_1` (`nomefunc`, `codferrafunc`),
  KEY `idx_fer_perdas_2` (`codcliente`, `codferrafunc`),
  KEY `idx_fer_perdas_3` (`endobra`, `codferrafunc`),
  KEY `idx_fer_perdas_4` (`codprop`, `codferrafunc`),
  KEY `idx_fer_perdas_5` (`codfunc`, `codferrafunc`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Cabeçalho de perdas/extravios de ferramentas';

-- ----------------------------------------------------------------------------
-- Tabela: fer_perda_itens (Origem Paradox: ferraPerdaFerra.DB)
-- Domínio: Ferramentas | Itens de ferramentas perdidas
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fer_perda_itens` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [Number(8)]',
  `codferraperda` INT NULL COMMENT 'Paradox: CodFerraPerda [Number(8)]',
  `codferramenta` INT NULL COMMENT 'Paradox: Codferramenta [Number(8)]',
  `descricao` VARCHAR(100) NULL COMMENT 'Paradox: Descricao [Alpha(100)]',
  `modelo` VARCHAR(50) NULL COMMENT 'Paradox: Modelo [Alpha(50)]',
  `dataperda` DATE NULL COMMENT 'Paradox: DataPerda [Date(4)]',
  `atualizado` VARCHAR(1) NULL COMMENT 'Paradox: Atualizado [Alpha(1)]',
  `obs` VARCHAR(50) NULL COMMENT 'Paradox: Obs [Alpha(50)]',
  `qde` DECIMAL(15,4) NULL COMMENT 'Paradox: Qde [Number(8)]',
  PRIMARY KEY (`codigo`),
  KEY `idx_fer_perda_itens_1` (`codferraperda`, `codigo`),
  KEY `idx_fer_perda_itens_2` (`descricao`, `codigo`),
  KEY `idx_fer_perda_itens_3` (`codferramenta`, `codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Itens de ferramentas perdidas';

-- ----------------------------------------------------------------------------
-- Tabela: obra_medicoes (Origem Paradox: MedicaoTOT.DB + Arquivo\MedicaoTOT.DB)
-- Domínio: Obras | Cabeçalho de medições de obra (BANCOS + Arquivo)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `obra_medicoes` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [Number(8)]',
  `data` DATE NULL COMMENT 'Paradox: Data [Date(4)]',
  `fatparfinal` VARCHAR(1) NULL COMMENT 'Paradox: Fatparfinal [Alpha(1)]',
  `codproposta` INT NULL COMMENT 'Paradox: Codproposta [Number(8)]',
  `mednumero` INT NULL COMMENT 'Paradox: Mednumero [Number(8)]',
  `quantm2total` DECIMAL(15,4) NULL COMMENT 'Paradox: Quantm2total [Number(8)]',
  `acumtotal` DECIMAL(15,4) NULL COMMENT 'Paradox: AcumTotal [Number(8)]',
  `prevtotal` DECIMAL(15,4) NULL COMMENT 'Paradox: PrevTotal [Number(8)]',
  `saldototal` DECIMAL(15,4) NULL COMMENT 'Paradox: SaldoTotal [Number(8)]',
  `obs` LONGTEXT NULL COMMENT 'Paradox: Obs [MemoBlob(250)]',
  `faturada` VARCHAR(15) NULL COMMENT 'Paradox: FATURADA [Alpha(15)]',
  `origem_arquivo` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0=BANCOS (Producao), 1=Arquivo (Historico)',
  PRIMARY KEY (`codigo`),
  KEY `idx_obra_medicoes_1` (`mednumero`, `codigo`),
  KEY `idx_obra_medicoes_2` (`codproposta`, `codigo`),
  KEY `idx_obra_medicoes_origem` (`origem_arquivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Cabeçalho de medições de obra (BANCOS + Arquivo)';

-- ----------------------------------------------------------------------------
-- Tabela: obra_medicao_detalhes (Origem Paradox: MedicaoMed.DB + Arquivo\MedicaoMed.DB)
-- Domínio: Obras | Memória de cálculo de áreas medidas (BANCOS + Arquivo)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `obra_medicao_detalhes` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [Number(8)]',
  `codmed` INT NULL COMMENT 'Paradox: Codmed [Number(8)]',
  `codproduto` INT NULL COMMENT 'Paradox: Codproduto [Number(8)]',
  `comp` DECIMAL(15,4) NULL COMMENT 'Paradox: Comp [Number(8)]',
  `altura` DECIMAL(15,4) NULL COMMENT 'Paradox: Altura [Number(8)]',
  `x` DECIMAL(15,4) NULL COMMENT 'Paradox: X [Number(8)]',
  `totalm2` DECIMAL(15,4) NULL COMMENT 'Paradox: Totalm2 [Number(8)]',
  `obs` VARCHAR(50) NULL COMMENT 'Paradox: Obs [Alpha(50)]',
  `local` VARCHAR(50) NULL COMMENT 'Paradox: Local [Alpha(50)]',
  `codprop` INT NULL COMMENT 'Paradox: Codprop [Number(8)]',
  `origem_arquivo` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0=BANCOS (Producao), 1=Arquivo (Historico)',
  PRIMARY KEY (`codigo`),
  KEY `idx_obra_medicao_detalhes_1` (`local`, `codigo`),
  KEY `idx_obra_medicao_detalhes_2` (`codproduto`, `codigo`),
  KEY `idx_obra_medicao_detalhes_3` (`codprop`, `codigo`),
  KEY `idx_obra_medicao_detalhes_4` (`codmed`, `codigo`),
  KEY `idx_obra_medicao_detalhes_origem` (`origem_arquivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Memória de cálculo de áreas medidas (BANCOS + Arquivo)';

-- ----------------------------------------------------------------------------
-- Tabela: obra_medicao_resumos (Origem Paradox: medicaoresumo.DB + Arquivo\medicaoresumo.DB)
-- Domínio: Obras | Resumo consolidado por produto da medição (BANCOS + Arquivo)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `obra_medicao_resumos` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [Number(8)]',
  `codmed` INT NULL COMMENT 'Paradox: Codmed [Number(8)]',
  `codprod` INT NULL COMMENT 'Paradox: Codprod [Number(8)]',
  `quantm2` DECIMAL(15,4) NULL COMMENT 'Paradox: Quantm2 [Number(8)]',
  `uni` VARCHAR(5) NULL COMMENT 'Paradox: Uni [Alpha(5)]',
  `descricao` VARCHAR(100) NULL COMMENT 'Paradox: Descricao [Alpha(100)]',
  `acumulado` DECIMAL(15,4) NULL COMMENT 'Paradox: Acumulado [Number(8)]',
  `previsao` DECIMAL(15,4) NULL COMMENT 'Paradox: Previsao [Number(8)]',
  `saldo` DECIMAL(15,4) NULL COMMENT 'Paradox: Saldo [Number(8)]',
  `origem_arquivo` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0=BANCOS (Producao), 1=Arquivo (Historico)',
  PRIMARY KEY (`codigo`),
  KEY `idx_obra_medicao_resumos_1` (`codmed`, `codigo`),
  KEY `idx_obra_medicao_resumos_2` (`codprod`, `codigo`),
  KEY `idx_obra_medicao_resumos_origem` (`origem_arquivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Resumo consolidado por produto da medição (BANCOS + Arquivo)';

-- ----------------------------------------------------------------------------
-- Tabela: obra_empreiteiros (Origem Paradox: levantobraemp.DB)
-- Domínio: Obras | Levantamento de mão de obra terceirizada/empreiteiros
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `obra_empreiteiros` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [Number(8)]',
  `propostan` VARCHAR(20) NULL COMMENT 'Paradox: PropostaN [Alpha(20)]',
  `codprop` INT NULL COMMENT 'Paradox: Codprop [Number(8)]',
  `pedidon` VARCHAR(20) NULL COMMENT 'Paradox: PedidoN [Alpha(20)]',
  `obra` VARCHAR(100) NULL COMMENT 'Paradox: Obra [Alpha(100)]',
  `razaosocial` VARCHAR(100) NULL COMMENT 'Paradox: RazaoSocial [Alpha(100)]',
  `valortotalgeral` DECIMAL(15,2) NULL COMMENT 'Paradox: ValorTotalGeral [Currency(8)]',
  `empresa` VARCHAR(100) NULL COMMENT 'Paradox: Empresa [Alpha(100)]',
  `data` DATE NULL COMMENT 'Paradox: Data [Date(4)]',
  PRIMARY KEY (`codigo`),
  KEY `idx_obra_empreiteiros_1` (`propostan`, `codigo`),
  KEY `idx_obra_empreiteiros_2` (`codprop`, `codigo`),
  KEY `idx_obra_empreiteiros_3` (`obra`, `codigo`),
  KEY `idx_obra_empreiteiros_4` (`razaosocial`, `codigo`),
  KEY `idx_obra_empreiteiros_5` (`empresa`, `codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Levantamento de mão de obra terceirizada/empreiteiros';

-- ----------------------------------------------------------------------------
-- Tabela: obra_empreiteiro_itens (Origem Paradox: levantobraempProd.DB)
-- Domínio: Obras | Serviços/itens executados por empreiteiros
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `obra_empreiteiro_itens` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [Number(8)]',
  `codlevant` INT NULL COMMENT 'Paradox: Codlevant [Number(8)]',
  `codprop` INT NULL COMMENT 'Paradox: Codprop [Number(8)]',
  `qude` DECIMAL(15,4) NULL COMMENT 'Paradox: Qude [Number(8)]',
  `descricao` VARCHAR(50) NULL COMMENT 'Paradox: Descricao [Alpha(50)]',
  `unid` VARCHAR(3) NULL COMMENT 'Paradox: Unid [Alpha(3)]',
  `precounit` DECIMAL(15,2) NULL COMMENT 'Paradox: Precounit [Currency(8)]',
  `valortot` DECIMAL(15,2) NULL COMMENT 'Paradox: ValorTot [Currency(8)]',
  PRIMARY KEY (`codigo`),
  KEY `idx_obra_empreiteiro_itens_1` (`codprop`, `codigo`),
  KEY `idx_obra_empreiteiro_itens_2` (`codlevant`, `codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Serviços/itens executados por empreiteiros';

-- ----------------------------------------------------------------------------
-- Tabela: obra_fechamentos (Origem Paradox: FechaObra.DB + Arquivo\FechaObra.DB)
-- Domínio: Obras | Fechamento gerencial e lucratividade de obras (BANCOS + Arquivo)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `obra_fechamentos` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [Number(8)]',
  `obra` VARCHAR(50) NULL COMMENT 'Paradox: Obra [Alpha(50)]',
  `endereco` VARCHAR(100) NULL COMMENT 'Paradox: Endereco [Alpha(100)]',
  `datainicio` DATE NULL COMMENT 'Paradox: DataInicio [Date(4)]',
  `datatermino` DATE NULL COMMENT 'Paradox: DataTermino [Date(4)]',
  `consumomat` DECIMAL(15,4) NULL COMMENT 'Paradox: ConsumoMat [Number(8)]',
  `metragemfinal` DECIMAL(15,4) NULL COMMENT 'Paradox: Metragemfinal [Number(8)]',
  `kgrm2` DECIMAL(15,4) NULL COMMENT 'Paradox: Kgrm2 [Number(8)]',
  `totalhorashomem` DECIMAL(15,4) NULL COMMENT 'Paradox: TotalHorasHomem [Number(8)]',
  `prodm2hora` DECIMAL(15,4) NULL COMMENT 'Paradox: Prodm2hora [Number(8)]',
  `prodm2dia` DECIMAL(15,4) NULL COMMENT 'Paradox: Prodm2dia [Number(8)]',
  `totalfaturado` DECIMAL(15,2) NULL COMMENT 'Paradox: TotalFaturado [Currency(8)]',
  `totalpago` DECIMAL(15,2) NULL COMMENT 'Paradox: Totalpago [Currency(8)]',
  `totalgastomatprima` DECIMAL(15,2) NULL COMMENT 'Paradox: TotalGastoMatPrima [Currency(8)]',
  `salariobase` DECIMAL(15,2) NULL COMMENT 'Paradox: SalarioBase [Currency(8)]',
  `salarioencargos` DECIMAL(15,2) NULL COMMENT 'Paradox: SalarioEncargos [Currency(8)]',
  `totalhorasrs` DECIMAL(15,2) NULL COMMENT 'Paradox: TotalHorasRS [Currency(8)]',
  `gastostotais` DECIMAL(15,2) NULL COMMENT 'Paradox: GastosTotais [Currency(8)]',
  `recebtotais` DECIMAL(15,2) NULL COMMENT 'Paradox: RecebTotais [Currency(8)]',
  `lucroobra` DECIMAL(15,2) NULL COMMENT 'Paradox: LucroObra [Currency(8)]',
  `tipo` VARCHAR(3) NULL COMMENT 'Paradox: Tipo [Alpha(3)]',
  `previsao` DECIMAL(15,4) NULL COMMENT 'Paradox: Previsao [Number(8)]',
  `posicao` VARCHAR(20) NULL COMMENT 'Paradox: Posicao [Alpha(20)]',
  `previsaokg` DECIMAL(15,4) NULL COMMENT 'Paradox: PrevisaoKg [Number(8)]',
  `valortotalprevisto` DECIMAL(15,2) NULL COMMENT 'Paradox: ValorTotalPrevisto [Currency(8)]',
  `porcmedido` DECIMAL(15,4) NULL COMMENT 'Paradox: PorcMedido [Number(8)]',
  `porcfaturado` DECIMAL(15,4) NULL COMMENT 'Paradox: PorcFaturado [Number(8)]',
  `porcpago` DECIMAL(15,4) NULL COMMENT 'Paradox: PorcPago [Number(8)]',
  `origem_arquivo` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0=BANCOS (Producao), 1=Arquivo (Historico)',
  PRIMARY KEY (`codigo`),
  KEY `idx_obra_fechamentos_1` (`obra`, `codigo`),
  KEY `idx_obra_fechamentos_2` (`endereco`, `codigo`),
  KEY `idx_obra_fechamentos_origem` (`origem_arquivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Fechamento gerencial e lucratividade de obras (BANCOS + Arquivo)';

-- ----------------------------------------------------------------------------
-- Tabela: obra_fechamento_propostas (Origem Paradox: fechaobraNprop.DB + Arquivo\fechaobraNprop.DB)
-- Domínio: Obras | Vínculo entre fechamento de obra e propostas (BANCOS + Arquivo)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `obra_fechamento_propostas` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [Number(8)]',
  `codprop` INT NULL COMMENT 'Paradox: CodProp [Number(8)]',
  `nproposta` VARCHAR(20) NULL COMMENT 'Paradox: NProposta [Alpha(10)]',
  `codfechaobra` INT NULL COMMENT 'Paradox: Codfechaobra [Number(8)]',
  `origem_arquivo` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0=BANCOS (Producao), 1=Arquivo (Historico)',
  PRIMARY KEY (`codigo`),
  KEY `idx_obra_fechamento_propostas_1` (`codfechaobra`, `codigo`),
  KEY `idx_obra_fechamento_propostas_origem` (`origem_arquivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Vínculo entre fechamento de obra e propostas (BANCOS + Arquivo)';

-- ----------------------------------------------------------------------------
-- Tabela: obra_fechamento_produtos (Origem Paradox: fechaObraProd.DB + Arquivo\fechaObraProd.DB)
-- Domínio: Obras | Detalhamento de produtos no fechamento de obra (BANCOS + Arquivo)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `obra_fechamento_produtos` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [Number(8)]',
  `codfecha` INT NULL COMMENT 'Paradox: Codfecha [Number(8)]',
  `previsao` DECIMAL(15,4) NULL COMMENT 'Paradox: Previsao [Number(8)]',
  `codmat` INT NULL COMMENT 'Paradox: Codmat [Number(8)]',
  `material` VARCHAR(100) NULL COMMENT 'Paradox: Material [Alpha(100)]',
  `codcor` INT NULL COMMENT 'Paradox: Codcor [Number(8)]',
  `cor` VARCHAR(50) NULL COMMENT 'Paradox: Cor [Alpha(50)]',
  `realizado` DECIMAL(15,4) NULL COMMENT 'Paradox: Realizado [Number(8)]',
  `valorm2` DECIMAL(15,2) NULL COMMENT 'Paradox: Valorm2 [Currency(8)]',
  `faturado` DECIMAL(15,4) NULL COMMENT 'Paradox: Faturado [Number(8)]',
  `excedou` DECIMAL(15,4) NULL COMMENT 'Paradox: Excedou [Number(8)]',
  `consumo` DECIMAL(15,4) NULL COMMENT 'Paradox: Consumo [Number(8)]',
  `totalkgrm2` DECIMAL(15,4) NULL COMMENT 'Paradox: Totalkgrm2 [Number(8)]',
  `origem_arquivo` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0=BANCOS (Producao), 1=Arquivo (Historico)',
  PRIMARY KEY (`codigo`),
  KEY `idx_obra_fechamento_produtos_1` (`codfecha`, `codigo`),
  KEY `idx_obra_fechamento_produtos_origem` (`origem_arquivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Detalhamento de produtos no fechamento de obra (BANCOS + Arquivo)';

-- ----------------------------------------------------------------------------
-- Tabela: obra_fechamento_funcionarios (Origem Paradox: fechaObra_func.DB)
-- Domínio: Obras | Mobilização e reserva de funcionários por obra
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `obra_fechamento_funcionarios` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [AutoInc(4)]',
  `codfunc` INT NULL COMMENT 'Paradox: Codfunc [Number(8)]',
  `codfechaobra` INT NULL COMMENT 'Paradox: Codfechaobra [Number(8)]',
  `codproposta` INT NULL COMMENT 'Paradox: Codproposta [Number(8)]',
  `datasaida` DATE NULL COMMENT 'Paradox: DataSaida [Date(4)]',
  `obs` VARCHAR(240) NULL COMMENT 'Paradox: Obs [Alpha(240)]',
  `dataentrada` DATE NULL COMMENT 'Paradox: DataEntrada [Date(4)]',
  `reserva` VARCHAR(1) NULL COMMENT 'Paradox: Reserva [Alpha(1)]',
  PRIMARY KEY (`codigo`),
  KEY `idx_obra_fechamento_funcionarios_1` (`codfunc`, `codigo`),
  KEY `idx_obra_fechamento_funcionarios_2` (`codfechaobra`, `codigo`),
  KEY `idx_obra_fechamento_funcionarios_3` (`codproposta`, `codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Mobilização e reserva de funcionários por obra';

-- ----------------------------------------------------------------------------
-- Tabela: fat_faturamentos (Origem Paradox: faturamento.DB + Arquivo\faturamento.DB)
-- Domínio: Faturamento | Cabeçalho de faturamentos de pedidos/medições (BANCOS + Arquivo)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fat_faturamentos` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [Number(8)]',
  `codfatn` VARCHAR(15) NULL COMMENT 'Paradox: Codfatn [Alpha(15)]',
  `codproposta` INT NULL COMMENT 'Paradox: Codproposta [Number(8)]',
  `codcliente` INT NULL COMMENT 'Paradox: Codcliente [Number(8)]',
  `fatnum` INT NULL COMMENT 'Paradox: Fatnum [Number(8)]',
  `desc1` DECIMAL(15,2) NULL COMMENT 'Paradox: Desc1 [Currency(8)]',
  `desc2` DECIMAL(15,2) NULL COMMENT 'Paradox: Desc2 [Currency(8)]',
  `desc3` DECIMAL(15,2) NULL COMMENT 'Paradox: Desc3 [Currency(8)]',
  `desc4` DECIMAL(15,2) NULL COMMENT 'Paradox: Desc4 [Currency(8)]',
  `desc5` DECIMAL(15,2) NULL COMMENT 'Paradox: Desc5 [Currency(8)]',
  `desc6` DECIMAL(15,2) NULL COMMENT 'Paradox: Desc6 [Currency(8)]',
  `descdesc1` VARCHAR(100) NULL COMMENT 'Paradox: Descdesc1 [Alpha(100)]',
  `descdesc2` VARCHAR(100) NULL COMMENT 'Paradox: Descdesc2 [Alpha(100)]',
  `descdesc3` VARCHAR(100) NULL COMMENT 'Paradox: Descdesc3 [Alpha(100)]',
  `descdesc4` VARCHAR(100) NULL COMMENT 'Paradox: Descdesc4 [Alpha(100)]',
  `descdesc5` VARCHAR(100) NULL COMMENT 'Paradox: Descdesc5 [Alpha(100)]',
  `descdesc6` VARCHAR(100) NULL COMMENT 'Paradox: Descdesc6 [Alpha(100)]',
  `acres1` DECIMAL(15,2) NULL COMMENT 'Paradox: Acres1 [Currency(8)]',
  `acres2` DECIMAL(15,2) NULL COMMENT 'Paradox: Acres2 [Currency(8)]',
  `acres3` DECIMAL(15,2) NULL COMMENT 'Paradox: Acres3 [Currency(8)]',
  `acres4` DECIMAL(15,2) NULL COMMENT 'Paradox: Acres4 [Currency(8)]',
  `descacres1` VARCHAR(100) NULL COMMENT 'Paradox: Descacres1 [Alpha(100)]',
  `descacres2` VARCHAR(100) NULL COMMENT 'Paradox: Descacres2 [Alpha(100)]',
  `descacres3` VARCHAR(100) NULL COMMENT 'Paradox: Descacres3 [Alpha(100)]',
  `descacres4` VARCHAR(100) NULL COMMENT 'Paradox: Descacres4 [Alpha(100)]',
  `totalbruto` DECIMAL(15,2) NULL COMMENT 'Paradox: Totalbruto [Currency(8)]',
  `totalacres` DECIMAL(15,2) NULL COMMENT 'Paradox: Totalacres [Currency(8)]',
  `totaldesc` DECIMAL(15,2) NULL COMMENT 'Paradox: Totaldesc [Currency(8)]',
  `totalliquido` DECIMAL(15,2) NULL COMMENT 'Paradox: Totalliquido [Currency(8)]',
  `obsfat` LONGTEXT NULL COMMENT 'Paradox: Obsfat [MemoBlob(250)]',
  `metragemtotal` DECIMAL(15,4) NULL COMMENT 'Paradox: Metragemtotal [Number(8)]',
  `razaofat` VARCHAR(100) NULL COMMENT 'Paradox: Razaofat [Alpha(100)]',
  `endfat` VARCHAR(100) NULL COMMENT 'Paradox: Endfat [Alpha(100)]',
  `cidfat` VARCHAR(50) NULL COMMENT 'Paradox: Cidfat [Alpha(50)]',
  `cepfat` VARCHAR(15) NULL COMMENT 'Paradox: Cepfat [Alpha(15)]',
  `estfat` VARCHAR(4) NULL COMMENT 'Paradox: Estfat [Alpha(4)]',
  `inscfat` VARCHAR(30) NULL COMMENT 'Paradox: Inscfat [Alpha(30)]',
  `cnpjfat` VARCHAR(30) NULL COMMENT 'Paradox: Cnpjfat [Alpha(30)]',
  `datafaturamento` DATE NULL COMMENT 'Paradox: Datafaturamento [Date(4)]',
  `codcondfat` INT NULL COMMENT 'Paradox: Codcondfat [Number(8)]',
  `local` VARCHAR(50) NULL COMMENT 'Paradox: LOCAL [Alpha(50)]',
  `medicaon` DECIMAL(15,4) NULL COMMENT 'Paradox: MEDICAON [Number(8)]',
  `medicaocod` DECIMAL(15,4) NULL COMMENT 'Paradox: MEDICAOCOD [Number(8)]',
  `descserv` LONGTEXT NULL COMMENT 'Paradox: DescServ [MemoBlob(250)]',
  `obsdesc1` VARCHAR(100) NULL COMMENT 'Paradox: OBSDESC1 [Alpha(100)]',
  `obsdesc2` VARCHAR(100) NULL COMMENT 'Paradox: OBSDESC2 [Alpha(100)]',
  `obsdesc3` VARCHAR(100) NULL COMMENT 'Paradox: OBSDESC3 [Alpha(100)]',
  `origem_arquivo` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0=BANCOS (Producao), 1=Arquivo (Historico)',
  PRIMARY KEY (`codigo`),
  KEY `idx_fat_faturamentos_1` (`codproposta`, `codigo`),
  KEY `idx_fat_faturamentos_2` (`codcliente`, `codigo`),
  KEY `idx_fat_faturamentos_3` (`fatnum`, `codigo`),
  KEY `idx_fat_faturamentos_origem` (`origem_arquivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Cabeçalho de faturamentos de pedidos/medições (BANCOS + Arquivo)';

-- ----------------------------------------------------------------------------
-- Tabela: fat_faturamento_itens (Origem Paradox: faturProd.DB + Arquivo\faturProd.DB)
-- Domínio: Faturamento | Itens faturados (BANCOS + Arquivo)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fat_faturamento_itens` (
  `codprodfat` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codprodfat [Number(8)]',
  `codfat` VARCHAR(20) NULL COMMENT 'Paradox: Codfat [Alpha(10)]',
  `codproposta` INT NULL COMMENT 'Paradox: Codproposta [Number(8)]',
  `qtde` DECIMAL(15,4) NULL COMMENT 'Paradox: Qtde [Number(8)]',
  `unid` VARCHAR(5) NULL COMMENT 'Paradox: Unid [Alpha(5)]',
  `unitario` DECIMAL(15,2) NULL COMMENT 'Paradox: Unitario [Currency(8)]',
  `total` DECIMAL(15,2) NULL COMMENT 'Paradox: Total [Currency(8)]',
  `codprod` INT NULL COMMENT 'Paradox: Codprod [Number(8)]',
  `descprod` VARCHAR(50) NULL COMMENT 'Paradox: Descprod [Alpha(50)]',
  `origem_arquivo` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0=BANCOS (Producao), 1=Arquivo (Historico)',
  PRIMARY KEY (`codprodfat`),
  KEY `idx_fat_faturamento_itens_1` (`codfat`, `codprodfat`),
  KEY `idx_fat_faturamento_itens_2` (`codproposta`, `codprodfat`),
  KEY `idx_fat_faturamento_itens_3` (`codprod`, `codprodfat`),
  KEY `idx_fat_faturamento_itens_origem` (`origem_arquivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Itens faturados (BANCOS + Arquivo)';

-- ----------------------------------------------------------------------------
-- Tabela: fin_contas_receber (Origem Paradox: dupreceber.DB + Arquivo\dupreceber.DB)
-- Domínio: Financeiro | Duplicatas / Contas a Receber (BANCOS + Arquivo)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fin_contas_receber` (
  `codigodup` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigodup [AutoInc(4)]',
  `codigopedido` INT NULL COMMENT 'Paradox: Codigopedido [Number(8)]',
  `codpedido2` VARCHAR(20) NULL COMMENT 'Paradox: Codpedido2 [Alpha(10)]',
  `codcliente` INT NULL COMMENT 'Paradox: Codcliente [Number(8)]',
  `razaosocial` VARCHAR(100) NULL COMMENT 'Paradox: RazaoSocial [Alpha(100)]',
  `codvendedor` VARCHAR(20) NULL COMMENT 'Paradox: Codvendedor [Alpha(20)]',
  `dataemissaoped` DATE NULL COMMENT 'Paradox: Dataemissaoped [Date(4)]',
  `condpagto` DECIMAL(15,4) NULL COMMENT 'Paradox: Condpagto [Number(8)]',
  `parcelamento` INT NULL COMMENT 'Paradox: Parcelamento [Number(8)]',
  `vencimento` DATE NULL COMMENT 'Paradox: Vencimento [Date(4)]',
  `valor` DECIMAL(15,2) NULL COMMENT 'Paradox: Valor [Number(8)]',
  `obs` VARCHAR(100) NULL COMMENT 'Paradox: Obs [Alpha(100)]',
  `dupnumero` VARCHAR(10) NULL COMMENT 'Paradox: DUPNUMERO [Alpha(10)]',
  `datapgto` DATE NULL COMMENT 'Paradox: Datapgto [Date(4)]',
  `local` VARCHAR(20) NULL COMMENT 'Paradox: Local [Alpha(20)]',
  `posicao` VARCHAR(1) NULL COMMENT 'Paradox: Posicao [Alpha(1)]',
  `ultima` VARCHAR(1) NULL COMMENT 'Paradox: Ultima [Alpha(1)]',
  `juros` DECIMAL(15,2) NULL COMMENT 'Paradox: Juros [Number(8)]',
  `desconto` DECIMAL(15,2) NULL COMMENT 'Paradox: Desconto [Number(8)]',
  `totalpago` DECIMAL(15,2) NULL COMMENT 'Paradox: Totalpago [Number(8)]',
  `faltapagar` DECIMAL(15,2) NULL COMMENT 'Paradox: Faltapagar [Number(8)]',
  `origem_arquivo` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0=BANCOS (Producao), 1=Arquivo (Historico)',
  PRIMARY KEY (`codigodup`),
  KEY `idx_fin_contas_receber_1` (`dupnumero`, `codigodup`),
  KEY `idx_fin_contas_receber_2` (`vencimento`, `codigodup`),
  KEY `idx_fin_contas_receber_3` (`razaosocial`, `codigodup`),
  KEY `idx_fin_contas_receber_4` (`codpedido2`, `codigodup`),
  KEY `idx_fin_contas_receber_origem` (`origem_arquivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Duplicatas / Contas a Receber (BANCOS + Arquivo)';

-- ----------------------------------------------------------------------------
-- Tabela: fin_plano_faturamento (Origem Paradox: planofaturamento.DB)
-- Domínio: Financeiro | Previsão/plano de faturamento por obra
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fin_plano_faturamento` (
  `codigodup` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigodup [AutoInc(4)]',
  `codigopedido` INT NULL COMMENT 'Paradox: Codigopedido [Number(8)]',
  `codpedido2` VARCHAR(20) NULL COMMENT 'Paradox: Codpedido2 [Alpha(10)]',
  `codcliente` INT NULL COMMENT 'Paradox: Codcliente [Number(8)]',
  `razaosocial` VARCHAR(100) NULL COMMENT 'Paradox: RazaoSocial [Alpha(100)]',
  `codvendedor` VARCHAR(20) NULL COMMENT 'Paradox: Codvendedor [Alpha(20)]',
  `dataemissaoped` DATE NULL COMMENT 'Paradox: Dataemissaoped [Date(4)]',
  `condpagto` DECIMAL(15,4) NULL COMMENT 'Paradox: Condpagto [Number(8)]',
  `parcelamento` INT NULL COMMENT 'Paradox: Parcelamento [Number(8)]',
  `vencimento` DATE NULL COMMENT 'Paradox: Vencimento [Date(4)]',
  `valor` DECIMAL(15,2) NULL COMMENT 'Paradox: Valor [Number(8)]',
  `obs` VARCHAR(100) NULL COMMENT 'Paradox: Obs [Alpha(100)]',
  `dupnumero` VARCHAR(10) NULL COMMENT 'Paradox: DUPNUMERO [Alpha(10)]',
  `datapgto` DATE NULL COMMENT 'Paradox: Datapgto [Date(4)]',
  `local` VARCHAR(20) NULL COMMENT 'Paradox: Local [Alpha(20)]',
  `posicao` VARCHAR(1) NULL COMMENT 'Paradox: Posicao [Alpha(1)]',
  `ultima` VARCHAR(1) NULL COMMENT 'Paradox: Ultima [Alpha(1)]',
  `juros` DECIMAL(15,2) NULL COMMENT 'Paradox: Juros [Number(8)]',
  `desconto` DECIMAL(15,2) NULL COMMENT 'Paradox: Desconto [Number(8)]',
  `totalpago` DECIMAL(15,2) NULL COMMENT 'Paradox: Totalpago [Number(8)]',
  `faltapagar` DECIMAL(15,2) NULL COMMENT 'Paradox: Faltapagar [Number(8)]',
  PRIMARY KEY (`codigodup`),
  KEY `idx_fin_plano_faturamento_1` (`codpedido2`, `codigodup`),
  KEY `idx_fin_plano_faturamento_2` (`razaosocial`, `codigodup`),
  KEY `idx_fin_plano_faturamento_3` (`vencimento`, `codigodup`),
  KEY `idx_fin_plano_faturamento_4` (`dupnumero`, `codigodup`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Previsão/plano de faturamento por obra';

-- ----------------------------------------------------------------------------
-- Tabela: fin_compras_fornecedor (Origem Paradox: Comprafor.DB)
-- Domínio: Financeiro | Pedidos e confirmações financeiras de compras a fornecedores
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fin_compras_fornecedor` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [Number(8)]',
  `cod2pedido` VARCHAR(15) NULL COMMENT 'Paradox: Cod2Pedido [Alpha(15)]',
  `codcliente` INT NULL COMMENT 'Paradox: CodCliente [Number(8)]',
  `codfornecedor` INT NULL COMMENT 'Paradox: CodFornecedor [Number(8)]',
  `codvendedor` INT NULL COMMENT 'Paradox: CodVendedor [Number(8)]',
  `codcondpag` INT NULL COMMENT 'Paradox: CodCondPag [Number(8)]',
  `codtransporte` INT NULL COMMENT 'Paradox: CodTransporte [Number(8)]',
  `codprazo` INT NULL COMMENT 'Paradox: CodPrazo [Number(8)]',
  `txicms` VARCHAR(80) NULL COMMENT 'Paradox: TxIcms [Alpha(80)]',
  `frete` DECIMAL(15,2) NULL COMMENT 'Paradox: Frete [Number(8)]',
  `obscliente1` LONGTEXT NULL COMMENT 'Paradox: ObsCliente1 [MemoBlob(250)]',
  `obsfornecedor` LONGTEXT NULL COMMENT 'Paradox: ObsFornecedor [MemoBlob(250)]',
  `obsdemonstra` LONGTEXT NULL COMMENT 'Paradox: ObsDemonstra [MemoBlob(250)]',
  `tabelacliente` VARCHAR(1) NULL COMMENT 'Paradox: TabelaCliente [Alpha(1)]',
  `valordesc1` DECIMAL(15,2) NULL COMMENT 'Paradox: ValorDesc1 [Number(8)]',
  `valordesc2` DECIMAL(15,2) NULL COMMENT 'Paradox: ValorDesc2 [Number(8)]',
  `valordesc3` DECIMAL(15,2) NULL COMMENT 'Paradox: ValorDesc3 [Number(8)]',
  `valordesc4` DECIMAL(15,2) NULL COMMENT 'Paradox: ValorDesc4 [Number(8)]',
  `valordesc5` DECIMAL(15,2) NULL COMMENT 'Paradox: ValorDesc5 [Number(8)]',
  `descdesc1` VARCHAR(100) NULL COMMENT 'Paradox: DescDesc1 [Alpha(100)]',
  `descdesc2` VARCHAR(100) NULL COMMENT 'Paradox: DescDesc2 [Alpha(100)]',
  `descdesc3` VARCHAR(100) NULL COMMENT 'Paradox: DescDesc3 [Alpha(100)]',
  `descdesc4` VARCHAR(100) NULL COMMENT 'Paradox: DescDesc4 [Alpha(100)]',
  `descdesc5` VARCHAR(100) NULL COMMENT 'Paradox: DescDesc5 [Alpha(100)]',
  `totaldesconto` DECIMAL(15,2) NULL COMMENT 'Paradox: TotalDesconto [Number(8)]',
  `datasaida` DATE NULL COMMENT 'Paradox: DataSaida [Date(4)]',
  `prevdescarga` DATE NULL COMMENT 'Paradox: PrevDescarga [Date(4)]',
  `datavencimento` DATE NULL COMMENT 'Paradox: DataVencimento [Date(4)]',
  `valorbruto` DECIMAL(15,2) NULL COMMENT 'Paradox: ValorBruto [Number(8)]',
  `valorliquido` DECIMAL(15,2) NULL COMMENT 'Paradox: ValorLiquido [Number(8)]',
  `razaoclinota` VARCHAR(100) NULL COMMENT 'Paradox: Razaoclinota [Alpha(100)]',
  `endereconota` VARCHAR(200) NULL COMMENT 'Paradox: Endereconota [Alpha(200)]',
  `cgcinscnota` VARCHAR(100) NULL COMMENT 'Paradox: Cgcinscnota [Alpha(100)]',
  `ipi` DECIMAL(15,2) NULL COMMENT 'Paradox: Ipi [Number(8)]',
  `acrescimo1` DECIMAL(15,2) NULL COMMENT 'Paradox: Acrescimo1 [Number(8)]',
  `acrescimo2` DECIMAL(15,2) NULL COMMENT 'Paradox: Acrescimo2 [Number(8)]',
  `descipi` VARCHAR(20) NULL COMMENT 'Paradox: Descipi [Alpha(20)]',
  `descacres1` VARCHAR(20) NULL COMMENT 'Paradox: Descacres1 [Alpha(20)]',
  `descacres2` VARCHAR(20) NULL COMMENT 'Paradox: Descacres2 [Alpha(20)]',
  `totalacrescimo` DECIMAL(15,2) NULL COMMENT 'Paradox: Totalacrescimo [Number(8)]',
  `endretirada` VARCHAR(100) NULL COMMENT 'Paradox: Endretirada [Alpha(100)]',
  `cidaderetirada` VARCHAR(50) NULL COMMENT 'Paradox: Cidaderetirada [Alpha(50)]',
  `entadoretirada` VARCHAR(50) NULL COMMENT 'Paradox: Entadoretirada [Alpha(50)]',
  `cepretirada` VARCHAR(25) NULL COMMENT 'Paradox: Cepretirada [Alpha(25)]',
  `incluirretirada` VARCHAR(1) NULL COMMENT 'Paradox: Incluirretirada [Alpha(1)]',
  `totalfornecedor` DECIMAL(15,2) NULL COMMENT 'Paradox: Totalfornecedor [Number(8)]',
  `liquidado` VARCHAR(1) NULL COMMENT 'Paradox: Liquidado [Alpha(1)]',
  `nomeclienteped` VARCHAR(100) NULL COMMENT 'Paradox: Nomeclienteped [Alpha(100)]',
  `nomevendped` VARCHAR(100) NULL COMMENT 'Paradox: Nomevendped [Alpha(100)]',
  `nomecondpagto` VARCHAR(50) NULL COMMENT 'Paradox: Nomecondpagto [Alpha(50)]',
  `nometrans` VARCHAR(50) NULL COMMENT 'Paradox: Nometrans [Alpha(50)]',
  `nomeprazo` VARCHAR(50) NULL COMMENT 'Paradox: NomePrazo [Alpha(50)]',
  `nomefornecedor` VARCHAR(100) NULL COMMENT 'Paradox: NomeFornecedor [Alpha(100)]',
  `pgtoforn` VARCHAR(30) NULL COMMENT 'Paradox: PgtoForn [Alpha(30)]',
  `prazoentforn` VARCHAR(30) NULL COMMENT 'Paradox: PrazoentForn [Alpha(30)]',
  `nomeforretirada` VARCHAR(100) NULL COMMENT 'Paradox: Nomeforretirada [Alpha(100)]',
  `datafechamento` DATE NULL COMMENT 'Paradox: Datafechamento [Date(4)]',
  `comissaomad` DECIMAL(15,2) NULL COMMENT 'Paradox: Comissaomad [Number(8)]',
  `valordesc6` DECIMAL(15,2) NULL COMMENT 'Paradox: Valordesc6 [Number(8)]',
  `descdesc6` VARCHAR(20) NULL COMMENT 'Paradox: Descdesc6 [Alpha(20)]',
  `nffornecedor` VARCHAR(20) NULL COMMENT 'Paradox: Nffornecedor [Alpha(20)]',
  `pedidon` VARCHAR(10) NULL COMMENT 'Paradox: PedidoN [Alpha(10)]',
  `datapedido` DATE NULL COMMENT 'Paradox: Datapedido [Date(4)]',
  `nomefornf` VARCHAR(30) NULL COMMENT 'Paradox: Nomefornf [Alpha(30)]',
  PRIMARY KEY (`codigo`),
  KEY `idx_fin_compras_fornecedor_1` (`pedidon`, `codigo`),
  KEY `idx_fin_compras_fornecedor_2` (`razaoclinota`, `codigo`),
  KEY `idx_fin_compras_fornecedor_3` (`datasaida`, `codigo`),
  KEY `idx_fin_compras_fornecedor_4` (`nomevendped`, `codigo`),
  KEY `idx_fin_compras_fornecedor_5` (`nomefornecedor`, `codigo`),
  KEY `idx_fin_compras_fornecedor_6` (`nomeclienteped`, `codigo`),
  KEY `idx_fin_compras_fornecedor_7` (`codcliente`, `codigo`),
  KEY `idx_fin_compras_fornecedor_8` (`cod2pedido`, `codigo`),
  KEY `idx_fin_compras_fornecedor_9` (`codvendedor`, `codigo`),
  KEY `idx_fin_compras_fornecedor_10` (`codfornecedor`, `codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Pedidos e confirmações financeiras de compras a fornecedores';

-- ----------------------------------------------------------------------------
-- Tabela: fin_compra_fornecedor_itens (Origem Paradox: Prodcomprafor.DB)
-- Domínio: Financeiro | Itens de pedidos de compra a fornecedores
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fin_compra_fornecedor_itens` (
  `codigoprodped` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigoprodped [Number(8)]',
  `codpedido1` INT NULL COMMENT 'Paradox: Codpedido1 [Number(8)]',
  `cod2pedido` VARCHAR(15) NULL COMMENT 'Paradox: Cod2Pedido [Alpha(15)]',
  `produto` INT NULL COMMENT 'Paradox: Produto [Number(8)]',
  `quant` DECIMAL(15,4) NULL COMMENT 'Paradox: Quant [Number(8)]',
  `valorfor` DECIMAL(15,2) NULL COMMENT 'Paradox: ValorFor [Number(8)]',
  `totalfor` DECIMAL(15,2) NULL COMMENT 'Paradox: Totalfor [Number(8)]',
  `obsproduto` VARCHAR(100) NULL COMMENT 'Paradox: Obsproduto [Alpha(100)]',
  `comp` VARCHAR(1) NULL COMMENT 'Paradox: Comp [Alpha(1)]',
  `valorcli` DECIMAL(15,2) NULL COMMENT 'Paradox: Valorcli [Number(8)]',
  `totalcli` DECIMAL(15,2) NULL COMMENT 'Paradox: Totalcli [Number(8)]',
  `descprod` VARCHAR(100) NULL COMMENT 'Paradox: Descprod [Alpha(100)]',
  `dataentrada` DATE NULL COMMENT 'Paradox: Dataentrada [Date(4)]',
  PRIMARY KEY (`codigoprodped`),
  KEY `idx_fin_compra_fornecedor_itens_1` (`codpedido1`, `codigoprodped`),
  KEY `idx_fin_compra_fornecedor_itens_2` (`produto`, `codigoprodped`),
  KEY `idx_fin_compra_fornecedor_itens_3` (`cod2pedido`, `codigoprodped`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Itens de pedidos de compra a fornecedores';

-- ----------------------------------------------------------------------------
-- Tabela: fin_contas_pagar (Origem Paradox: dupPAGAR.DB)
-- Domínio: Financeiro | Duplicatas / Contas a Pagar
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fin_contas_pagar` (
  `codigodup` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigodup [AutoInc(4)]',
  `codigopedido` INT NULL COMMENT 'Paradox: Codigopedido [Number(8)]',
  `codpedido2` VARCHAR(20) NULL COMMENT 'Paradox: Codpedido2 [Alpha(10)]',
  `codcliente` INT NULL COMMENT 'Paradox: Codcliente [Number(8)]',
  `razaosocial` VARCHAR(100) NULL COMMENT 'Paradox: RazaoSocial [Alpha(100)]',
  `codvendedor` INT NULL COMMENT 'Paradox: Codvendedor [Number(8)]',
  `dataemissaoped` DATE NULL COMMENT 'Paradox: Dataemissaoped [Date(4)]',
  `condpagto` DECIMAL(15,4) NULL COMMENT 'Paradox: Condpagto [Number(8)]',
  `parcelamento` INT NULL COMMENT 'Paradox: Parcelamento [Number(8)]',
  `vencimento` DATE NULL COMMENT 'Paradox: Vencimento [Date(4)]',
  `valor` DECIMAL(15,2) NULL COMMENT 'Paradox: Valor [Number(8)]',
  `obs` VARCHAR(100) NULL COMMENT 'Paradox: Obs [Alpha(100)]',
  `dupnumero` VARCHAR(10) NULL COMMENT 'Paradox: DUPNUMERO [Alpha(10)]',
  `datapgto` DATE NULL COMMENT 'Paradox: Datapgto [Date(4)]',
  `local` VARCHAR(20) NULL COMMENT 'Paradox: Local [Alpha(20)]',
  `posicao` VARCHAR(1) NULL COMMENT 'Paradox: Posicao [Alpha(1)]',
  `ultima` VARCHAR(1) NULL COMMENT 'Paradox: Ultima [Alpha(1)]',
  `juros` DECIMAL(15,2) NULL COMMENT 'Paradox: Juros [Number(8)]',
  `desconto` DECIMAL(15,2) NULL COMMENT 'Paradox: Desconto [Number(8)]',
  `totalpago` DECIMAL(15,2) NULL COMMENT 'Paradox: Totalpago [Number(8)]',
  `faltapagar` DECIMAL(15,2) NULL COMMENT 'Paradox: Faltapagar [Number(8)]',
  `formapgto` VARCHAR(30) NULL COMMENT 'Paradox: Formapgto [Alpha(30)]',
  PRIMARY KEY (`codigodup`),
  KEY `idx_fin_contas_pagar_1` (`razaosocial`, `codigodup`),
  KEY `idx_fin_contas_pagar_2` (`codpedido2`, `codigodup`),
  KEY `idx_fin_contas_pagar_3` (`vencimento`, `codigodup`),
  KEY `idx_fin_contas_pagar_4` (`dupnumero`, `codigodup`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Duplicatas / Contas a Pagar';

-- ----------------------------------------------------------------------------
-- Tabela: fin_despesas_fixas (Origem Paradox: caddespfixa.DB)
-- Domínio: Financeiro | Cadastro e quitação de despesas fixas mensais
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fin_despesas_fixas` (
  `coddespfixa` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Coddespfixa [Number(8)]',
  `descricao` VARCHAR(100) NULL COMMENT 'Paradox: Descricao [Alpha(100)]',
  `mes` VARCHAR(20) NULL COMMENT 'Paradox: Mes [Alpha(20)]',
  `valor` DECIMAL(15,2) NULL COMMENT 'Paradox: Valor [Currency(8)]',
  `obs` LONGTEXT NULL COMMENT 'Paradox: Obs [MemoBlob(250)]',
  `posicao` VARCHAR(1) NULL COMMENT 'Paradox: Posicao [Alpha(1)]',
  `valorpago` DECIMAL(15,2) NULL COMMENT 'Paradox: Valorpago [Currency(8)]',
  `juros` DECIMAL(15,2) NULL COMMENT 'Paradox: Juros [Currency(8)]',
  `desconto` DECIMAL(15,2) NULL COMMENT 'Paradox: Desconto [Currency(8)]',
  `vencimento` DATE NULL COMMENT 'Paradox: Vencimento [Date(4)]',
  `datapagamento` DATE NULL COMMENT 'Paradox: Datapagamento [Date(4)]',
  PRIMARY KEY (`coddespfixa`),
  KEY `idx_fin_despesas_fixas_1` (`descricao`, `coddespfixa`),
  KEY `idx_fin_despesas_fixas_2` (`mes`, `coddespfixa`),
  KEY `idx_fin_despesas_fixas_3` (`vencimento`, `coddespfixa`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Cadastro e quitação de despesas fixas mensais';

-- ----------------------------------------------------------------------------
-- Tabela: fin_resumo_despesas (Origem Paradox: Tabtotdespres.DB)
-- Domínio: Financeiro | Totalizador gerencial de despesas vs faturamento
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fin_resumo_despesas` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [AutoInc(4)]',
  `dataini` DATE NULL COMMENT 'Paradox: Dataini [Date(4)]',
  `datafim` DATE NULL COMMENT 'Paradox: Datafim [Date(4)]',
  `totrecibos` DECIMAL(15,2) NULL COMMENT 'Paradox: Totrecibos [Currency(8)]',
  `totfat` DECIMAL(15,2) NULL COMMENT 'Paradox: TotFat [Currency(8)]',
  `totvenda` DECIMAL(15,2) NULL COMMENT 'Paradox: TotVenda [Currency(8)]',
  `totgeral` DECIMAL(15,2) NULL COMMENT 'Paradox: TotGeral [Currency(8)]',
  `totdesp` DECIMAL(15,2) NULL COMMENT 'Paradox: TotDesp [Currency(8)]',
  `outdesp` DECIMAL(15,2) NULL COMMENT 'Paradox: OutDesp [Currency(8)]',
  `medfat` DECIMAL(15,2) NULL COMMENT 'Paradox: MedFat [Currency(8)]',
  `meddesp` DECIMAL(15,2) NULL COMMENT 'Paradox: MedDesp [Currency(8)]',
  `porcdesp` DECIMAL(15,4) NULL COMMENT 'Paradox: PorcDesp [Number(8)]',
  `obs` LONGTEXT NULL COMMENT 'Paradox: Obs [MemoBlob(250)]',
  PRIMARY KEY (`codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Totalizador gerencial de despesas vs faturamento';

-- ----------------------------------------------------------------------------
-- Tabela: fin_resumo_despesa_itens (Origem Paradox: tabtotaldesp.DB)
-- Domínio: Financeiro | Itens do totalizador gerencial de despesas
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fin_resumo_despesa_itens` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [AutoInc(4)]',
  `dataini` DATE NULL COMMENT 'Paradox: Dataini [Date(4)]',
  `datafim` DATE NULL COMMENT 'Paradox: Datafim [Date(4)]',
  `nmes` INT NULL COMMENT 'Paradox: Nmes [Number(8)]',
  `despesa` VARCHAR(100) NULL COMMENT 'Paradox: Despesa [Alpha(100)]',
  `totaldesp` DECIMAL(15,2) NULL COMMENT 'Paradox: TotalDesp [Currency(8)]',
  `porc` DECIMAL(15,4) NULL COMMENT 'Paradox: Porc [Number(8)]',
  `codres` INT NULL COMMENT 'Paradox: Codres [Number(8)]',
  PRIMARY KEY (`codigo`),
  KEY `idx_fin_resumo_despesa_itens_1` (`despesa`, `codigo`),
  KEY `idx_fin_resumo_despesa_itens_2` (`codres`, `codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Itens do totalizador gerencial de despesas';

-- ----------------------------------------------------------------------------
-- Tabela: fin_comissao_meses (Origem Paradox: comimes.DB)
-- Domínio: Financeiro | Fechamento mensal de comissões por vendedor
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fin_comissao_meses` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [AutoInc(4)]',
  `codmes` VARCHAR(20) NULL COMMENT 'Paradox: Codmes [Alpha(20)]',
  `obs` LONGTEXT NULL COMMENT 'Paradox: Obs [MemoBlob(250)]',
  `codvend` INT NULL COMMENT 'Paradox: Codvend [Number(8)]',
  PRIMARY KEY (`codigo`),
  KEY `idx_fin_comissao_meses_1` (`codmes`, `codigo`),
  KEY `idx_fin_comissao_meses_2` (`codvend`, `codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Fechamento mensal de comissões por vendedor';

-- ----------------------------------------------------------------------------
-- Tabela: fin_comissao_itens (Origem Paradox: comvendedor.DB)
-- Domínio: Financeiro | Itens de comissão por venda liquidada
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fin_comissao_itens` (
  `codigofichavendedor` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigofichavendedor [AutoInc(4)]',
  `codmes` VARCHAR(20) NULL COMMENT 'Paradox: Codmes [Alpha(20)]',
  `codvendedor` VARCHAR(15) NULL COMMENT 'Paradox: Codvendedor [Alpha(15)]',
  `nomevendedor` VARCHAR(50) NULL COMMENT 'Paradox: NomeVendedor [Alpha(50)]',
  `codpedido` VARCHAR(20) NULL COMMENT 'Paradox: Codpedido [Alpha(20)]',
  `codprod` INT NULL COMMENT 'Paradox: Codprod [Number(8)]',
  `totalcomissao` DECIMAL(15,2) NULL COMMENT 'Paradox: Totalcomissao [Number(8)]',
  `datasaidaprod` DATE NULL COMMENT 'Paradox: Datasaidaprod [Date(4)]',
  `dataliquidado` DATE NULL COMMENT 'Paradox: Dataliquidado [Date(4)]',
  `comissao` DECIMAL(15,2) NULL COMMENT 'Paradox: Comissao [Number(8)]',
  `cod2pedido` INT NULL COMMENT 'Paradox: Cod2pedido [Number(8)]',
  `frete` DECIMAL(15,2) NULL COMMENT 'Paradox: Frete [Number(8)]',
  `totalpedido` DECIMAL(15,2) NULL COMMENT 'Paradox: Totalpedido [Number(8)]',
  `liquido` DECIMAL(15,2) NULL COMMENT 'Paradox: Liquido [Number(8)]',
  PRIMARY KEY (`codigofichavendedor`),
  KEY `idx_fin_comissao_itens_1` (`codmes`, `codigofichavendedor`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Itens de comissão por venda liquidada';

-- ----------------------------------------------------------------------------
-- Tabela: fin_vendedor_despesas (Origem Paradox: despvendedor.DB)
-- Domínio: Financeiro | Despesas descontadas/lançadas por vendedor
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fin_vendedor_despesas` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [AutoInc(4)]',
  `codigovendedor` INT NULL COMMENT 'Paradox: Codigovendedor [Number(8)]',
  `data` DATE NULL COMMENT 'Paradox: Data [Date(4)]',
  `descricao` VARCHAR(100) NULL COMMENT 'Paradox: Descricao [Alpha(100)]',
  `valor` DECIMAL(15,2) NULL COMMENT 'Paradox: Valor [Number(8)]',
  `pago` VARCHAR(1) NULL COMMENT 'Paradox: Pago [Alpha(1)]',
  `codmes` VARCHAR(20) NULL COMMENT 'Paradox: Codmes [Alpha(15)]',
  `mes` VARCHAR(10) NULL COMMENT 'Paradox: Mes [Alpha(10)]',
  PRIMARY KEY (`codigo`),
  KEY `idx_fin_vendedor_despesas_1` (`codmes`, `codigo`),
  KEY `idx_fin_vendedor_despesas_2` (`codigovendedor`, `codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Despesas descontadas/lançadas por vendedor';

-- ----------------------------------------------------------------------------
-- Tabela: fin_compras_legado (Origem Paradox: COMPRAFORNECEDOR.DB)
-- Domínio: Financeiro | Registro legado antigo de compras de fornecedor
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fin_compras_legado` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: CODIGO [AutoInc(4)]',
  `data` DATE NULL COMMENT 'Paradox: DATA [Date(4)]',
  `pedido` INT NULL COMMENT 'Paradox: PEDIDO [Number(8)]',
  `vendedor` VARCHAR(100) NULL COMMENT 'Paradox: VENDEDOR [Alpha(100)]',
  `numero_nf` VARCHAR(10) NULL COMMENT 'Paradox: NºDANF [Alpha(10)]',
  `codforn` INT NULL COMMENT 'Paradox: CODFORN [Number(8)]',
  `razaosocial` VARCHAR(150) NULL COMMENT 'Paradox: RAZAOSOCIAL [Alpha(150)]',
  `endereco` VARCHAR(200) NULL COMMENT 'Paradox: ENDERECO [Alpha(200)]',
  `cgc` VARCHAR(50) NULL COMMENT 'Paradox: CGC [Alpha(50)]',
  `insc` VARCHAR(50) NULL COMMENT 'Paradox: INSC [Alpha(50)]',
  `cep` VARCHAR(15) NULL COMMENT 'Paradox: CEP [Alpha(15)]',
  `telefone` VARCHAR(15) NULL COMMENT 'Paradox: TELEFONE [Alpha(15)]',
  `contato` VARCHAR(100) NULL COMMENT 'Paradox: CONTATO [Alpha(100)]',
  `outros` VARCHAR(100) NULL COMMENT 'Paradox: OUTROS [Alpha(100)]',
  `valor_nota` DECIMAL(15,2) NULL COMMENT 'Paradox: VALOR DA NOTA [Currency(8)]',
  `condpagamento` VARCHAR(20) NULL COMMENT 'Paradox: CONDPAGAMENTO [Alpha(20)]',
  `ndeduplicatas` INT NULL COMMENT 'Paradox: NDEDUPLICATAS [Number(8)]',
  `frete` DECIMAL(15,2) NULL COMMENT 'Paradox: Frete [Currency(8)]',
  `transportadora` VARCHAR(20) NULL COMMENT 'Paradox: Transportadora [Alpha(20)]',
  PRIMARY KEY (`codigo`),
  KEY `idx_fin_compras_legado_1` (`razaosocial`, `codigo`),
  KEY `idx_fin_compras_legado_2` (`numero_nf`, `codigo`),
  KEY `idx_fin_compras_legado_3` (`pedido`, `codigo`),
  KEY `idx_fin_compras_legado_4` (`codforn`, `codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Registro legado antigo de compras de fornecedor';

-- ----------------------------------------------------------------------------
-- Tabela: fin_duplicatas_forn_legado (Origem Paradox: duplicataforn.DB)
-- Domínio: Financeiro | Registro legado antigo de duplicatas de fornecedor
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fin_duplicatas_forn_legado` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `codfornecedor` VARCHAR(10) NULL COMMENT 'Paradox: Codfornecedor [Alpha(10)]',
  `nnotafiscal` VARCHAR(15) NULL COMMENT 'Paradox: Nnotafiscal [Alpha(15)]',
  `duplicatanum` VARCHAR(15) NULL COMMENT 'Paradox: Duplicatanum [Alpha(15)]',
  `dataemissao` DATE NULL COMMENT 'Paradox: Dataemissao [Date(4)]',
  `datavencimento` DATE NULL COMMENT 'Paradox: Datavencimento [Date(4)]',
  `valor` DECIMAL(15,2) NULL COMMENT 'Paradox: Valor [Currency(8)]',
  `juros` DECIMAL(15,2) NULL COMMENT 'Paradox: Juros [Currency(8)]',
  `obs` VARCHAR(50) NULL COMMENT 'Paradox: OBS [Alpha(50)]',
  `datapagamento` DATE NULL COMMENT 'Paradox: Datapagamento [Date(4)]',
  `pg` VARCHAR(1) NULL COMMENT 'Paradox: Pg [Alpha(1)]',
  PRIMARY KEY (`id`),
  KEY `idx_fin_duplicatas_forn_legado_1` (`nnotafiscal`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Registro legado antigo de duplicatas de fornecedor';

-- ----------------------------------------------------------------------------
-- Tabela: fin_scanner_nf_forn (Origem Paradox: SCANNERNFFORN.DB)
-- Domínio: Financeiro | Imagens digitalizadas legadas de NFs de fornecedor
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fin_scanner_nf_forn` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `numeronf` VARCHAR(15) NULL COMMENT 'Paradox: NUMERONF [Alpha(15)]',
  `scannernf` LONGBLOB NULL COMMENT 'Paradox: SCANNERNF [Graphic(10)]',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Imagens digitalizadas legadas de NFs de fornecedor';

-- ----------------------------------------------------------------------------
-- Tabela: fin_fluxo_caixa (Origem Paradox: fluxo.DB)
-- Domínio: Financeiro | Movimentações diárias de entradas e saídas de caixa
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fin_fluxo_caixa` (
  `codfluxo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codfluxo [Number(8)]',
  `data` DATE NULL COMMENT 'Paradox: Data [Date(4)]',
  `periodo` VARCHAR(20) NULL COMMENT 'Paradox: Período [Alpha(20)]',
  `descricao` VARCHAR(100) NULL COMMENT 'Paradox: Descricao [Alpha(100)]',
  `codfunc` VARCHAR(100) NULL COMMENT 'Paradox: Codfunc [Alpha(100)]',
  `entrada` DECIMAL(15,2) NULL COMMENT 'Paradox: Entrada [Currency(8)]',
  `saida` DECIMAL(15,2) NULL COMMENT 'Paradox: Saida [Currency(8)]',
  `saldoanterior` DECIMAL(15,2) NULL COMMENT 'Paradox: SaldoAnterior [Currency(8)]',
  `saldoposterior` DECIMAL(15,2) NULL COMMENT 'Paradox: SaldoPosterior [Currency(8)]',
  `obs` LONGTEXT NULL COMMENT 'Paradox: Obs [MemoBlob(250)]',
  `codmesfluxo` INT NULL COMMENT 'Paradox: Codmesfluxo [Number(8)]',
  `codcontrole` INT NULL COMMENT 'Paradox: Codcontrole [Number(8)]',
  `tipocontrole` VARCHAR(10) NULL COMMENT 'Paradox: Tipocontrole [Alpha(10)]',
  PRIMARY KEY (`codfluxo`),
  KEY `idx_fin_fluxo_caixa_1` (`descricao`, `codfluxo`),
  KEY `idx_fin_fluxo_caixa_2` (`codfunc`, `codfluxo`),
  KEY `idx_fin_fluxo_caixa_3` (`data`, `codfluxo`),
  KEY `idx_fin_fluxo_caixa_4` (`periodo`, `codfluxo`),
  KEY `idx_fin_fluxo_caixa_5` (`codmesfluxo`, `codfluxo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Movimentações diárias de entradas e saídas de caixa';

-- ----------------------------------------------------------------------------
-- Tabela: fin_fluxo_fechamentos (Origem Paradox: fluxofecha.DB)
-- Domínio: Financeiro | Fechamentos diários do fluxo de caixa
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fin_fluxo_fechamentos` (
  `codfechacaixa` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codfechacaixa [Number(8)]',
  `data` DATE NULL COMMENT 'Paradox: Data [Date(4)]',
  `saldoanterior` DECIMAL(15,2) NULL COMMENT 'Paradox: Saldoanterior [Currency(8)]',
  `entradas` DECIMAL(15,2) NULL COMMENT 'Paradox: Entradas [Currency(8)]',
  `saidas` DECIMAL(15,2) NULL COMMENT 'Paradox: Saidas [Currency(8)]',
  `saldoposterior` DECIMAL(15,2) NULL COMMENT 'Paradox: Saldoposterior [Currency(8)]',
  `obs` LONGTEXT NULL COMMENT 'Paradox: Obs [MemoBlob(250)]',
  `codusuario` VARCHAR(20) NULL COMMENT 'Paradox: Codusuario [Alpha(20)]',
  PRIMARY KEY (`codfechacaixa`),
  KEY `idx_fin_fluxo_fechamentos_1` (`codusuario`, `codfechacaixa`),
  KEY `idx_fin_fluxo_fechamentos_2` (`data`, `codfechacaixa`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Fechamentos diários do fluxo de caixa';

-- ----------------------------------------------------------------------------
-- Tabela: fin_fluxo_mensal (Origem Paradox: fluxomes.DB)
-- Domínio: Financeiro | Consolidação mensal do fluxo de caixa
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `fin_fluxo_mensal` (
  `codmesfluxo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codmesfluxo [Number(8)]',
  `datainicial` DATE NULL COMMENT 'Paradox: Datainicial [Date(4)]',
  `datafinal` DATE NULL COMMENT 'Paradox: Datafinal [Date(4)]',
  `saldomesanterior` DECIMAL(15,2) NULL COMMENT 'Paradox: Saldomesanterior [Currency(8)]',
  `saldomes` DECIMAL(15,2) NULL COMMENT 'Paradox: Saldomes [Currency(8)]',
  `entradas` DECIMAL(15,2) NULL COMMENT 'Paradox: Entradas [Currency(8)]',
  `saidas` DECIMAL(15,2) NULL COMMENT 'Paradox: Saidas [Currency(8)]',
  `obs` LONGTEXT NULL COMMENT 'Paradox: Obs [MemoBlob(250)]',
  PRIMARY KEY (`codmesfluxo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Consolidação mensal do fluxo de caixa';

-- ----------------------------------------------------------------------------
-- Tabela: rh_funcionarios (Origem Paradox: Func.DB)
-- Domínio: RH/Folha | Cadastro principal de funcionários
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `rh_funcionarios` (
  `codfunc` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: CodFunc [AutoInc(4)]',
  `nome` VARCHAR(80) NULL COMMENT 'Paradox: Nome [Alpha(80)]',
  `cpf` VARCHAR(18) NULL COMMENT 'Paradox: Cpf [Alpha(12)] - ampliado para suportar mascara 000.000.000-00',
  `rg` VARCHAR(15) NULL COMMENT 'Paradox: Rg [Alpha(15)]',
  `orgaoemissor` VARCHAR(10) NULL COMMENT 'Paradox: OrgaoEmissor [Alpha(10)]',
  `dataemissao` DATE NULL COMMENT 'Paradox: DataEmissao [Date(4)]',
  `ufemissor` VARCHAR(2) NULL COMMENT 'Paradox: UfEmissor [Alpha(2)]',
  `tipologradouro` VARCHAR(5) NULL COMMENT 'Paradox: TipoLogradouro [Alpha(5)]',
  `endresid` VARCHAR(50) NULL COMMENT 'Paradox: EndResid [Alpha(50)]',
  `numero` VARCHAR(10) NULL COMMENT 'Paradox: Numero [Alpha(10)]',
  `comp` VARCHAR(15) NULL COMMENT 'Paradox: Comp [Alpha(15)]',
  `bairro` VARCHAR(50) NULL COMMENT 'Paradox: Bairro [Alpha(50)]',
  `cep` VARCHAR(9) NULL COMMENT 'Paradox: Cep [Alpha(9)]',
  `cidade` VARCHAR(30) NULL COMMENT 'Paradox: Cidade [Alpha(30)]',
  `uf` VARCHAR(2) NULL COMMENT 'Paradox: UF [Alpha(2)]',
  `email` VARCHAR(30) NULL COMMENT 'Paradox: Email [Alpha(30)]',
  `tel` VARCHAR(15) NULL COMMENT 'Paradox: Tel [Alpha(15)]',
  `celular` VARCHAR(15) NULL COMMENT 'Paradox: Celular [Alpha(15)]',
  `dataadmissao` DATE NULL COMMENT 'Paradox: DataAdmissao [Date(4)]',
  `tipofunc` VARCHAR(30) NULL COMMENT 'Paradox: TipoFunc [Alpha(30)]',
  `comissionado` VARCHAR(3) NULL COMMENT 'Paradox: Comissionado [Alpha(3)]',
  `comissao` DECIMAL(15,2) NULL COMMENT 'Paradox: Comissao [Number(8)]',
  `numctps` VARCHAR(10) NULL COMMENT 'Paradox: NumCTPS [Alpha(10)]',
  `seriectps` VARCHAR(10) NULL COMMENT 'Paradox: SerieCTPS [Alpha(10)]',
  `numpis` VARCHAR(15) NULL COMMENT 'Paradox: NumPIS [Alpha(15)]',
  `obsfunc` VARCHAR(240) NULL COMMENT 'Paradox: ObsFunc [Alpha(240)]',
  `setor` VARCHAR(30) NULL COMMENT 'Paradox: Setor [Alpha(30)]',
  `funcao` VARCHAR(50) NULL COMMENT 'Paradox: Funcao [Alpha(50)]',
  `atividade` VARCHAR(30) NULL COMMENT 'Paradox: Atividade [Alpha(30)]',
  `horastrabalhadas` VARCHAR(30) NULL COMMENT 'Paradox: Horastrabalhadas [Alpha(30)]',
  `salhora` DECIMAL(15,2) NULL COMMENT 'Paradox: Salhora [Currency(8)]',
  `chapa` VARCHAR(5) NULL COMMENT 'Paradox: Chapa [Alpha(5)]',
  `ativo` VARCHAR(20) NULL COMMENT 'Paradox: Ativo [Alpha(20)]',
  `datademissao` DATE NULL COMMENT 'Paradox: Datademissao [Date(4)]',
  `posicao` VARCHAR(15) NULL COMMENT 'Paradox: Posicao [Alpha(15)]',
  `salfamilia` INT NULL COMMENT 'Paradox: Salfamilia [Number(8)]',
  `conta01` VARCHAR(200) NULL COMMENT 'Paradox: Conta01 [Alpha(200)]',
  `conta02` VARCHAR(200) NULL COMMENT 'Paradox: Conta02 [Alpha(200)]',
  `valetransporte` VARCHAR(1) NULL COMMENT 'Paradox: Valetransporte [Alpha(1)]',
  `filiadosindicato` VARCHAR(1) NULL COMMENT 'Paradox: FiliadoSindicato [Alpha(1)]',
  `valor_sindicato` DECIMAL(15,2) NULL COMMENT 'Paradox: Valor_sindicato [Currency(8)]',
  `status` VARCHAR(20) NULL COMMENT 'Paradox: Status [Alpha(20)]',
  `filhode` VARCHAR(200) NULL COMMENT 'Paradox: Filhode [Alpha(200)]',
  `nacionalidade` VARCHAR(200) NULL COMMENT 'Paradox: Nacionalidade [Alpha(200)]',
  `data_nascimento` DATE NULL COMMENT 'Paradox: Data_nascimento [Date(4)]',
  `grauescolaridade` VARCHAR(200) NULL COMMENT 'Paradox: Grauescolaridade [Alpha(200)]',
  PRIMARY KEY (`codfunc`),
  KEY `idx_rh_funcionarios_1` (`chapa`, `codfunc`),
  KEY `idx_rh_funcionarios_2` (`nome`, `codfunc`),
  KEY `idx_rh_funcionarios_3` (`cpf`, `codfunc`),
  KEY `idx_rh_funcionarios_4` (`rg`, `codfunc`),
  KEY `idx_rh_funcionarios_5` (`tel`, `codfunc`),
  KEY `idx_rh_funcionarios_6` (`celular`, `codfunc`),
  KEY `idx_rh_funcionarios_7` (`numctps`, `codfunc`),
  KEY `idx_rh_funcionarios_8` (`numpis`, `codfunc`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Cadastro principal de funcionários';

-- ----------------------------------------------------------------------------
-- Tabela: rh_funcionario_dependentes (Origem Paradox: dependente.DB)
-- Domínio: RH/Folha | Dependentes dos funcionários
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `rh_funcionario_dependentes` (
  `coddependente` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Coddependente [AutoInc(4)]',
  `codfunc` INT NULL COMMENT 'Paradox: Codfunc [Number(8)]',
  `datanasc` DATE NULL COMMENT 'Paradox: Datanasc [Date(4)]',
  `sexo` VARCHAR(20) NULL COMMENT 'Paradox: Sexo [Alpha(20)]',
  `nome` VARCHAR(200) NULL COMMENT 'Paradox: Nome [Alpha(200)]',
  PRIMARY KEY (`coddependente`),
  KEY `idx_rh_funcionario_dependentes_1` (`codfunc`, `coddependente`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Dependentes dos funcionários';

-- ----------------------------------------------------------------------------
-- Tabela: rh_funcionario_especialidades (Origem Paradox: Func_especialidade.DB)
-- Domínio: RH/Folha | Especialidades técnicas dos funcionários
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `rh_funcionario_especialidades` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [AutoInc(4)]',
  `codfunc` INT NULL COMMENT 'Paradox: Codfunc [Number(8)]',
  `descricao` VARCHAR(200) NULL COMMENT 'Paradox: Descricao [Alpha(200)]',
  PRIMARY KEY (`codigo`),
  KEY `idx_rh_funcionario_especialidades_1` (`codfunc`, `codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Especialidades técnicas dos funcionários';

-- ----------------------------------------------------------------------------
-- Tabela: rh_funcionario_ocorrencias (Origem Paradox: func_ocorrencias.DB)
-- Domínio: RH/Folha | Histórico de ocorrências dos funcionários
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `rh_funcionario_ocorrencias` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [AutoInc(4)]',
  `data` DATE NULL COMMENT 'Paradox: Data [Date(4)]',
  `codfunc` INT NULL COMMENT 'Paradox: Codfunc [Number(8)]',
  `descricao` VARCHAR(250) NULL COMMENT 'Paradox: Descricao [Alpha(250)]',
  `tipo` VARCHAR(50) NULL COMMENT 'Paradox: Tipo [Alpha(50)]',
  PRIMARY KEY (`codigo`),
  KEY `idx_rh_funcionario_ocorrencias_1` (`codfunc`, `codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Histórico de ocorrências dos funcionários';

-- ----------------------------------------------------------------------------
-- Tabela: rh_funcoes (Origem Paradox: FUNCAO.DB)
-- Domínio: RH/Folha | Cadastro de cargos/funções e valor-hora
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `rh_funcoes` (
  `codfuncao` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: CodFUNCAO [Number(8)]',
  `codigofuncao` VARCHAR(10) NULL COMMENT 'Paradox: CODIGOFUNCAO [Alpha(10)]',
  `descricao` VARCHAR(50) NULL COMMENT 'Paradox: DESCRICAO [Alpha(50)]',
  `obs` LONGTEXT NULL COMMENT 'Paradox: OBS [MemoBlob(250)]',
  `valorhora` DECIMAL(15,2) NULL COMMENT 'Paradox: VALORHORA [Currency(8)]',
  PRIMARY KEY (`codfuncao`),
  KEY `idx_rh_funcoes_1` (`descricao`, `codfuncao`),
  KEY `idx_rh_funcoes_2` (`codigofuncao`, `codfuncao`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Cadastro de cargos/funções e valor-hora';

-- ----------------------------------------------------------------------------
-- Tabela: rh_setores (Origem Paradox: SETOR.DB)
-- Domínio: RH/Folha | Cadastro de setores
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `rh_setores` (
  `codsetor` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codsetor [Number(8)]',
  `codigosetor` VARCHAR(10) NULL COMMENT 'Paradox: CODIGOSETOR [Alpha(10)]',
  `descricao` VARCHAR(50) NULL COMMENT 'Paradox: DESCRICAO [Alpha(50)]',
  `obs` LONGTEXT NULL COMMENT 'Paradox: OBS [MemoBlob(250)]',
  PRIMARY KEY (`codsetor`),
  KEY `idx_rh_setores_1` (`codigosetor`, `codsetor`),
  KEY `idx_rh_setores_2` (`descricao`, `codsetor`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Cadastro de setores';

-- ----------------------------------------------------------------------------
-- Tabela: rh_atividades (Origem Paradox: CADATIV.DB)
-- Domínio: RH/Folha | Cadastro de atividades para apropriação de horas
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `rh_atividades` (
  `cod` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Cod [Number(8)]',
  `codatividade` VARCHAR(6) NULL COMMENT 'Paradox: Codatividade [Alpha(6)]',
  `descricao` VARCHAR(100) NULL COMMENT 'Paradox: Descricao [Alpha(100)]',
  `datalimite` DATE NULL COMMENT 'Paradox: Datalimite [Date(4)]',
  `apropriada` TINYINT(1) NULL COMMENT 'Paradox: Apropriada [Logical(1)]',
  PRIMARY KEY (`cod`),
  KEY `idx_rh_atividades_1` (`descricao`, `cod`),
  KEY `idx_rh_atividades_2` (`codatividade`, `cod`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Cadastro de atividades para apropriação de horas';

-- ----------------------------------------------------------------------------
-- Tabela: rh_os_of_vinculos (Origem Paradox: OSdeOF.DB)
-- Domínio: RH/Folha | Vínculo auxiliar entre OS/Fornecimento, Atividade e OF
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `rh_os_of_vinculos` (
  `codosdeof` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: CodOSdeOF [Number(8)]',
  `codfornecimento` VARCHAR(10) NULL COMMENT 'Paradox: Codfornecimento [Alpha(10)]',
  `codatividade` VARCHAR(6) NULL COMMENT 'Paradox: CodAtividade [Alpha(6)]',
  `descricaoatividade` VARCHAR(50) NULL COMMENT 'Paradox: Descricaoatividade [Alpha(50)]',
  `codof` INT NULL COMMENT 'Paradox: CODOF [Number(8)]',
  PRIMARY KEY (`codosdeof`),
  KEY `idx_rh_os_of_vinculos_1` (`codof`, `codosdeof`),
  KEY `idx_rh_os_of_vinculos_2` (`codatividade`, `codosdeof`),
  KEY `idx_rh_os_of_vinculos_3` (`codfornecimento`, `codosdeof`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Vínculo auxiliar entre OS/Fornecimento, Atividade e OF';

-- ----------------------------------------------------------------------------
-- Tabela: rh_controle_horas (Origem Paradox: CADCONTROLEDEHORAS.DB + Arquivo\CADCONTROLEDEHORAS.DB)
-- Domínio: RH/Folha | Apontamento diário de horas trabalhadas e extras (BANCOS + Arquivo)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `rh_controle_horas` (
  `cod` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: COD [Number(8)]',
  `codfun` INT NULL COMMENT 'Paradox: Codfun [Number(8)]',
  `nome` VARCHAR(50) NULL COMMENT 'Paradox: NOME [Alpha(50)]',
  `setor` VARCHAR(30) NULL COMMENT 'Paradox: SETOR [Alpha(30)]',
  `funcao` VARCHAR(30) NULL COMMENT 'Paradox: FUNCAO [Alpha(30)]',
  `horainicial` TIME NULL COMMENT 'Paradox: Horainicial [Time(4)]',
  `horafinal` TIME NULL COMMENT 'Paradox: Horafinal [Time(4)]',
  `dia` DATE NULL COMMENT 'Paradox: Dia [Date(4)]',
  `horastotal1` TIME NULL COMMENT 'Paradox: Horastotal1 [Time(4)]',
  `codatividade` VARCHAR(6) NULL COMMENT 'Paradox: Codatividade [Alpha(6)]',
  `codforne` VARCHAR(20) NULL COMMENT 'Paradox: Codforne [Alpha(10)]',
  `comfirmado` VARCHAR(10) NULL COMMENT 'Paradox: Comfirmado [Alpha(10)]',
  `setorfuncfis` VARCHAR(30) NULL COMMENT 'Paradox: Setorfuncfis [Alpha(30)]',
  `he` VARCHAR(1) NULL COMMENT 'Paradox: He [Alpha(1)]',
  `origem_arquivo` TINYINT(1) NOT NULL DEFAULT 0 COMMENT '0=BANCOS (Producao), 1=Arquivo (Historico)',
  PRIMARY KEY (`cod`),
  KEY `idx_rh_controle_horas_1` (`codforne`, `cod`),
  KEY `idx_rh_controle_horas_2` (`codfun`, `cod`),
  KEY `idx_rh_controle_horas_origem` (`origem_arquivo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Apontamento diário de horas trabalhadas e extras (BANCOS + Arquivo)';

-- ----------------------------------------------------------------------------
-- Tabela: rh_horas_legado (Origem Paradox: cadhoras.DB)
-- Domínio: RH/Folha | Tabela legada/auxiliar de horas por chapa
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `rh_horas_legado` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [AutoInc(4)]',
  `chapa` INT NULL COMMENT 'Paradox: Chapa [Number(8)]',
  `data` DATE NULL COMMENT 'Paradox: Data [Date(4)]',
  `nome` VARCHAR(50) NULL COMMENT 'Paradox: Nome [Alpha(50)]',
  `setor` VARCHAR(30) NULL COMMENT 'Paradox: Setor [Alpha(30)]',
  `funcao` VARCHAR(30) NULL COMMENT 'Paradox: Funcao [Alpha(30)]',
  `atividade` VARCHAR(30) NULL COMMENT 'Paradox: Atividade [Alpha(30)]',
  `horas` DECIMAL(15,4) NULL COMMENT 'Paradox: Horas [Number(8)]',
  `codpro` INT NULL COMMENT 'Paradox: CODPRO [Number(8)]',
  PRIMARY KEY (`codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Tabela legada/auxiliar de horas por chapa';

-- ----------------------------------------------------------------------------
-- Tabela: rh_total_horas_chapa (Origem Paradox: totalhoraschapa.DB)
-- Domínio: RH/Folha | Totalizador auxiliar de horas por chapa
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `rh_total_horas_chapa` (
  `codtotalfunc` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codtotalfunc [AutoInc(4)]',
  `dataini` DATE NULL COMMENT 'Paradox: Dataini [Date(4)]',
  `datafim` DATE NULL COMMENT 'Paradox: Datafim [Date(4)]',
  `totalhorasprod` VARCHAR(20) NULL COMMENT 'Paradox: Totalhorasprod [Alpha(20)]',
  `totalhorasimpro` VARCHAR(20) NULL COMMENT 'Paradox: Totalhorasimpro [Alpha(20)]',
  `totalhoraextra` VARCHAR(20) NULL COMMENT 'Paradox: Totalhoraextra [Alpha(20)]',
  `codchapa` VARCHAR(6) NULL COMMENT 'Paradox: Codchapa [Alpha(6)]',
  PRIMARY KEY (`codtotalfunc`),
  KEY `idx_rh_total_horas_chapa_1` (`datafim`, `codtotalfunc`),
  KEY `idx_rh_total_horas_chapa_2` (`codchapa`, `codtotalfunc`),
  KEY `idx_rh_total_horas_chapa_3` (`dataini`, `codtotalfunc`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Totalizador auxiliar de horas por chapa';

-- ----------------------------------------------------------------------------
-- Tabela: rh_total_setor_atividade (Origem Paradox: totalsetoratividade.DB)
-- Domínio: RH/Folha | Totalizador auxiliar de horas por setor/atividade
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `rh_total_setor_atividade` (
  `codtot` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codtot [AutoInc(4)]',
  `codativi` VARCHAR(6) NULL COMMENT 'Paradox: Codativi [Alpha(6)]',
  `codof` VARCHAR(4) NULL COMMENT 'Paradox: Codof [Alpha(4)]',
  `codsetor` INT NULL COMMENT 'Paradox: Codsetor [Number(8)]',
  `nomesetor` VARCHAR(50) NULL COMMENT 'Paradox: Nomesetor [Alpha(50)]',
  `horasprodutivas` VARCHAR(15) NULL COMMENT 'Paradox: Horasprodutivas [Alpha(15)]',
  `horasimprodutivas` VARCHAR(15) NULL COMMENT 'Paradox: Horasimprodutivas [Alpha(15)]',
  `horastotais` VARCHAR(15) NULL COMMENT 'Paradox: Horastotais [Alpha(15)]',
  `horasextras` VARCHAR(15) NULL COMMENT 'Paradox: Horasextras [Alpha(15)]',
  PRIMARY KEY (`codtot`),
  KEY `idx_rh_total_setor_atividade_1` (`codativi`, `codtot`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Totalizador auxiliar de horas por setor/atividade';

-- ----------------------------------------------------------------------------
-- Tabela: rh_folha_pagamento (Origem Paradox: folhapgtofunc.DB)
-- Domínio: RH/Folha | Cálculo mensal da folha de pagamento e adiantamentos
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `rh_folha_pagamento` (
  `codfolha` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codfolha [AutoInc(4)]',
  `codfunc` INT NULL COMMENT 'Paradox: Codfunc [Number(8)]',
  `mes` INT NULL COMMENT 'Paradox: Mes [Number(8)]',
  `ano` INT NULL COMMENT 'Paradox: Ano [Number(8)]',
  `tipoent` VARCHAR(5) NULL COMMENT 'Paradox: Tipoent [Alpha(5)]',
  `hn` DECIMAL(15,4) NULL COMMENT 'Paradox: HN [Number(8)]',
  `salario_hora` DECIMAL(15,2) NULL COMMENT 'Paradox: Salario_hora [Currency(8)]',
  `subtotal_salario_hora` DECIMAL(15,2) NULL COMMENT 'Paradox: Subtotal_salario_hora [Currency(8)]',
  `rsr` DECIMAL(15,2) NULL COMMENT 'Paradox: RSR [Currency(8)]',
  `insalubridade` DECIMAL(15,2) NULL COMMENT 'Paradox: Insalubridade [Currency(8)]',
  `reembolso_faltas` DECIMAL(15,2) NULL COMMENT 'Paradox: Reembolso_faltas [Currency(8)]',
  `faltas` DECIMAL(15,2) NULL COMMENT 'Paradox: Faltas [Currency(8)]',
  `faltas_hora` DECIMAL(15,4) NULL COMMENT 'Paradox: Faltas_hora [Number(8)]',
  `falta_dsr` DECIMAL(15,4) NULL COMMENT 'Paradox: Falta_dsr [Number(8)]',
  `total_bruto` DECIMAL(15,2) NULL COMMENT 'Paradox: Total_bruto [Currency(8)]',
  `inss` DECIMAL(15,2) NULL COMMENT 'Paradox: Inss [Currency(8)]',
  `adiant_sal` DECIMAL(15,2) NULL COMMENT 'Paradox: Adiant_sal [Currency(8)]',
  `vale_trans` DECIMAL(15,2) NULL COMMENT 'Paradox: Vale_trans [Currency(8)]',
  `cesta_basica` DECIMAL(15,2) NULL COMMENT 'Paradox: Cesta_basica [Currency(8)]',
  `cafe_manha` DECIMAL(15,2) NULL COMMENT 'Paradox: Cafe_manha [Currency(8)]',
  `credito_mes_ant` DECIMAL(15,2) NULL COMMENT 'Paradox: Credito_mes_ant [Currency(8)]',
  `cont_sindical` DECIMAL(15,2) NULL COMMENT 'Paradox: Cont_sindical [Currency(8)]',
  `plano_sindic` DECIMAL(15,2) NULL COMMENT 'Paradox: Plano_sindic [Currency(8)]',
  `cont_confede` DECIMAL(15,2) NULL COMMENT 'Paradox: Cont_confede [Currency(8)]',
  `tot_desconto` DECIMAL(15,2) NULL COMMENT 'Paradox: Tot_desconto [Currency(8)]',
  `sal_familia` DECIMAL(15,2) NULL COMMENT 'Paradox: Sal_familia [Currency(8)]',
  `qtde_filho_sal_fam` INT NULL COMMENT 'Paradox: Qtde_filho_sal_fam [Number(8)]',
  `credito_prox_mes` DECIMAL(15,2) NULL COMMENT 'Paradox: Credito_prox_mes [Currency(8)]',
  `salario_liquido` DECIMAL(15,2) NULL COMMENT 'Paradox: Salario_liquido [Currency(8)]',
  `vale` DECIMAL(15,2) NULL COMMENT 'Paradox: Vale [Currency(8)]',
  `totalareceber` DECIMAL(15,2) NULL COMMENT 'Paradox: Totalareceber [Currency(8)]',
  `total_he` DECIMAL(15,4) NULL COMMENT 'Paradox: Total_HE [Number(8)]',
  `valor_he` DECIMAL(15,2) NULL COMMENT 'Paradox: Valor_HE [Currency(8)]',
  `outros` DECIMAL(15,2) NULL COMMENT 'Paradox: Outros [Currency(8)]',
  `total_receber_f` DECIMAL(15,2) NULL COMMENT 'Paradox: Total_receber_f [Currency(8)]',
  `obs` LONGTEXT NULL COMMENT 'Paradox: Obs [MemoBlob(250)]',
  `dsr` DECIMAL(15,4) NULL COMMENT 'Paradox: Dsr [Number(8)]',
  `horasmes` DECIMAL(15,4) NULL COMMENT 'Paradox: Horasmes [Number(8)]',
  `funcfabrica` VARCHAR(1) NULL COMMENT 'Paradox: Funcfabrica [Alpha(1)]',
  `valetransporte` VARCHAR(1) NULL COMMENT 'Paradox: Valetransporte [Alpha(1)]',
  `valor_cestabasica` DECIMAL(15,2) NULL COMMENT 'Paradox: Valor_Cestabasica [Currency(8)]',
  `valor_salariominimo` DECIMAL(15,2) NULL COMMENT 'Paradox: Valor_SalarioMinimo [Currency(8)]',
  `valor_salarioservente` DECIMAL(15,2) NULL COMMENT 'Paradox: Valor_SalarioServente [Currency(8)]',
  `data_adm` DATE NULL COMMENT 'Paradox: Data_adm [Date(4)]',
  `pis` DECIMAL(15,2) NULL COMMENT 'Paradox: Pis [Currency(8)]',
  `hr` DECIMAL(15,4) NULL COMMENT 'Paradox: HR [Number(8)]',
  PRIMARY KEY (`codfolha`),
  KEY `idx_rh_folha_pagamento_1` (`salario_hora`, `codfolha`),
  KEY `idx_rh_folha_pagamento_2` (`tipoent`, `codfolha`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Cálculo mensal da folha de pagamento e adiantamentos';

-- ----------------------------------------------------------------------------
-- Tabela: rh_parametros_folha (Origem Paradox: Parametro_Folha.DB)
-- Domínio: RH/Folha | Parâmetros globais de cálculo da folha (INSS, VT, cesta, salários)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `rh_parametros_folha` (
  `codigo` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codigo [AutoInc(4)]',
  `cesta_basica` DECIMAL(15,2) NULL COMMENT 'Paradox: Cesta_basica [Currency(8)]',
  `salario_servente` DECIMAL(15,2) NULL COMMENT 'Paradox: Salario_servente [Currency(8)]',
  `salario_minimo` DECIMAL(15,2) NULL COMMENT 'Paradox: Salario_minimo [Currency(8)]',
  `contrib_confederativa` DECIMAL(15,2) NULL COMMENT 'Paradox: Contrib_confederativa [Currency(8)]',
  `vale_transporte` DECIMAL(15,2) NULL COMMENT 'Paradox: Vale_transporte [Currency(8)]',
  `cafedamanha` DECIMAL(15,2) NULL COMMENT 'Paradox: Cafedamanha [Currency(8)]',
  `insalubridade` DECIMAL(15,2) NULL COMMENT 'Paradox: Insalubridade [Currency(8)]',
  `salario_familia_v1` DECIMAL(15,2) NULL COMMENT 'Paradox: Salario_familia_v1 [Currency(8)]',
  `salario_familia_v2` DECIMAL(15,2) NULL COMMENT 'Paradox: Salario_familia_v2 [Currency(8)]',
  `salario_familia_vpg1` DECIMAL(15,2) NULL COMMENT 'Paradox: Salario_famiia_vpg1 [Currency(8)]',
  `salario_familia_vpg2` DECIMAL(15,2) NULL COMMENT 'Paradox: Salario_familia_vpg2 [Currency(8)]',
  `regra_inss_menor` DECIMAL(15,2) NULL COMMENT 'Paradox: Regra_inss_menor [Currency(8)]',
  `regra_inss_acima` DECIMAL(15,2) NULL COMMENT 'Paradox: Regra_inss_acima [Currency(8)]',
  `regra_inss_v1` DECIMAL(15,2) NULL COMMENT 'Paradox: Regra_inss_v1 [Currency(8)]',
  `regra_inss_v2` DECIMAL(15,2) NULL COMMENT 'Paradox: Regra_inss_v2 [Currency(8)]',
  `regra_inss_v3` DECIMAL(15,2) NULL COMMENT 'Paradox: Regra_inss_v3 [Currency(8)]',
  PRIMARY KEY (`codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Parâmetros globais de cálculo da folha (INSS, VT, cesta, salários)';

-- ----------------------------------------------------------------------------
-- Tabela: sys_niveis (Origem Paradox: niveis.DB)
-- Domínio: Sistema | Níveis/perfis de acesso por módulo
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `sys_niveis` (
  `codnivel` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codnivel [Number(8)]',
  `descricao` VARCHAR(20) NULL COMMENT 'Paradox: Descricao [Alpha(20)]',
  `cadastro` TINYINT(1) NULL COMMENT 'Paradox: Cadastro [Logical(1)]',
  `proposta` TINYINT(1) NULL COMMENT 'Paradox: Proposta [Logical(1)]',
  `creceber` TINYINT(1) NULL COMMENT 'Paradox: Creceber [Logical(1)]',
  `cpagar` TINYINT(1) NULL COMMENT 'Paradox: Cpagar [Logical(1)]',
  `utilitario` TINYINT(1) NULL COMMENT 'Paradox: Utilitario [Logical(1)]',
  `produtividade` TINYINT(1) NULL COMMENT 'Paradox: Produtividade [Logical(1)]',
  `estoque` TINYINT(1) NULL COMMENT 'Paradox: Estoque [Logical(1)]',
  `consumo` TINYINT(1) NULL COMMENT 'Paradox: Consumo [Logical(1)]',
  `formulacao` TINYINT(1) NULL COMMENT 'Paradox: Formulacao [Logical(1)]',
  `financeiro` TINYINT(1) NULL COMMENT 'Paradox: Financeiro [Logical(1)]',
  `folha` TINYINT(1) NULL COMMENT 'Paradox: Folha [Logical(1)]',
  PRIMARY KEY (`codnivel`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Níveis/perfis de acesso por módulo';

-- ----------------------------------------------------------------------------
-- Tabela: sys_usuarios (Origem Paradox: acesso.DB)
-- Domínio: Sistema | Usuários do sistema e vínculo ao nível de acesso
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `sys_usuarios` (
  `codacesso` INT NOT NULL AUTO_INCREMENT COMMENT 'Paradox: Codacesso [Number(8)]',
  `usuario` VARCHAR(50) NULL COMMENT 'Paradox: Usuario [Alpha(50)]',
  `senha` VARCHAR(255) NULL COMMENT 'Paradox: Senha [Alpha(5)]',
  `nivel` VARCHAR(50) NULL COMMENT 'Paradox: Nivel [Alpha(50)]',
  `codnivel` INT NULL COMMENT 'Paradox: CODNIVEL [Number(8)]',
  PRIMARY KEY (`codacesso`),
  KEY `idx_sys_usuarios_1` (`nivel`, `codacesso`),
  KEY `idx_sys_usuarios_2` (`usuario`, `codacesso`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Usuários do sistema e vínculo ao nível de acesso';

-- ----------------------------------------------------------------------------
-- Tabela: sys_configuracoes (Origem Paradox: config.DB)
-- Domínio: Sistema | Configurações de diretórios/rede
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `sys_configuracoes` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `codigo` INT NULL COMMENT 'Paradox: Codigo [Number(8)]',
  `diretorio_arquivo` VARCHAR(200) NULL COMMENT 'Paradox: Diretorio_arquivo [Alpha(200)]',
  `computador_rede` VARCHAR(200) NULL COMMENT 'Paradox: Computador_rede [Alpha(200)]',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Configurações de diretórios/rede';

-- ----------------------------------------------------------------------------
-- Tabela: sys_ftp (Origem Paradox: ftp.DB)
-- Domínio: Sistema | Configuração legada de FTP
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `sys_ftp` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `ftp` VARCHAR(30) NULL COMMENT 'Paradox: Ftp [Alpha(30)]',
  `username` VARCHAR(30) NULL COMMENT 'Paradox: Username [Alpha(30)]',
  `senha` VARCHAR(30) NULL COMMENT 'Paradox: Senha [Alpha(30)]',
  `porta` VARCHAR(10) NULL COMMENT 'Paradox: Porta [Alpha(10)]',
  `diretorioraiz` VARCHAR(50) NULL COMMENT 'Paradox: DiretorioRaiz [Alpha(50)]',
  `pasta` VARCHAR(50) NULL COMMENT 'Paradox: Pasta [Alpha(50)]',
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Configuração legada de FTP';

-- ----------------------------------------------------------------------------
-- Tabela: sys_sequenciadores (Substitui tabcodigos.DB + codigos.DB)
-- Armazena numeracoes de documentos de negocio (Proposta, Pedido, etc.)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `sys_sequenciadores` (
  `chave` VARCHAR(60) NOT NULL,
  `origem_paradox` VARCHAR(30) NOT NULL COMMENT 'tabcodigos.DB ou codigos.DB',
  `ultimo_valor` BIGINT NOT NULL DEFAULT 0,
  `descricao` VARCHAR(150) NULL,
  `atualizado_em` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`chave`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Sequenciadores de documentos migrados de tabcodigos.DB e codigos.DB';

-- ----------------------------------------------------------------------------
-- Tabela: sys_audit_log (Substitui arquivo texto legado Set.dll)
-- ----------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS `sys_audit_log` (
  `id` BIGINT NOT NULL AUTO_INCREMENT,
  `data_hora` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `usuario` VARCHAR(50) NULL,
  `modulo` VARCHAR(60) NULL,
  `acao` VARCHAR(255) NOT NULL,
  `detalhes` TEXT NULL,
  PRIMARY KEY (`id`),
  KEY `idx_audit_data` (`data_hora`),
  KEY `idx_audit_usuario` (`usuario`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci COMMENT='Log de auditoria do sistema (substitui Set.dll)';

SET FOREIGN_KEY_CHECKS = 1;
