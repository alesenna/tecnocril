-- ============================================================================
-- SISTEMA TECNOCRIL - SCRIPT 02: INTEGRIDADE REFERENCIAL (FOREIGN KEYS)
-- ============================================================================
-- IMPORTANTE:
--   Execute este script SOMENTE APOS concluir a carga de dados pelo
--   TecnocrilMigrador e revisar o relatorio de registros orfaos.
--   Como o Paradox 7 nao garantia integridade referencial fisica, registros
--   historicos antigos podem apontar para pais excluidos (ou cod = 0).
-- ============================================================================

USE `tecnocril`;

-- ----------------------------------------------------------------------------
-- PARTE 1: DIAGNOSTICO RAPIDO DE REGISTROS ORFAOS (RODE ANTES DAS FKs)
-- ----------------------------------------------------------------------------
SELECT 'sys_usuarios -> sys_niveis' AS relacao, COUNT(*) AS orfaos
  FROM sys_usuarios c LEFT JOIN sys_niveis p ON p.codnivel = c.codnivel
  WHERE c.codnivel IS NOT NULL AND c.codnivel <> 0 AND p.codnivel IS NULL
UNION ALL
SELECT 'com_proposta_itens -> com_propostas', COUNT(*)
  FROM com_proposta_itens c LEFT JOIN com_propostas p ON p.codigo = c.codproposta
  WHERE c.codproposta IS NOT NULL AND c.codproposta <> 0 AND p.codigo IS NULL
UNION ALL
SELECT 'com_pedido_itens -> com_pedidos', COUNT(*)
  FROM com_pedido_itens c LEFT JOIN com_pedidos p ON p.codigo = c.codproposta
  WHERE c.codproposta IS NOT NULL AND c.codproposta <> 0 AND p.codigo IS NULL
UNION ALL
SELECT 'fat_faturamentos -> com_pedidos', COUNT(*)
  FROM fat_faturamentos c LEFT JOIN com_pedidos p ON p.codigo = c.codproposta
  WHERE c.codproposta IS NOT NULL AND c.codproposta <> 0 AND p.codigo IS NULL
UNION ALL
SELECT 'obra_medicoes -> com_pedidos', COUNT(*)
  FROM obra_medicoes c LEFT JOIN com_pedidos p ON p.codigo = c.codproposta
  WHERE c.codproposta IS NOT NULL AND c.codproposta <> 0 AND p.codigo IS NULL
UNION ALL
SELECT 'obra_medicao_detalhes -> obra_medicoes', COUNT(*)
  FROM obra_medicao_detalhes c LEFT JOIN obra_medicoes p ON p.codigo = c.codmed
  WHERE c.codmed IS NOT NULL AND c.codmed <> 0 AND p.codigo IS NULL
UNION ALL
SELECT 'obra_medicao_resumos -> obra_medicoes', COUNT(*)
  FROM obra_medicao_resumos c LEFT JOIN obra_medicoes p ON p.codigo = c.codmed
  WHERE c.codmed IS NOT NULL AND c.codmed <> 0 AND p.codigo IS NULL
UNION ALL
SELECT 'obra_empreiteiro_itens -> obra_empreiteiros', COUNT(*)
  FROM obra_empreiteiro_itens c LEFT JOIN obra_empreiteiros p ON p.codigo = c.codlevant
  WHERE c.codlevant IS NOT NULL AND c.codlevant <> 0 AND p.codigo IS NULL
UNION ALL
SELECT 'prod_formulacao_itens -> prod_formulacoes', COUNT(*)
  FROM prod_formulacao_itens c LEFT JOIN prod_formulacoes p ON p.codformulacao = c.codformulacao
  WHERE c.codformulacao IS NOT NULL AND c.codformulacao <> 0 AND p.codformulacao IS NULL
UNION ALL
SELECT 'prod_of_produtos -> prod_ordens_fabricacao', COUNT(*)
  FROM prod_of_produtos c LEFT JOIN prod_ordens_fabricacao p ON p.codigoof = c.codof
  WHERE c.codof IS NOT NULL AND c.codof <> 0 AND p.codigoof IS NULL
