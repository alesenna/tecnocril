using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using MySqlConnector;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class FechamentoObraRepository
    {
        private readonly DbConnectionFactory _factory;

        public FechamentoObraRepository(DbConnectionFactory factory) => _factory = factory;

        private sealed class TotaisPrevisaoRow
        {
            public decimal Metros { get; set; }
            public decimal Kilos { get; set; }
            public decimal ValorPrevisto { get; set; }
        }

        private sealed class TotaisTransfRow
        {
            public decimal Entregue { get; set; }
            public decimal Devolvido { get; set; }
        }

        private sealed class TotaisFinanceiroRow
        {
            public decimal TotalFaturado { get; set; }
            public decimal TotalPago { get; set; }
        }

        // ==================== 1. CRUD DE OBRA / FECHAMENTO ====================
        public async Task<List<FechamentoObra>> ListarAsync(
            string filtroObra = "",
            string filtroPosicao = "", // "", "ANDAMENTO", "PARADA", "FECHADA"
            bool incluirArquivo = true,
            int limit = 500)
        {
            const string sql = @"
SELECT codigo AS Codigo, obra AS Obra, endereco AS Endereco,
       datainicio AS DataInicio, datatermino AS DataTermino,
       COALESCE(consumomat, 0) AS ConsumoMat, COALESCE(metragemfinal, 0) AS MetragemFinal,
       COALESCE(kgrm2, 0) AS Kgrm2, COALESCE(totalhorashomem, 0) AS TotalHorasHomem,
       COALESCE(prodm2hora, 0) AS Prodm2Hora, COALESCE(prodm2dia, 0) AS Prodm2Dia,
       COALESCE(totalfaturado, 0) AS TotalFaturado, COALESCE(totalpago, 0) AS TotalPago,
       COALESCE(totalgastomatprima, 0) AS TotalGastoMatPrima,
       COALESCE(salariobase, 0) AS SalarioBase, COALESCE(salarioencargos, 0) AS SalarioEncargos,
       COALESCE(totalhorasrs, 0) AS TotalHorasRS,
       COALESCE(gastostotais, 0) AS GastosTotais, COALESCE(recebtotais, 0) AS RecebTotais,
       COALESCE(lucroobra, 0) AS LucroObra,
       COALESCE(NULLIF(tipo, ''), 'CN') AS Tipo,
       COALESCE(previsao, 0) AS Previsao,
       COALESCE(NULLIF(TRIM(posicao), ''), 'ANDAMENTO') AS Posicao,
       COALESCE(previsaokg, 0) AS PrevisaoKg,
       COALESCE(valortotalprevisto, 0) AS ValorTotalPrevisto,
       COALESCE(porcmedido, 0) AS PorcMedido,
       COALESCE(porcfaturado, 0) AS PorcFaturado,
       COALESCE(porcpago, 0) AS PorcPago,
       COALESCE(origem_arquivo, 0) AS OrigemArquivo
FROM obra_fechamentos
WHERE (@Arq = 1 OR COALESCE(origem_arquivo, 0) = 0)
  AND (@Obra = '' OR obra LIKE @ObraLike OR endereco LIKE @ObraLike OR CAST(codigo AS CHAR) = @Obra)
  AND (@Pos = '' OR UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'ANDAMENTO')) = @Pos)
ORDER BY CASE UPPER(COALESCE(posicao, '')) WHEN 'ANDAMENTO' THEN 0 WHEN 'PARADA' THEN 1 ELSE 2 END,
         COALESCE(datatermino, datainicio) DESC, codigo DESC
