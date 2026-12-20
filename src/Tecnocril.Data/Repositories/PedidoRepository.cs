using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class PedidoRepository
    {
        private readonly DbConnectionFactory _factory;

        public PedidoRepository(DbConnectionFactory factory) => _factory = factory;

        private const string SelectPedidoCols = @"
codigo AS Codigo, data AS Data, propn AS PropN, vendedor AS Vendedor, obra AS Obra,
razaosocial AS RazaoSocial, endereco AS Endereco, cgc AS Cgc, insc AS Insc, cep AS Cep,
telefone AS Telefone, contato AS Contato, outros AS Outros, tipoped AS TipoPed,
COALESCE(valorbruto, 0) AS ValorBruto, nfnumero AS NfNumero, codcliente AS CodCliente,
fechado AS Fechado, engenheiro AS Engenheiro, telenge AS TelEnge, celular AS Celular,
inicioobra AS InicioObra, obsservico AS ObsServico, emissor AS Emissor,
COALESCE(valorliquido, 0) AS ValorLiquido, pedidon AS PedidoN,
transpor AS Transpor, placatranspn AS PlacaTranspN, datasaidaped AS DataSaidaPed,
obspedido AS ObsPedido, dataemipedido AS DataEmiPedido, condpgto AS CondPgto,
desccond AS DescCond, COALESCE(saloficial, 0) AS SalOficial, outrosped AS OutrosPed,
COALESCE(consfinal, 0) AS ConsFinal, COALESCE(valorbrutokgr, 0) AS ValorBrutoKgr,
COALESCE(valorliquidokgr, 0) AS ValorLiquidoKgr, codvendedor AS CodVendedor,
nordemcomp AS NOrdemComp, COALESCE(valordinheiro, 0) AS ValorDinheiro,
COALESCE(troco, 0) AS Troco, condicao AS Condicao, apilido AS Apilido, posidep AS PosiDep,
COALESCE(origem_arquivo, 0) AS OrigemArquivo";

        public async Task<List<Pedido>> ListarOrdensServicoAsync(
            string filtroPropN = "",
            string filtroObra = "",
            string filtroRazao = "",
            string filtroVendedor = "",
            bool incluirArquivo = false,
            int limit = 500)
        {
            string sql = $@"
SELECT {SelectPedidoCols}
FROM com_pedidos
WHERE COALESCE(consfinal, 0) = 0
  AND (@IncluirArquivo = 1 OR COALESCE(origem_arquivo, 0) = 0)
  AND (@PropN = '' OR propn LIKE @PropNLike)
  AND (@Obra = '' OR obra LIKE @ObraLike)
  AND (@Razao = '' OR razaosocial LIKE @RazaoLike)
  AND (@Vend = '' OR vendedor LIKE @VendLike)
ORDER BY codigo DESC
LIMIT @Limit;";
            string pn = (filtroPropN ?? string.Empty).Trim();
            string ob = (filtroObra ?? string.Empty).Trim();
            string rz = (filtroRazao ?? string.Empty).Trim();
            string vd = (filtroVendedor ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<Pedido>(sql, new
                {
                    IncluirArquivo = incluirArquivo ? 1 : 0,
                    PropN = pn, PropNLike = "%" + pn + "%",
                    Obra = ob, ObraLike = "%" + ob + "%",
                    Razao = rz, RazaoLike = "%" + rz + "%",
                    Vend = vd, VendLike = "%" + vd + "%",
                    Limit = limit
                })).ToList();
            }
        }

        public async Task<List<Pedido>> ListarPedidosAsync(
            string filtroPropN = "",
            string filtroObra = "",
            string filtroRazao = "",
            string filtroPedidoN = "",
            bool incluirArquivo = false,
            int limit = 500)
        {
            string sql = $@"
SELECT {SelectPedidoCols}
FROM com_pedidos
WHERE COALESCE(consfinal, 0) = 0
  AND (@IncluirArquivo = 1 OR COALESCE(origem_arquivo, 0) = 0)
  AND (@PropN = '' OR propn LIKE @PropNLike)
  AND (@Obra = '' OR obra LIKE @ObraLike)
  AND (@Razao = '' OR razaosocial LIKE @RazaoLike)
  AND (@PedN = '' OR CAST(COALESCE(pedidon, '') AS CHAR) LIKE @PedNLike)
ORDER BY codigo DESC
LIMIT @Limit;";
            string pn = (filtroPropN ?? string.Empty).Trim();
            string ob = (filtroObra ?? string.Empty).Trim();
            string rz = (filtroRazao ?? string.Empty).Trim();
            string pd = (filtroPedidoN ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<Pedido>(sql, new
                {
                    IncluirArquivo = incluirArquivo ? 1 : 0,
                    PropN = pn, PropNLike = "%" + pn + "%",
                    Obra = ob, ObraLike = "%" + ob + "%",
                    Razao = rz, RazaoLike = "%" + rz + "%",
                    PedN = pd, PedNLike = "%" + pd + "%",
                    Limit = limit
                })).ToList();
            }
        }

        public async Task<List<Pedido>> ListarConsumidorFinalAsync(
            string filtroPedidoN = "",
            string filtroObra = "",
            string filtroRazao = "",
            string filtroVendedor = "",
            bool incluirArquivo = false,
            int limit = 500)
        {
            string sql = $@"
SELECT {SelectPedidoCols}
FROM com_pedidos
WHERE COALESCE(consfinal, 0) = 1
  AND (@IncluirArquivo = 1 OR COALESCE(origem_arquivo, 0) = 0)
  AND (@PedN = '' OR CAST(COALESCE(pedidon, '') AS CHAR) LIKE @PedNLike)
  AND (@Obra = '' OR obra LIKE @ObraLike)
  AND (@Razao = '' OR razaosocial LIKE @RazaoLike)
  AND (@Vend = '' OR vendedor LIKE @VendLike)
ORDER BY codigo DESC
LIMIT @Limit;";
            string pd = (filtroPedidoN ?? string.Empty).Trim();
            string ob = (filtroObra ?? string.Empty).Trim();
            string rz = (filtroRazao ?? string.Empty).Trim();
            string vd = (filtroVendedor ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<Pedido>(sql, new
                {
                    IncluirArquivo = incluirArquivo ? 1 : 0,
                    PedN = pd, PedNLike = "%" + pd + "%",
                    Obra = ob, ObraLike = "%" + ob + "%",
                    Razao = rz, RazaoLike = "%" + rz + "%",
                    Vend = vd, VendLike = "%" + vd + "%",
                    Limit = limit
                })).ToList();
            }
        }

        public async Task<Pedido> ObterPorIdAsync(int codigo)
        {
            string sql = $"SELECT {SelectPedidoCols} FROM com_pedidos WHERE codigo = @Id LIMIT 1;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.QueryFirstOrDefaultAsync<Pedido>(sql, new { Id = codigo });
            }
        }

        public async Task<List<PedidoItem>> ListarItensAsync(int codPropostaPedido)
        {
            const string sql = @"
SELECT codigomat AS CodigoMat, COALESCE(codproposta, 0) AS CodProposta, codcor AS CodCor,
       material AS Material, COALESCE(metros, 0) AS Metros, cor AS Cor, cartela AS Cartela,
       COALESCE(preco, 0) AS Preco, COALESCE(kgrm2, 0) AS KgrM2, COALESCE(totalprod, 0) AS TotalProd,
       entregue AS Entregue, parcial AS Parcial, COALESCE(valoripi, 0) AS ValorIpi,
       COALESCE(valorliqpro, 0) AS ValorLiqPro, COALESCE(totalkilos, 0) AS TotalKilos,
       COALESCE(valorunikilo, 0) AS ValorUniKilo, COALESCE(kilostransf, 0) AS KilosTransf,
       kilosrest AS KilosRest, codprod AS CodProd, unid AS Unid, unidpedido AS UnidPedido,
       ok AS Ok, nf AS Nf, COALESCE(origem_arquivo, 0) AS OrigemArquivo
FROM com_pedido_itens
WHERE codproposta = @Cod
ORDER BY codigomat;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<PedidoItem>(sql, new { Cod = codPropostaPedido })).ToList();
            }
        }

        /// <summary>
        /// Aprova uma Proposta (com_propostas -> com_pedidos + com_pedido_itens),
        /// marcando fechado = 'AC' (Com NF) ou 'AS' (Sem NF) e posidep = 'P'.
        /// </summary>
        public async Task<int> AprovarPropostaAsync(int codPropostaOrigem, string situacaoAprovacao, string emissor)
        {
            string sit = string.Equals(situacaoAprovacao, "AS", StringComparison.OrdinalIgnoreCase) ? "AS" : "AC";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    var prop = await conn.QueryFirstOrDefaultAsync<Proposta>(
                        "SELECT codigo AS Codigo, data AS Data, propn AS PropN, vendedor AS Vendedor, obra AS Obra, razaosocial AS RazaoSocial, endereco AS Endereco, cgc AS Cgc, insc AS Insc, cep AS Cep, telefone AS Telefone, contato AS Contato, outros AS Outros, tipoped AS TipoPed, COALESCE(valorbruto,0) AS ValorBruto, nfnumero AS NfNumero, codcliente AS CodCliente, engenheiro AS Engenheiro, telenge AS TelEnge, celular AS Celular, obsservico AS ObsServico, emissor AS Emissor, COALESCE(valorliquido,0) AS ValorLiquido, COALESCE(saloficial,0) AS SalOficial, outrosped AS OutrosPed, codvendedor AS CodVendedor, apilido AS Apilido FROM com_propostas WHERE codigo = @Id;",
                        new { Id = codPropostaOrigem }, tx);
                    if (prop == null)
                        throw new InvalidOperationException("Proposta não encontrada.");

                    await conn.ExecuteAsync(
                        "UPDATE com_propostas SET fechado = @Sit WHERE codigo = @Id;",
                        new { Sit = sit, Id = codPropostaOrigem }, tx);

                    const string sqlInsPed = @"
INSERT INTO com_pedidos
  (data, propn, vendedor, obra, razaosocial, endereco, cgc, insc, cep, telefone, contato, outros,
   tipoped, valorbruto, nfnumero, codcliente, fechado, engenheiro, telenge, celular, inicioobra,
   obsservico, emissor, valorliquido, saloficial, outrosped, consfinal, codvendedor, apilido, posidep, origem_arquivo)
VALUES
  (@Data, @PropN, @Vendedor, @Obra, @RazaoSocial, @Endereco, @Cgc, @Insc, @Cep, @Telefone, @Contato, @Outros,
   @TipoPed, @ValorBruto, @NfNumero, @CodCliente, @Fechado, @Engenheiro, @TelEnge, @Celular, NULL,
   @ObsServico, @Emissor, @ValorLiquido, @SalOficial, @OutrosPed, 0, @CodVendedor, @Apilido, 'P', 0);
SELECT LAST_INSERT_ID();";

                    int novoCodOs = await conn.ExecuteScalarAsync<int>(sqlInsPed, new
                    {
                        Data = prop.Data ?? DateTime.Today,
                        prop.PropN,
                        prop.Vendedor,
                        prop.Obra,
                        prop.RazaoSocial,
                        prop.Endereco,
                        prop.Cgc,
                        prop.Insc,
                        prop.Cep,
                        prop.Telefone,
                        prop.Contato,
                        prop.Outros,
                        prop.TipoPed,
                        prop.ValorBruto,
                        prop.NfNumero,
                        prop.CodCliente,
                        Fechado = sit,
                        prop.Engenheiro,
                        prop.TelEnge,
                        prop.Celular,
                        prop.ObsServico,
                        Emissor = string.IsNullOrWhiteSpace(prop.Emissor) ? emissor : prop.Emissor,
                        prop.ValorLiquido,
                        prop.SalOficial,
                        prop.OutrosPed,
                        prop.CodVendedor,
                        prop.Apilido
                    }, tx);

                    const string sqlCopyItens = @"
INSERT INTO com_pedido_itens
  (codproposta, codcor, material, metros, cor, cartela, preco, kgrm2, totalprod, totalkilos, valorunikilo, codprod, unid, unidpedido, origem_arquivo)
SELECT
  @NovoCod, codcor, material, metros, cor, cartela, preco, kgrm2, totalprod,
  CASE WHEN COALESCE(totalkilos, 0) > 0 THEN totalkilos ELSE COALESCE(metros, 0) * COALESCE(kgrm2, 0) END,
  valorunikilo, codprod, unid, COALESCE(NULLIF(unidpedido, ''), 'KG'), 0
FROM com_proposta_itens
WHERE codproposta = @OrigemCod
ORDER BY codigomat;";
                    await conn.ExecuteAsync(sqlCopyItens, new { NovoCod = novoCodOs, OrigemCod = codPropostaOrigem }, tx);

                    tx.Commit();
                    return novoCodOs;
                }
            }
        }

        public async Task<int> SalvarAsync(Pedido p, IEnumerable<PedidoItem> itens, bool inicializarKilosRestESyncFornecimento = false)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    if (p.Codigo <= 0)
                    {
                        const string sqlIns = @"
INSERT INTO com_pedidos
  (data, propn, vendedor, obra, razaosocial, endereco, cgc, insc, cep, telefone, contato, outros,
   tipoped, valorbruto, nfnumero, codcliente, fechado, engenheiro, telenge, celular, inicioobra,
   obsservico, emissor, valorliquido, pedidon, transpor, placatranspn, datasaidaped, obspedido,
   dataemipedido, condpgto, desccond, saloficial, outrosped, consfinal, valorbrutokgr,
   valorliquidokgr, codvendedor, nordemcomp, valordinheiro, troco, condicao, apilido, posidep, origem_arquivo)
VALUES
  (@Data, @PropN, @Vendedor, @Obra, @RazaoSocial, @Endereco, @Cgc, @Insc, @Cep, @Telefone, @Contato, @Outros,
   @TipoPed, @ValorBruto, @NfNumero, @CodCliente, @Fechado, @Engenheiro, @TelEnge, @Celular, @InicioObra,
   @ObsServico, @Emissor, @ValorLiquido, @PedidoN, @Transpor, @PlacaTranspN, @DataSaidaPed, @ObsPedido,
   @DataEmiPedido, @CondPgto, @DescCond, @SalOficial, @OutrosPed, @ConsFinal, @ValorBrutoKgr,
   @ValorLiquidoKgr, @CodVendedor, @NOrdemComp, @ValorDinheiro, @Troco, @Condicao, @Apilido, @PosiDep, 0);
SELECT LAST_INSERT_ID();";
                        p.Codigo = await conn.ExecuteScalarAsync<int>(sqlIns, p, tx);
                    }
                    else
                    {
                        const string sqlUpd = @"
UPDATE com_pedidos SET
  data=@Data, propn=@PropN, vendedor=@Vendedor, obra=@Obra, razaosocial=@RazaoSocial, endereco=@Endereco,
  cgc=@Cgc, insc=@Insc, cep=@Cep, telefone=@Telefone, contato=@Contato, outros=@Outros, tipoped=@TipoPed,
  valorbruto=@ValorBruto, nfnumero=@NfNumero, codcliente=@CodCliente, fechado=@Fechado,
  engenheiro=@Engenheiro, telenge=@TelEnge, celular=@Celular, inicioobra=@InicioObra,
  obsservico=@ObsServico, emissor=@Emissor, valorliquido=@ValorLiquido, pedidon=@PedidoN,
  transpor=@Transpor, placatranspn=@PlacaTranspN, datasaidaped=@DataSaidaPed, obspedido=@ObsPedido,
  dataemipedido=@DataEmiPedido, condpgto=@CondPgto, desccond=@DescCond, saloficial=@SalOficial,
  outrosped=@OutrosPed, consfinal=@ConsFinal, valorbrutokgr=@ValorBrutoKgr,
  valorliquidokgr=@ValorLiquidoKgr, codvendedor=@CodVendedor, nordemcomp=@NOrdemComp,
  valordinheiro=@ValorDinheiro, troco=@Troco, condicao=@Condicao, apilido=@Apilido, posidep=@PosiDep
WHERE codigo=@Codigo;";
                        await conn.ExecuteAsync(sqlUpd, p, tx);
                    }

                    if (itens != null)
                    {
                        await conn.ExecuteAsync("DELETE FROM com_pedido_itens WHERE codproposta = @Cod;", new { Cod = p.Codigo }, tx);
                        const string sqlItem = @"
INSERT INTO com_pedido_itens
  (codproposta, codcor, material, metros, cor, cartela, preco, kgrm2, totalprod, entregue, parcial,
   valoripi, valorliqpro, totalkilos, valorunikilo, kilostransf, kilosrest, codprod, unid, unidpedido, ok, nf, origem_arquivo)
VALUES
  (@CodProposta, @CodCor, @Material, @Metros, @Cor, @Cartela, @Preco, @KgrM2, @TotalProd, @Entregue, @Parcial,
   @ValorIpi, @ValorLiqPro, @TotalKilos, @ValorUniKilo, @KilosTransf, @KilosRest, @CodProd, @Unid, @UnidPedido, @Ok, @Nf, 0);";
                        foreach (var item in itens)
                        {
                            item.CodProposta = p.Codigo;
                            if (inicializarKilosRestESyncFornecimento && !item.KilosRest.HasValue)
                                item.KilosRest = item.TotalKilos;
                            await conn.ExecuteAsync(sqlItem, item, tx);
                        }
                    }

                    if (inicializarKilosRestESyncFornecimento && p.PedidoN.HasValue && p.PedidoN.Value > 0)
                    {
                        await conn.ExecuteAsync(
                            "UPDATE obra_fornecimentos SET npedido = @Ped WHERE codos = @CodOs AND (npedido IS NULL OR npedido = '');",
                            new { Ped = p.PedidoN.Value.ToString(), CodOs = p.Codigo }, tx);
                    }

                    tx.Commit();
                    return p.Codigo;
                }
            }
        }

        /// <summary>
        /// Explode cad_produto_associados (MATERIALJUNTO) para os itens atuais da OS/Pedido.
        /// Retorna a lista de novos itens dependentes calculados (Totalkilos = MetrosPai * KgrM2).
        /// </summary>
        public async Task<List<PedidoItem>> MontarProdutosDependentesAsync(IEnumerable<PedidoItem> itensAtuais)
        {
            var novos = new List<PedidoItem>();
            const string sql = @"
SELECT a.codigo AS Codigo, COALESCE(a.kgr_m2, 0) AS KgrM2, a.codmaterial AS CodMaterial,
       a.codprod AS CodProd, COALESCE(m.material, '') AS NomeMaterialAssociado
FROM cad_produto_associados a
LEFT JOIN cad_produtos m ON m.codigomat = a.codmaterial
WHERE a.codprod = @CodProd
ORDER BY a.codigo;";

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                foreach (var pai in itensAtuais.ToList())
                {
                    if (!pai.CodProd.HasValue || pai.CodProd.Value <= 0) continue;
                    var deps = (await conn.QueryAsync<ProdutoAssociado>(sql, new { CodProd = pai.CodProd.Value })).ToList();
                    foreach (var d in deps)
                    {
                        decimal totalKg = Math.Round(pai.Metros * d.KgrM2, 4, MidpointRounding.AwayFromZero);
                        novos.Add(new PedidoItem
                        {
                            CodProposta = pai.CodProposta,
                            CodProd = d.CodMaterial,
                            Material = d.NomeMaterialAssociado,
                            KgrM2 = d.KgrM2,
                            TotalKilos = totalKg,
                            KilosRest = totalKg,
                            Unid = "KG",
                            UnidPedido = "KG"
                        });
                    }
                }
            }
            return novos;
        }

        public async Task<string> VerificarBloqueiosExclusaoOsAsync(int codOs, string tipoPed)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                int transf = await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM est_transferencias_obra WHERE codproposta = @Cod;", new { Cod = codOs });
                if (transf > 0)
                    return "Esta Ordem de Serviço já possui transferências de material. Apague as transferências antes de excluir.";

                int fat = await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM fat_faturamentos WHERE codproposta = @Cod;", new { Cod = codOs });
                if (fat > 0)
                    return "Esta Ordem de Serviço já possui faturamento emitido. Apague os faturamentos antes de excluir.";

                int prod = await conn.ExecuteScalarAsync<int>(
                    "SELECT COUNT(1) FROM obra_fornecimentos WHERE codos = @Cod OR (@Tipo <> '' AND codfornecimento = @Tipo);",
                    new { Cod = codOs, Tipo = (tipoPed ?? string.Empty).Trim() });
                if (prod > 0)
                    return "Existe cadastro desta obra no Controle de Produtividade (obra_fornecimentos). Exclua a produtividade primeiro.";
            }
            return null;
        }

        public async Task ExcluirAsync(int codPedido, bool excluirDuplicatas = false)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    await conn.ExecuteAsync("DELETE FROM com_pedido_itens WHERE codproposta = @Cod;", new { Cod = codPedido }, tx);
                    if (excluirDuplicatas)
                        await conn.ExecuteAsync("DELETE FROM fin_contas_receber WHERE codpedido2 = @CodStr;", new { CodStr = codPedido.ToString() }, tx);
                    await conn.ExecuteAsync("DELETE FROM com_pedidos WHERE codigo = @Cod;", new { Cod = codPedido }, tx);
                    tx.Commit();
                }
            }
        }

        // --- Produtividade / Fornecimento (obra_fornecimentos / CADOFORNE) ---
        public async Task<ObraFornecimento> ObterFornecimentoPorOsAsync(int codOs)
        {
            const string sql = @"
SELECT cod AS Cod, codfornecimento AS CodFornecimento, descricao AS Descricao,
       codatividade AS CodAtividade, codos AS CodOs, npedido AS NPedido, nproposta AS NProposta
FROM obra_fornecimentos
WHERE codos = @Cod
LIMIT 1;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.QueryFirstOrDefaultAsync<ObraFornecimento>(sql, new { Cod = codOs });
            }
        }

        public async Task<int> GerarProdutividadeAsync(Pedido os)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                int existe = await conn.ExecuteScalarAsync<int>("SELECT COUNT(1) FROM obra_fornecimentos WHERE codos = @Cod;", new { Cod = os.Codigo });
                if (existe > 0)
                    throw new InvalidOperationException("Já foi gerada a produtividade desta obra.");

                const string sql = @"