UNION ALL
SELECT 'prod_of_materias_primas -> prod_ordens_fabricacao', COUNT(*)
  FROM prod_of_materias_primas c LEFT JOIN prod_ordens_fabricacao p ON p.codigoof = c.codof
  WHERE c.codof IS NOT NULL AND c.codof <> 0 AND p.codigoof IS NULL
UNION ALL
SELECT 'fin_compra_fornecedor_itens -> fin_compras_fornecedor', COUNT(*)
  FROM fin_compra_fornecedor_itens c LEFT JOIN fin_compras_fornecedor p ON p.codigo = c.codpedido1
  WHERE c.codpedido1 IS NOT NULL AND c.codpedido1 <> 0 AND p.codigo IS NULL
UNION ALL
SELECT 'rh_funcionario_dependentes -> rh_funcionarios', COUNT(*)
  FROM rh_funcionario_dependentes c LEFT JOIN rh_funcionarios p ON p.codfunc = c.codfunc
  WHERE c.codfunc IS NOT NULL AND c.codfunc <> 0 AND p.codfunc IS NULL
UNION ALL
SELECT 'rh_folha_pagamento -> rh_funcionarios', COUNT(*)
  FROM rh_folha_pagamento c LEFT JOIN rh_funcionarios p ON p.codfunc = c.codfunc
  WHERE c.codfunc IS NOT NULL AND c.codfunc <> 0 AND p.codfunc IS NULL;

-- ----------------------------------------------------------------------------
-- PARTE 2: CRIACAO DAS FOREIGN KEYS (APLICAR APOS SANEAMENTO DE ORFAOS)
-- ----------------------------------------------------------------------------
-- Dica: Para chaves opcionais com valor 0 herdado do Paradox, converta 0 -> NULL
-- antes de ativar as constraints abaixo.

-- Seguranca
ALTER TABLE `sys_usuarios`
  ADD CONSTRAINT `fk_sys_usuarios_nivel`
  FOREIGN KEY (`codnivel`) REFERENCES `sys_niveis` (`codnivel`)
  ON UPDATE CASCADE ON DELETE RESTRICT;

-- Cadastros Base
ALTER TABLE `cad_produto_associados`
  ADD CONSTRAINT `fk_prod_assoc_produto`
  FOREIGN KEY (`codprod`) REFERENCES `cad_produtos` (`codigomat`)
  ON UPDATE CASCADE ON DELETE CASCADE;

-- Comercial
ALTER TABLE `com_proposta_itens`
  ADD CONSTRAINT `fk_proposta_itens_proposta`
  FOREIGN KEY (`codproposta`) REFERENCES `com_propostas` (`codigo`)
  ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE `com_proposta_fotos`
  ADD CONSTRAINT `fk_proposta_fotos_proposta`
  FOREIGN KEY (`codproposta`) REFERENCES `com_propostas` (`codigo`)
  ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE `com_pedido_itens`
  ADD CONSTRAINT `fk_pedido_itens_pedido`
  FOREIGN KEY (`codproposta`) REFERENCES `com_pedidos` (`codigo`)
  ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE `com_nf_antiga_itens`
  ADD CONSTRAINT `fk_nf_antiga_itens_nf`
  FOREIGN KEY (`codproposta`) REFERENCES `com_nf_antigas` (`codigo`)
  ON UPDATE CASCADE ON DELETE CASCADE;

-- Producao & Estoque
ALTER TABLE `prod_formulacao_itens`
  ADD CONSTRAINT `fk_form_itens_formulacao`
  FOREIGN KEY (`codformulacao`) REFERENCES `prod_formulacoes` (`codformulacao`)
  ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE `prod_of_produtos`
  ADD CONSTRAINT `fk_of_prod_of`
  FOREIGN KEY (`codof`) REFERENCES `prod_ordens_fabricacao` (`codigoof`)
  ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE `prod_of_materias_primas`
  ADD CONSTRAINT `fk_of_mp_of`
  FOREIGN KEY (`codof`) REFERENCES `prod_ordens_fabricacao` (`codigoof`)
  ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE `est_entrada_materias_primas`
  ADD CONSTRAINT `fk_est_ent_mp_entrada`
  FOREIGN KEY (`codentrada`) REFERENCES `est_entradas` (`codigo`)
  ON UPDATE CASCADE ON DELETE CASCADE;

