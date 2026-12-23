using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using MySqlConnector;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class FinanceiroRepository
    {
        private readonly DbConnectionFactory _factory;

        public FinanceiroRepository(DbConnectionFactory factory) => _factory = factory;

        private sealed class DiaTotaisSqlRow
        {
            public decimal Ent { get; set; }
            public decimal Sai { get; set; }
        }

        private sealed class ProjecaoDiaSqlRow
        {
            public DateTime Dt { get; set; }
            public decimal Val { get; set; }
            public int Qtd { get; set; }
        }

        // =====================================================================
        // 1. CONTAS A RECEBER (fin_contas_receber)
        // =====================================================================
        public async Task<List<ContaReceberItem>> ListarContasReceberAsync(
            DateTime? vencDe = null,
            DateTime? vencAte = null,
            DateTime? pgtoDe = null,
            DateTime? pgtoAte = null,
            string statusFiltro = "",   // "", "A", "VENCIDOS", "P", "C"
            string filtroCliente = "",
            string filtroDup = "",
            string filtroLocal = "",
            bool incluirArquivo = false,
            int limit = 1500)
        {
            const string sql = @"
SELECT codigodup AS CodigoDup, codigopedido AS CodigoPedido, codpedido2 AS CodPedido2,
       codcliente AS CodCliente, COALESCE(razaosocial, '') AS RazaoSocial,
       COALESCE(codvendedor, '') AS CodVendedor, dataemissaoped AS DataEmissaoPed,
       condpagto AS CondPagto, parcelamento AS Parcelamento, vencimento AS Vencimento,
       COALESCE(valor, 0) AS Valor, COALESCE(obs, '') AS Obs,
       COALESCE(dupnumero, '') AS DupNumero, datapgto AS DataPgto,
       COALESCE(NULLIF(TRIM(local), ''), 'Bradesco') AS Local,
       UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) AS Posicao,
       COALESCE(ultima, '') AS Ultima,
       COALESCE(juros, 0) AS Juros, COALESCE(desconto, 0) AS Desconto,
       CASE
         WHEN UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'P'
           THEN COALESCE(NULLIF(totalpago, 0), GREATEST(0, COALESCE(valor, 0) + COALESCE(juros, 0) - COALESCE(desconto, 0)), 0)
         ELSE COALESCE(totalpago, 0)
       END AS TotalPago,
       CASE
         WHEN UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) IN ('P', 'C', 'X') THEN 0
         ELSE GREATEST(0, COALESCE(valor, 0) - COALESCE(totalpago, 0))
       END AS FaltaPagar,
       COALESCE(origem_arquivo, 0) AS OrigemArquivo