INSERT INTO obra_fornecimentos (codfornecimento, descricao, codos, npedido, nproposta, origem_arquivo)
VALUES (@CodFornecimento, @Descricao, @CodOs, @NPedido, @NProposta, 0);
SELECT LAST_INSERT_ID();";
                string codForn = !string.IsNullOrWhiteSpace(os.PropN) ? os.PropN : os.TipoPed;
                if (codForn.Length > 10) codForn = codForn.Substring(0, 10);
                string desc = $"{os.PropN} - {os.Obra}".Trim(' ', '-');
                if (desc.Length > 100) desc = desc.Substring(0, 100);
                return await conn.ExecuteScalarAsync<int>(sql, new
                {
                    CodFornecimento = codForn,
                    Descricao = desc,
                    CodOs = os.Codigo,
                    NPedido = os.PedidoN.HasValue ? os.PedidoN.Value.ToString() : string.Empty,
                    NProposta = os.PropN ?? string.Empty
                });
            }
        }

        // --- Duplicatas Consumidor Final (fin_contas_receber / dupreceber) ---
        public async Task<List<DuplicataReceber>> ListarDuplicatasPorPedidoAsync(int codPedido)
        {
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
WHERE codpedido2 = @CodStr
ORDER BY codigodup;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<DuplicataReceber>(sql, new { CodStr = codPedido.ToString() })).ToList();
            }
        }

        public async Task<int> GerarDuplicatasConsumidorFinalAsync(Pedido pedido, CondicaoPagamento cond)
        {
            if (!pedido.DataSaidaPed.HasValue)
                throw new InvalidOperationException("Informe a Data de Saída/Entrega antes de gerar as duplicatas.");
            if (!pedido.PedidoN.HasValue || pedido.PedidoN.Value <= 0)
                throw new InvalidOperationException("Gere o Número do Pedido antes de gerar as duplicatas.");
            if (cond == null || cond.NParcelas <= 0)
                throw new InvalidOperationException("Selecione uma Condição de Pagamento válida (1 a 6 parcelas).");

            int nParc = Math.Min(6, Math.Max(1, cond.NParcelas));
            int[] dias = { cond.Dias1, cond.Dias2, cond.Dias3, cond.Dias4, cond.Dias5, cond.Dias6 };
            string[] sufixos = { "_A", "_B", "_C", "_D", "_E", "_F" };
            decimal total = pedido.ValorLiquido > 0 ? pedido.ValorLiquido : pedido.ValorBruto;
            decimal valorParcela = Math.Round(total / nParc, 2, MidpointRounding.AwayFromZero);

            const string sql = @"
INSERT INTO fin_contas_receber
  (codigopedido, codpedido2, codcliente, razaosocial, codvendedor, dataemissaoped,
   condpagto, parcelamento, vencimento, valor, dupnumero, local, posicao, origem_arquivo)
VALUES
  (@CodigoPedido, @CodPedido2, @CodCliente, @RazaoSocial, @CodVendedor, @DataEmissaoPed,
   @CondPagto, @Parcelamento, @Vencimento, @Valor, @DupNumero, 'Bradesco', '', 0);";

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    for (int i = 0; i < nParc; i++)
                    {
                        await conn.ExecuteAsync(sql, new
                        {
                            CodigoPedido = pedido.PedidoN.Value,
                            CodPedido2 = pedido.Codigo.ToString(),
                            CodCliente = pedido.CodCliente,
                            RazaoSocial = pedido.RazaoSocial,
                            CodVendedor = pedido.CodVendedor.HasValue ? pedido.CodVendedor.Value.ToString() : string.Empty,
                            DataEmissaoPed = pedido.DataSaidaPed.Value.Date,
                            CondPagto = (decimal)cond.CodCondPag,
                            Parcelamento = i + 1,
                            Vencimento = pedido.DataSaidaPed.Value.Date.AddDays(dias[i]),
                            Valor = valorParcela,
                            DupNumero = pedido.PedidoN.Value.ToString() + sufixos[i]
                        }, tx);
                    }
                    tx.Commit();
                }
            }
            return nParc;
        }

        public async Task AtualizarDuplicataAsync(DuplicataReceber d)
        {
            const string sql = @"
UPDATE fin_contas_receber SET
  dupnumero=@DupNumero, dataemissaoped=@DataEmissaoPed, vencimento=@Vencimento,
  valor=@Valor, local=@Local, datapgto=@DataPgto, posicao=@Posicao, obs=@Obs,
  juros=@Juros, desconto=@Desconto, totalpago=@TotalPago, faltapagar=@FaltaPagar
WHERE codigodup=@CodigoDup;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync(sql, d);
            }
        }

        public async Task ExcluirDuplicatasPorPedidoAsync(int codPedido)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM fin_contas_receber WHERE codpedido2 = @CodStr;", new { CodStr = codPedido.ToString() });
            }
        }
    }
}