LIMIT @Limit;";
            string ob = (filtroObra ?? string.Empty).Trim();
            string pos = (filtroPosicao ?? string.Empty).Trim().ToUpperInvariant();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FechamentoObra>(sql, new
                {
                    Arq = incluirArquivo ? 1 : 0,
                    Obra = ob,
                    ObraLike = "%" + ob + "%",
                    Pos = pos,
                    Limit = limit
                })).ToList();
            }
        }

        public async Task<FechamentoObra> ObterPorIdAsync(int codigo)
        {
            const string sql = @"
SELECT codigo AS Codigo, obra AS Obra, endereco AS Endereco,
       datainicio AS DataInicio, datatermino AS DataTermino,
       COALESCE(consumomat, 0) AS ConsumoMat, COALESCE(metragemfinal, 0) AS MetragemFinal,
       COALESCE(kgrm2, 0) AS Kgrm2, COALESCE(totalhorashomem, 0) AS TotalHorasHomem,
       COALESCE(prodm2hora, 0) AS Prodm2Hora, COALESCE(prodm2dia, 0) AS Prodm2Dia,
       COALESCE(totalfaturado, 0) AS TotalFaturado, COALESCE(totalpago, 0) AS TotalPago,
       COALESCE(totalgastomatprima, 0) AS TotalGastoMatPrima,
       COALESCE(salariobase, 0) AS SalarioBase, COALESCE(salarioencargos, 0) AS SalarioEncargos,
       COALESCE(totalhorasrs, 0) AS TotalHorasRS,
       COALESCE(gastostotais, 0) AS GastosTotais, COALESCE(recebtotais, 0) AS RecebTotais,
       COALESCE(lucroobra, 0) AS LucroObra,
       COALESCE(NULLIF(tipo, ''), 'CN') AS Tipo,
       COALESCE(previsao, 0) AS Previsao,
       COALESCE(NULLIF(TRIM(posicao), ''), 'ANDAMENTO') AS Posicao,
       COALESCE(previsaokg, 0) AS PrevisaoKg,
       COALESCE(valortotalprevisto, 0) AS ValorTotalPrevisto,
       COALESCE(porcmedido, 0) AS PorcMedido,
       COALESCE(porcfaturado, 0) AS PorcFaturado,
       COALESCE(porcpago, 0) AS PorcPago,
       COALESCE(origem_arquivo, 0) AS OrigemArquivo
FROM obra_fechamentos
WHERE codigo = @Cod
LIMIT 1;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.QueryFirstOrDefaultAsync<FechamentoObra>(sql, new { Cod = codigo });
            }
        }

        public async Task<int> SalvarCabecalhoAsync(FechamentoObra f)
        {
            if (string.IsNullOrWhiteSpace(f.Obra))
                throw new InvalidOperationException("Informe o nome da Obra.");

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (f.Codigo <= 0)
                {
                    const string ins = @"
INSERT INTO obra_fechamentos
  (obra, endereco, datainicio, datatermino, consumomat, metragemfinal, kgrm2, totalhorashomem,
   prodm2hora, prodm2dia, totalfaturado, totalpago, totalgastomatprima, salariobase, salarioencargos,
   totalhorasrs, gastostotais, recebtotais, lucroobra, tipo, previsao, posicao, previsaokg,
   valortotalprevisto, porcmedido, porcfaturado, porcpago, origem_arquivo)
VALUES
  (@Obra, @Endereco, @DataInicio, @DataTermino, @ConsumoMat, @MetragemFinal, @Kgrm2, @TotalHorasHomem,
   @Prodm2Hora, @Prodm2Dia, @TotalFaturado, @TotalPago, @TotalGastoMatPrima, @SalarioBase, @SalarioEncargos,
   @TotalHorasRS, @GastosTotais, @RecebTotais, @LucroObra, @Tipo, @Previsao, @Posicao, @PrevisaoKg,
   @ValorTotalPrevisto, @PorcMedido, @PorcFaturado, @PorcPago, 0);
SELECT LAST_INSERT_ID();";
                    f.Codigo = await conn.ExecuteScalarAsync<int>(ins, f);
                    return f.Codigo;
                }
                else
                {
                    const string upd = @"
UPDATE obra_fechamentos SET
  obra=@Obra, endereco=@Endereco, datainicio=@DataInicio, datatermino=@DataTermino,
  consumomat=@ConsumoMat, metragemfinal=@MetragemFinal, kgrm2=@Kgrm2, totalhorashomem=@TotalHorasHomem,
  prodm2hora=@Prodm2Hora, prodm2dia=@Prodm2Dia, totalfaturado=@TotalFaturado, totalpago=@TotalPago,
  totalgastomatprima=@TotalGastoMatPrima, salariobase=@SalarioBase, salarioencargos=@SalarioEncargos,
  totalhorasrs=@TotalHorasRS, gastostotais=@GastosTotais, recebtotais=@RecebTotais, lucroobra=@LucroObra,
  tipo=@Tipo, previsao=@Previsao, posicao=@Posicao, previsaokg=@PrevisaoKg,
  valortotalprevisto=@ValorTotalPrevisto, porcmedido=@PorcMedido, porcfaturado=@PorcFaturado, porcpago=@PorcPago
WHERE codigo=@Codigo;";
                    await conn.ExecuteAsync(upd, f);
                    return f.Codigo;
                }
            }
        }

        public async Task ExcluirObraAsync(int codFechaObra)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        // Bug corrigido do legado: remove também vínculos de funcionários e plano de faturamento sem deixar órfãos
                        await conn.ExecuteAsync("DELETE FROM obra_fechamento_propostas WHERE codfechaobra = @Cod;", new { Cod = codFechaObra }, tx);
                        await conn.ExecuteAsync("DELETE FROM obra_fechamento_produtos WHERE codfecha = @Cod;", new { Cod = codFechaObra }, tx);
                        await conn.ExecuteAsync("DELETE FROM obra_fechamento_funcionarios WHERE codfechaobra = @Cod;", new { Cod = codFechaObra }, tx);
                        await conn.ExecuteAsync("DELETE FROM fin_plano_faturamento WHERE codpedido2 = @CodStr;", new { CodStr = codFechaObra.ToString() }, tx);
                        await conn.ExecuteAsync("DELETE FROM obra_fechamentos WHERE codigo = @Cod;", new { Cod = codFechaObra }, tx);
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        // ==================== 2. VÍNCULO DE PROPOSTAS / PEDIDOS À OBRA ====================
        public async Task<List<FechamentoObraProposta>> ListarPropostasVinculadasAsync(int codFechaObra)
        {
            const string sql = @"
SELECT fp.codigo AS Codigo, fp.codfechaobra AS CodFechaObra, fp.codprop AS CodProp,
       COALESCE(NULLIF(fp.nproposta, ''), p.propn, '') AS NProposta,
       p.pedidon AS PedidoN, p.razaosocial AS RazaoSocial, p.obra AS ObraPedido,
       p.tipoped AS TipoPed, p.dataemipedido AS DataEmiPedido, p.datasaidaped AS DataSaidaPed,
       p.engenheiro AS Engenheiro, p.telenge AS TelEnge, COALESCE(p.valorbruto, 0) AS ValorBruto
FROM obra_fechamento_propostas fp
LEFT JOIN com_pedidos p ON p.codigo = fp.codprop
WHERE fp.codfechaobra = @Cod
ORDER BY fp.codigo;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FechamentoObraProposta>(sql, new { Cod = codFechaObra })).ToList();
            }
        }

        public async Task<int> VincularPedidoAsync(int codFechaObra, int codPedido, string nProposta)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                // Bug corrigido do legado: impede vincular o mesmo pedido duas vezes (que duplicava todos os totais!)
                int existe = await conn.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) FROM obra_fechamento_propostas WHERE codfechaobra = @F AND codprop = @P;",
                    new { F = codFechaObra, P = codPedido });
                if (existe > 0)
                    throw new InvalidOperationException("Este pedido/proposta já está vinculado a esta obra.");

                const string ins = @"
