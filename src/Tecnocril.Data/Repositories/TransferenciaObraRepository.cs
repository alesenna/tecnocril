using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class TransferenciaObraRepository
    {
        private readonly DbConnectionFactory _factory;

        public TransferenciaObraRepository(DbConnectionFactory factory) => _factory = factory;

        public async Task<List<Pedido>> ListarRelacaoPedidosAsync(
            string posidep = "TODOS",
            string filtroPedN = "",
            string filtroPropN = "",
            string filtroObra = "",
            string filtroCliente = "",
            DateTime? dataDe = null,
            DateTime? dataAte = null,
            bool incluirArquivo = false,
            int limit = 500)
        {
            const string sql = @"
SELECT codigo AS Codigo, data AS Data, propn AS PropN, vendedor AS Vendedor, obra AS Obra,
       razaosocial AS RazaoSocial, endereco AS Endereco, telefone AS Telefone,
       pedidon AS PedidoN, dataemipedido AS DataEmiPedido, datasaidaped AS DataSaidaPed,
       COALESCE(consfinal, 0) AS ConsFinal, apilido AS Apilido,
       COALESCE(NULLIF(posidep, ''), 'P') AS PosiDep, fechado AS Fechado,
       COALESCE(origem_arquivo, 0) AS OrigemArquivo
FROM com_pedidos
WHERE (@IncluirArquivo = 1 OR COALESCE(origem_arquivo, 0) = 0)
  AND (@Pos = 'TODOS' OR UPPER(COALESCE(NULLIF(posidep, ''), 'P')) = @Pos)
  AND (@PedN = '' OR CAST(COALESCE(pedidon, '') AS CHAR) LIKE @PedNLike)
  AND (@PropN = '' OR propn LIKE @PropNLike)
  AND (@Obra = '' OR obra LIKE @ObraLike)
  AND (@Cli = '' OR razaosocial LIKE @CliLike)
  AND (@DataDe IS NULL OR dataemipedido >= @DataDe)
  AND (@DataAte IS NULL OR dataemipedido <= @DataAte)
ORDER BY codigo DESC
LIMIT @Limit;";

            string pd = (filtroPedN ?? string.Empty).Trim();
            string pn = (filtroPropN ?? string.Empty).Trim();
            string ob = (filtroObra ?? string.Empty).Trim();
            string cl = (filtroCliente ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<Pedido>(sql, new
                {
                    IncluirArquivo = incluirArquivo ? 1 : 0,
                    Pos = string.IsNullOrWhiteSpace(posidep) ? "TODOS" : posidep.Trim().ToUpperInvariant(),
                    PedN = pd, PedNLike = "%" + pd + "%",
                    PropN = pn, PropNLike = "%" + pn + "%",
                    Obra = ob, ObraLike = "%" + ob + "%",
                    Cli = cl, CliLike = "%" + cl + "%",
                    DataDe = dataDe?.Date,
                    DataAte = dataAte?.Date,
                    Limit = limit
                })).ToList();
            }
        }

        public async Task AtualizarPosicaoPedidoAsync(int codPedido, string novaPosicao)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync(
                    "UPDATE com_pedidos SET posidep = @Pos WHERE codigo = @Cod;",
                    new { Pos = (novaPosicao ?? "P").Trim().ToUpperInvariant(), Cod = codPedido });
            }
        }

        public async Task<List<OfProdutoItem>> ListarProdutosOfPorPedidoAsync(int codPedido)
        {
            const string sql = @"
SELECT o.codigo AS Codigo, o.codof AS CodOf, COALESCE(o.qude, 0) AS Qude,
       o.unidade AS Unidade, COALESCE(f.descricaoproduto, o.descricao, '') AS Descricao,
       COALESCE(o.cor, '') AS Cor, COALESCE(o.atualizado, '') AS Atualizado
FROM prod_of_produtos o
LEFT JOIN prod_formulacoes f ON f.codformulacao = o.codformulacao
WHERE o.codproposta = @Cod
ORDER BY o.codigo;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                try
                {
                    return (await conn.QueryAsync<OfProdutoItem>(sql, new { Cod = codPedido })).ToList();
                }
                catch
                {
                    return new List<OfProdutoItem>();
                }
            }
        }

        private const string SelectTransfSql = @"
SELECT t.codigo AS Codigo, t.codmaterial AS CodMaterial, t.codproposta AS CodProposta,
       COALESCE(t.qudematotal, 0) AS QudeMatTotal, COALESCE(t.qudematentregue, 0) AS QudeMatEntregue,
       COALESCE(t.qudefalta, 0) AS QudeFalta, t.data AS Data, COALESCE(t.precokgr, 0) AS PrecoKgr,
       COALESCE(t.qudematdevol, 0) AS QudeMatDevol, t.obra AS Obra, t.propn AS PropN,
       COALESCE(NULLIF(t.tipo, ''), 'S') AS Tipo, t.veiculo AS Veiculo, t.responsavel AS Responsavel,
       t.apilido AS Apilido, t.pedidonu AS PedidoNu, t.codcor AS CodCor,
       COALESCE(t.origem_arquivo, 0) AS OrigemArquivo,
       COALESCE(
           (SELECT m.material FROM cad_produtos m WHERE m.codformulacao = t.codmaterial LIMIT 1),
           (SELECT m2.material FROM cad_produtos m2 WHERE m2.codigomat = t.codmaterial LIMIT 1),
           CAST(COALESCE(t.codmaterial, '') AS CHAR)
       ) AS NomeMaterial,
       COALESCE(c.nome, '') AS NomeCor