-- Ferramentas
ALTER TABLE `fer_entradas`
  ADD CONSTRAINT `fk_fer_ent_entrada`
  FOREIGN KEY (`codentrada`) REFERENCES `est_entradas` (`codigo`)
  ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE `fer_entrega_itens`
  ADD CONSTRAINT `fk_fer_ent_itens_entrega`
  FOREIGN KEY (`codferrafunc`) REFERENCES `fer_entregas` (`codferrafunc`)
  ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE `fer_perda_itens`
  ADD CONSTRAINT `fk_fer_perda_itens_perda`
  FOREIGN KEY (`codferraperda`) REFERENCES `fer_perdas` (`codferrafunc`)
  ON UPDATE CASCADE ON DELETE CASCADE;

-- Obras & Medicoes
ALTER TABLE `obra_medicao_detalhes`
  ADD CONSTRAINT `fk_med_det_medicao`
  FOREIGN KEY (`codmed`) REFERENCES `obra_medicoes` (`codigo`)
  ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE `obra_medicao_resumos`
  ADD CONSTRAINT `fk_med_res_medicao`
  FOREIGN KEY (`codmed`) REFERENCES `obra_medicoes` (`codigo`)
  ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE `obra_empreiteiro_itens`
  ADD CONSTRAINT `fk_emp_itens_emp`
  FOREIGN KEY (`codlevant`) REFERENCES `obra_empreiteiros` (`codigo`)
  ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE `obra_fechamento_propostas`
  ADD CONSTRAINT `fk_fecha_prop_fechamento`
  FOREIGN KEY (`codfechaobra`) REFERENCES `obra_fechamentos` (`codigo`)
  ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE `obra_fechamento_produtos`
  ADD CONSTRAINT `fk_fecha_prod_fechamento`
  FOREIGN KEY (`codfecha`) REFERENCES `obra_fechamentos` (`codigo`)
  ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE `obra_fechamento_funcionarios`
  ADD CONSTRAINT `fk_fecha_func_fechamento`
  FOREIGN KEY (`codfechaobra`) REFERENCES `obra_fechamentos` (`codigo`)
  ON UPDATE CASCADE ON DELETE CASCADE;

-- Compras & Despesas
ALTER TABLE `fin_compra_fornecedor_itens`
  ADD CONSTRAINT `fk_comp_forn_itens_compra`
  FOREIGN KEY (`codpedido1`) REFERENCES `fin_compras_fornecedor` (`codigo`)
  ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE `fin_resumo_despesa_itens`
  ADD CONSTRAINT `fk_res_desp_itens_resumo`
  FOREIGN KEY (`codres`) REFERENCES `fin_resumo_despesas` (`codigo`)
  ON UPDATE CASCADE ON DELETE CASCADE;

-- RH & Folha
ALTER TABLE `rh_funcionario_dependentes`
  ADD CONSTRAINT `fk_func_dep_func`
  FOREIGN KEY (`codfunc`) REFERENCES `rh_funcionarios` (`codfunc`)
  ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE `rh_funcionario_especialidades`
  ADD CONSTRAINT `fk_func_esp_func`
  FOREIGN KEY (`codfunc`) REFERENCES `rh_funcionarios` (`codfunc`)
  ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE `rh_funcionario_ocorrencias`
  ADD CONSTRAINT `fk_func_oco_func`
  FOREIGN KEY (`codfunc`) REFERENCES `rh_funcionarios` (`codfunc`)
  ON UPDATE CASCADE ON DELETE CASCADE;

ALTER TABLE `rh_folha_pagamento`
  ADD CONSTRAINT `fk_folha_func`
  FOREIGN KEY (`codfunc`) REFERENCES `rh_funcionarios` (`codfunc`)
  ON UPDATE CASCADE ON DELETE RESTRICT;