FROM fin_contas_receber
WHERE (@Arq = 1 OR COALESCE(origem_arquivo, 0) = 0)
  AND (@VencDe IS NULL OR vencimento >= @VencDe)
  AND (@VencAte IS NULL OR vencimento <= @VencAte)
  AND (@PgtoDe IS NULL OR datapgto >= @PgtoDe)
  AND (@PgtoAte IS NULL OR datapgto <= @PgtoAte)
  AND (@Cli = '' OR razaosocial LIKE @CliLike OR obs LIKE @CliLike)
  AND (@Dup = '' OR dupnumero LIKE @DupLike OR codpedido2 LIKE @DupLike OR CAST(COALESCE(codigopedido, '') AS CHAR) LIKE @DupLike)
  AND (@Loc = '' OR UPPER(COALESCE(local, '')) LIKE @LocLike)
  AND (
        @St = ''
        OR (@St = 'A' AND UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A')
        OR (@St = 'VENCIDOS' AND UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A' AND vencimento < CURDATE())
        OR (@St = 'P' AND UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'P')
        OR (@St = 'C' AND UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) IN ('C', 'X'))
      )
ORDER BY vencimento DESC, codigodup DESC
LIMIT @Limit;";
            string cli = (filtroCliente ?? string.Empty).Trim();
            string dup = (filtroDup ?? string.Empty).Trim();
            string loc = (filtroLocal ?? string.Empty).Trim().ToUpperInvariant();
            string st = (statusFiltro ?? string.Empty).Trim().ToUpperInvariant();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<ContaReceberItem>(sql, new
                {
                    Arq = incluirArquivo ? 1 : 0,
                    VencDe = vencDe?.Date,
                    VencAte = vencAte?.Date,
                    PgtoDe = pgtoDe?.Date,
                    PgtoAte = pgtoAte?.Date,
                    Cli = cli,
                    CliLike = "%" + cli + "%",
                    Dup = dup,
                    DupLike = "%" + dup + "%",
                    Loc = loc,
                    LocLike = "%" + loc + "%",
                    St = st,
                    Limit = limit
                })).ToList();
            }
        }

        public async Task<int> SalvarContaReceberAsync(ContaReceberItem c)
        {
            if (string.IsNullOrWhiteSpace(c.RazaoSocial))
                throw new InvalidOperationException("Informe o cliente / razão social.");
            if (c.Valor <= 0)
                throw new InvalidOperationException("O valor do título deve ser maior que zero.");

            string pos = string.IsNullOrWhiteSpace(c.Posicao) ? "A" : c.Posicao.Trim().ToUpperInvariant();
            c.Posicao = pos;
            if (pos == "A")
                c.FaltaPagar = Math.Max(0m, Math.Round(c.Valor - c.TotalPago, 2));
            else
                c.FaltaPagar = 0m;

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (c.CodigoDup <= 0)
                {
                    const string ins = @"
INSERT INTO fin_contas_receber
  (codigopedido, codpedido2, codcliente, razaosocial, codvendedor, dataemissaoped, condpagto,
   parcelamento, vencimento, valor, obs, dupnumero, datapgto, local, posicao, ultima,
   juros, desconto, totalpago, faltapagar, origem_arquivo)
VALUES
  (@CodigoPedido, @CodPedido2, @CodCliente, @RazaoSocial, @CodVendedor, @DataEmissaoPed, @CondPagto,
   @Parcelamento, @Vencimento, @Valor, @Obs, @DupNumero, @DataPgto, @Local, @Posicao, @Ultima,
   @Juros, @Desconto, @TotalPago, @FaltaPagar, 0);
SELECT LAST_INSERT_ID();";
                    c.CodigoDup = await conn.ExecuteScalarAsync<int>(ins, c);
                    return c.CodigoDup;
                }
                else
                {
                    const string upd = @"
UPDATE fin_contas_receber SET
  codcliente=@CodCliente, razaosocial=@RazaoSocial, codvendedor=@CodVendedor,
  dataemissaoped=@DataEmissaoPed, parcelamento=@Parcelamento, vencimento=@Vencimento,
  valor=@Valor, obs=@Obs, dupnumero=@DupNumero, local=@Local,
  juros=@Juros, desconto=@Desconto, totalpago=@TotalPago, faltapagar=@FaltaPagar
WHERE codigodup=@CodigoDup;";
                    await conn.ExecuteAsync(upd, c);
                    return c.CodigoDup;
                }
            }
        }

        public async Task InserirParcelasReceberAsync(IEnumerable<ContaReceberItem> parcelas)
        {
            var list = (parcelas ?? Enumerable.Empty<ContaReceberItem>()).ToList();
            if (list.Count == 0) return;

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        const string ins = @"
INSERT INTO fin_contas_receber
  (codigopedido, codpedido2, codcliente, razaosocial, codvendedor, dataemissaoped, condpagto,
   parcelamento, vencimento, valor, obs, dupnumero, datapgto, local, posicao, ultima,
   juros, desconto, totalpago, faltapagar, origem_arquivo)
VALUES
  (@CodigoPedido, @CodPedido2, @CodCliente, @RazaoSocial, @CodVendedor, @DataEmissaoPed, @CondPagto,
   @Parcelamento, @Vencimento, @Valor, @Obs, @DupNumero, NULL, @Local, 'A', @Ultima,
   0, 0, 0, @Valor, 0);";
                        foreach (var p in list)
                            await conn.ExecuteAsync(ins, p, tx);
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

        public async Task BaixarContaReceberAsync(BaixaTituloRequest req)
        {
            if (req == null || req.CodigoDup <= 0)
                throw new InvalidOperationException("Título inválido.");
            if (req.ValorPagoAgora <= 0)
                throw new InvalidOperationException("Informe um valor recebido maior que zero.");

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        var atual = await conn.QueryFirstOrDefaultAsync<ContaReceberItem>(@"
SELECT codigodup AS CodigoDup, COALESCE(razaosocial, '') AS RazaoSocial,
       COALESCE(dupnumero, '') AS DupNumero, COALESCE(valor, 0) AS Valor,
       COALESCE(juros, 0) AS Juros, COALESCE(desconto, 0) AS Desconto,
       COALESCE(totalpago, 0) AS TotalPago,
       UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) AS Posicao,
       COALESCE(obs, '') AS Obs, COALESCE(local, '') AS Local
FROM fin_contas_receber WHERE codigodup = @Id FOR UPDATE;", new { Id = req.CodigoDup }, tx);

                        if (atual == null)
                            throw new InvalidOperationException("Título não encontrado.");
                        if (atual.Posicao == "C" || atual.Posicao == "X")
                            throw new InvalidOperationException("Não é possível baixar um título cancelado.");

                        decimal novoJuros = Math.Round(atual.Juros + req.Juros, 2);
                        decimal novoDesc = Math.Round(atual.Desconto + req.Desconto, 2);
                        decimal novoTotalPago = Math.Round(atual.TotalPago + req.ValorPagoAgora, 2);
                        decimal valorLiquidoEsperado = Math.Max(0m, Math.Round(atual.Valor + novoJuros - novoDesc, 2));

                        bool quitar = req.QuitarTotalmente || novoTotalPago >= valorLiquidoEsperado;
                        decimal novaFalta = quitar ? 0m : Math.Max(0m, Math.Round(valorLiquidoEsperado - novoTotalPago, 2));
                        string novaPos = quitar ? "P" : "A";
                        string novaObs = string.IsNullOrWhiteSpace(req.Obs) ? atual.Obs : req.Obs.Trim();
                        string novoLocal = string.IsNullOrWhiteSpace(req.Local) ? atual.Local : req.Local.Trim();

                        await conn.ExecuteAsync(@"
UPDATE fin_contas_receber SET
  posicao = @Pos, datapgto = @DtPgto, juros = @Juros, desconto = @Desc,
  totalpago = @TotPago, faltapagar = @Falta, local = @Local, obs = @Obs
WHERE codigodup = @Id;",
                            new
                            {
                                Pos = novaPos,
                                DtPgto = req.DataPagamento.Date,
                                Juros = novoJuros,
                                Desc = novoDesc,
                                TotPago = novoTotalPago,
                                Falta = novaFalta,
                                Local = novoLocal,
                                Obs = novaObs,
                                Id = req.CodigoDup
                            }, tx);

                        if (req.LancarNoFluxoCaixa)
                        {
                            string descFluxo = $"REC. DUP {atual.DupNumero} - {atual.RazaoSocial}";
                            if (descFluxo.Length > 100) descFluxo = descFluxo.Substring(0, 100);
                            await InserirMovimentoFluxoInternoAsync(conn, tx, new FluxoCaixaMovimento
                            {
                                Data = req.DataPagamento.Date,
                                Periodo = req.DataPagamento.ToString("MM/yyyy"),
                                Descricao = descFluxo,
                                CodFunc = req.Usuario ?? string.Empty,
                                Entrada = Math.Round(req.ValorPagoAgora, 2),
                                Saida = 0m,
                                Obs = $"Baixa Contas a Receber #{req.CodigoDup} ({novoLocal}). {req.Obs}".Trim(),
                                CodControle = req.CodigoDup,
                                TipoControle = "DUPREC"
                            });
                        }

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

        public async Task EstornarContaReceberAsync(int codigoDup)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        await conn.ExecuteAsync(@"
UPDATE fin_contas_receber SET
  posicao = 'A', datapgto = NULL, juros = 0, desconto = 0, totalpago = 0, faltapagar = COALESCE(valor, 0)
WHERE codigodup = @Id;", new { Id = codigoDup }, tx);

                        await conn.ExecuteAsync(
                            "DELETE FROM fin_fluxo_caixa WHERE codcontrole = @Id AND tipocontrole = 'DUPREC';",
                            new { Id = codigoDup }, tx);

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

        public async Task CancelarContaReceberAsync(int codigoDup, string motivo)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        await conn.ExecuteAsync(@"
UPDATE fin_contas_receber SET
  posicao = 'C', faltapagar = 0,
  obs = LEFT(CONCAT(COALESCE(NULLIF(obs,''), ''), CASE WHEN COALESCE(obs,'')='' THEN '' ELSE ' | ' END, 'CANCELADO: ', @Mot), 100)
WHERE codigodup = @Id;", new { Id = codigoDup, Mot = (motivo ?? "Cancelamento manual").Trim() }, tx);

                        await conn.ExecuteAsync(
                            "DELETE FROM fin_fluxo_caixa WHERE codcontrole = @Id AND tipocontrole = 'DUPREC';",
                            new { Id = codigoDup }, tx);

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

        // =====================================================================
        // 2. CONTAS A PAGAR (fin_contas_pagar)
        // =====================================================================
        public async Task<List<ContaPagar>> ListarContasPagarAsync(
            DateTime? vencDe = null,
            DateTime? vencAte = null,
            DateTime? pgtoDe = null,
            DateTime? pgtoAte = null,
            string statusFiltro = "",
            string filtroFornecedor = "",
            string filtroDup = "",
            string filtroForma = "",
            int limit = 1500)
        {
            const string sql = @"
SELECT codigodup AS CodigoDup, codigopedido AS CodigoPedido, COALESCE(codpedido2, '') AS CodPedido2,
       codcliente AS CodCliente, COALESCE(razaosocial, '') AS RazaoSocial,
       codvendedor AS CodVendedor, dataemissaoped AS DataEmissaoPed,
       condpagto AS CondPagto, parcelamento AS Parcelamento, vencimento AS Vencimento,
       COALESCE(valor, 0) AS Valor, COALESCE(obs, '') AS Obs,
       COALESCE(dupnumero, '') AS DupNumero, datapgto AS DataPgto,
       COALESCE(NULLIF(TRIM(local), ''), 'Caixa') AS Local,
       UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) AS Posicao,
       COALESCE(ultima, '') AS Ultima,
       COALESCE(juros, 0) AS Juros, COALESCE(desconto, 0) AS Desconto,
       CASE
         WHEN UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'P'
           THEN COALESCE(NULLIF(totalpago, 0), GREATEST(0, COALESCE(valor, 0) + COALESCE(juros, 0) - COALESCE(desconto, 0)), 0)
         ELSE COALESCE(totalpago, 0)
       END AS TotalPago,
       CASE
         WHEN UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) IN ('P', 'C', 'X') THEN 0
         ELSE GREATEST(0, COALESCE(valor, 0) - COALESCE(totalpago, 0))
       END AS FaltaPagar,
       COALESCE(NULLIF(TRIM(formapgto), ''), 'Boleto') AS FormaPgto
FROM fin_contas_pagar
WHERE (@VencDe IS NULL OR vencimento >= @VencDe)
  AND (@VencAte IS NULL OR vencimento <= @VencAte)
  AND (@PgtoDe IS NULL OR datapgto >= @PgtoDe)
  AND (@PgtoAte IS NULL OR datapgto <= @PgtoAte)
  AND (@Forn = '' OR razaosocial LIKE @FornLike OR obs LIKE @FornLike)
  AND (@Dup = '' OR dupnumero LIKE @DupLike OR codpedido2 LIKE @DupLike)
  AND (@Forma = '' OR UPPER(COALESCE(formapgto, '')) LIKE @FormaLike)
  AND (
        @St = ''
        OR (@St = 'A' AND UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A')
        OR (@St = 'VENCIDOS' AND UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A' AND vencimento < CURDATE())
        OR (@St = 'P' AND UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'P')
        OR (@St = 'C' AND UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) IN ('C', 'X'))
      )
ORDER BY vencimento DESC, codigodup DESC
LIMIT @Limit;";
            string forn = (filtroFornecedor ?? string.Empty).Trim();
            string dup = (filtroDup ?? string.Empty).Trim();
            string forma = (filtroForma ?? string.Empty).Trim().ToUpperInvariant();
            string st = (statusFiltro ?? string.Empty).Trim().ToUpperInvariant();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<ContaPagar>(sql, new
                {
                    VencDe = vencDe?.Date,
                    VencAte = vencAte?.Date,
                    PgtoDe = pgtoDe?.Date,
                    PgtoAte = pgtoAte?.Date,
                    Forn = forn,
                    FornLike = "%" + forn + "%",
                    Dup = dup,
                    DupLike = "%" + dup + "%",
                    Forma = forma,
                    FormaLike = "%" + forma + "%",
                    St = st,
                    Limit = limit
                })).ToList();
            }
        }

        public async Task<int> SalvarContaPagarAsync(ContaPagar c)
        {
            if (string.IsNullOrWhiteSpace(c.RazaoSocial))
                throw new InvalidOperationException("Informe o fornecedor / favorecido.");
            if (c.Valor <= 0)
                throw new InvalidOperationException("O valor da conta deve ser maior que zero.");

            string pos = string.IsNullOrWhiteSpace(c.Posicao) ? "A" : c.Posicao.Trim().ToUpperInvariant();
            c.Posicao = pos;
            c.FaltaPagar = pos == "A" ? Math.Max(0m, Math.Round(c.Valor - c.TotalPago, 2)) : 0m;

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (c.CodigoDup <= 0)
                {
                    const string ins = @"
INSERT INTO fin_contas_pagar
  (codigopedido, codpedido2, codcliente, razaosocial, codvendedor, dataemissaoped, condpagto,
   parcelamento, vencimento, valor, obs, dupnumero, datapgto, local, posicao, ultima,
   juros, desconto, totalpago, faltapagar, formapgto)
VALUES
  (@CodigoPedido, @CodPedido2, @CodCliente, @RazaoSocial, @CodVendedor, @DataEmissaoPed, @CondPagto,
   @Parcelamento, @Vencimento, @Valor, @Obs, @DupNumero, @DataPgto, @Local, @Posicao, @Ultima,
   @Juros, @Desconto, @TotalPago, @FaltaPagar, @FormaPgto);
SELECT LAST_INSERT_ID();";
                    c.CodigoDup = await conn.ExecuteScalarAsync<int>(ins, c);
                    return c.CodigoDup;
                }
                else
                {
                    const string upd = @"
UPDATE fin_contas_pagar SET
  codcliente=@CodCliente, razaosocial=@RazaoSocial, dataemissaoped=@DataEmissaoPed,
  parcelamento=@Parcelamento, vencimento=@Vencimento, valor=@Valor, obs=@Obs,
  dupnumero=@DupNumero, local=@Local, formapgto=@FormaPgto,
  juros=@Juros, desconto=@Desconto, totalpago=@TotalPago, faltapagar=@FaltaPagar
WHERE codigodup=@CodigoDup;";
                    await conn.ExecuteAsync(upd, c);
                    return c.CodigoDup;
                }
            }
        }

        public async Task InserirParcelasPagarAsync(IEnumerable<ContaPagar> parcelas)
        {
            var list = (parcelas ?? Enumerable.Empty<ContaPagar>()).ToList();
            if (list.Count == 0) return;

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        const string ins = @"
INSERT INTO fin_contas_pagar
  (codigopedido, codpedido2, codcliente, razaosocial, codvendedor, dataemissaoped, condpagto,
   parcelamento, vencimento, valor, obs, dupnumero, datapgto, local, posicao, ultima,
   juros, desconto, totalpago, faltapagar, formapgto)
VALUES
  (@CodigoPedido, @CodPedido2, @CodCliente, @RazaoSocial, @CodVendedor, @DataEmissaoPed, @CondPagto,
   @Parcelamento, @Vencimento, @Valor, @Obs, @DupNumero, NULL, @Local, 'A', @Ultima,
   0, 0, 0, @Valor, @FormaPgto);";
                        foreach (var p in list)
                            await conn.ExecuteAsync(ins, p, tx);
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

        public async Task BaixarContaPagarAsync(BaixaTituloRequest req)
        {
            if (req == null || req.CodigoDup <= 0)
                throw new InvalidOperationException("Título inválido.");
            if (req.ValorPagoAgora <= 0)
                throw new InvalidOperationException("Informe um valor pago maior que zero.");

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        var atual = await conn.QueryFirstOrDefaultAsync<ContaPagar>(@"
SELECT codigodup AS CodigoDup, COALESCE(razaosocial, '') AS RazaoSocial,
       COALESCE(dupnumero, '') AS DupNumero, COALESCE(valor, 0) AS Valor,
       COALESCE(juros, 0) AS Juros, COALESCE(desconto, 0) AS Desconto,
       COALESCE(totalpago, 0) AS TotalPago,
       UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) AS Posicao,
       COALESCE(obs, '') AS Obs, COALESCE(local, '') AS Local, COALESCE(formapgto, '') AS FormaPgto
FROM fin_contas_pagar WHERE codigodup = @Id FOR UPDATE;", new { Id = req.CodigoDup }, tx);

                        if (atual == null)
                            throw new InvalidOperationException("Título a pagar não encontrado.");
                        if (atual.Posicao == "C" || atual.Posicao == "X")
                            throw new InvalidOperationException("Não é possível pagar um título cancelado.");

                        decimal novoJuros = Math.Round(atual.Juros + req.Juros, 2);
                        decimal novoDesc = Math.Round(atual.Desconto + req.Desconto, 2);
                        decimal novoTotalPago = Math.Round(atual.TotalPago + req.ValorPagoAgora, 2);
                        decimal valorLiquidoEsperado = Math.Max(0m, Math.Round(atual.Valor + novoJuros - novoDesc, 2));

                        bool quitar = req.QuitarTotalmente || novoTotalPago >= valorLiquidoEsperado;
                        decimal novaFalta = quitar ? 0m : Math.Max(0m, Math.Round(valorLiquidoEsperado - novoTotalPago, 2));
                        string novaPos = quitar ? "P" : "A";
                        string novaObs = string.IsNullOrWhiteSpace(req.Obs) ? atual.Obs : req.Obs.Trim();
                        string novoLocal = string.IsNullOrWhiteSpace(req.Local) ? atual.Local : req.Local.Trim();
                        string novaForma = string.IsNullOrWhiteSpace(req.FormaPgto) ? atual.FormaPgto : req.FormaPgto.Trim();

                        await conn.ExecuteAsync(@"
UPDATE fin_contas_pagar SET
  posicao = @Pos, datapgto = @DtPgto, juros = @Juros, desconto = @Desc,
  totalpago = @TotPago, faltapagar = @Falta, local = @Local, formapgto = @Forma, obs = @Obs
WHERE codigodup = @Id;",
                            new
                            {
                                Pos = novaPos,
                                DtPgto = req.DataPagamento.Date,
                                Juros = novoJuros,
                                Desc = novoDesc,
                                TotPago = novoTotalPago,
                                Falta = novaFalta,
                                Local = novoLocal,
                                Forma = novaForma,
                                Obs = novaObs,
                                Id = req.CodigoDup
                            }, tx);

                        if (req.LancarNoFluxoCaixa)
                        {
                            string descFluxo = $"PGTO {atual.DupNumero} - {atual.RazaoSocial}";
                            if (descFluxo.Length > 100) descFluxo = descFluxo.Substring(0, 100);
                            await InserirMovimentoFluxoInternoAsync(conn, tx, new FluxoCaixaMovimento
                            {
                                Data = req.DataPagamento.Date,
                                Periodo = req.DataPagamento.ToString("MM/yyyy"),
                                Descricao = descFluxo,
                                CodFunc = req.Usuario ?? string.Empty,
                                Entrada = 0m,
                                Saida = Math.Round(req.ValorPagoAgora, 2),
                                Obs = $"Baixa Contas a Pagar #{req.CodigoDup} ({novaForma} / {novoLocal}). {req.Obs}".Trim(),
                                CodControle = req.CodigoDup,
                                TipoControle = "DUPPAG"
                            });
                        }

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

        public async Task EstornarContaPagarAsync(int codigoDup)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        await conn.ExecuteAsync(@"
UPDATE fin_contas_pagar SET
  posicao = 'A', datapgto = NULL, juros = 0, desconto = 0, totalpago = 0, faltapagar = COALESCE(valor, 0)
WHERE codigodup = @Id;", new { Id = codigoDup }, tx);

                        await conn.ExecuteAsync(
                            "DELETE FROM fin_fluxo_caixa WHERE codcontrole = @Id AND tipocontrole = 'DUPPAG';",
                            new { Id = codigoDup }, tx);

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

        public async Task CancelarContaPagarAsync(int codigoDup, string motivo)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        await conn.ExecuteAsync(@"
UPDATE fin_contas_pagar SET
  posicao = 'C', faltapagar = 0,
  obs = LEFT(CONCAT(COALESCE(NULLIF(obs,''), ''), CASE WHEN COALESCE(obs,'')='' THEN '' ELSE ' | ' END, 'CANCELADO: ', @Mot), 100)
WHERE codigodup = @Id;", new { Id = codigoDup, Mot = (motivo ?? "Cancelamento manual").Trim() }, tx);

                        await conn.ExecuteAsync(
                            "DELETE FROM fin_fluxo_caixa WHERE codcontrole = @Id AND tipocontrole = 'DUPPAG';",
                            new { Id = codigoDup }, tx);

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

        // =====================================================================
        // 3. DESPESAS FIXAS (fin_despesas_fixas)
        // =====================================================================
        public async Task<List<DespesaFixa>> ListarDespesasFixasAsync(string filtroMes = "", string statusFiltro = "", string filtroDesc = "")
        {
            const string sql = @"
SELECT coddespfixa AS CodDespFixa, COALESCE(descricao, '') AS Descricao,
       COALESCE(mes, '') AS Mes, COALESCE(valor, 0) AS Valor,
       COALESCE(obs, '') AS Obs, UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) AS Posicao,
       COALESCE(valorpago, 0) AS ValorPago, COALESCE(juros, 0) AS Juros,
       COALESCE(desconto, 0) AS Desconto, vencimento AS Vencimento,
       datapagamento AS DataPagamento
FROM fin_despesas_fixas
WHERE (@Mes = '' OR mes LIKE @MesLike)
  AND (@Desc = '' OR descricao LIKE @DescLike OR obs LIKE @DescLike)
  AND (@St = '' OR UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = @St)
ORDER BY vencimento DESC, coddespfixa DESC;";
            string m = (filtroMes ?? string.Empty).Trim();
            string d = (filtroDesc ?? string.Empty).Trim();
            string st = (statusFiltro ?? string.Empty).Trim().ToUpperInvariant();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<DespesaFixa>(sql, new
                {
                    Mes = m,
                    MesLike = "%" + m + "%",
                    Desc = d,
                    DescLike = "%" + d + "%",
                    St = st
                })).ToList();
            }
        }

        public async Task<int> SalvarDespesaFixaAsync(DespesaFixa d)
        {
            if (string.IsNullOrWhiteSpace(d.Descricao))
                throw new InvalidOperationException("Informe a descrição da despesa fixa.");
            if (d.Valor <= 0)
                throw new InvalidOperationException("Informe um valor maior que zero.");

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (d.CodDespFixa <= 0)
                {
                    const string ins = @"
INSERT INTO fin_despesas_fixas
  (descricao, mes, valor, obs, posicao, valorpago, juros, desconto, vencimento, datapagamento)
VALUES
  (@Descricao, @Mes, @Valor, @Obs, 'A', 0, 0, 0, @Vencimento, NULL);
SELECT LAST_INSERT_ID();";
                    d.CodDespFixa = await conn.ExecuteScalarAsync<int>(ins, d);
                    return d.CodDespFixa;
                }
                else
                {
                    const string upd = @"
UPDATE fin_despesas_fixas SET
  descricao=@Descricao, mes=@Mes, valor=@Valor, obs=@Obs, vencimento=@Vencimento
WHERE coddespfixa=@CodDespFixa;";
                    await conn.ExecuteAsync(upd, d);
                    return d.CodDespFixa;
                }
            }
        }

        public async Task QuitarDespesaFixaAsync(int codDespFixa, DateTime dtPgto, decimal valorPago, decimal juros, decimal desconto, bool lancarNoFluxo, string usuario)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        var d = await conn.QueryFirstOrDefaultAsync<DespesaFixa>(
                            "SELECT coddespfixa AS CodDespFixa, COALESCE(descricao,'') AS Descricao, COALESCE(mes,'') AS Mes FROM fin_despesas_fixas WHERE coddespfixa=@Id FOR UPDATE;",
                            new { Id = codDespFixa }, tx);
                        if (d == null) throw new InvalidOperationException("Despesa fixa não encontrada.");

                        await conn.ExecuteAsync(@"
UPDATE fin_despesas_fixas SET
  posicao='P', datapagamento=@Dt, valorpago=@Val, juros=@Jur, desconto=@Desc
WHERE coddespfixa=@Id;", new { Dt = dtPgto.Date, Val = valorPago, Jur = juros, Desc = desconto, Id = codDespFixa }, tx);

                        if (lancarNoFluxo)
                        {
                            string descF = $"DESP. FIXA {d.Mes} - {d.Descricao}";
                            if (descF.Length > 100) descF = descF.Substring(0, 100);
                            await InserirMovimentoFluxoInternoAsync(conn, tx, new FluxoCaixaMovimento
                            {
                                Data = dtPgto.Date,
                                Periodo = dtPgto.ToString("MM/yyyy"),
                                Descricao = descF,
                                CodFunc = usuario ?? string.Empty,
                                Entrada = 0m,
                                Saida = Math.Round(valorPago, 2),
                                Obs = $"Quitação Despesa Fixa #{codDespFixa}",
                                CodControle = codDespFixa,
                                TipoControle = "DESPFIX"
                            });
                        }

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

        public async Task ExcluirDespesaFixaAsync(int codDespFixa)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        await conn.ExecuteAsync("DELETE FROM fin_fluxo_caixa WHERE codcontrole=@Id AND tipocontrole='DESPFIX';", new { Id = codDespFixa }, tx);
                        await conn.ExecuteAsync("DELETE FROM fin_despesas_fixas WHERE coddespfixa=@Id;", new { Id = codDespFixa }, tx);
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

        public async Task<int> GerarDespesasFixasProximoMesAsync(string mesOrigem, string mesDestino, DateTime dataBaseDestino)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var origem = (await conn.QueryAsync<DespesaFixa>(
                    "SELECT descricao AS Descricao, COALESCE(valor,0) AS Valor, COALESCE(obs,'') AS Obs, vencimento AS Vencimento FROM fin_despesas_fixas WHERE mes = @M;",
                    new { M = mesOrigem.Trim() })).ToList();
                if (origem.Count == 0) return 0;

                var existentes = new HashSet<string>(
                    await conn.QueryAsync<string>("SELECT UPPER(TRIM(descricao)) FROM fin_despesas_fixas WHERE mes = @M;", new { M = mesDestino.Trim() }),
                    StringComparer.OrdinalIgnoreCase);

                int geradas = 0;
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (var item in origem)
                        {
                            if (existentes.Contains((item.Descricao ?? string.Empty).Trim())) continue;
                            int dia = item.Vencimento.HasValue ? Math.Min(item.Vencimento.Value.Day, DateTime.DaysInMonth(dataBaseDestino.Year, dataBaseDestino.Month)) : 10;
                            DateTime venc = new DateTime(dataBaseDestino.Year, dataBaseDestino.Month, dia);
                            await conn.ExecuteAsync(@"
INSERT INTO fin_despesas_fixas (descricao, mes, valor, obs, posicao, valorpago, juros, desconto, vencimento, datapagamento)
VALUES (@Desc, @Mes, @Val, @Obs, 'A', 0, 0, 0, @Venc, NULL);",
                                new { Desc = item.Descricao, Mes = mesDestino.Trim(), Val = item.Valor, Obs = item.Obs, Venc = venc }, tx);
                            geradas++;
                        }
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
                return geradas;
            }
        }

        // =====================================================================
        // 4. FLUXO DE CAIXA (fin_fluxo_caixa + fin_fluxo_fechamentos)
        // =====================================================================
        public async Task<(decimal SaldoAnterior, List<FluxoCaixaMovimento> Movimentos)> ListarFluxoCaixaAsync(
            DateTime dataDe,
            DateTime dataAte,
            string tipoFiltro = "", // "", "ENTRADAS", "SAIDAS", "DUPREC", "DUPPAG", "DESPFIX", "MANUAL"
            string filtroDesc = "")
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();

                decimal saldoAnterior = await conn.ExecuteScalarAsync<decimal>(@"
SELECT COALESCE(SUM(COALESCE(entrada, 0) - COALESCE(saida, 0)), 0)
FROM fin_fluxo_caixa
WHERE data < @De;", new { De = dataDe.Date });

                const string sql = @"
SELECT codfluxo AS CodFluxo, data AS Data, COALESCE(periodo, '') AS Periodo,
       COALESCE(descricao, '') AS Descricao, COALESCE(codfunc, '') AS CodFunc,
       COALESCE(entrada, 0) AS Entrada, COALESCE(saida, 0) AS Saida,
       COALESCE(saldoanterior, 0) AS SaldoAnterior, COALESCE(saldoposterior, 0) AS SaldoPosterior,
       COALESCE(obs, '') AS Obs, codmesfluxo AS CodMesFluxo,
       codcontrole AS CodControle, COALESCE(NULLIF(TRIM(tipocontrole), ''), 'MANUAL') AS TipoControle
FROM fin_fluxo_caixa
WHERE data >= @De AND data <= @Ate
  AND (@Desc = '' OR descricao LIKE @DescLike OR obs LIKE @DescLike OR codfunc LIKE @DescLike)
  AND (
        @Tipo = ''
        OR (@Tipo = 'ENTRADAS' AND COALESCE(entrada, 0) > 0)
        OR (@Tipo = 'SAIDAS' AND COALESCE(saida, 0) > 0)
        OR UPPER(COALESCE(NULLIF(TRIM(tipocontrole), ''), 'MANUAL')) = @Tipo
      )
ORDER BY data ASC, codfluxo ASC;";
                string d = (filtroDesc ?? string.Empty).Trim();
                string t = (tipoFiltro ?? string.Empty).Trim().ToUpperInvariant();
                var list = (await conn.QueryAsync<FluxoCaixaMovimento>(sql, new
                {
                    De = dataDe.Date,
                    Ate = dataAte.Date,
                    Desc = d,
                    DescLike = "%" + d + "%",
                    Tipo = t
                })).ToList();

                // Recalcula saldo acumulado dinamicamente em ordem cronológica (corrige bug clássico do legado!)
                decimal running = saldoAnterior;
                foreach (var mov in list)
                {
                    mov.SaldoAnterior = running;
                    running = Math.Round(running + mov.Entrada - mov.Saida, 2);
                    mov.SaldoPosterior = running;
                }

                return (saldoAnterior, list);
            }
        }

        public async Task<decimal> ObterSaldoAtualCaixaAsync()
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.ExecuteScalarAsync<decimal>(
                    "SELECT COALESCE(SUM(COALESCE(entrada, 0) - COALESCE(saida, 0)), 0) FROM fin_fluxo_caixa;");
            }
        }

        public async Task<int> SalvarMovimentoFluxoAsync(FluxoCaixaMovimento m)
        {
            if (string.IsNullOrWhiteSpace(m.Descricao))
                throw new InvalidOperationException("Informe a descrição do lançamento.");
            if (m.Entrada <= 0 && m.Saida <= 0)
                throw new InvalidOperationException("Informe um valor de Entrada ou Saída maior que zero.");

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        int id;
                        if (m.CodFluxo <= 0)
                        {
                            id = await InserirMovimentoFluxoInternoAsync(conn, tx, m);
                        }
                        else
                        {
                            await conn.ExecuteAsync(@"
UPDATE fin_fluxo_caixa SET
  data=@Data, periodo=@Periodo, descricao=@Descricao, codfunc=@CodFunc,
  entrada=@Entrada, saida=@Saida, obs=@Obs
WHERE codfluxo=@CodFluxo;", m, tx);
                            id = m.CodFluxo;
                        }
                        tx.Commit();
                        return id;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        private static async Task<int> InserirMovimentoFluxoInternoAsync(MySqlConnection conn, MySqlTransaction tx, FluxoCaixaMovimento m)
        {
            DateTime dt = (m.Data ?? DateTime.Today).Date;
            decimal saldoAnt = await conn.ExecuteScalarAsync<decimal>(
                "SELECT COALESCE(SUM(COALESCE(entrada, 0) - COALESCE(saida, 0)), 0) FROM fin_fluxo_caixa WHERE data <= @Dt;",
                new { Dt = dt }, tx);

            m.Data = dt;
            m.Periodo = dt.ToString("MM/yyyy");
            m.SaldoAnterior = saldoAnt;
            m.SaldoPosterior = Math.Round(saldoAnt + m.Entrada - m.Saida, 2);

            const string ins = @"
INSERT INTO fin_fluxo_caixa
  (data, periodo, descricao, codfunc, entrada, saida, saldoanterior, saldoposterior, obs, codcontrole, tipocontrole)
VALUES
  (@Data, @Periodo, @Descricao, @CodFunc, @Entrada, @Saida, @SaldoAnterior, @SaldoPosterior, @Obs, @CodControle, @TipoControle);
SELECT LAST_INSERT_ID();";
            m.CodFluxo = await conn.ExecuteScalarAsync<int>(ins, m, tx);
            return m.CodFluxo;
        }

        public async Task ExcluirMovimentoFluxoAsync(int codFluxo)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM fin_fluxo_caixa WHERE codfluxo = @Id;", new { Id = codFluxo });
            }
        }

        public async Task<int> RegistrarFechamentoCaixaDiarioAsync(DateTime data, string usuario, string obs)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                decimal saldoAnt = await conn.ExecuteScalarAsync<decimal>(
                    "SELECT COALESCE(SUM(COALESCE(entrada,0) - COALESCE(saida,0)), 0) FROM fin_fluxo_caixa WHERE data < @Dt;",
                    new { Dt = data.Date });
                var dia = await conn.QueryFirstAsync<DiaTotaisSqlRow>(
                    "SELECT COALESCE(SUM(COALESCE(entrada,0)),0) AS Ent, COALESCE(SUM(COALESCE(saida,0)),0) AS Sai FROM fin_fluxo_caixa WHERE data = @Dt;",
                    new { Dt = data.Date });
                decimal saldoPost = Math.Round(saldoAnt + dia.Ent - dia.Sai, 2);

                const string ins = @"
