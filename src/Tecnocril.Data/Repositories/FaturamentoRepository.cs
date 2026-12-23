using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class FaturamentoRepository
    {
        private readonly DbConnectionFactory _factory;

        public FaturamentoRepository(DbConnectionFactory factory) => _factory = factory;

        private const string SelectFatCols = @"
SELECT f.codigo AS Codigo, f.codfatn AS CodFatN, COALESCE(f.codproposta, 0) AS CodProposta,
       f.codcliente AS CodCliente, COALESCE(f.fatnum, 1) AS FatNum,
       COALESCE(f.desc1, 0) AS Desc1, COALESCE(f.desc2, 0) AS Desc2, COALESCE(f.desc3, 0) AS Desc3,
       COALESCE(f.desc4, 0) AS Desc4, COALESCE(f.desc5, 0) AS Desc5, COALESCE(f.desc6, 0) AS Desc6,
       f.descdesc1 AS DescDesc1, f.descdesc2 AS DescDesc2, f.descdesc3 AS DescDesc3,
       f.descdesc4 AS DescDesc4, f.descdesc5 AS DescDesc5, f.descdesc6 AS DescDesc6,
       COALESCE(f.acres1, 0) AS Acres1, COALESCE(f.acres2, 0) AS Acres2,
       COALESCE(f.acres3, 0) AS Acres3, COALESCE(f.acres4, 0) AS Acres4,
       f.descacres1 AS DescAcres1, f.descacres2 AS DescAcres2,
       f.descacres3 AS DescAcres3, f.descacres4 AS DescAcres4,
       COALESCE(f.totalbruto, 0) AS TotalBruto, COALESCE(f.totalacres, 0) AS TotalAcres,
       COALESCE(f.totaldesc, 0) AS TotalDesc, COALESCE(f.totalliquido, 0) AS TotalLiquido,
       f.obsfat AS ObsFat, COALESCE(f.metragemtotal, 0) AS MetragemTotal,
       f.razaofat AS RazaoFat, f.endfat AS EndFat, f.cidfat AS CidFat, f.cepfat AS CepFat,
       f.estfat AS EstFat, f.inscfat AS InscFat, f.cnpjfat AS CnpjFat,
       f.datafaturamento AS DataFaturamento, f.codcondfat AS CodCondFat, f.local AS Local,
       f.medicaon AS MedicaoN, f.medicaocod AS MedicaoCod, f.descserv AS DescServ,
       f.obsdesc1 AS ObsDesc1, f.obsdesc2 AS ObsDesc2, f.obsdesc3 AS ObsDesc3,
       COALESCE(f.origem_arquivo, 0) AS OrigemArquivo,
       COALESCE(cp.descricao, '') AS DescCondPgto,
       COALESCE(p.propn, '') AS PropN, COALESCE(p.obra, '') AS Obra,
       COALESCE(p.vendedor, '') AS Vendedor, p.codvendedor AS CodVendedor
FROM fat_faturamentos f
LEFT JOIN cad_condicoes_pagamento cp ON cp.codcondpag = f.codcondfat
LEFT JOIN com_pedidos p ON p.codigo = f.codproposta";

        public async Task<List<Faturamento>> ListarPorPropostaAsync(int codProposta)
        {
            string sql = $"{SelectFatCols} WHERE f.codproposta = @Cod ORDER BY f.fatnum, f.codigo;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var list = (await conn.QueryAsync<Faturamento>(sql, new { Cod = codProposta })).ToList();
                foreach (var f in list) f.Recalcular();
                return list;
            }
        }

        public async Task<Faturamento> ObterPorIdAsync(int codigo)
        {
            string sql = $"{SelectFatCols} WHERE f.codigo = @Id LIMIT 1;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var f = await conn.QueryFirstOrDefaultAsync<Faturamento>(sql, new { Id = codigo });
                f?.Recalcular();
                return f;
            }
        }

        public async Task<bool> ExisteCodFatNAsync(string codFatN, int ignorarCodigo = 0)
        {
            const string sql = "SELECT COUNT(1) FROM fat_faturamentos WHERE codfatn = @CodFatN AND codigo <> @Ign;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.ExecuteScalarAsync<int>(sql, new { CodFatN = (codFatN ?? string.Empty).Trim(), Ign = ignorarCodigo }) > 0;
            }
        }

        public async Task<List<FaturamentoItem>> ListarItensAsync(string codFatN)
        {
            if (string.IsNullOrWhiteSpace(codFatN)) return new List<FaturamentoItem>();
            const string sql = @"
SELECT codprodfat AS CodProdFat, codfat AS CodFat, COALESCE(codproposta, 0) AS CodProposta,
       COALESCE(qtde, 0) AS Qtde, COALESCE(NULLIF(unid, ''), 'm²') AS Unid,
       COALESCE(unitario, 0) AS Unitario, COALESCE(total, 0) AS Total,
       codprod AS CodProd, descprod AS DescProd, COALESCE(origem_arquivo, 0) AS OrigemArquivo
FROM fat_faturamento_itens
WHERE codfat = @CodFat
ORDER BY codprodfat;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var list = (await conn.QueryAsync<FaturamentoItem>(sql, new { CodFat = codFatN.Trim() })).ToList();
                foreach (var it in list) it.Recalcular();
                return list;
            }
        }

        public async Task<List<DuplicataReceber>> ListarDuplicatasPorFaturaAsync(string codFatN)
        {
            if (string.IsNullOrWhiteSpace(codFatN)) return new List<DuplicataReceber>();
            const string sql = @"
SELECT codigodup AS CodigoDup, codigopedido AS CodigoPedido, codpedido2 AS CodPedido2,
       codcliente AS CodCliente, razaosocial AS RazaoSocial, codvendedor AS CodVendedor,
       dataemissaoped AS DataEmissaoPed, condpagto AS CondPagto, parcelamento AS Parcelamento,
       vencimento AS Vencimento, COALESCE(valor, 0) AS Valor, obs AS Obs, dupnumero AS DupNumero,
       datapgto AS DataPgto, local AS Local, posicao AS Posicao, ultima AS Ultima,
       COALESCE(juros, 0) AS Juros, COALESCE(desconto, 0) AS Desconto,
       COALESCE(totalpago, 0) AS TotalPago, COALESCE(faltapagar, 0) AS FaltaPagar,
       COALESCE(origem_arquivo, 0) AS OrigemArquivo
FROM fin_contas_receber
WHERE codpedido2 = @CodFat
ORDER BY codigodup;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var list = (await conn.QueryAsync<DuplicataReceber>(sql, new { CodFat = codFatN.Trim() })).ToList();
                foreach (var d in list)
                {
                    if (string.Equals((d.Posicao ?? string.Empty).Trim(), "P", StringComparison.OrdinalIgnoreCase))
                    {
                        d.TotalPago = Math.Round(d.Valor + d.Juros - d.Desconto, 2, MidpointRounding.AwayFromZero);
                        d.FaltaPagar = d.TotalPago <= d.Valor ? Math.Round(d.Valor - d.TotalPago, 2, MidpointRounding.AwayFromZero) : 0m;
                    }
                    else
                    {
                        d.FaltaPagar = d.Valor;
                    }
                }
                return list;
            }
        }

        public async Task<int> SalvarAsync(Faturamento f, IEnumerable<FaturamentoItem> itens)
        {
            var list = (itens ?? Enumerable.Empty<FaturamentoItem>()).ToList();
            foreach (var it in list) it.Recalcular();
            if (list.Count > 0) f.TotalBruto = list.Sum(x => x.Total);
            f.Recalcular();

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    if (f.Codigo <= 0)
                    {
                        const string sqlIns = @"
INSERT INTO fat_faturamentos
  (codfatn, codproposta, codcliente, fatnum, desc1, desc2, desc3, desc4, desc5, desc6,
   descdesc1, descdesc2, descdesc3, descdesc4, descdesc5, descdesc6,
   acres1, acres2, acres3, acres4, descacres1, descacres2, descacres3, descacres4,
   totalbruto, totalacres, totaldesc, totalliquido, obsfat, metragemtotal,
   razaofat, endfat, cidfat, cepfat, estfat, inscfat, cnpjfat, datafaturamento,
   codcondfat, local, medicaon, medicaocod, descserv, obsdesc1, obsdesc2, obsdesc3, origem_arquivo)
VALUES
  (@CodFatN, @CodProposta, @CodCliente, @FatNum, @Desc1, @Desc2, @Desc3, @Desc4, @Desc5, @Desc6,
   @DescDesc1, @DescDesc2, @DescDesc3, @DescDesc4, @DescDesc5, @DescDesc6,
   @Acres1, @Acres2, @Acres3, @Acres4, @DescAcres1, @DescAcres2, @DescAcres3, @DescAcres4,
   @TotalBruto, @TotalAcres, @TotalDesc, @TotalLiquido, @ObsFat, @MetragemTotal,
   @RazaoFat, @EndFat, @CidFat, @CepFat, @EstFat, @InscFat, @CnpjFat, @DataFaturamento,
   @CodCondFat, @Local, @MedicaoN, @MedicaoCod, @DescServ, @ObsDesc1, @ObsDesc2, @ObsDesc3, 0);
SELECT LAST_INSERT_ID();";
                        f.Codigo = await conn.ExecuteScalarAsync<int>(sqlIns, f, tx);
                    }
                    else
                    {
                        const string sqlUpd = @"
UPDATE fat_faturamentos SET
  codfatn=@CodFatN, codproposta=@CodProposta, codcliente=@CodCliente, fatnum=@FatNum,
  desc1=@Desc1, desc2=@Desc2, desc3=@Desc3, desc4=@Desc4, desc5=@Desc5, desc6=@Desc6,
  descdesc1=@DescDesc1, descdesc2=@DescDesc2, descdesc3=@DescDesc3,
  descdesc4=@DescDesc4, descdesc5=@DescDesc5, descdesc6=@DescDesc6,
  acres1=@Acres1, acres2=@Acres2, acres3=@Acres3, acres4=@Acres4,
  descacres1=@DescAcres1, descacres2=@DescAcres2, descacres3=@DescAcres3, descacres4=@DescAcres4,
  totalbruto=@TotalBruto, totalacres=@TotalAcres, totaldesc=@TotalDesc, totalliquido=@TotalLiquido,
  obsfat=@ObsFat, metragemtotal=@MetragemTotal, razaofat=@RazaoFat, endfat=@EndFat,
  cidfat=@CidFat, cepfat=@CepFat, estfat=@EstFat, inscfat=@InscFat, cnpjfat=@CnpjFat,
  datafaturamento=@DataFaturamento, codcondfat=@CodCondFat, local=@Local,
  medicaon=@MedicaoN, medicaocod=@MedicaoCod, descserv=@DescServ,
  obsdesc1=@ObsDesc1, obsdesc2=@ObsDesc2, obsdesc3=@ObsDesc3
WHERE codigo=@Codigo;";
                        await conn.ExecuteAsync(sqlUpd, f, tx);
                    }

                    if (!string.IsNullOrWhiteSpace(f.CodFatN))
                    {
                        await conn.ExecuteAsync("DELETE FROM fat_faturamento_itens WHERE codfat = @CodFat;", new { CodFat = f.CodFatN.Trim() }, tx);
                        const string sqlItem = @"
INSERT INTO fat_faturamento_itens (codfat, codproposta, qtde, unid, unitario, total, codprod, descprod, origem_arquivo)
VALUES (@CodFat, @CodProposta, @Qtde, @Unid, @Unitario, @Total, @CodProd, @DescProd, 0);";
                        foreach (var it in list)
                        {
                            it.CodFat = f.CodFatN.Trim();
                            it.CodProposta = f.CodProposta;
                            await conn.ExecuteAsync(sqlItem, it, tx);
                        }
                    }

                    if (f.MedicaoCod.HasValue && f.MedicaoCod.Value > 0)
                    {
                        await conn.ExecuteAsync(
                            "UPDATE obra_medicoes SET faturada = 'FATURADA' WHERE codigo = @CodMed;",
                            new { CodMed = (int)f.MedicaoCod.Value }, tx);
                    }

                    tx.Commit();
                    return f.Codigo;
                }
            }
        }

        /// <summary>
        /// Altera o numero da fatura de forma transacional em fat_faturamentos, fat_faturamento_itens e fin_contas_receber
        /// (corrigindo o bug legado de loop infinito e duplicatas orfas em MudarNFat.pas).
        /// </summary>
        public async Task MudarNumeroFaturaAsync(int codFatId, string codFatAntigo, string codFatNovo)
        {
            string antigo = (codFatAntigo ?? string.Empty).Trim();
            string novo = (codFatNovo ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(novo)) throw new InvalidOperationException("Informe o novo número da fatura.");
            if (string.Equals(antigo, novo, StringComparison.OrdinalIgnoreCase)) return;
            if (await ExisteCodFatNAsync(novo, codFatId))
                throw new InvalidOperationException($"Já existe uma fatura com o número '{novo}'.");

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    await conn.ExecuteAsync("UPDATE fat_faturamentos SET codfatn = @Novo WHERE codigo = @Id;", new { Novo = novo, Id = codFatId }, tx);
                    if (!string.IsNullOrEmpty(antigo))
                    {
                        await conn.ExecuteAsync("UPDATE fat_faturamento_itens SET codfat = @Novo WHERE codfat = @Antigo;", new { Novo = novo, Antigo = antigo }, tx);
                        await conn.ExecuteAsync(
                            "UPDATE fin_contas_receber SET codpedido2 = @Novo, dupnumero = REPLACE(dupnumero, @Antigo, @Novo) WHERE codpedido2 = @Antigo;",
                            new { Novo = novo, Antigo = antigo }, tx);
                    }
                    tx.Commit();
                }
            }
        }

        public async Task<int> GerarDuplicatasAsync(Faturamento f, CondicaoPagamento cond, string fechadoProposta)
        {
            if (!f.DataFaturamento.HasValue)
                throw new InvalidOperationException("Informe a Data de Faturamento antes de gerar as duplicatas.");
            if (string.IsNullOrWhiteSpace(f.CodFatN))
                throw new InvalidOperationException("Informe o Número da Fatura antes de gerar as duplicatas.");
            if (cond == null || cond.NParcelas <= 0)
                throw new InvalidOperationException("Selecione uma Condição de Pagamento válida (1 a 6 parcelas).");

            int nParc = Math.Min(6, Math.Max(1, cond.NParcelas));
            int[] dias = { cond.Dias1, cond.Dias2, cond.Dias3, cond.Dias4, cond.Dias5, cond.Dias6 };
            string[] sufixos = { "_A", "_B", "_C", "_D", "_E", "_F" };
            string ultimaFlag = string.Equals((fechadoProposta ?? "AC").Trim(), "AC", StringComparison.OrdinalIgnoreCase) ? "C" : "S";

            decimal total = f.TotalLiquido;
            decimal parcelaBase = Math.Round(total / nParc, 2, MidpointRounding.AwayFromZero);
            decimal somaAcum = 0m;

            const string sql = @"
INSERT INTO fin_contas_receber
  (codigopedido, codpedido2, codcliente, razaosocial, codvendedor, dataemissaoped,
   condpagto, parcelamento, vencimento, valor, dupnumero, local, posicao, ultima, origem_arquivo)
VALUES
  (@CodigoPedido, @CodPedido2, @CodCliente, @RazaoSocial, @CodVendedor, @DataEmissaoPed,
   @CondPagto, @Parcelamento, @Vencimento, @Valor, @DupNumero, @Local, '', @Ultima, 0);";

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    for (int i = 0; i < nParc; i++)
                    {
                        decimal valorParc = (i == nParc - 1) ? Math.Round(total - somaAcum, 2, MidpointRounding.AwayFromZero) : parcelaBase;
                        somaAcum += valorParc;
                        string dupNum = f.CodFatN.Trim() + sufixos[i];
                        if (dupNum.Length > 10) dupNum = dupNum.Substring(0, 10);

                        await conn.ExecuteAsync(sql, new
                        {
                            CodigoPedido = f.CodProposta,
                            CodPedido2 = f.CodFatN.Trim(),
                            CodCliente = f.CodCliente,
                            RazaoSocial = f.RazaoFat,
                            CodVendedor = f.CodVendedor.HasValue ? f.CodVendedor.Value.ToString() : string.Empty,
                            DataEmissaoPed = f.DataFaturamento.Value.Date,
                            CondPagto = (decimal)cond.CodCondPag,
                            Parcelamento = i + 1,
                            Vencimento = f.DataFaturamento.Value.Date.AddDays(dias[i]),
                            Valor = valorParc,
                            DupNumero = dupNum,
                            Local = string.IsNullOrWhiteSpace(f.Local) ? "Bradesco" : f.Local,
                            Ultima = ultimaFlag
                        }, tx);
                    }
                    tx.Commit();
                }
            }
            return nParc;
        }

        public async Task ExcluirDuplicatasAsync(string codFatN)
        {
            if (string.IsNullOrWhiteSpace(codFatN)) return;
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM fin_contas_receber WHERE codpedido2 = @CodFat;", new { CodFat = codFatN.Trim() });
            }
        }

        public async Task ExcluirFaturamentoAsync(int codFatId, string codFatN, decimal? medicaoCod)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    if (!string.IsNullOrWhiteSpace(codFatN))
                    {
                        await conn.ExecuteAsync("DELETE FROM fat_faturamento_itens WHERE codfat = @CodFat;", new { CodFat = codFatN.Trim() }, tx);
                        await conn.ExecuteAsync("DELETE FROM fin_contas_receber WHERE codpedido2 = @CodFat;", new { CodFat = codFatN.Trim() }, tx);
                    }
                    await conn.ExecuteAsync("DELETE FROM fat_faturamentos WHERE codigo = @Id;", new { Id = codFatId }, tx);

                    if (medicaoCod.HasValue && medicaoCod.Value > 0)
                    {
                        int outras = await conn.ExecuteScalarAsync<int>(
                            "SELECT COUNT(1) FROM fat_faturamentos WHERE medicaocod = @CodMed;",
                            new { CodMed = medicaoCod.Value }, tx);
                        if (outras == 0)
                        {
                            await conn.ExecuteAsync(
                                "UPDATE obra_medicoes SET faturada = 'NÃO FATURADA' WHERE codigo = @CodMed;",
                                new { CodMed = (int)medicaoCod.Value }, tx);
                        }
                    }

                    tx.Commit();
                }
            }
        }
    }
}
