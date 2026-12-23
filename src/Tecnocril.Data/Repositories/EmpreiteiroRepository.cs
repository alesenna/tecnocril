using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class EmpreiteiroRepository
    {
        private readonly DbConnectionFactory _factory;

        public EmpreiteiroRepository(DbConnectionFactory factory) => _factory = factory;

        public async Task<List<EmpreiteiroLevantamento>> ListarAsync(
            string filtroEmpresa = "",
            string filtroObra = "",
            string filtroPropN = "",
            int limit = 500)
        {
            const string sql = @"
SELECT codigo AS Codigo, propostan AS PropostaN, codprop AS CodProp, pedidon AS PedidoN,
       obra AS Obra, razaosocial AS RazaoSocial, COALESCE(valortotalgeral, 0) AS ValorTotalGeral,
       empresa AS Empresa, data AS Data
FROM obra_empreiteiros
WHERE (@Emp = '' OR empresa LIKE @EmpLike)
  AND (@Obra = '' OR obra LIKE @ObraLike)
  AND (@Prop = '' OR propostan LIKE @PropLike)
ORDER BY codigo DESC
LIMIT @Limit;";
            string e = (filtroEmpresa ?? string.Empty).Trim();
            string o = (filtroObra ?? string.Empty).Trim();
            string p = (filtroPropN ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<EmpreiteiroLevantamento>(sql, new
                {
                    Emp = e, EmpLike = "%" + e + "%",
                    Obra = o, ObraLike = "%" + o + "%",
                    Prop = p, PropLike = "%" + p + "%",
                    Limit = limit
                })).ToList();
            }
        }

        public async Task<List<EmpreiteiroItem>> ListarItensAsync(int codLevant)
        {
            const string sql = @"
SELECT codigo AS Codigo, COALESCE(codlevant, 0) AS CodLevant, codprop AS CodProp,
       COALESCE(qude, 0) AS Qude, descricao AS Descricao, COALESCE(NULLIF(unid, ''), 'm²') AS Unid,
       COALESCE(precounit, 0) AS PrecoUnit, COALESCE(valortot, 0) AS ValorTot
FROM obra_empreiteiro_itens
WHERE codlevant = @Cod
ORDER BY codigo;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var list = (await conn.QueryAsync<EmpreiteiroItem>(sql, new { Cod = codLevant })).ToList();
                foreach (var it in list) it.Recalcular();
                return list;
            }
        }

        public async Task<int> SalvarAsync(EmpreiteiroLevantamento h, IEnumerable<EmpreiteiroItem> itens)
        {
            var list = (itens ?? Enumerable.Empty<EmpreiteiroItem>()).ToList();
            foreach (var it in list) it.Recalcular();
            h.ValorTotalGeral = list.Sum(x => x.ValorTot);

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    if (h.Codigo <= 0)
                    {
                        const string sqlIns = @"
INSERT INTO obra_empreiteiros (propostan, codprop, pedidon, obra, razaosocial, valortotalgeral, empresa, data)
VALUES (@PropostaN, @CodProp, @PedidoN, @Obra, @RazaoSocial, @ValorTotalGeral, @Empresa, @Data);
SELECT LAST_INSERT_ID();";
                        h.Codigo = await conn.ExecuteScalarAsync<int>(sqlIns, h, tx);
                    }
                    else
                    {
                        const string sqlUpd = @"
UPDATE obra_empreiteiros SET
  propostan=@PropostaN, codprop=@CodProp, pedidon=@PedidoN, obra=@Obra,
  razaosocial=@RazaoSocial, valortotalgeral=@ValorTotalGeral, empresa=@Empresa, data=@Data
WHERE codigo=@Codigo;";
                        await conn.ExecuteAsync(sqlUpd, h, tx);
                    }

                    await conn.ExecuteAsync("DELETE FROM obra_empreiteiro_itens WHERE codlevant = @Cod;", new { Cod = h.Codigo }, tx);
                    const string sqlItem = @"
INSERT INTO obra_empreiteiro_itens (codlevant, codprop, qude, descricao, unid, precounit, valortot)
VALUES (@CodLevant, @CodProp, @Qude, @Descricao, @Unid, @PrecoUnit, @ValorTot);";
                    foreach (var it in list)
                    {
                        it.CodLevant = h.Codigo;
                        it.CodProp = h.CodProp;
                        await conn.ExecuteAsync(sqlItem, it, tx);
                    }

                    tx.Commit();
                    return h.Codigo;
                }
            }
        }

        public async Task ExcluirAsync(int codLevant)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    await conn.ExecuteAsync("DELETE FROM obra_empreiteiro_itens WHERE codlevant = @Cod;", new { Cod = codLevant }, tx);
                    await conn.ExecuteAsync("DELETE FROM obra_empreiteiros WHERE codigo = @Cod;", new { Cod = codLevant }, tx);
                    tx.Commit();
                }
            }
        }
    }
}
