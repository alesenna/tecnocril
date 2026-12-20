using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class MedicaoRepository
    {
        private readonly DbConnectionFactory _factory;

        public MedicaoRepository(DbConnectionFactory factory) => _factory = factory;

        private const string SelectMedicaoSql = @"
SELECT m.codigo AS Codigo, m.data AS Data, m.fatparfinal AS FatParFinal,
       COALESCE(m.codproposta, 0) AS CodProposta, m.mednumero AS MedNumero,
       COALESCE(m.quantm2total, 0) AS QuantM2Total, COALESCE(m.acumtotal, 0) AS AcumTotal,
       COALESCE(m.prevtotal, 0) AS PrevTotal, COALESCE(m.saldototal, 0) AS SaldoTotal,
       m.obs AS Obs, COALESCE(NULLIF(m.faturada, ''), 'NÃO FATURADA') AS Faturada,
       COALESCE(m.origem_arquivo, 0) AS OrigemArquivo,
       COALESCE(p.propn, '') AS NProp, COALESCE(p.razaosocial, '') AS Cliente,
       COALESCE(p.obra, '') AS Obra, COALESCE(p.vendedor, '') AS Vendedor
FROM obra_medicoes m
LEFT JOIN com_pedidos p ON p.codigo = m.codproposta";

        public async Task<List<Medicao>> ListarAsync(
            string filtroMedNum = "",
            string filtroPropN = "",
            string filtroClienteObra = "",
            DateTime? dataDe = null,
            DateTime? dataAte = null,
            bool incluirArquivo = false,
            int limit = 500)
        {
            string sql = $@"
{SelectMedicaoSql}
WHERE (@IncluirArquivo = 1 OR COALESCE(m.origem_arquivo, 0) = 0)
  AND (@MedNum = '' OR CAST(COALESCE(m.mednumero, '') AS CHAR) LIKE @MedNumLike)
  AND (@PropN = '' OR p.propn LIKE @PropNLike)
  AND (@CliObra = '' OR p.razaosocial LIKE @CliObraLike OR p.obra LIKE @CliObraLike)
  AND (@DataDe IS NULL OR m.data >= @DataDe)
  AND (@DataAte IS NULL OR m.data <= @DataAte)
ORDER BY m.codigo DESC
LIMIT @Limit;";
            string mn = (filtroMedNum ?? string.Empty).Trim();
            string pn = (filtroPropN ?? string.Empty).Trim();
            string co = (filtroClienteObra ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<Medicao>(sql, new
                {
                    IncluirArquivo = incluirArquivo ? 1 : 0,
                    MedNum = mn, MedNumLike = "%" + mn + "%",
                    PropN = pn, PropNLike = "%" + pn + "%",
                    CliObra = co, CliObraLike = "%" + co + "%",
                    DataDe = dataDe?.Date,
                    DataAte = dataAte?.Date,
                    Limit = limit
                })).ToList();
            }
        }

        public async Task<List<Medicao>> ListarPorPropostaAsync(int codProposta)
        {
            string sql = $"{SelectMedicaoSql} WHERE m.codproposta = @Cod ORDER BY m.mednumero, m.codigo;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<Medicao>(sql, new { Cod = codProposta })).ToList();
            }
        }

        public async Task<Medicao> ObterPorIdAsync(int codigo)
        {
            string sql = $"{SelectMedicaoSql} WHERE m.codigo = @Id LIMIT 1;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.QueryFirstOrDefaultAsync<Medicao>(sql, new { Id = codigo });
            }
        }

        public async Task<List<MedicaoDetalhe>> ListarDetalhesAsync(int codMed)
        {
            const string sql = @"
SELECT d.codigo AS Codigo, COALESCE(d.codmed, 0) AS CodMed, d.codproduto AS CodProduto,
       COALESCE(d.comp, 0) AS Comp, COALESCE(d.altura, 0) AS Altura, COALESCE(d.x, 1) AS X,
       COALESCE(d.totalm2, 0) AS TotalM2, d.obs AS Obs, d.local AS Local,
       COALESCE(d.codprop, 0) AS CodProp, COALESCE(d.origem_arquivo, 0) AS OrigemArquivo,
       COALESCE(pr.material, '') AS NomeProduto, COALESCE(NULLIF(pr.faixa, ''), 'N') AS Faixa
FROM obra_medicao_detalhes d
LEFT JOIN cad_produtos pr ON pr.codigomat = d.codproduto
WHERE d.codmed = @Cod
ORDER BY d.codigo;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var list = (await conn.QueryAsync<MedicaoDetalhe>(sql, new { Cod = codMed })).ToList();
                foreach (var it in list) it.Recalcular();
                return list;
            }
        }

        public async Task<List<MedicaoDetalhe>> ListarDetalhesPorPropostaAsync(int codProposta)
        {
            const string sql = @"
SELECT d.codigo AS Codigo, COALESCE(d.codmed, 0) AS CodMed, d.codproduto AS CodProduto,
       COALESCE(d.comp, 0) AS Comp, COALESCE(d.altura, 0) AS Altura, COALESCE(d.x, 1) AS X,
       COALESCE(d.totalm2, 0) AS TotalM2, d.obs AS Obs, d.local AS Local,
       COALESCE(d.codprop, 0) AS CodProp, COALESCE(d.origem_arquivo, 0) AS OrigemArquivo,
       COALESCE(pr.material, '') AS NomeProduto, COALESCE(NULLIF(pr.faixa, ''), 'N') AS Faixa
FROM obra_medicao_detalhes d
LEFT JOIN cad_produtos pr ON pr.codigomat = d.codproduto
WHERE d.codprop = @Cod
ORDER BY d.local, d.codigo;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var list = (await conn.QueryAsync<MedicaoDetalhe>(sql, new { Cod = codProposta })).ToList();
                foreach (var it in list) it.Recalcular();
                return list;
            }
        }

        public async Task<List<string>> ListarLocaisPorPropostaAsync(int codProposta)
        {
            const string sql = @"
SELECT DISTINCT COALESCE(local, '') AS Local
FROM obra_medicao_detalhes
WHERE codprop = @Cod AND local IS NOT NULL AND TRIM(local) <> ''
ORDER BY local;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<string>(sql, new { Cod = codProposta })).ToList();
            }
        }

        public async Task<List<MedicaoResumo>> ListarResumosAsync(int codMed)
        {
            const string sql = @"
SELECT r.codigo AS Codigo, COALESCE(r.codmed, 0) AS CodMed, r.codprod AS CodProd,
       COALESCE(r.quantm2, 0) AS QuantM2, COALESCE(NULLIF(r.uni, ''), 'm²') AS Uni,
       r.descricao AS Descricao, COALESCE(r.acumulado, 0) AS Acumulado,
       COALESCE(r.previsao, 0) AS Previsao, COALESCE(r.saldo, 0) AS Saldo,
       COALESCE(r.origem_arquivo, 0) AS OrigemArquivo,
       COALESCE(pr.preco, 0) AS ValorProd
FROM obra_medicao_resumos r
LEFT JOIN cad_produtos pr ON pr.codigomat = r.codprod
WHERE r.codmed = @Cod
ORDER BY r.codigo;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var list = (await conn.QueryAsync<MedicaoResumo>(sql, new { Cod = codMed })).ToList();
                foreach (var r in list) r.RecalcularSaldo();
                return list;
            }
        }

        public async Task<int> SalvarAsync(Medicao m, IEnumerable<MedicaoDetalhe> detalhes, IEnumerable<MedicaoResumo> resumos)
        {
            var detList = (detalhes ?? Enumerable.Empty<MedicaoDetalhe>()).ToList();
            var resList = (resumos ?? Enumerable.Empty<MedicaoResumo>()).ToList();
            foreach (var d in detList) d.Recalcular();
            foreach (var r in resList) r.RecalcularSaldo();

            m.QuantM2Total = detList.Sum(x => x.TotalM2);
            m.AcumTotal = resList.Sum(x => x.Acumulado);
            m.PrevTotal = resList.Sum(x => x.Previsao);
            m.SaldoTotal = m.AcumTotal - m.PrevTotal;

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    if (m.Codigo <= 0)
                    {
                        const string sqlIns = @"
INSERT INTO obra_medicoes
  (data, fatparfinal, codproposta, mednumero, quantm2total, acumtotal, prevtotal, saldototal, obs, faturada, origem_arquivo)
VALUES
  (@Data, @FatParFinal, @CodProposta, @MedNumero, @QuantM2Total, @AcumTotal, @PrevTotal, @SaldoTotal, @Obs, @Faturada, 0);
SELECT LAST_INSERT_ID();";
                        m.Codigo = await conn.ExecuteScalarAsync<int>(sqlIns, m, tx);
                    }
                    else
                    {
                        const string sqlUpd = @"
UPDATE obra_medicoes SET
  data=@Data, fatparfinal=@FatParFinal, codproposta=@CodProposta, mednumero=@MedNumero,
  quantm2total=@QuantM2Total, acumtotal=@AcumTotal, prevtotal=@PrevTotal, saldototal=@SaldoTotal,
  obs=@Obs, faturada=@Faturada
WHERE codigo=@Codigo;";
                        await conn.ExecuteAsync(sqlUpd, m, tx);
                    }

                    await conn.ExecuteAsync("DELETE FROM obra_medicao_detalhes WHERE codmed = @Cod;", new { Cod = m.Codigo }, tx);
                    const string sqlDet = @"
INSERT INTO obra_medicao_detalhes (codmed, codproduto, comp, altura, x, totalm2, obs, local, codprop, origem_arquivo)
VALUES (@CodMed, @CodProduto, @Comp, @Altura, @X, @TotalM2, @Obs, @Local, @CodProp, 0);";
                    foreach (var d in detList)
                    {
                        d.CodMed = m.Codigo;
                        d.CodProp = m.CodProposta;
                        await conn.ExecuteAsync(sqlDet, d, tx);
                    }

                    await conn.ExecuteAsync("DELETE FROM obra_medicao_resumos WHERE codmed = @Cod;", new { Cod = m.Codigo }, tx);
                    const string sqlRes = @"
INSERT INTO obra_medicao_resumos (codmed, codprod, quantm2, uni, descricao, acumulado, previsao, saldo, origem_arquivo)
VALUES (@CodMed, @CodProd, @QuantM2, @Uni, @Descricao, @Acumulado, @Previsao, @Saldo, 0);";
                    foreach (var r in resList)
                    {
                        r.CodMed = m.Codigo;
                        await conn.ExecuteAsync(sqlRes, r, tx);
                    }

                    tx.Commit();
                    return m.Codigo;
                }
            }
        }

        public async Task SalvarResumosAsync(int codMed, IEnumerable<MedicaoResumo> resumos)
        {
            var list = (resumos ?? Enumerable.Empty<MedicaoResumo>()).ToList();
            foreach (var r in list) r.RecalcularSaldo();

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    await conn.ExecuteAsync("DELETE FROM obra_medicao_resumos WHERE codmed = @Cod;", new { Cod = codMed }, tx);
                    const string sqlRes = @"
INSERT INTO obra_medicao_resumos (codmed, codprod, quantm2, uni, descricao, acumulado, previsao, saldo, origem_arquivo)
VALUES (@CodMed, @CodProd, @QuantM2, @Uni, @Descricao, @Acumulado, @Previsao, @Saldo, 0);";
                    foreach (var r in list)
                    {
                        r.CodMed = codMed;
                        await conn.ExecuteAsync(sqlRes, r, tx);
                    }
                    await conn.ExecuteAsync(
                        "UPDATE obra_medicoes SET acumtotal=@Acum, prevtotal=@Prev, saldototal=@Saldo WHERE codigo=@Cod;",
                        new { Acum = list.Sum(x => x.Acumulado), Prev = list.Sum(x => x.Previsao), Saldo = list.Sum(x => x.Saldo), Cod = codMed }, tx);
                    tx.Commit();
                }
            }
        }

        private sealed class ProdutoTotalRow
        {
            public int CodProd { get; set; }
            public decimal Total { get; set; }
        }

        /// <summary>
        /// Retorna mapa CodProd -> SUM(metros) decimal exato dos itens da proposta/pedido (corrigindo truncamento AsInteger do legado).
        /// </summary>
        public async Task<Dictionary<int, decimal>> ObterPrevisoesPorProdutoAsync(int codProposta)
        {
            const string sql = @"
SELECT codprod AS CodProd, SUM(COALESCE(metros, 0)) AS Total
FROM com_pedido_itens
WHERE codproposta = @Cod AND codprod IS NOT NULL
GROUP BY codprod;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var rows = await conn.QueryAsync<ProdutoTotalRow>(sql, new { Cod = codProposta });
                var map = new Dictionary<int, decimal>();
                foreach (var r in rows)
                    map[r.CodProd] = r.Total;
                return map;
            }
        }

        public async Task<Dictionary<int, decimal>> ObterAcumuladoAnteriorPorProdutoAsync(int codProposta, int codMedAtual, int? medNumAtual)
        {
            const string sql = @"
SELECT r.codprod AS CodProd, SUM(COALESCE(r.quantm2, 0)) AS Total
FROM obra_medicao_resumos r
INNER JOIN obra_medicoes m ON m.codigo = r.codmed
WHERE m.codproposta = @CodProp
  AND m.codigo <> @CodMed
  AND (@MedNum IS NULL OR COALESCE(m.mednumero, 0) < @MedNum)
  AND r.codprod IS NOT NULL
GROUP BY r.codprod;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var rows = await conn.QueryAsync<ProdutoTotalRow>(sql, new { CodProp = codProposta, CodMed = codMedAtual, MedNum = medNumAtual });
                var map = new Dictionary<int, decimal>();
                foreach (var r in rows)
                    map[r.CodProd] = r.Total;
                return map;
            }
        }

        public async Task ExcluirAsync(int codMed)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                string status = await conn.ExecuteScalarAsync<string>("SELECT COALESCE(faturada, '') FROM obra_medicoes WHERE codigo = @Cod;", new { Cod = codMed });
                if (string.Equals((status ?? string.Empty).Trim(), "FATURADA", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Esta medição já está FATURADA e não pode ser excluída antes de remover o faturamento.");

                using (var tx = conn.BeginTransaction())
                {
                    await conn.ExecuteAsync("DELETE FROM obra_medicao_detalhes WHERE codmed = @Cod;", new { Cod = codMed }, tx);
                    await conn.ExecuteAsync("DELETE FROM obra_medicao_resumos WHERE codmed = @Cod;", new { Cod = codMed }, tx);
                    await conn.ExecuteAsync("DELETE FROM obra_medicoes WHERE codigo = @Cod;", new { Cod = codMed }, tx);
                    tx.Commit();
                }
            }
        }
    }
}