FROM est_transferencias_obra t
LEFT JOIN cad_cores c ON c.codcor = t.codcor";

        public async Task<List<TransferenciaObra>> ListarPorPedidoAsync(int codPropostaPedido, string tipo = "TODOS")
        {
            string sql = $@"
{SelectTransfSql}
WHERE t.codproposta = @Cod
  AND (@Tipo = 'TODOS' OR UPPER(COALESCE(t.tipo, '')) = @Tipo)
ORDER BY t.data DESC, t.codigo DESC;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<TransferenciaObra>(sql, new
                {
                    Cod = codPropostaPedido,
                    Tipo = string.IsNullOrWhiteSpace(tipo) ? "TODOS" : tipo.Trim().ToUpperInvariant()
                })).ToList();
            }
        }

        public async Task<List<TransferenciaObra>> ListarPorPedidoEDataAsync(int codPropostaPedido, DateTime? data)
        {
            string sql = $@"
{SelectTransfSql}
WHERE t.codproposta = @Cod
  AND (@Data IS NULL OR t.data = @Data)
ORDER BY t.codigo;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<TransferenciaObra>(sql, new { Cod = codPropostaPedido, Data = data?.Date })).ToList();
            }
        }

        public async Task<List<TransferenciaResumoMaterial>> ListarResumoPorPedidoAsync(int codPropostaPedido, string tipo = "TODOS")
        {
            const string sql = @"
SELECT t.codmaterial AS CodMaterial,
       COALESCE(
           (SELECT m.material FROM cad_produtos m WHERE m.codformulacao = t.codmaterial LIMIT 1),
           (SELECT m2.material FROM cad_produtos m2 WHERE m2.codigomat = t.codmaterial LIMIT 1),
           CAST(COALESCE(t.codmaterial, '') AS CHAR)
       ) AS NomeMaterial,
       SUM(COALESCE(t.qudematentregue, 0)) AS TotalEntregue,
       SUM(COALESCE(t.qudematdevol, 0)) AS TotalDevolvido
FROM est_transferencias_obra t
WHERE t.codproposta = @Cod
  AND (@Tipo = 'TODOS' OR UPPER(COALESCE(t.tipo, '')) = @Tipo)
GROUP BY t.codmaterial
ORDER BY NomeMaterial;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<TransferenciaResumoMaterial>(sql, new
                {
                    Cod = codPropostaPedido,
                    Tipo = string.IsNullOrWhiteSpace(tipo) ? "TODOS" : tipo.Trim().ToUpperInvariant()
                })).ToList();
            }
        }

        public async Task<List<TransferenciaObra>> PesquisarAsync(
            string filtroPropN = "",
            string filtroPedidoN = "",
            string filtroObra = "",
            string filtroApilido = "",
            DateTime? data = null,
            bool incluirArquivo = false,
            int limit = 500)
        {
            string sql = $@"
{SelectTransfSql}
WHERE (@IncluirArquivo = 1 OR COALESCE(t.origem_arquivo, 0) = 0)
  AND (@PropN = '' OR t.propn LIKE @PropNLike)
  AND (@PedN = '' OR CAST(COALESCE(t.pedidonu, '') AS CHAR) LIKE @PedNLike)
  AND (@Obra = '' OR t.obra LIKE @ObraLike)
  AND (@Apil = '' OR t.apilido LIKE @ApilLike)
  AND (@Data IS NULL OR t.data = @Data)
ORDER BY t.data DESC, t.codigo DESC
LIMIT @Limit;";
            string pn = (filtroPropN ?? string.Empty).Trim();
            string pd = (filtroPedidoN ?? string.Empty).Trim();
            string ob = (filtroObra ?? string.Empty).Trim();
            string ap = (filtroApilido ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<TransferenciaObra>(sql, new
                {
                    IncluirArquivo = incluirArquivo ? 1 : 0,
                    PropN = pn, PropNLike = "%" + pn + "%",
                    PedN = pd, PedNLike = "%" + pd + "%",
                    Obra = ob, ObraLike = "%" + ob + "%",
                    Apil = ap, ApilLike = "%" + ap + "%",
                    Data = data?.Date,
                    Limit = limit
                })).ToList();
            }
        }

        public async Task<int> SalvarAsync(TransferenciaObra t)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (t.Codigo <= 0)
                {
                    const string sqlIns = @"
INSERT INTO est_transferencias_obra
  (codmaterial, codproposta, qudematotal, qudematentregue, qudefalta, data, precokgr,
   qudematdevol, obra, propn, tipo, veiculo, responsavel, apilido, pedidonu, codcor, origem_arquivo)
VALUES
  (@CodMaterial, @CodProposta, @QudeMatTotal, @QudeMatEntregue, @QudeFalta, @Data, @PrecoKgr,
   @QudeMatDevol, @Obra, @PropN, @Tipo, @Veiculo, @Responsavel, @Apilido, @PedidoNu, @CodCor, 0);
SELECT LAST_INSERT_ID();";
                    return await conn.ExecuteScalarAsync<int>(sqlIns, t);
                }
                const string sqlUpd = @"
UPDATE est_transferencias_obra SET
  codmaterial=@CodMaterial, codproposta=@CodProposta, qudematentregue=@QudeMatEntregue,
  qudematdevol=@QudeMatDevol, data=@Data, obra=@Obra, propn=@PropN, tipo=@Tipo,
  veiculo=@Veiculo, responsavel=@Responsavel, apilido=@Apilido, pedidonu=@PedidoNu, codcor=@CodCor
WHERE codigo=@Codigo;";
                await conn.ExecuteAsync(sqlUpd, t);
                return t.Codigo;
            }
        }

        public async Task ExcluirAsync(int codigo)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM est_transferencias_obra WHERE codigo = @Id;", new { Id = codigo });
            }
        }
    }
}