INSERT INTO fin_fluxo_fechamentos (data, saldoanterior, entradas, saidas, saldoposterior, obs, codusuario)
VALUES (@Dt, @Ant, @Ent, @Sai, @Post, @Obs, @Usr);
SELECT LAST_INSERT_ID();";
                return await conn.ExecuteScalarAsync<int>(ins, new
                {
                    Dt = data.Date,
                    Ant = saldoAnt,
                    Ent = dia.Ent,
                    Sai = dia.Sai,
                    Post = saldoPost,
                    Obs = obs ?? string.Empty,
                    Usr = usuario ?? string.Empty
                });
            }
        }

        public async Task<List<FluxoCaixaFechamento>> ListarFechamentosCaixaAsync()
        {
            const string sql = @"
SELECT codfechacaixa AS CodFechaCaixa, data AS Data,
       COALESCE(saldoanterior, 0) AS SaldoAnterior, COALESCE(entradas, 0) AS Entradas,
       COALESCE(saidas, 0) AS Saidas, COALESCE(saldoposterior, 0) AS SaldoPosterior,
       COALESCE(obs, '') AS Obs, COALESCE(codusuario, '') AS CodUsuario
FROM fin_fluxo_fechamentos
ORDER BY data DESC, codfechacaixa DESC
LIMIT 200;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FluxoCaixaFechamento>(sql)).ToList();
            }
        }

        // =====================================================================
        // 5. PROJEÇÃO DE CAIXA (SALDO ATUAL + A RECEBER − A PAGAR − DESP. FIXAS)
        // =====================================================================
        public async Task<(decimal SaldoAtual, List<ProjecaoFluxoRow> Projecao)> CalcularProjecaoCaixaAsync(int diasHorizonte)
        {
            DateTime hoje = DateTime.Today;
            DateTime limite = hoje.AddDays(Math.Max(7, diasHorizonte));

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                decimal saldoAtual = await conn.ExecuteScalarAsync<decimal>(
                    "SELECT COALESCE(SUM(COALESCE(entrada, 0) - COALESCE(saida, 0)), 0) FROM fin_fluxo_caixa;");

                var recRows = (await conn.QueryAsync<ProjecaoDiaSqlRow>(@"
SELECT vencimento AS Dt,
       SUM(GREATEST(0, COALESCE(valor, 0) - COALESCE(totalpago, 0))) AS Val,
       CAST(COUNT(*) AS SIGNED) AS Qtd
FROM fin_contas_receber
WHERE COALESCE(origem_arquivo, 0) = 0
  AND UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A'
  AND vencimento >= @Hoje AND vencimento <= @Lim
GROUP BY vencimento;", new { Hoje = hoje, Lim = limite })).ToList();

                var pagRows = (await conn.QueryAsync<ProjecaoDiaSqlRow>(@"
SELECT vencimento AS Dt,
       SUM(GREATEST(0, COALESCE(valor, 0) - COALESCE(totalpago, 0))) AS Val,
       CAST(COUNT(*) AS SIGNED) AS Qtd
FROM fin_contas_pagar
WHERE UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A'
  AND vencimento >= @Hoje AND vencimento <= @Lim
GROUP BY vencimento;", new { Hoje = hoje, Lim = limite })).ToList();

                var fixRows = (await conn.QueryAsync<ProjecaoDiaSqlRow>(@"
SELECT vencimento AS Dt,
       SUM(COALESCE(valor, 0)) AS Val,
       CAST(COUNT(*) AS SIGNED) AS Qtd
FROM fin_despesas_fixas
WHERE UPPER(COALESCE(NULLIF(TRIM(posicao), ''), 'A')) = 'A'
  AND vencimento >= @Hoje AND vencimento <= @Lim
GROUP BY vencimento;", new { Hoje = hoje, Lim = limite })).ToList();

                var mapa = new SortedDictionary<DateTime, ProjecaoFluxoRow>();
                ProjecaoFluxoRow Obter(DateTime dt)
                {
                    if (!mapa.TryGetValue(dt.Date, out var r))
                    {
                        r = new ProjecaoFluxoRow { Data = dt.Date };
                        mapa[dt.Date] = r;
                    }
                    return r;
                }

                foreach (var r in recRows)
                {
                    var row = Obter(r.Dt);
                    row.EntradasPrevistas += r.Val;
                    row.Detalhes = ConcatInfo(row.Detalhes, $"{r.Qtd} rec.");
                }
                foreach (var p in pagRows)
                {
                    var row = Obter(p.Dt);
                    row.SaidasPrevistas += p.Val;
                    row.Detalhes = ConcatInfo(row.Detalhes, $"{p.Qtd} pag.");
                }
                foreach (var f in fixRows)
                {
                    var row = Obter(f.Dt);
                    row.SaidasPrevistas += f.Val;
                    row.Detalhes = ConcatInfo(row.Detalhes, $"{f.Qtd} desp.fixa");
                }

                decimal running = saldoAtual;
                var lista = mapa.Values.ToList();
                foreach (var row in lista)
                {
                    running = Math.Round(running + row.EntradasPrevistas - row.SaidasPrevistas, 2);
                    row.SaldoAcumulado = running;
                }
                return (saldoAtual, lista);
            }
        }

        private static string ConcatInfo(string atual, string add) =>
            string.IsNullOrEmpty(atual) ? add : $"{atual} | {add}";
    }
}
