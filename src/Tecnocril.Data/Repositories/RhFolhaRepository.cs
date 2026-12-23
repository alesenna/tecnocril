using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class RhFolhaRepository
    {
        private readonly DbConnectionFactory _factory;

        public RhFolhaRepository(DbConnectionFactory factory) => _factory = factory;

        private sealed class PontoResumoFolhaRow
        {
            public int CodFun { get; set; }
            public decimal HorasNormais { get; set; }
            public decimal HorasExtras { get; set; }
            public decimal HorasFaltas { get; set; }
            public int SemanasFalta { get; set; }
        }

        // =====================================================================
        // 1. CONTROLE DE HORAS / PONTO (rh_controle_horas)
        // =====================================================================
        public async Task<List<PontoApontamento>> ListarPontoAsync(
            DateTime dataDe,
            DateTime dataAte,
            int? codFunc = null,
            string filtroObra = "",
            string statusFiltro = "", // "", "Confirmado", "Não Conf.", "Erro"
            string tipoFiltro = "",   // "", "NORMAL", "HE", "FERIAS", "FALTA"
            bool incluirArquivo = false,
            int limit = 2000)
        {
            const string sql = @"
SELECT h.cod AS Cod, h.codfun AS CodFun,
       COALESCE(NULLIF(f.chapa,''), h.nome, '') AS Chapa,
       COALESCE(NULLIF(f.nome,''), CONCAT('Func #', COALESCE(h.codfun,0))) AS NomeFunc,
       COALESCE(NULLIF(h.setorfuncfis,''), f.setor, h.funcao, '') AS Setor,
       COALESCE(NULLIF(f.funcao,''), '') AS Funcao,
       h.dia AS Dia, h.horainicial AS HoraInicial, h.horafinal AS HoraFinal,
       COALESCE(h.horastotal1, '00:00:00') AS HorasTotal,
       COALESCE(h.codatividade,'') AS CodAtividade,
       COALESCE(h.codforne,'') AS CodForne,
       COALESCE(h.setor, 'True') AS Produtiva,
       COALESCE(NULLIF(TRIM(h.comfirmado),''), 'Não Conf.') AS Confirmado,
       COALESCE(h.he,'') AS He,
       COALESCE(h.origem_arquivo, 0) AS OrigemArquivo
FROM rh_controle_horas h
LEFT JOIN rh_funcionarios f ON f.codfunc = h.codfun
WHERE h.dia >= @De AND h.dia <= @Ate
  AND (@Arq = 1 OR COALESCE(h.origem_arquivo, 0) = 0)
  AND (@Func IS NULL OR h.codfun = @Func)
  AND (@Obra = '' OR h.codforne LIKE @ObraLike)
  AND (@St = '' OR UPPER(COALESCE(NULLIF(TRIM(h.comfirmado),''), 'NÃO CONF.')) = UPPER(@St))
  AND (
        @Tipo = ''
        OR (@Tipo = 'FALTA' AND UPPER(TRIM(COALESCE(h.codforne,''))) = 'FALTA')
        OR (@Tipo = 'HE' AND UPPER(TRIM(COALESCE(h.he,''))) = 'S')
        OR (@Tipo = 'FERIAS' AND UPPER(TRIM(COALESCE(h.he,''))) = 'F')
        OR (@Tipo = 'NORMAL' AND UPPER(TRIM(COALESCE(h.codforne,''))) <> 'FALTA' AND TRIM(COALESCE(h.he,'')) = '')
      )
ORDER BY h.dia DESC, NomeFunc, h.cod DESC
LIMIT @Limit;";
            string ob = (filtroObra ?? string.Empty).Trim();
            string st = (statusFiltro ?? string.Empty).Trim();
            string tp = (tipoFiltro ?? string.Empty).Trim().ToUpperInvariant();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<PontoApontamento>(sql, new
                {
                    De = dataDe.Date,
                    Ate = dataAte.Date,
                    Arq = incluirArquivo ? 1 : 0,
                    Func = codFunc,
                    Obra = ob,
                    ObraLike = "%" + ob + "%",
                    St = st,
                    Tipo = tp,
                    Limit = limit
                })).ToList();
            }
        }

        public async Task<List<FornecimentoObraLookup>> ListarFornecimentosObraAsync(string filtro = "")
        {
            const string sql = @"
SELECT TRIM(codfornecimento) AS CodFornecimento,
       MAX(COALESCE(nproposta,'')) AS NProposta,
       MAX(COALESCE(descricao,'')) AS Obra,
       MAX(COALESCE(npedido,'')) AS Cliente
FROM obra_fornecimentos
WHERE NULLIF(TRIM(codfornecimento),'') IS NOT NULL
  AND (@F = '' OR codfornecimento LIKE @FLike OR descricao LIKE @FLike OR nproposta LIKE @FLike OR npedido LIKE @FLike)
GROUP BY TRIM(codfornecimento)
ORDER BY CodFornecimento DESC
LIMIT 400;";
            string f = (filtro ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FornecimentoObraLookup>(sql, new { F = f, FLike = "%" + f + "%" })).ToList();
            }
        }

        public async Task<int> SalvarApontamentoAsync(PontoApontamento p)
        {
            if (!p.CodFun.HasValue || p.CodFun.Value <= 0)
                throw new InvalidOperationException("Selecione um funcionário.");
            if (!p.Dia.HasValue)
                throw new InvalidOperationException("Informe a data do apontamento.");
            if (p.HorasTotal <= TimeSpan.Zero)
                throw new InvalidOperationException("Informe uma quantidade de horas maior que 00:00.");

            string codForn = (p.CodForne ?? string.Empty).Trim();
            string produtiva = string.Equals(codForn, "FALTA", StringComparison.OrdinalIgnoreCase) ? "False" : (string.IsNullOrWhiteSpace(p.Produtiva) ? "True" : p.Produtiva);

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (p.Cod <= 0)
                {
                    const string ins = @"
INSERT INTO rh_controle_horas
  (codfun, nome, setor, funcao, horainicial, horafinal, dia, horastotal1,
   codatividade, codforne, comfirmado, setorfuncfis, he, origem_arquivo)
VALUES
  (@CodFun, @Chapa, @Prod, @Setor, @HoraInicial, @HoraFinal, @Dia, @HorasTotal,
   @CodAtividade, @CodForne, @Confirmado, @Setor, @He, 0);
SELECT LAST_INSERT_ID();";
                    p.Cod = await conn.ExecuteScalarAsync<int>(ins, new
                    {
                        p.CodFun,
                        Chapa = p.Chapa ?? string.Empty,
                        Prod = produtiva,
                        Setor = p.Setor ?? string.Empty,
                        p.HoraInicial,
                        p.HoraFinal,
                        Dia = p.Dia.Value.Date,
                        p.HorasTotal,
                        CodAtividade = p.CodAtividade ?? string.Empty,
                        CodForne = codForn,
                        Confirmado = string.IsNullOrWhiteSpace(p.Confirmado) ? "Não Conf." : p.Confirmado,
                        He = p.He ?? string.Empty
                    });
                    return p.Cod;
                }
                else
                {
                    const string upd = @"
UPDATE rh_controle_horas SET
  codfun=@CodFun, nome=@Chapa, setor=@Prod, funcao=@Setor, setorfuncfis=@Setor,
  dia=@Dia, horastotal1=@HorasTotal, codforne=@CodForne, comfirmado=@Confirmado, he=@He
WHERE cod=@Cod;";
                    await conn.ExecuteAsync(upd, new
                    {
                        p.CodFun,
                        Chapa = p.Chapa ?? string.Empty,
                        Prod = produtiva,
                        Setor = p.Setor ?? string.Empty,
                        Dia = p.Dia.Value.Date,
                        p.HorasTotal,
                        CodForne = codForn,
                        Confirmado = string.IsNullOrWhiteSpace(p.Confirmado) ? "Não Conf." : p.Confirmado,
                        He = p.He ?? string.Empty,
                        p.Cod
                    });
                    return p.Cod;
                }
            }
        }

        public async Task<int> ConfirmarPontoEmLoteAsync(IEnumerable<int> codigos)
        {
            var ids = (codigos ?? Enumerable.Empty<int>()).Where(x => x > 0).Distinct().ToList();
            if (ids.Count == 0) return 0;
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.ExecuteAsync(
                    "UPDATE rh_controle_horas SET comfirmado = 'Confirmado' WHERE cod IN @Ids;",
                    new { Ids = ids });
            }
        }

        public async Task ExcluirApontamentoAsync(int cod)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM rh_controle_horas WHERE cod = @Id;", new { Id = cod });
            }
        }

        // =====================================================================
        // 2. PARÂMETROS DA FOLHA (rh_parametros_folha)
        // =====================================================================
        public async Task<ParametroFolha> ObterParametrosFolhaAsync()
        {
            const string sql = @"
SELECT codigo AS Codigo,
       COALESCE(cesta_basica, 150) AS CestaBasica,
       COALESCE(salario_servente, 1412) AS SalarioServente,
       COALESCE(salario_minimo, 1412) AS SalarioMinimo,
       COALESCE(contrib_confederativa, 0.01) AS ContribConfederativa,
       COALESCE(vale_transporte, 0.06) AS ValeTransporte,
       COALESCE(cafedamanha, 0.01) AS CafeDaManha,
       COALESCE(insalubridade, 0.20) AS Insalubridade,
       COALESCE(salario_familia_v1, 1819.26) AS SalarioFamiliaV1,
       COALESCE(salario_familia_v2, 1819.26) AS SalarioFamiliaV2,
       COALESCE(salario_familia_vpg1, 62.04) AS SalarioFamiliaVpg1,
       COALESCE(salario_familia_vpg2, 62.04) AS SalarioFamiliaVpg2,
       COALESCE(regra_inss_menor, 1412) AS RegraInssMenor,
       COALESCE(regra_inss_acima, 4000.03) AS RegraInssAcima,
       COALESCE(regra_inss_v1, 0.075) AS RegraInssV1,
       COALESCE(regra_inss_v2, 0.09) AS RegraInssV2,
       COALESCE(regra_inss_v3, 0.12) AS RegraInssV3
FROM rh_parametros_folha
ORDER BY codigo
LIMIT 1;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.QueryFirstOrDefaultAsync<ParametroFolha>(sql) ?? new ParametroFolha();
            }
        }

        public async Task SalvarParametrosFolhaAsync(ParametroFolha p)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (p.Codigo <= 0)
                {
                    const string ins = @"
INSERT INTO rh_parametros_folha
  (cesta_basica, salario_servente, salario_minimo, contrib_confederativa, vale_transporte,
   cafedamanha, insalubridade, salario_familia_v1, salario_familia_v2, salario_familia_vpg1,
   salario_familia_vpg2, regra_inss_menor, regra_inss_acima, regra_inss_v1, regra_inss_v2, regra_inss_v3)
VALUES
  (@CestaBasica, @SalarioServente, @SalarioMinimo, @ContribConfederativa, @ValeTransporte,
   @CafeDaManha, @Insalubridade, @SalarioFamiliaV1, @SalarioFamiliaV2, @SalarioFamiliaVpg1,
   @SalarioFamiliaVpg2, @RegraInssMenor, @RegraInssAcima, @RegraInssV1, @RegraInssV2, @RegraInssV3);
SELECT LAST_INSERT_ID();";
                    p.Codigo = await conn.ExecuteScalarAsync<int>(ins, p);
                }
                else
                {
                    const string upd = @"
UPDATE rh_parametros_folha SET
  cesta_basica=@CestaBasica, salario_servente=@SalarioServente, salario_minimo=@SalarioMinimo,
  contrib_confederativa=@ContribConfederativa, vale_transporte=@ValeTransporte, cafedamanha=@CafeDaManha,
  insalubridade=@Insalubridade, salario_familia_v1=@SalarioFamiliaV1, salario_familia_v2=@SalarioFamiliaV2,
  salario_familia_vpg1=@SalarioFamiliaVpg1, salario_familia_vpg2=@SalarioFamiliaVpg2,
  regra_inss_menor=@RegraInssMenor, regra_inss_acima=@RegraInssAcima,
  regra_inss_v1=@RegraInssV1, regra_inss_v2=@RegraInssV2, regra_inss_v3=@RegraInssV3
WHERE codigo=@Codigo;";
                    await conn.ExecuteAsync(upd, p);
                }
            }
        }

        // =====================================================================
        // 3. FOLHA DE PAGAMENTO & ADIANTAMENTO (rh_folha_pagamento)
        // =====================================================================
        public async Task<List<FolhaPagamentoItem>> ListarFolhaCompetenciaAsync(int mes, int ano, string filtroTipoEnt = "")
        {
            const string sql = @"
SELECT fp.codfolha AS CodFolha, COALESCE(fp.codfunc, 0) AS CodFunc,
       COALESCE(f.nome, CONCAT('Func #', COALESCE(fp.codfunc, 0))) AS NomeFunc,
       COALESCE(f.chapa, '') AS Chapa, COALESCE(f.funcao, '') AS Funcao, COALESCE(f.setor, '') AS Setor,
       COALESCE(fp.mes, @Mes) AS Mes, COALESCE(fp.ano, @Ano) AS Ano,
       COALESCE(NULLIF(TRIM(fp.tipoent),''), 'CX') AS TipoEnt,
       COALESCE(fp.hn, 0) AS HN, COALESCE(fp.hr, 0) AS HR,
       COALESCE(fp.salario_hora, 0) AS SalarioHora,
       COALESCE(fp.subtotal_salario_hora, 0) AS SubtotalSalarioHora,
       COALESCE(fp.dsr, 0) AS Dsr, COALESCE(fp.horasmes, 0) AS HorasMes,
       COALESCE(fp.falta_dsr, 0) AS FaltaDsr, COALESCE(fp.rsr, 0) AS Rsr,
       COALESCE(fp.insalubridade, 0) AS Insalubridade, COALESCE(fp.reembolso_faltas, 0) AS ReembolsoFaltas,
       COALESCE(fp.faltas_hora, 0) AS FaltasHora, COALESCE(fp.faltas, 0) AS Faltas,
       COALESCE(fp.total_he, 0) AS TotalHe, COALESCE(fp.valor_he, 0) AS ValorHe,
       COALESCE(fp.total_bruto, 0) AS TotalBruto,
       COALESCE(fp.inss, 0) AS Inss, COALESCE(fp.adiant_sal, 0) AS AdiantSal,
       COALESCE(fp.vale_trans, 0) AS ValeTrans, COALESCE(fp.cesta_basica, 0) AS CestaBasica,
       COALESCE(fp.cafe_manha, 0) AS CafeManha, COALESCE(fp.credito_mes_ant, 0) AS CreditoMesAnt,
       COALESCE(fp.cont_sindical, 0) AS ContSindical, COALESCE(fp.plano_sindic, 0) AS PlanoSindic,
       COALESCE(fp.cont_confede, 0) AS ContConfede, COALESCE(fp.credito_prox_mes, 0) AS CreditoProxMes,
       COALESCE(fp.tot_desconto, 0) AS TotDesconto,
       COALESCE(fp.qtde_filho_sal_fam, 0) AS QtdeFilhoSalFam, COALESCE(fp.sal_familia, 0) AS SalFamilia,
       COALESCE(fp.salario_liquido, 0) AS SalarioLiquido, COALESCE(fp.vale, 0) AS Vale,
       COALESCE(fp.outros, 0) AS Outros, COALESCE(fp.pis, 0) AS Pis,
       COALESCE(fp.totalareceber, 0) AS TotalAReceber, COALESCE(fp.total_receber_f, 0) AS TotalReceberF,
       COALESCE(fp.funcfabrica, 'N') AS FuncFabrica, COALESCE(fp.valetransporte, 'N') AS ValeTransporteFlag,
       COALESCE(fp.valor_cestabasica, 0) AS ValorCestaBasica,
       COALESCE(fp.valor_salariominimo, 0) AS ValorSalarioMinimo,
       COALESCE(fp.valor_salarioservente, 0) AS ValorSalarioServente,
       fp.data_adm AS DataAdm, COALESCE(fp.obs, '') AS Obs
FROM rh_folha_pagamento fp
LEFT JOIN rh_funcionarios f ON f.codfunc = fp.codfunc
WHERE fp.mes = @Mes AND fp.ano = @Ano
  AND (@Tipo = '' OR UPPER(COALESCE(fp.tipoent,'')) = @Tipo)
ORDER BY NomeFunc;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var list = (await conn.QueryAsync<FolhaPagamentoItem>(sql, new
                {
                    Mes = mes,
                    Ano = ano,
                    Tipo = (filtroTipoEnt ?? string.Empty).Trim().ToUpperInvariant()
                })).ToList();

                // Para folhas antigas do Paradox onde TotalBruto/Liquido eram fkCalculated (=0 no DB), recalcula em memória p/ exibição fiel
                var param = await ObterParametrosFolhaAsync();
                foreach (var it in list)
                {
                    if (it.TotalBruto == 0 && it.SalarioLiquido == 0 && it.HN > 0 && it.SalarioHora > 0)
                    {
                        if (it.ValorSalarioMinimo <= 0) it.ValorSalarioMinimo = param.SalarioMinimo;
                        if (it.ValorCestaBasica <= 0) it.ValorCestaBasica = param.CestaBasica;
                        if (it.ValorSalarioServente <= 0) it.ValorSalarioServente = param.SalarioServente;
                        it.Recalcular(param, 1.5m, false);
                    }
                }
                return list;
            }
        }

        public async Task<int> GerarOuRecalcularFolhaMesAsync(
            int mes,
            int ano,
            DateTime pontoDe,
            DateTime pontoAte,
            decimal dsrDias,
            decimal horasMesPadrao,
            decimal pctAdiantamento,
            decimal fatorHoraExtra,
            bool somenteConfirmado,
            bool cobrarSindical)
        {
            var param = await ObterParametrosFolhaAsync();

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();

                // 1. Apurar ponto do período (TIME_TO_SEC / 3600.0 exato — sem perder minutos nem quebrar virada de ano!)
                var pontoMap = (await conn.QueryAsync<PontoResumoFolhaRow>(@"
SELECT COALESCE(codfun, 0) AS CodFun,
       SUM(CASE WHEN UPPER(TRIM(COALESCE(codforne,''))) <> 'FALTA' AND TRIM(COALESCE(he,'')) = ''
                THEN TIME_TO_SEC(COALESCE(horastotal1,'00:00:00')) ELSE 0 END) / 3600.0 AS HorasNormais,
       SUM(CASE WHEN UPPER(TRIM(COALESCE(he,''))) = 'S'
                THEN TIME_TO_SEC(COALESCE(horastotal1,'00:00:00')) ELSE 0 END) / 3600.0 AS HorasExtras,
       SUM(CASE WHEN UPPER(TRIM(COALESCE(codforne,''))) = 'FALTA'
                THEN TIME_TO_SEC(COALESCE(horastotal1,'00:00:00')) ELSE 0 END) / 3600.0 AS HorasFaltas,
       CAST(COUNT(DISTINCT CASE WHEN UPPER(TRIM(COALESCE(codforne,''))) = 'FALTA' THEN YEARWEEK(dia, 1) END) AS SIGNED) AS SemanasFalta
FROM rh_controle_horas
WHERE dia >= @De AND dia <= @Ate
  AND (@Conf = 0 OR UPPER(TRIM(COALESCE(comfirmado,''))) = 'CONFIRMADO')
GROUP BY COALESCE(codfun, 0);",
                    new { De = pontoDe.Date, Ate = pontoAte.Date, Conf = somenteConfirmado ? 1 : 0 }))
                    .ToDictionary(x => x.CodFun, x => x);

                // 2. Funcionários ativos elegíveis
                var funcs = (await conn.QueryAsync<Funcionario>(@"
SELECT codfunc AS CodFunc, COALESCE(nome,'') AS Nome, COALESCE(chapa,'') AS Chapa,
       COALESCE(funcao,'') AS Funcao, COALESCE(setor,'') AS Setor,
       COALESCE(tipofunc,'') AS TipoFunc, COALESCE(posicao,'CX') AS Posicao,
       COALESCE(salhora,0) AS SalHora, COALESCE(salfamilia,0) AS SalFamilia,
       COALESCE(valetransporte,'N') AS ValeTransporte,
       COALESCE(filiadosindicato,'N') AS FiliadoSindicato,
       COALESCE(valor_sindicato,0) AS ValorSindicato,
       dataadmissao AS DataAdmissao
FROM rh_funcionarios
WHERE datademissao IS NULL
  AND UPPER(COALESCE(ativo,'ATIVO')) NOT LIKE '%INAT%'
  AND UPPER(COALESCE(ativo,'ATIVO')) NOT LIKE '%DEMIT%'
  AND COALESCE(salhora, 0) > 0
ORDER BY nome;")).ToList();

                // 3. Existentes na competência (preserva ajustes manuais como Vale/Outros/Obs/Reembolso)
                var existentes = (await conn.QueryAsync<FolhaPagamentoItem>(@"
SELECT codfolha AS CodFolha, COALESCE(codfunc,0) AS CodFunc,
       COALESCE(reembolso_faltas,0) AS ReembolsoFaltas, COALESCE(credito_mes_ant,0) AS CreditoMesAnt,
       COALESCE(credito_prox_mes,0) AS CreditoProxMes, COALESCE(vale,0) AS Vale,
       COALESCE(outros,0) AS Outros, COALESCE(pis,0) AS Pis, COALESCE(adiant_sal,0) AS AdiantSal,
       COALESCE(obs,'') AS Obs
FROM rh_folha_pagamento WHERE mes = @Mes AND ano = @Ano;", new { Mes = mes, Ano = ano }))
                    .GroupBy(x => x.CodFunc).ToDictionary(g => g.Key, g => g.First());

                int processados = 0;
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (var f in funcs)
                        {
                            pontoMap.TryGetValue(f.CodFunc, out var pt);
                            existentes.TryGetValue(f.CodFunc, out var prev);

                            bool fabrica = (f.TipoFunc ?? "").IndexOf("Fabrica", StringComparison.OrdinalIgnoreCase) >= 0
                                || (f.TipoFunc ?? "").IndexOf("Fábrica", StringComparison.OrdinalIgnoreCase) >= 0;

                            decimal horasReais = pt != null ? Math.Round(pt.HorasNormais, 2) : 0m;
                            decimal hn = horasReais > 0 ? horasReais : horasMesPadrao;
                            decimal faltasH = pt != null ? Math.Round(pt.HorasFaltas, 2) : 0m;
                            decimal faltaDsr = pt != null ? Math.Min(dsrDias, pt.SemanasFalta) : 0m;
                            decimal he = pt != null ? Math.Round(pt.HorasExtras, 2) : 0m;

                            decimal adiant = prev != null && prev.AdiantSal > 0
                                ? prev.AdiantSal
                                : (pctAdiantamento > 0 ? Math.Round(f.SalHora * 220m * (pctAdiantamento / 100m), 2, MidpointRounding.AwayFromZero) : 0m);

                            var item = new FolhaPagamentoItem
                            {
                                CodFolha = prev?.CodFolha ?? 0,
                                CodFunc = f.CodFunc,
                                Mes = mes,
                                Ano = ano,
                                TipoEnt = string.IsNullOrWhiteSpace(f.Posicao) ? "CX" : f.Posicao.Trim().Substring(0, Math.Min(5, f.Posicao.Trim().Length)),
                                HN = hn,
                                HR = horasReais,
                                SalarioHora = f.SalHora,
                                Dsr = dsrDias,
                                HorasMes = horasMesPadrao,
                                FaltaDsr = faltaDsr,
                                FaltasHora = faltasH,
                                TotalHe = he,
                                AdiantSal = adiant,
                                ReembolsoFaltas = prev?.ReembolsoFaltas ?? 0m,
                                CreditoMesAnt = prev?.CreditoMesAnt ?? 0m,
                                CreditoProxMes = prev?.CreditoProxMes ?? 0m,
                                Vale = prev?.Vale ?? 0m,
                                Outros = prev?.Outros ?? 0m,
                                Pis = prev?.Pis ?? 0m,
                                PlanoSindic = string.Equals(f.FiliadoSindicato, "S", StringComparison.OrdinalIgnoreCase) ? f.ValorSindicato : 0m,
                                QtdeFilhoSalFam = f.SalFamilia,
                                FuncFabrica = fabrica ? "S" : "N",
                                ValeTransporteFlag = string.Equals(f.ValeTransporte, "S", StringComparison.OrdinalIgnoreCase) ? "S" : "N",
                                ValorCestaBasica = param.CestaBasica,
                                ValorSalarioMinimo = param.SalarioMinimo,
                                ValorSalarioServente = param.SalarioServente,
                                DataAdm = f.DataAdmissao,
                                Obs = prev?.Obs ?? string.Empty
                            };

                            item.Recalcular(param, fatorHoraExtra, cobrarSindical);
                            await PersistirItemFolhaInternoAsync(conn, tx, item);
                            processados++;
                        }
                        tx.Commit();
                        return processados;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task SalvarItemFolhaAsync(FolhaPagamentoItem item)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    await PersistirItemFolhaInternoAsync(conn, tx, item);
                    tx.Commit();
                }
            }
        }

        private static async Task PersistirItemFolhaInternoAsync(MySqlConnector.MySqlConnection conn, MySqlConnector.MySqlTransaction tx, FolhaPagamentoItem item)
        {
            if (item.CodFolha <= 0)
            {
                const string ins = @"
INSERT INTO rh_folha_pagamento
  (codfunc, mes, ano, tipoent, hn, hr, salario_hora, subtotal_salario_hora, rsr, insalubridade,
   reembolso_faltas, faltas, faltas_hora, falta_dsr, total_bruto, inss, adiant_sal, vale_trans,
   cesta_basica, cafe_manha, credito_mes_ant, cont_sindical, plano_sindic, cont_confede, tot_desconto,
   sal_familia, qtde_filho_sal_fam, credito_prox_mes, salario_liquido, vale, totalareceber,
   total_he, valor_he, outros, total_receber_f, obs, dsr, horasmes, funcfabrica, valetransporte,
   valor_cestabasica, valor_salariominimo, valor_salarioservente, data_adm, pis)
VALUES
  (@CodFunc, @Mes, @Ano, @TipoEnt, @HN, @HR, @SalarioHora, @SubtotalSalarioHora, @Rsr, @Insalubridade,
   @ReembolsoFaltas, @Faltas, @FaltasHora, @FaltaDsr, @TotalBruto, @Inss, @AdiantSal, @ValeTrans,
   @CestaBasica, @CafeManha, @CreditoMesAnt, @ContSindical, @PlanoSindic, @ContConfede, @TotDesconto,
   @SalFamilia, @QtdeFilhoSalFam, @CreditoProxMes, @SalarioLiquido, @Vale, @TotalAReceber,
   @TotalHe, @ValorHe, @Outros, @TotalReceberF, @Obs, @Dsr, @HorasMes, @FuncFabrica, @ValeTransporteFlag,
   @ValorCestaBasica, @ValorSalarioMinimo, @ValorSalarioServente, @DataAdm, @Pis);
SELECT LAST_INSERT_ID();";
                item.CodFolha = await conn.ExecuteScalarAsync<int>(ins, item, tx);
            }
            else
            {
                // Bug corrigido do legado: UPDATE sempre filtrado por codfolha (nunca sobrescreve meses anteriores!)
                const string upd = @"
UPDATE rh_folha_pagamento SET
  tipoent=@TipoEnt, hn=@HN, hr=@HR, salario_hora=@SalarioHora, subtotal_salario_hora=@SubtotalSalarioHora,
  rsr=@Rsr, insalubridade=@Insalubridade, reembolso_faltas=@ReembolsoFaltas, faltas=@Faltas,
  faltas_hora=@FaltasHora, falta_dsr=@FaltaDsr, total_bruto=@TotalBruto, inss=@Inss,
  adiant_sal=@AdiantSal, vale_trans=@ValeTrans, cesta_basica=@CestaBasica, cafe_manha=@CafeManha,
  credito_mes_ant=@CreditoMesAnt, cont_sindical=@ContSindical, plano_sindic=@PlanoSindic,
  cont_confede=@ContConfede, tot_desconto=@TotDesconto, sal_familia=@SalFamilia,
  qtde_filho_sal_fam=@QtdeFilhoSalFam, credito_prox_mes=@CreditoProxMes, salario_liquido=@SalarioLiquido,
  vale=@Vale, totalareceber=@TotalAReceber, total_he=@TotalHe, valor_he=@ValorHe, outros=@Outros,
  total_receber_f=@TotalReceberF, obs=@Obs, dsr=@Dsr, horasmes=@HorasMes, funcfabrica=@FuncFabrica,
  valetransporte=@ValeTransporteFlag, valor_cestabasica=@ValorCestaBasica,
  valor_salariominimo=@ValorSalarioMinimo, valor_salarioservente=@ValorSalarioServente, pis=@Pis
WHERE codfolha=@CodFolha;";
                await conn.ExecuteAsync(upd, item, tx);
            }
        }
    }
}