INSERT INTO obra_fechamento_propostas (codprop, nproposta, codfechaobra, origem_arquivo)
VALUES (@CodProp, @NProp, @CodFecha, 0);
SELECT LAST_INSERT_ID();";
                return await conn.ExecuteScalarAsync<int>(ins, new { CodProp = codPedido, NProp = nProposta ?? string.Empty, CodFecha = codFechaObra });
            }
        }

        public async Task DesvincularPedidoAsync(int codVinculo)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM obra_fechamento_propostas WHERE codigo = @Id;", new { Id = codVinculo });
            }
        }

        // ==================== 3. MOTOR DE CÁLCULO UNIFICADO E DETALHAMENTO COMPLETO ====================
        public async Task<FechamentoObraDetalhes> CarregarDetalhesECalcularAsync(
            int codFechaObra,
            FechamentoCalculoOpcoes opcoes,
            bool persistirNoBanco)
        {
            opcoes = opcoes ?? new FechamentoCalculoOpcoes();
            var det = new FechamentoObraDetalhes();

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();

                var obra = await ObterPorIdAsync(codFechaObra);
                if (obra == null) return null;
                det.Resumo = obra;

                det.Propostas = await ListarPropostasVinculadasAsync(codFechaObra);
                det.FuncionariosAlocados = await ListarFuncionariosObraAsync(codFechaObra);
                det.PlanoFaturamento = await ListarPlanoObraAsync(codFechaObra);

                var codProps = det.Propostas.Select(x => x.CodProp).Distinct().ToList();
                if (codProps.Count == 0)
                {
                    MontarDre(obra, det.Dre, opcoes);
                    return det;
                }

                // 3.1 Itens previstos (com_pedido_itens)
                const string sqlItens = @"
SELECT codigomat AS CodigoMat, codproposta AS CodProposta, material AS Material,
       COALESCE(metros, 0) AS Metros, cor AS Cor, COALESCE(preco, 0) AS Preco,
       COALESCE(kgrm2, 0) AS KgrM2, COALESCE(totalprod, 0) AS TotalProd,
       COALESCE(totalkilos, 0) AS TotalKilos, COALESCE(valorunikilo, 0) AS ValorUniKilo,
       codprod AS CodProd, unid AS Unid
FROM com_pedido_itens
WHERE codproposta IN @Cods
ORDER BY codproposta, codigomat;";
                det.ItensPrevistos = (await conn.QueryAsync<PedidoItem>(sqlItens, new { Cods = codProps })).ToList();

                // 3.2 Transferências de material (est_transferencias_obra) — sem GROUP BY, compatível com only_full_group_by
                const string sqlTransf = @"
SELECT t.codigo AS Codigo, t.codmaterial AS CodMaterial, t.codproposta AS CodProposta,
       COALESCE(t.qudematentregue, 0) AS QudeMatEntregue,
       COALESCE(t.qudematdevol, 0) AS QudeMatDevol,
       t.data AS Data, COALESCE(t.precokgr, 0) AS PrecoKgr,
       t.obra AS Obra, t.propn AS PropN, t.tipo AS Tipo,
       t.veiculo AS Veiculo, t.responsavel AS Responsavel, t.pedidonu AS PedidoNu,
       COALESCE(
         (SELECT fm.descricaoproduto FROM prod_formulacoes fm WHERE fm.codformulacao = t.codmaterial LIMIT 1),
         (SELECT p.material FROM cad_produtos p WHERE p.codformulacao = t.codmaterial OR p.codigomat = t.codmaterial LIMIT 1),
         CONCAT('Material #', COALESCE(t.codmaterial, 0))
       ) AS NomeMaterial,
       COALESCE((SELECT c.nome FROM cad_cores c WHERE c.codcor = t.codcor LIMIT 1), '') AS NomeCor
FROM est_transferencias_obra t
WHERE t.codproposta IN @Cods
  AND (@Arq = 1 OR COALESCE(t.origem_arquivo, 0) = 0)
ORDER BY t.data DESC, t.codigo DESC;";
                det.Transferencias = (await conn.QueryAsync<TransferenciaObra>(sqlTransf, new { Cods = codProps, Arq = opcoes.IncluirArquivo ? 1 : 0 })).ToList();

                // 3.3 Custo real de matéria-prima por produto transferido (agrega primeiro p/ nunca duplicar somas e respeitar only_full_group_by)
                const string sqlMatCusto = @"
SELECT agg.CodMaterial,
       COALESCE(
         (SELECT fm.descricaoproduto FROM prod_formulacoes fm WHERE fm.codformulacao = agg.CodMaterial LIMIT 1),
         (SELECT p.material FROM cad_produtos p WHERE p.codigomat = agg.CodMaterial OR p.codformulacao = agg.CodMaterial LIMIT 1),
         CONCAT('Material #', COALESCE(agg.CodMaterial, 0))
       ) AS Material,
       agg.EntregueKg,
       agg.DevolvidoKg,
       COALESCE(
         NULLIF((SELECT fm.valorcustoprod FROM prod_formulacoes fm WHERE fm.codformulacao = agg.CodMaterial AND COALESCE(fm.valorcustoprod, 0) > 0 LIMIT 1), 0),
         NULLIF((SELECT fm2.valorcustoprod FROM cad_produtos p INNER JOIN prod_formulacoes fm2 ON fm2.codformulacao = p.codformulacao WHERE p.codigomat = agg.CodMaterial AND COALESCE(fm2.valorcustoprod, 0) > 0 LIMIT 1), 0),
         NULLIF(agg.PrecoMedioTransf, 0),
         0
       ) AS CustoUnitarioKg
FROM (
    SELECT t.codmaterial AS CodMaterial,
           SUM(COALESCE(t.qudematentregue, 0)) AS EntregueKg,
           SUM(COALESCE(t.qudematdevol, 0)) AS DevolvidoKg,
           AVG(NULLIF(t.precokgr, 0)) AS PrecoMedioTransf
    FROM est_transferencias_obra t
    WHERE t.codproposta IN @Cods
      AND (@Arq = 1 OR COALESCE(t.origem_arquivo, 0) = 0)
    GROUP BY t.codmaterial
) agg
ORDER BY Material;";
                det.MateriaisCusto = (await conn.QueryAsync<FechamentoMaterialCustoRow>(sqlMatCusto, new { Cods = codProps, Arq = opcoes.IncluirArquivo ? 1 : 0 })).ToList();

                // 3.4 Matérias-primas explodidas nas OFs da obra (visão RelFinalProdFab corrigida)
                const string sqlOfMp = @"
SELECT m.codof AS CodOf, o.data AS DataOf,
       COALESCE(NULLIF(m.nomemateriap, ''), mp.descricao, '') AS NomeMateriaP,
       COALESCE(NULLIF(m.unidade, ''), mp.unidade, '') AS Unidade,
       COALESCE(m.quantidadetotalfab, 0) AS QuantidadeTotalFab,
       COALESCE(NULLIF(mp.valortotalproduto, 0), mp.preco, 0) AS PrecoUnitario
FROM prod_of_materias_primas m
LEFT JOIN prod_ordens_fabricacao o ON o.codigoof = m.codof
LEFT JOIN prod_materias_primas mp ON mp.codmateriaprima = m.codmateriaprima
WHERE m.codprop IN @Cods
  AND (@Arq = 1 OR COALESCE(m.origem_arquivo, 0) = 0)
ORDER BY o.data DESC, m.codof, m.codprodform;";
                det.OfMateriasPrimas = (await conn.QueryAsync<FechamentoOfMpRow>(sqlOfMp, new { Cods = codProps, Arq = opcoes.IncluirArquivo ? 1 : 0 })).ToList();

                // 3.5 Horas-Homem por Funcionário (TIME_TO_SEC / 3600 exato, sem perder minutos nem bug < 24h!)
                var codFornes = await ObterCodigosFornecimentoAsync(conn, codProps, det.Propostas);
                if (codFornes.Count > 0)
                {
                    const string sqlHoras = @"
SELECT agg.CodFunc,
       COALESCE(NULLIF(f.nome, ''), NULLIF(agg.NomeHora, ''), CONCAT('Func #', agg.CodFunc)) AS NomeFunc,
       COALESCE(NULLIF(f.funcao, ''), NULLIF(agg.FuncaoHora, ''), '') AS Funcao,
       agg.CodForne,
       agg.HorasNormais,
       agg.HorasExtras,
       COALESCE(
         NULLIF(f.salhora, 0),
         (SELECT MAX(fn.valorhora) FROM rh_funcoes fn WHERE UPPER(fn.descricao) = UPPER(COALESCE(NULLIF(f.funcao, ''), agg.FuncaoHora))),
         0
       ) AS SalHora
FROM (
    SELECT COALESCE(h.codfun, 0) AS CodFunc,
           TRIM(h.codforne) AS CodForne,
           MAX(h.nome) AS NomeHora,
           MAX(h.funcao) AS FuncaoHora,
           SUM(CASE WHEN UPPER(COALESCE(h.he, 'N')) = 'S' THEN 0 ELSE TIME_TO_SEC(COALESCE(h.horastotal1, '00:00:00')) END) / 3600.0 AS HorasNormais,
           SUM(CASE WHEN UPPER(COALESCE(h.he, 'N')) = 'S' THEN TIME_TO_SEC(COALESCE(h.horastotal1, '00:00:00')) ELSE 0 END) / 3600.0 AS HorasExtras
    FROM rh_controle_horas h
    WHERE TRIM(h.codforne) IN @Fornes
      AND (@Arq = 1 OR COALESCE(h.origem_arquivo, 0) = 0)
    GROUP BY COALESCE(h.codfun, 0), TRIM(h.codforne)
) agg
LEFT JOIN rh_funcionarios f ON f.codfunc = agg.CodFunc
ORDER BY NomeFunc;";
                    det.HorasPorFuncionario = (await conn.QueryAsync<FechamentoHoraFuncRow>(sqlHoras, new { Fornes = codFornes, Arq = opcoes.IncluirArquivo ? 1 : 0 })).ToList();
                }

                // 3.6 Medições e Resumos
                const string sqlMeds = @"
SELECT m.codigo AS Codigo, m.data AS Data, m.fatparfinal AS FatParFinal, m.codproposta AS CodProposta,
       m.mednumero AS MedNumero, COALESCE(m.quantm2total, 0) AS QuantM2Total,
       COALESCE(m.faturada, 'NÃO FATURADA') AS Faturada, p.propn AS NProp
FROM obra_medicoes m
LEFT JOIN com_pedidos p ON p.codigo = m.codproposta
WHERE m.codproposta IN @Cods
  AND (@Arq = 1 OR COALESCE(m.origem_arquivo, 0) = 0)
ORDER BY m.data DESC, m.mednumero DESC;";
                det.Medicoes = (await conn.QueryAsync<Medicao>(sqlMeds, new { Cods = codProps, Arq = opcoes.IncluirArquivo ? 1 : 0 })).ToList();

                if (det.Medicoes.Count > 0)
                {
                    var codMeds = det.Medicoes.Select(m => m.Codigo).ToList();
                    const string sqlMedRes = @"
SELECT codigo AS Codigo, codmed AS CodMed, codprod AS CodProd,
       COALESCE(quantm2, 0) AS QuantM2, uni AS Uni, descricao AS Descricao,
       COALESCE(acumulado, 0) AS Acumulado, COALESCE(previsao, 0) AS Previsao,
       COALESCE(saldo, COALESCE(acumulado,0) - COALESCE(previsao,0)) AS Saldo
FROM obra_medicao_resumos
WHERE codmed IN @MedIds
ORDER BY codmed, codigo;";
                    det.MedicoesResumo = (await conn.QueryAsync<MedicaoResumo>(sqlMedRes, new { MedIds = codMeds })).ToList();
                }

                // 3.7 Faturamentos (somando TODOS os 6 descontos Desc1..Desc6!) e Duplicatas
                const string sqlFats = @"
SELECT codigo AS Codigo, codfatn AS CodFatN, codproposta AS CodProposta, fatnum AS FatNum,
       datafaturamento AS DataFaturamento, razaofat AS RazaoFat, medicaoN AS MedicaoN,
       COALESCE(metragemtotal, 0) AS MetragemTotal,
       COALESCE(totalbruto, 0) AS TotalBruto,
       COALESCE(acres1,0) + COALESCE(acres2,0) + COALESCE(acres3,0) + COALESCE(acres4,0) AS TotalAcres,
       COALESCE(desc1,0) + COALESCE(desc2,0) + COALESCE(desc3,0) + COALESCE(desc4,0) + COALESCE(desc5,0) + COALESCE(desc6,0) AS TotalDesc,
       COALESCE(totalbruto,0)
         + (COALESCE(acres1,0) + COALESCE(acres2,0) + COALESCE(acres3,0) + COALESCE(acres4,0))
         - (COALESCE(desc1,0) + COALESCE(desc2,0) + COALESCE(desc3,0) + COALESCE(desc4,0) + COALESCE(desc5,0) + COALESCE(desc6,0)) AS TotalLiquido,
       local AS Local
FROM fat_faturamentos
WHERE codproposta IN @Cods
  AND (@Arq = 1 OR COALESCE(origem_arquivo, 0) = 0)
ORDER BY datafaturamento DESC, codigo DESC;";
                det.Faturamentos = (await conn.QueryAsync<Faturamento>(sqlFats, new { Cods = codProps, Arq = opcoes.IncluirArquivo ? 1 : 0 })).ToList();

                var codFatNs = det.Faturamentos.Select(f => (f.CodFatN ?? string.Empty).Trim()).Where(s => !string.IsNullOrEmpty(s)).Distinct().ToList();
                const string sqlDups = @"
SELECT codigodup AS CodigoDup, codigopedido AS CodigoPedido, codpedido2 AS CodPedido2,
       razaosocial AS RazaoSocial, dataemissaoped AS DataEmissaoPed, parcelamento AS Parcelamento,
       vencimento AS Vencimento, COALESCE(valor, 0) AS Valor, obs AS Obs, dupnumero AS DupNumero,
       datapgto AS DataPgto, local AS Local, COALESCE(posicao, 'A') AS Posicao,
       COALESCE(juros, 0) AS Juros, COALESCE(desconto, 0) AS Desconto,
       CASE WHEN UPPER(COALESCE(posicao, 'A')) = 'P' THEN COALESCE(NULLIF(totalpago, 0), valor, 0) ELSE COALESCE(totalpago, 0) END AS TotalPago,
       CASE WHEN UPPER(COALESCE(posicao, 'A')) = 'P' THEN 0 ELSE GREATEST(0, COALESCE(valor, 0) - COALESCE(totalpago, 0)) END AS FaltaPagar
FROM fin_contas_receber
WHERE (codigopedido IN @Cods OR (@TemFats = 1 AND TRIM(codpedido2) IN @FatNs))
  AND UPPER(COALESCE(posicao, 'A')) NOT IN ('C', 'X')
  AND (@Arq = 1 OR COALESCE(origem_arquivo, 0) = 0)
ORDER BY vencimento, codigodup;";
                det.Duplicatas = (await conn.QueryAsync<DuplicataReceber>(sqlDups, new
                {
                    Cods = codProps,
                    TemFats = codFatNs.Count > 0 ? 1 : 0,
                    FatNs = codFatNs.Count > 0 ? codFatNs : new List<string> { "__NONE__" },
                    Arq = opcoes.IncluirArquivo ? 1 : 0
                })).ToList();

                // 3.8 Mão de Obra Terceirizada / Empreiteiros (antes ignorado no FechaObraOF!)
                const string sqlEmp = @"
SELECT e.codigo AS Codigo, e.propostan AS PropostaN, e.codprop AS CodProp,
       e.pedidon AS PedidoN, e.obra AS Obra, e.razaosocial AS RazaoSocial,
       e.empresa AS Empresa, e.data AS Data,
       COALESCE(NULLIF(e.valortotalgeral, 0),
                (SELECT SUM(COALESCE(i.qude,0) * COALESCE(i.precounit,0)) FROM obra_empreiteiro_itens i WHERE i.codlevant = e.codigo),
                0) AS ValorTotalGeral
FROM obra_empreiteiros e
WHERE e.codprop IN @Cods
ORDER BY e.data DESC, e.codigo DESC;";
                det.Empreiteiros = (await conn.QueryAsync<EmpreiteiroLevantamento>(sqlEmp, new { Cods = codProps })).ToList();

                // 3.9 Aplicar custos de mão de obra por funcionário com encargos parametrizados
                decimal fatorExtra = 1m + (opcoes.AdicionalHoraExtraPct / 100m);
                decimal taxaEnc = opcoes.PercentualEncargos / 100m;
                foreach (var hf in det.HorasPorFuncionario)
                {
                    hf.CustoBase = Math.Round((hf.HorasNormais * hf.SalHora) + (hf.HorasExtras * hf.SalHora * fatorExtra), 2, MidpointRounding.AwayFromZero);
                    hf.CustoEncargos = Math.Round(hf.CustoBase * taxaEnc, 2, MidpointRounding.AwayFromZero);
                }

                // Sempre popular os campos extras em memória (mesmo se não persistir)
                obra.TotalEntregueKg = det.Transferencias.Sum(t => t.QudeMatEntregue);
                obra.TotalDevolvidoKg = det.Transferencias.Sum(t => t.QudeMatDevol);
                obra.HorasExtras = det.HorasPorFuncionario.Sum(h => h.HorasExtras);
                obra.TotalEmpreiteiros = det.Empreiteiros.Sum(e => e.ValorTotalGeral);
                obra.CustoOfMateriasPrimas = det.OfMateriasPrimas.Sum(m => m.CustoTotal);

                if (persistirNoBanco)
                {
                    AplicarConsolidacao(obra, det, opcoes);
                    await SalvarCabecalhoAsync(obra);
                }

                MontarDre(obra, det.Dre, opcoes);
                return det;
            }
        }

        private static async Task<List<string>> ObterCodigosFornecimentoAsync(MySqlConnection conn, List<int> codProps, List<FechamentoObraProposta> props)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in props)
            {
                if (!string.IsNullOrWhiteSpace(p.TipoPed)) set.Add(p.TipoPed.Trim());
            }
            // Busca também na tabela obra_fornecimentos (CADOFORNE) pelos códigos de OS/Proposta
            var extras = await conn.QueryAsync<string>(@"
SELECT DISTINCT TRIM(codfornecimento)
FROM obra_fornecimentos
WHERE (codos IN @Cods OR nproposta IN @NProps)
  AND NULLIF(TRIM(codfornecimento), '') IS NOT NULL;",
                new
                {
                    Cods = codProps,
                    NProps = props.Select(p => p.NProposta ?? string.Empty).Where(s => !string.IsNullOrWhiteSpace(s)).DefaultIfEmpty("__NONE__").ToList()
                });
            foreach (var s in extras)
            {
                if (!string.IsNullOrWhiteSpace(s)) set.Add(s.Trim());
            }
            return set.ToList();
        }

        private static void AplicarConsolidacao(FechamentoObra obra, FechamentoObraDetalhes det, FechamentoCalculoOpcoes opcoes)
        {
            obra.ValorTotalPrevisto = det.Propostas.Sum(p => p.ValorBruto);
            obra.Previsao = det.ItensPrevistos.Sum(i => i.Metros);
            obra.PrevisaoKg = det.ItensPrevistos.Sum(i => i.TotalKilos);

            obra.TotalEntregueKg = det.Transferencias.Sum(t => t.QudeMatEntregue);
            obra.TotalDevolvidoKg = det.Transferencias.Sum(t => t.QudeMatDevol);
            obra.ConsumoMat = Math.Round(obra.TotalEntregueKg - obra.TotalDevolvidoKg, 4);

            obra.MetragemFinal = Math.Round(det.MedicoesResumo.Sum(r => r.QuantM2), 4);
            obra.Kgrm2 = obra.MetragemFinal > 0 ? Math.Round(obra.ConsumoMat / obra.MetragemFinal, 2) : 0m;

            obra.TotalHorasHomem = Math.Round(det.HorasPorFuncionario.Sum(h => h.TotalHoras), 2);
            obra.HorasExtras = Math.Round(det.HorasPorFuncionario.Sum(h => h.HorasExtras), 2);
            obra.Prodm2Hora = obra.TotalHorasHomem > 0 ? Math.Round(obra.MetragemFinal / obra.TotalHorasHomem, 2) : 0m;
            decimal jornada = opcoes.JornadaHorasDia > 0 ? opcoes.JornadaHorasDia : 9m;
            obra.Prodm2Dia = Math.Round(obra.Prodm2Hora * jornada, 2);

            obra.SalarioBase = Math.Round(det.HorasPorFuncionario.Sum(h => h.CustoBase), 2);
            obra.SalarioEncargos = Math.Round(det.HorasPorFuncionario.Sum(h => h.CustoEncargos), 2);
            obra.TotalHorasRS = Math.Round(obra.SalarioBase + obra.SalarioEncargos, 2);

            decimal custoMp = 0m;
            foreach (var mc in det.MateriaisCusto)
            {
                decimal kg = opcoes.DescontarDevolucoesNoCustoMp ? mc.ConsumoLiquidoKg : mc.EntregueKg;
                custoMp += Math.Round(kg * mc.CustoUnitarioKg, 2, MidpointRounding.AwayFromZero);
            }
            obra.TotalGastoMatPrima = Math.Round(custoMp, 2);

            obra.TotalEmpreiteiros = Math.Round(det.Empreiteiros.Sum(e => e.ValorTotalGeral), 2);

            decimal fatPorDups = det.Duplicatas.Sum(d => d.Valor);
            decimal fatPorNotas = det.Faturamentos.Sum(f => f.TotalLiquido);
            obra.TotalFaturado = Math.Round(fatPorDups > 0 ? fatPorDups : fatPorNotas, 2);
            obra.TotalPago = Math.Round(det.Duplicatas.Sum(d => d.TotalPago), 2);
            obra.RecebTotais = obra.TotalPago;

            obra.PorcMedido = obra.Previsao > 0 ? Math.Round((obra.MetragemFinal * 100m) / obra.Previsao, 2) : 0m;
            obra.PorcFaturado = obra.ValorTotalPrevisto > 0 ? Math.Round((obra.TotalFaturado * 100m) / obra.ValorTotalPrevisto, 2) : 0m;
            obra.PorcPago = obra.ValorTotalPrevisto > 0 ? Math.Round((obra.TotalPago * 100m) / obra.ValorTotalPrevisto, 2) : 0m;

            obra.GastosTotais = Math.Round(
                obra.TotalGastoMatPrima + obra.TotalHorasRS + (opcoes.IncluirEmpreiteiros ? obra.TotalEmpreiteiros : 0m),
                2);
            obra.LucroObra = Math.Round(obra.RecebTotais - obra.GastosTotais, 2);
        }

        private static void MontarDre(FechamentoObra o, List<FechamentoDreRow> dre, FechamentoCalculoOpcoes opcoes)
        {
            dre.Clear();
            decimal basePct = o.TotalFaturado > 0 ? o.TotalFaturado : (o.ValorTotalPrevisto > 0 ? o.ValorTotalPrevisto : 1m);
            string Pct(decimal v) => $"{(v * 100m / basePct):N1}%";

            dre.Add(new FechamentoDreRow { Categoria = "ORÇAMENTO", Descricao = "Valor Total Previsto (Contrato / Propostas)", Valor = o.ValorTotalPrevisto, PercentualTexto = "100,0%" });
            dre.Add(new FechamentoDreRow { Categoria = "RECEITA", Descricao = "Total Faturado Líquido (Títulos Válidos)", Valor = o.TotalFaturado, PercentualTexto = $"{o.PorcFaturado:N1}% do previsto" });
            dre.Add(new FechamentoDreRow { Categoria = "RECEITA", Descricao = "Total Efetivamente Recebido (Caixa)", Valor = o.TotalPago, PercentualTexto = $"{o.PorcPago:N1}% do previsto" });
            dre.Add(new FechamentoDreRow { Categoria = "RECEITA", Descricao = "Saldo a Receber (Duplicatas em Aberto)", Valor = o.SaldoAReceber, PercentualTexto = Pct(o.SaldoAReceber) });

            dre.Add(new FechamentoDreRow { Categoria = "CUSTO DIRETO", Descricao = "(-) Custo de Matéria-Prima / Revestimentos (Líquido)", Valor = -o.TotalGastoMatPrima, PercentualTexto = Pct(o.TotalGastoMatPrima) });
            dre.Add(new FechamentoDreRow { Categoria = "CUSTO DIRETO", Descricao = "(-) Mão de Obra Própria — Salário Base", Valor = -o.SalarioBase, PercentualTexto = Pct(o.SalarioBase) });
            dre.Add(new FechamentoDreRow { Categoria = "CUSTO DIRETO", Descricao = $"(-) Mão de Obra Própria — Encargos ({opcoes.PercentualEncargos:N0}%)", Valor = -o.SalarioEncargos, PercentualTexto = Pct(o.SalarioEncargos) });
            dre.Add(new FechamentoDreRow
            {
                Categoria = "CUSTO DIRETO",
                Descricao = opcoes.IncluirEmpreiteiros ? "(-) Mão de Obra Terceirizada / Empreiteiros" : "(Info) Empreiteiros (não somado nos gastos)",
                Valor = opcoes.IncluirEmpreiteiros ? -o.TotalEmpreiteiros : o.TotalEmpreiteiros,
                PercentualTexto = Pct(o.TotalEmpreiteiros)
            });
            dre.Add(new FechamentoDreRow { Categoria = "TOTAL CUSTOS", Descricao = "(=) GASTOS TOTAIS DA OBRA", Valor = -o.GastosTotais, PercentualTexto = Pct(o.GastosTotais) });
            dre.Add(new FechamentoDreRow { Categoria = "RESULTADO CAIXA", Descricao = "(=) LUCRO / PREJUÍZO REALIZADO (Recebido − Gastos)", Valor = o.LucroObra, PercentualTexto = $"Margem: {o.MargemCaixaPct:N1}%" });
            dre.Add(new FechamentoDreRow { Categoria = "RESULTADO COMPETÊNCIA", Descricao = "(=) LUCRO / PREJUÍZO PROJETADO (Faturado − Gastos)", Valor = o.LucroCompetencia, PercentualTexto = $"Margem: {o.MargemCompetenciaPct:N1}%" });
        }

        // ==================== 4. MOBILIZAÇÃO / RESERVA DE FUNCIONÁRIOS ====================
        public async Task<List<FechamentoFuncionarioAlocacao>> ListarFuncionariosObraAsync(int codFechaObra)
        {
            const string sql = @"
SELECT a.codigo AS Codigo, a.codfunc AS CodFunc, COALESCE(f.nome, '') AS NomeFunc,
       COALESCE(f.funcao, '') AS Funcao, COALESCE(f.atividade, '') AS Atividade,
       a.codfechaobra AS CodFechaObra, COALESCE(o.obra, '') AS NomeObra,
       COALESCE(o.posicao, '') AS PosicaoObra, o.datainicio AS DataInicioObra, o.datatermino AS DataTerminoObra,
       a.codproposta AS CodProposta, a.dataentrada AS DataEntrada, a.datasaida AS DataSaida,
       COALESCE(a.reserva, 'N') AS Reserva, a.obs AS Obs
FROM obra_fechamento_funcionarios a
LEFT JOIN rh_funcionarios f ON f.codfunc = a.codfunc
LEFT JOIN obra_fechamentos o ON o.codigo = a.codfechaobra
WHERE a.codfechaobra = @Cod
ORDER BY f.nome;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FechamentoFuncionarioAlocacao>(sql, new { Cod = codFechaObra })).ToList();
            }
        }

        public async Task<List<FechamentoFuncionarioAlocacao>> ListarMobilizacaoGlobalAsync(DateTime ateData, bool incluirObrasFechadas = false)
        {
            const string sql = @"
SELECT a.codigo AS Codigo, a.codfunc AS CodFunc, COALESCE(f.nome, '') AS NomeFunc,
       COALESCE(f.funcao, '') AS Funcao, COALESCE(f.atividade, '') AS Atividade,
       a.codfechaobra AS CodFechaObra, COALESCE(o.obra, '') AS NomeObra,
       COALESCE(o.posicao, '') AS PosicaoObra, o.datainicio AS DataInicioObra, o.datatermino AS DataTerminoObra,
       a.codproposta AS CodProposta, a.dataentrada AS DataEntrada, a.datasaida AS DataSaida,
       COALESCE(a.reserva, 'N') AS Reserva, a.obs AS Obs
FROM obra_fechamento_funcionarios a
INNER JOIN obra_fechamentos o ON o.codigo = a.codfechaobra
INNER JOIN rh_funcionarios f ON f.codfunc = a.codfunc
WHERE (o.datatermino IS NULL OR o.datatermino <= @Ate)
  AND a.datasaida IS NULL
  AND (@Fechadas = 1 OR UPPER(COALESCE(o.posicao, 'ANDAMENTO')) <> 'FECHADA')
ORDER BY o.datatermino, o.obra, f.nome;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FechamentoFuncionarioAlocacao>(sql, new { Ate = ateData.Date, Fechadas = incluirObrasFechadas ? 1 : 0 })).ToList();
            }
        }

        public async Task AlocarFuncionarioAsync(int codFechaObra, int codFunc, DateTime dataEntrada, string obs = "")
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                const string sql = @"
INSERT INTO obra_fechamento_funcionarios (codfunc, codfechaobra, dataentrada, reserva, obs)
VALUES (@Func, @Obra, @Dt, 'N', @Obs);";
                await conn.ExecuteAsync(sql, new { Func = codFunc, Obra = codFechaObra, Dt = dataEntrada.Date, Obs = obs ?? string.Empty });
            }
        }

        public async Task RemoverAlocacaoFuncionarioAsync(int codigo)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM obra_fechamento_funcionarios WHERE codigo = @Id;", new { Id = codigo });
            }
        }

        public async Task AtualizarReservaFuncionarioAsync(int codigo, bool reservar, string obs)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync(
                    "UPDATE obra_fechamento_funcionarios SET reserva = @Res, obs = @Obs WHERE codigo = @Id;",
                    new { Res = reservar ? "S" : "N", Obs = obs ?? string.Empty, Id = codigo });
            }
        }

        // ==================== 5. PLANO DE FATURAMENTO (fin_plano_faturamento) ====================
        public async Task<List<PlanoFaturamentoItem>> ListarPlanoObraAsync(int codFechaObra)
        {
            const string sql = @"
SELECT codigodup AS CodigoDup, codigopedido AS CodigoPedido, codpedido2 AS CodPedido2,
       codcliente AS CodCliente, razaosocial AS RazaoSocial, codvendedor AS CodVendedor,
       dataemissaoped AS DataEmissaoPed, parcelamento AS Parcelamento, vencimento AS Vencimento,
       COALESCE(valor, 0) AS Valor, obs AS Obs, dupnumero AS DupNumero,
       datapgto AS DataPgto, local AS Local, COALESCE(posicao, 'A') AS Posicao
FROM fin_plano_faturamento
WHERE codpedido2 = @CodStr
ORDER BY vencimento, parcelamento, codigodup;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<PlanoFaturamentoItem>(sql, new { CodStr = codFechaObra.ToString() })).ToList();
            }
        }

        public async Task<List<PlanoFaturamentoItem>> PesquisarPlanoGlobalAsync(
            DateTime? vencDe, DateTime? vencAte, string statusPosicao,
            string filtroProp, string filtroRazao, string filtroObs, string ordenarPor)
        {
            string order;
            switch ((ordenarPor ?? string.Empty).ToUpperInvariant())
            {
                case "PROPOSTA": order = "codigopedido, vencimento"; break;
                case "PLANO": order = "dupnumero, vencimento"; break;
                case "RAZAO": order = "razaosocial, vencimento"; break;
                default: order = "vencimento, codigodup"; break;
            }
            string sql = $@"
SELECT codigodup AS CodigoDup, codigopedido AS CodigoPedido, codpedido2 AS CodPedido2,
       codcliente AS CodCliente, razaosocial AS RazaoSocial, codvendedor AS CodVendedor,
       dataemissaoped AS DataEmissaoPed, parcelamento AS Parcelamento, vencimento AS Vencimento,
       COALESCE(valor, 0) AS Valor, obs AS Obs, dupnumero AS DupNumero,
       datapgto AS DataPgto, local AS Local, COALESCE(posicao, 'A') AS Posicao
FROM fin_plano_faturamento
WHERE (@De IS NULL OR vencimento >= @De)
  AND (@Ate IS NULL OR vencimento <= @Ate)
  AND (@St = '' OR UPPER(COALESCE(posicao, 'A')) = @St)
  AND (@Prop = '' OR CAST(codigopedido AS CHAR) LIKE @PropLike OR dupnumero LIKE @PropLike)
  AND (@Razao = '' OR razaosocial LIKE @RazaoLike)
  AND (@Obs = '' OR obs LIKE @ObsLike OR local LIKE @ObsLike)
ORDER BY {order}
LIMIT 1000;";
            string pr = (filtroProp ?? string.Empty).Trim();
            string rz = (filtroRazao ?? string.Empty).Trim();
            string ob = (filtroObs ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<PlanoFaturamentoItem>(sql, new
                {
                    De = vencDe?.Date,
                    Ate = vencAte?.Date,
                    St = (statusPosicao ?? string.Empty).Trim().ToUpperInvariant(),
                    Prop = pr,
                    PropLike = "%" + pr + "%",
                    Razao = rz,
                    RazaoLike = "%" + rz + "%",
                    Obs = ob,
                    ObsLike = "%" + ob + "%"
                })).ToList();
            }
        }

        public async Task<int> SalvarPlanoItemAsync(PlanoFaturamentoItem p)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (p.CodigoDup <= 0)
                {
                    const string ins = @"
INSERT INTO fin_plano_faturamento
  (codigopedido, codpedido2, codcliente, razaosocial, dataemissaoped, parcelamento, vencimento,
   valor, obs, dupnumero, datapgto, local, posicao)
VALUES
  (@CodigoPedido, @CodPedido2, @CodCliente, @RazaoSocial, @DataEmissaoPed, @Parcelamento, @Vencimento,
   @Valor, @Obs, @DupNumero, @DataPgto, @Local, @Posicao);
SELECT LAST_INSERT_ID();";
                    p.CodigoDup = await conn.ExecuteScalarAsync<int>(ins, p);
                    return p.CodigoDup;
                }
                else
                {
                    const string upd = @"
UPDATE fin_plano_faturamento SET
  razaosocial=@RazaoSocial, parcelamento=@Parcelamento, vencimento=@Vencimento,
  valor=@Valor, obs=@Obs, dupnumero=@DupNumero, datapgto=@DataPgto, local=@Local, posicao=@Posicao
WHERE codigodup=@CodigoDup;";
                    await conn.ExecuteAsync(upd, p);
                    return p.CodigoDup;
                }
            }
        }

        public async Task ExcluirPlanoItemAsync(int codigoDup)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM fin_plano_faturamento WHERE codigodup = @Id;", new { Id = codigoDup });
            }
        }

        // ==================== 6. POSIÇÃO FINANCEIRA INDIVIDUAL POR PEDIDO (finalfinanc.pas) ====================
        public async Task<(List<Faturamento> Faturas, List<DuplicataReceber> Duplicatas, List<Medicao> Medicoes, List<MedicaoResumo> MedResumos, List<EmpreiteiroLevantamento> Empreiteiros, List<EmpreiteiroItem> EmpItens)>
            CarregarPosicaoFinanceiraPedidoAsync(int codPedido)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var fats = (await conn.QueryAsync<Faturamento>(@"
SELECT codigo AS Codigo, codfatn AS CodFatN, codproposta AS CodProposta, fatnum AS FatNum,
       datafaturamento AS DataFaturamento, razaofat AS RazaoFat, medicaoN AS MedicaoN,
       COALESCE(totalbruto,0) AS TotalBruto,
       COALESCE(acres1,0)+COALESCE(acres2,0)+COALESCE(acres3,0)+COALESCE(acres4,0) AS TotalAcres,
       COALESCE(desc1,0)+COALESCE(desc2,0)+COALESCE(desc3,0)+COALESCE(desc4,0)+COALESCE(desc5,0)+COALESCE(desc6,0) AS TotalDesc,
       COALESCE(totalbruto,0)+(COALESCE(acres1,0)+COALESCE(acres2,0)+COALESCE(acres3,0)+COALESCE(acres4,0))
         -(COALESCE(desc1,0)+COALESCE(desc2,0)+COALESCE(desc3,0)+COALESCE(desc4,0)+COALESCE(desc5,0)+COALESCE(desc6,0)) AS TotalLiquido,
       local AS Local
FROM fat_faturamentos WHERE codproposta = @Cod ORDER BY datafaturamento DESC, codigo DESC;", new { Cod = codPedido })).ToList();

                var fatNs = fats.Select(f => (f.CodFatN ?? "").Trim()).Where(s => !string.IsNullOrEmpty(s)).Distinct().ToList();
                var dups = (await conn.QueryAsync<DuplicataReceber>(@"
SELECT codigodup AS CodigoDup, codigopedido AS CodigoPedido, codpedido2 AS CodPedido2,
       dataemissaoped AS DataEmissaoPed, parcelamento AS Parcelamento, vencimento AS Vencimento,
       COALESCE(valor,0) AS Valor, dupnumero AS DupNumero, datapgto AS DataPgto,
       COALESCE(posicao,'A') AS Posicao, local AS Local, obs AS Obs,
       CASE WHEN UPPER(COALESCE(posicao,'A'))='P' THEN COALESCE(NULLIF(totalpago,0),valor,0) ELSE COALESCE(totalpago,0) END AS TotalPago,
       CASE WHEN UPPER(COALESCE(posicao,'A'))='P' THEN 0 ELSE GREATEST(0, COALESCE(valor,0)-COALESCE(totalpago,0)) END AS FaltaPagar
FROM fin_contas_receber
WHERE (codigopedido = @Cod OR (@TemFats = 1 AND TRIM(codpedido2) IN @FatNs))
  AND UPPER(COALESCE(posicao,'A')) NOT IN ('C','X')
ORDER BY vencimento, codigodup;", new { Cod = codPedido, TemFats = fatNs.Count > 0 ? 1 : 0, FatNs = fatNs.Count > 0 ? fatNs : new List<string> { "__NONE__" } })).ToList();

                var meds = (await conn.QueryAsync<Medicao>(@"
SELECT codigo AS Codigo, data AS Data, fatparfinal AS FatParFinal, codproposta AS CodProposta,
       mednumero AS MedNumero, COALESCE(quantm2total,0) AS QuantM2Total,
       COALESCE(faturada,'NÃO FATURADA') AS Faturada
FROM obra_medicoes WHERE codproposta = @Cod ORDER BY data DESC, mednumero DESC;", new { Cod = codPedido })).ToList();

                var medIds = meds.Select(m => m.Codigo).ToList();
                var medRes = medIds.Count == 0 ? new List<MedicaoResumo>() : (await conn.QueryAsync<MedicaoResumo>(@"
SELECT codigo AS Codigo, codmed AS CodMed, codprod AS CodProd, COALESCE(quantm2,0) AS QuantM2,
       uni AS Uni, descricao AS Descricao, COALESCE(acumulado,0) AS Acumulado,
       COALESCE(previsao,0) AS Previsao, COALESCE(acumulado,0) - COALESCE(previsao,0) AS Saldo
FROM obra_medicao_resumos WHERE codmed IN @Ids ORDER BY codmed, codigo;", new { Ids = medIds })).ToList();

                var emps = (await conn.QueryAsync<EmpreiteiroLevantamento>(@"
SELECT e.codigo AS Codigo, e.propostan AS PropostaN, e.codprop AS CodProp, e.pedidon AS PedidoN,
       e.obra AS Obra, e.razaosocial AS RazaoSocial, e.empresa AS Empresa, e.data AS Data,
       COALESCE(NULLIF(e.valortotalgeral,0),
                (SELECT SUM(COALESCE(i.qude,0)*COALESCE(i.precounit,0)) FROM obra_empreiteiro_itens i WHERE i.codlevant = e.codigo), 0) AS ValorTotalGeral
FROM obra_empreiteiros e WHERE e.codprop = @Cod ORDER BY e.data DESC, e.codigo DESC;", new { Cod = codPedido })).ToList();

                var empIds = emps.Select(x => x.Codigo).ToList();
                var empItens = empIds.Count == 0 ? new List<EmpreiteiroItem>() : (await conn.QueryAsync<EmpreiteiroItem>(@"
SELECT codigo AS Codigo, codlevant AS CodLevant, codprop AS CodProp,
       COALESCE(qude,0) AS Qude, descricao AS Descricao, unid AS Unid,
       COALESCE(precounit,0) AS PrecoUnit,
       COALESCE(NULLIF(valortot,0), ROUND(COALESCE(qude,0)*COALESCE(precounit,0), 2)) AS ValorTot
FROM obra_empreiteiro_itens WHERE codlevant IN @Ids ORDER BY codlevant, codigo;", new { Ids = empIds })).ToList();

                return (fats, dups, meds, medRes, emps, empItens);
            }
        }
    }
}
