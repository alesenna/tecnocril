using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class FerramentaRepository
    {
        private readonly DbConnectionFactory _factory;

        public FerramentaRepository(DbConnectionFactory factory) => _factory = factory;

        // ==================== 1. CADASTRO E POSIÇÃO DE FERRAMENTAS ====================
        public async Task<List<Ferramenta>> ListarFerramentasAsync(
            string filtroDescricao = "",
            string filtroMarca = "",
            string marcaExata = "",
            bool ordenarPorMarca = false)
        {
            string order = ordenarPorMarca ? "marca, descricao" : "descricao, marca";
            string sql = $@"
SELECT codferramenta AS CodFerramenta, descricao AS Descricao, marca AS Marca,
       modelo AS Modelo, obs AS Obs, datacompra AS DataCompra, dataestragou AS DataEstragou,
       COALESCE(obra, 'N') AS Obra, COALESCE(estoque, 0) AS Estoque, COALESCE(valor, 0) AS Valor
FROM fer_ferramentas
WHERE (@Desc = '' OR descricao LIKE @DescLike OR CAST(codferramenta AS CHAR) = @Desc)
  AND (@Marca = '' OR marca LIKE @MarcaLike)
  AND (@MarcaExata = '' OR marca = @MarcaExata)
ORDER BY {order};";
            string d = (filtroDescricao ?? string.Empty).Trim();
            string m = (filtroMarca ?? string.Empty).Trim();
            string me = (marcaExata ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<Ferramenta>(sql, new
                {
                    Desc = d,
                    DescLike = "%" + d + "%",
                    Marca = m,
                    MarcaLike = "%" + m + "%",
                    MarcaExata = me
                })).ToList();
            }
        }

        public async Task<int> SalvarFerramentaAsync(Ferramenta f)
        {
            if (string.IsNullOrWhiteSpace(f.Descricao))
                throw new InvalidOperationException("Informe a descrição da ferramenta.");
            if (f.Estoque < 0) throw new InvalidOperationException("O estoque não pode ser negativo.");
            if (f.Valor < 0) throw new InvalidOperationException("O valor não pode ser negativo.");

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (f.CodFerramenta <= 0)
                {
                    const string ins = @"
INSERT INTO fer_ferramentas (descricao, marca, modelo, obs, datacompra, dataestragou, obra, estoque, valor)
VALUES (@Descricao, @Marca, @Modelo, @Obs, @DataCompra, @DataEstragou, @Obra, @Estoque, @Valor);
SELECT LAST_INSERT_ID();";
                    f.CodFerramenta = await conn.ExecuteScalarAsync<int>(ins, f);
                    return f.CodFerramenta;
                }
                else
                {
                    const string upd = @"
UPDATE fer_ferramentas SET
  descricao=@Descricao, marca=@Marca, modelo=@Modelo, obs=@Obs,
  datacompra=@DataCompra, dataestragou=@DataEstragou, obra=@Obra, estoque=@Estoque, valor=@Valor
WHERE codferramenta=@CodFerramenta;";
                    await conn.ExecuteAsync(upd, f);
                    return f.CodFerramenta;
                }
            }
        }

        public async Task ExcluirFerramentaAsync(int codFerramenta)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                int usoEnt = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM fer_entradas WHERE codferramenta = @Cod;", new { Cod = codFerramenta });
                if (usoEnt > 0) throw new InvalidOperationException($"Esta ferramenta possui {usoEnt} compra(s)/entrada(s) e não pode ser excluída.");

                int usoSai = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM fer_entrega_itens WHERE codferramenta = @Cod;", new { Cod = codFerramenta });
                if (usoSai > 0) throw new InvalidOperationException($"Esta ferramenta possui {usoSai} entrega(s) a funcionários e não pode ser excluída.");

                int usoPer = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM fer_perda_itens WHERE codferramenta = @Cod;", new { Cod = codFerramenta });
                if (usoPer > 0) throw new InvalidOperationException($"Esta ferramenta possui {usoPer} registro(s) de perda e não pode ser excluída.");

                await conn.ExecuteAsync("DELETE FROM fer_ferramentas WHERE codferramenta = @Cod;", new { Cod = codFerramenta });
            }
        }

        public async Task<List<FerramentaFichaEntradaRow>> ListarFichaEntradasAsync(int codFerramenta)
        {
            const string sql = @"
SELECT COALESCE(NULLIF(i.descricao, ''), f.descricao, '') AS Descricao,
       COALESCE(NULLIF(i.modelo, ''), f.modelo, '') AS Modelo,
       COALESCE(i.qde, 0) AS Qde, i.codentrada AS CodEntrada,
       COALESCE(i.atualizado, 'N') AS Atualizado,
       e.data AS Data, e.responsavel AS Responsavel
FROM fer_entradas i
LEFT JOIN est_entradas e ON e.codigo = i.codentrada
LEFT JOIN fer_ferramentas f ON f.codferramenta = i.codferramenta
WHERE i.codferramenta = @Cod
ORDER BY e.data DESC, i.codigo DESC;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FerramentaFichaEntradaRow>(sql, new { Cod = codFerramenta })).ToList();
            }
        }

        public async Task<List<FerramentaFichaSaidaRow>> ListarFichaSaidasAsync(int codFerramenta)
        {
            const string sql = @"
SELECT COALESCE(NULLIF(i.descricao, ''), f.descricao, '') AS Descricao,
       COALESCE(NULLIF(i.modelo, ''), f.modelo, '') AS Modelo,
       COALESCE(i.qde, 0) AS Qde,
       COALESCE(i.atualizado, 'N') AS Atualizado,
       COALESCE(i.entrege, 'N') AS Entrege,
       i.codferrafunc AS CodFerraFunc,
       i.datalimite AS DataLimite,
       COALESCE(NULLIF(e.nomefunc, ''), fn.nome, '') AS NomeFunc
FROM fer_entrega_itens i
LEFT JOIN fer_entregas e ON e.codferrafunc = i.codferrafunc
LEFT JOIN rh_funcionarios fn ON fn.codfunc = COALESCE(i.codfunc, e.codfunc)
LEFT JOIN fer_ferramentas f ON f.codferramenta = i.codferramenta
WHERE i.codferramenta = @Cod
ORDER BY i.datalimite DESC, i.codigo DESC;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FerramentaFichaSaidaRow>(sql, new { Cod = codFerramenta })).ToList();
            }
        }

        public async Task<List<FerramentaFichaPerdaRow>> ListarFichaPerdasAsync(int codFerramenta)
        {
            const string sql = @"
SELECT COALESCE(NULLIF(i.descricao, ''), f.descricao, '') AS Descricao,
       COALESCE(NULLIF(i.modelo, ''), f.modelo, '') AS Modelo,
       COALESCE(i.qde, 0) AS Qde,
       COALESCE(i.atualizado, 'N') AS Atualizado,
       i.codferraperda AS CodFerraPerda,
       COALESCE(i.dataperda, p.dataperda) AS DataPerda,
       COALESCE(NULLIF(p.nomefunc, ''), fn.nome, '') AS NomeFunc
FROM fer_perda_itens i
LEFT JOIN fer_perdas p ON p.codferrafunc = i.codferraperda
LEFT JOIN rh_funcionarios fn ON fn.codfunc = p.codfunc
LEFT JOIN fer_ferramentas f ON f.codferramenta = i.codferramenta
WHERE i.codferramenta = @Cod
ORDER BY COALESCE(i.dataperda, p.dataperda) DESC, i.codigo DESC;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FerramentaFichaPerdaRow>(sql, new { Cod = codFerramenta })).ToList();
            }
        }

        // ==================== 2. COMPRA DE FERRAMENTA (est_entradas matepouferra='F') ====================
        public async Task<List<EntradaEstoque>> ListarComprasFerramentaAsync(string filtroPedido = "", DateTime? data = null, int limit = 500)
        {
            const string sql = @"
SELECT e.codigo AS Codigo, e.data AS Data, e.responsavel AS Responsavel,
       e.codfornecedor AS CodFornecedor,
       COALESCE(NULLIF(e.nomefornecedor, ''), f.razaosocial, '') AS NomeFornecedor,
       e.pedidon AS PedidoN, e.obs AS Obs, e.matepouferra AS MatePouFerra
FROM est_entradas e
LEFT JOIN cad_fornecedores f ON f.codigo = e.codfornecedor
WHERE e.matepouferra = 'F'
  AND (@Ped = '' OR e.pedidon LIKE @PedLike OR CAST(e.codigo AS CHAR) = @Ped OR COALESCE(e.nomefornecedor, f.razaosocial, '') LIKE @PedLike)
  AND (@Dt IS NULL OR e.data = @Dt)
ORDER BY e.data DESC, e.codigo DESC
LIMIT @Limit;";
            string pd = (filtroPedido ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<EntradaEstoque>(sql, new { Ped = pd, PedLike = "%" + pd + "%", Dt = data?.Date, Limit = limit })).ToList();
            }
        }

        public async Task<List<FerramentaEntradaItem>> ListarItensCompraFerramentaAsync(int codEntrada)
        {
            const string sql = @"
SELECT i.codigo AS Codigo, i.codentrada AS CodEntrada, i.codferramenta AS CodFerramenta,
       COALESCE(NULLIF(i.descricao, ''), f.descricao, '') AS Descricao,
       COALESCE(NULLIF(i.marca, ''), f.marca, '') AS Marca,
       COALESCE(NULLIF(i.modelo, ''), f.modelo, '') AS Modelo,
       COALESCE(i.qde, 0) AS Qde,
       COALESCE(i.atualizado, 'N') AS Atualizado
FROM fer_entradas i
LEFT JOIN fer_ferramentas f ON f.codferramenta = i.codferramenta
WHERE i.codentrada = @Cod
ORDER BY i.codigo;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FerramentaEntradaItem>(sql, new { Cod = codEntrada })).ToList();
            }
        }

        public async Task<int> SalvarCompraFerramentaAsync(EntradaEstoque cab, List<FerramentaEntradaItem> itens, bool atualizarEstoque)
        {
            cab.MatePouFerra = "F";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (cab.CodFornecedor.HasValue && string.IsNullOrWhiteSpace(cab.NomeFornecedor))
                {
                    cab.NomeFornecedor = await conn.ExecuteScalarAsync<string>(
                        "SELECT razaosocial FROM cad_fornecedores WHERE codigo = @Cod;",
                        new { Cod = cab.CodFornecedor.Value });
                }

                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        if (cab.Codigo <= 0)
                        {
                            const string insCab = @"
INSERT INTO est_entradas (data, responsavel, codfornecedor, obs, matepouferra, nomefornecedor, pedidon)
VALUES (@Data, @Responsavel, @CodFornecedor, @Obs, 'F', @NomeFornecedor, @PedidoN);
SELECT LAST_INSERT_ID();";
                            cab.Codigo = await conn.ExecuteScalarAsync<int>(insCab, cab, tx);
                        }
                        else
                        {
                            var antigos = (await conn.QueryAsync<FerramentaEntradaItem>(
                                "SELECT codferramenta AS CodFerramenta, COALESCE(qde,0) AS Qde, COALESCE(atualizado,'N') AS Atualizado FROM fer_entradas WHERE codentrada = @Cod;",
                                new { Cod = cab.Codigo }, tx)).ToList();

                            foreach (var ant in antigos.Where(x => x.CodFerramenta.HasValue && string.Equals(x.Atualizado, "S", StringComparison.OrdinalIgnoreCase)))
                            {
                                await conn.ExecuteAsync(
                                    "UPDATE fer_ferramentas SET estoque = COALESCE(estoque, 0) - @Qde WHERE codferramenta = @Cod;",
                                    new { Qde = ant.Qde, Cod = ant.CodFerramenta.Value }, tx);
                            }

                            const string updCab = @"
UPDATE est_entradas SET
  data=@Data, responsavel=@Responsavel, codfornecedor=@CodFornecedor,
  obs=@Obs, matepouferra='F', nomefornecedor=@NomeFornecedor, pedidon=@PedidoN
WHERE codigo=@Codigo;";
                            await conn.ExecuteAsync(updCab, cab, tx);
                            await conn.ExecuteAsync("DELETE FROM fer_entradas WHERE codentrada = @Cod;", new { Cod = cab.Codigo }, tx);
                        }

                        const string insItem = @"
INSERT INTO fer_entradas (codferramenta, descricao, marca, qde, codentrada, atualizado, modelo)
VALUES (@CodFerramenta, @Descricao, @Marca, @Qde, @CodEntrada, @Atualizado, @Modelo);";

                        foreach (var it in itens.Where(x => x.CodFerramenta.HasValue && x.CodFerramenta.Value > 0 && x.Qde > 0))
                        {
                            it.CodEntrada = cab.Codigo;
                            it.Atualizado = atualizarEstoque ? "S" : "N";
                            await conn.ExecuteAsync(insItem, it, tx);

                            if (atualizarEstoque)
                            {
                                await conn.ExecuteAsync(@"
UPDATE fer_ferramentas
SET estoque = COALESCE(estoque, 0) + @Qde,
    datacompra = COALESCE(@Dt, datacompra)
WHERE codferramenta = @Cod;",
                                    new { Qde = it.Qde, Dt = cab.Data, Cod = it.CodFerramenta.Value }, tx);
                            }
                        }

                        tx.Commit();
                        return cab.Codigo;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task ExcluirCompraFerramentaAsync(int codEntrada)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        var antigos = (await conn.QueryAsync<FerramentaEntradaItem>(
                            "SELECT codferramenta AS CodFerramenta, COALESCE(qde,0) AS Qde, COALESCE(atualizado,'N') AS Atualizado FROM fer_entradas WHERE codentrada = @Cod;",
                            new { Cod = codEntrada }, tx)).ToList();

                        foreach (var ant in antigos.Where(x => x.CodFerramenta.HasValue && string.Equals(x.Atualizado, "S", StringComparison.OrdinalIgnoreCase)))
                        {
                            await conn.ExecuteAsync(
                                "UPDATE fer_ferramentas SET estoque = COALESCE(estoque, 0) - @Qde WHERE codferramenta = @Cod;",
                                new { Qde = ant.Qde, Cod = ant.CodFerramenta.Value }, tx);
                        }

                        await conn.ExecuteAsync("DELETE FROM fer_entradas WHERE codentrada = @Cod;", new { Cod = codEntrada }, tx);
                        await conn.ExecuteAsync("DELETE FROM est_entradas WHERE codigo = @Cod AND matepouferra = 'F';", new { Cod = codEntrada }, tx);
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

        // ==================== 3. ENTREGA DE FERRAMENTA P/ FUNCIONÁRIO (CAUTELA) ====================
        public async Task<List<FerramentaEntrega>> ListarEntregasAsync(string filtroFunc = "", string filtroObra = "", DateTime? data = null, int? codProp = null, int limit = 500)
        {
            const string sql = @"
SELECT e.codferrafunc AS CodFerraFunc, e.codfunc AS CodFunc,
       COALESCE(NULLIF(e.nomefunc, ''), fn.nome, '') AS NomeFunc,
       fn.funcao AS CargoFunc, fn.dataadmissao AS AdmissaoFunc,
       e.codprop AS CodProp, COALESCE(p.propn, '') AS PropN,
       e.endobra AS EndObra, e.codcliente AS CodCliente,
       COALESCE(c.razaosocial, p.razaosocial, '') AS NomeCliente,
       e.data AS Data, e.dataentrega AS DataEntrega, e.obs AS Obs
FROM fer_entregas e
LEFT JOIN rh_funcionarios fn ON fn.codfunc = e.codfunc
LEFT JOIN com_pedidos p ON p.codigo = e.codprop
LEFT JOIN cad_clientes c ON c.codigo = e.codcliente
WHERE (@Func = '' OR COALESCE(e.nomefunc, fn.nome, '') LIKE @FuncLike)
  AND (@Obra = '' OR e.endobra LIKE @ObraLike OR COALESCE(p.propn, '') LIKE @ObraLike)
  AND (@Dt IS NULL OR e.data = @Dt)
  AND (@CodProp IS NULL OR e.codprop = @CodProp)
ORDER BY e.data DESC, e.codferrafunc DESC
LIMIT @Limit;";
            string fu = (filtroFunc ?? string.Empty).Trim();
            string ob = (filtroObra ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FerramentaEntrega>(sql, new
                {
                    Func = fu,
                    FuncLike = "%" + fu + "%",
                    Obra = ob,
                    ObraLike = "%" + ob + "%",
                    Dt = data?.Date,
                    CodProp = codProp,
                    Limit = limit
                })).ToList();
            }
        }

        public async Task<List<FerramentaEntregaItem>> ListarItensEntregaAsync(int codFerraFunc)
        {
            const string sql = @"
SELECT i.codigo AS Codigo, i.codferrafunc AS CodFerraFunc, i.codferramenta AS CodFerramenta,
       COALESCE(NULLIF(i.descricao, ''), f.descricao, '') AS Descricao,
       COALESCE(NULLIF(i.modelo, ''), f.modelo, '') AS Modelo,
       i.datalimite AS DataLimite,
       COALESCE(i.atualizado, 'N') AS Atualizado,
       COALESCE(i.entrege, 'N') AS Entrege,
       COALESCE(i.qde, 0) AS Qde,
       COALESCE(i.codfunc, e.codfunc) AS CodFunc,
       COALESCE(NULLIF(e.nomefunc, ''), fn.nome, '') AS NomeFunc,
       e.data AS DataDisp, e.endobra AS EndObra
FROM fer_entrega_itens i
LEFT JOIN fer_entregas e ON e.codferrafunc = i.codferrafunc
LEFT JOIN rh_funcionarios fn ON fn.codfunc = COALESCE(i.codfunc, e.codfunc)
LEFT JOIN fer_ferramentas f ON f.codferramenta = i.codferramenta
WHERE i.codferrafunc = @Cod
ORDER BY i.codigo;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FerramentaEntregaItem>(sql, new { Cod = codFerraFunc })).ToList();
            }
        }

        public async Task<int> SalvarEntregaAsync(FerramentaEntrega cab, List<FerramentaEntregaItem> itens, bool baixarEstoque)
        {
            if (!cab.CodFunc.HasValue || cab.CodFunc.Value <= 0)
                throw new InvalidOperationException("Selecione o Funcionário responsável.");

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (string.IsNullOrWhiteSpace(cab.NomeFunc))
                {
                    cab.NomeFunc = await conn.ExecuteScalarAsync<string>(
                        "SELECT nome FROM rh_funcionarios WHERE codfunc = @Cod;",
                        new { Cod = cab.CodFunc.Value });
                }

                if (cab.CodFerraFunc > 0)
                {
                    int jaDevolvidos = await conn.ExecuteScalarAsync<int>(
                        "SELECT COUNT(*) FROM fer_entrega_itens WHERE codferrafunc = @Cod AND UPPER(COALESCE(entrege, 'N')) IN ('S', 'P');",
                        new { Cod = cab.CodFerraFunc });
                    if (jaDevolvidos > 0)
                        throw new InvalidOperationException("Esta disponibilização já possui itens devolvidos (total ou parcial) e não pode ser alterada por aqui. Use a tela de Retorno de Ferramenta.");
                }

                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        if (cab.CodFerraFunc <= 0)
                        {
                            const string insCab = @"
INSERT INTO fer_entregas (codfunc, codprop, endobra, codcliente, data, dataentrega, obs, nomefunc)
VALUES (@CodFunc, @CodProp, @EndObra, @CodCliente, @Data, @DataEntrega, @Obs, @NomeFunc);
SELECT LAST_INSERT_ID();";
                            cab.CodFerraFunc = await conn.ExecuteScalarAsync<int>(insCab, cab, tx);
                        }
                        else
                        {
                            // Estornar itens antigos já baixados antes de recriar
                            var antigos = (await conn.QueryAsync<FerramentaEntregaItem>(
                                "SELECT codferramenta AS CodFerramenta, COALESCE(qde,0) AS Qde, COALESCE(atualizado,'N') AS Atualizado FROM fer_entrega_itens WHERE codferrafunc = @Cod;",
                                new { Cod = cab.CodFerraFunc }, tx)).ToList();

                            foreach (var ant in antigos.Where(x => x.CodFerramenta.HasValue && string.Equals(x.Atualizado, "S", StringComparison.OrdinalIgnoreCase)))
                            {
                                await conn.ExecuteAsync(
                                    "UPDATE fer_ferramentas SET estoque = COALESCE(estoque, 0) + @Qde WHERE codferramenta = @Cod;",
                                    new { Qde = ant.Qde, Cod = ant.CodFerramenta.Value }, tx);
                            }

                            const string updCab = @"
UPDATE fer_entregas SET
  codfunc=@CodFunc, codprop=@CodProp, endobra=@EndObra, codcliente=@CodCliente,
  data=@Data, dataentrega=@DataEntrega, obs=@Obs, nomefunc=@NomeFunc
WHERE codferrafunc=@CodFerraFunc;";
                            await conn.ExecuteAsync(updCab, cab, tx);
                            await conn.ExecuteAsync("DELETE FROM fer_entrega_itens WHERE codferrafunc = @Cod;", new { Cod = cab.CodFerraFunc }, tx);
                        }

                        const string insItem = @"
INSERT INTO fer_entrega_itens
  (codferrafunc, codferramenta, descricao, modelo, datalimite, atualizado, entrege, qde, codfunc)
VALUES
  (@CodFerraFunc, @CodFerramenta, @Descricao, @Modelo, @DataLimite, @Atualizado, 'N', @Qde, @CodFunc);";

                        foreach (var it in itens.Where(x => x.CodFerramenta.HasValue && x.CodFerramenta.Value > 0 && x.Qde > 0))
                        {
                            it.CodFerraFunc = cab.CodFerraFunc;
                            it.CodFunc = cab.CodFunc; // Bug corrigido do legado: SEMPRE grava codfunc!
                            it.Atualizado = baixarEstoque ? "S" : "N";
                            it.Entrege = "N";
                            await conn.ExecuteAsync(insItem, it, tx);

                            if (baixarEstoque)
                            {
                                await conn.ExecuteAsync(
                                    "UPDATE fer_ferramentas SET estoque = COALESCE(estoque, 0) - @Qde WHERE codferramenta = @Cod;",
                                    new { Qde = it.Qde, Cod = it.CodFerramenta.Value }, tx);
                            }
                        }

                        tx.Commit();
                        return cab.CodFerraFunc;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task ExcluirEntregaAsync(int codFerraFunc)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                int jaDevolvidos = await conn.ExecuteScalarAsync<int>(
                    "SELECT COUNT(*) FROM fer_entrega_itens WHERE codferrafunc = @Cod AND UPPER(COALESCE(entrege, 'N')) IN ('S', 'P');",
                    new { Cod = codFerraFunc });
                if (jaDevolvidos > 0)
                    throw new InvalidOperationException("Não é possível excluir esta disponibilização porque já existem devoluções registradas.");

                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        var antigos = (await conn.QueryAsync<FerramentaEntregaItem>(
                            "SELECT codferramenta AS CodFerramenta, COALESCE(qde,0) AS Qde, COALESCE(atualizado,'N') AS Atualizado FROM fer_entrega_itens WHERE codferrafunc = @Cod;",
                            new { Cod = codFerraFunc }, tx)).ToList();

                        foreach (var ant in antigos.Where(x => x.CodFerramenta.HasValue && string.Equals(x.Atualizado, "S", StringComparison.OrdinalIgnoreCase)))
                        {
                            await conn.ExecuteAsync(
                                "UPDATE fer_ferramentas SET estoque = COALESCE(estoque, 0) + @Qde WHERE codferramenta = @Cod;",
                                new { Qde = ant.Qde, Cod = ant.CodFerramenta.Value }, tx);
                        }

                        await conn.ExecuteAsync("DELETE FROM fer_entrega_itens WHERE codferrafunc = @Cod;", new { Cod = codFerraFunc }, tx);
                        await conn.ExecuteAsync("DELETE FROM fer_entregas WHERE codferrafunc = @Cod;", new { Cod = codFerraFunc }, tx);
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

        // ==================== 4. FERRAMENTAS EM OBRA / FUNCIONÁRIO ====================
        public async Task<List<FerramentaEntregaItem>> PesquisarPorFuncionarioAsync(
            int? codFunc,
            string statusEntrege, // "", "S", "N", "P"
            bool todasPendentes,
            DateTime? dataDe,
            DateTime? dataAte)
        {
            const string sql = @"
SELECT i.codigo AS Codigo, i.codferrafunc AS CodFerraFunc, i.codferramenta AS CodFerramenta,
       COALESCE(NULLIF(i.descricao, ''), f.descricao, '') AS Descricao,
       COALESCE(NULLIF(i.modelo, ''), f.modelo, '') AS Modelo,
       i.datalimite AS DataLimite,
       COALESCE(i.atualizado, 'N') AS Atualizado,
       COALESCE(i.entrege, 'N') AS Entrege,
       COALESCE(i.qde, 0) AS Qde,
       COALESCE(i.codfunc, e.codfunc) AS CodFunc,
       COALESCE(NULLIF(e.nomefunc, ''), fn.nome, '') AS NomeFunc,
       e.data AS DataDisp, e.endobra AS EndObra
FROM fer_entrega_itens i
INNER JOIN fer_entregas e ON e.codferrafunc = i.codferrafunc
LEFT JOIN rh_funcionarios fn ON fn.codfunc = COALESCE(i.codfunc, e.codfunc)
LEFT JOIN fer_ferramentas f ON f.codferramenta = i.codferramenta
WHERE (@TodasPend = 1 OR @CodFunc IS NULL OR COALESCE(i.codfunc, e.codfunc) = @CodFunc)
  AND (
        (@TodasPend = 1 AND UPPER(COALESCE(i.entrege, 'N')) IN ('N', 'P') AND COALESCE(i.qde, 0) > 0)
        OR (@TodasPend = 0 AND (@Status = '' OR UPPER(COALESCE(i.entrege, 'N')) = @Status))
      )
  AND (@DtDe IS NULL OR COALESCE(e.data, i.datalimite) >= @DtDe)
  AND (@DtAte IS NULL OR COALESCE(e.data, i.datalimite) <= @DtAte)
ORDER BY NomeFunc, Descricao, i.codigo
LIMIT 2000;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FerramentaEntregaItem>(sql, new
                {
                    CodFunc = codFunc,
                    Status = (statusEntrege ?? string.Empty).Trim().ToUpperInvariant(),
                    TodasPend = todasPendentes ? 1 : 0,
                    DtDe = dataDe?.Date,
                    DtAte = dataAte?.Date
                })).ToList();
            }
        }

        public async Task<List<FerramentaTotalizadorRow>> TotalizarPorFuncionarioAsync(
            int? codFunc,
            string statusEntrege,
            bool todasPendentes,
            DateTime? dataDe,
            DateTime? dataAte)
        {
            const string sql = @"
SELECT i.codferramenta AS CodFerramenta,
       COALESCE(NULLIF(i.descricao, ''), f.descricao, '') AS Descricao,
       SUM(COALESCE(i.qde, 0)) AS TotalQde
FROM fer_entrega_itens i
INNER JOIN fer_entregas e ON e.codferrafunc = i.codferrafunc
LEFT JOIN fer_ferramentas f ON f.codferramenta = i.codferramenta
WHERE (@TodasPend = 1 OR @CodFunc IS NULL OR COALESCE(i.codfunc, e.codfunc) = @CodFunc)
  AND (
        (@TodasPend = 1 AND UPPER(COALESCE(i.entrege, 'N')) IN ('N', 'P') AND COALESCE(i.qde, 0) > 0)
        OR (@TodasPend = 0 AND (@Status = '' OR UPPER(COALESCE(i.entrege, 'N')) = @Status))
      )
  AND (@DtDe IS NULL OR COALESCE(e.data, i.datalimite) >= @DtDe)
  AND (@DtAte IS NULL OR COALESCE(e.data, i.datalimite) <= @DtAte)
GROUP BY i.codferramenta, COALESCE(NULLIF(i.descricao, ''), f.descricao, '')
ORDER BY Descricao;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FerramentaTotalizadorRow>(sql, new
                {
                    CodFunc = codFunc,
                    Status = (statusEntrege ?? string.Empty).Trim().ToUpperInvariant(),
                    TodasPend = todasPendentes ? 1 : 0,
                    DtDe = dataDe?.Date,
                    DtAte = dataAte?.Date
                })).ToList();
            }
        }

        // ==================== 5. RETORNO DE FERRAMENTA ====================
        public async Task<int> RetornoTotalAsync(int codFerraFunc, DateTime dataEntrega)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        var pendentes = (await conn.QueryAsync<FerramentaEntregaItem>(@"
SELECT codigo AS Codigo, codferramenta AS CodFerramenta, COALESCE(qde,0) AS Qde,
       COALESCE(atualizado,'N') AS Atualizado, COALESCE(entrege,'N') AS Entrege
FROM fer_entrega_itens
WHERE codferrafunc = @Cod AND UPPER(COALESCE(entrege,'N')) <> 'S' AND COALESCE(qde, 0) > 0;",
                            new { Cod = codFerraFunc }, tx)).ToList();

                        int retornados = 0;
                        foreach (var it in pendentes)
                        {
                            if (it.CodFerramenta.HasValue && string.Equals(it.Atualizado, "S", StringComparison.OrdinalIgnoreCase))
                            {
                                await conn.ExecuteAsync(
                                    "UPDATE fer_ferramentas SET estoque = COALESCE(estoque, 0) + @Qde WHERE codferramenta = @Cod;",
                                    new { Qde = it.Qde, Cod = it.CodFerramenta.Value }, tx);
                            }
                            await conn.ExecuteAsync(
                                "UPDATE fer_entrega_itens SET qde = 0, datalimite = @Dt, entrege = 'S' WHERE codigo = @Id;",
                                new { Dt = dataEntrega.Date, Id = it.Codigo }, tx);
                            retornados++;
                        }

                        if (retornados > 0)
                        {
                            await conn.ExecuteAsync(
                                "UPDATE fer_entregas SET dataentrega = @Dt WHERE codferrafunc = @Cod;",
                                new { Dt = dataEntrega.Date, Cod = codFerraFunc }, tx);
                        }

                        tx.Commit();
                        return retornados;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task RetornoParcialAsync(int codItem, DateTime dataEntrega, decimal qdeDevolvida)
        {
            if (qdeDevolvida <= 0)
                throw new InvalidOperationException("A quantidade a devolver deve ser maior que zero.");

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        var it = await conn.QueryFirstOrDefaultAsync<FerramentaEntregaItem>(
                            "SELECT codigo AS Codigo, codferrafunc AS CodFerraFunc, codferramenta AS CodFerramenta, COALESCE(qde,0) AS Qde, COALESCE(atualizado,'N') AS Atualizado, COALESCE(entrege,'N') AS Entrege FROM fer_entrega_itens WHERE codigo = @Id;",
                            new { Id = codItem }, tx);
                        if (it == null) throw new InvalidOperationException("Item não encontrado.");
                        if (string.Equals(it.Entrege, "S", StringComparison.OrdinalIgnoreCase) || it.Qde <= 0)
                            throw new InvalidOperationException("Este item já foi totalmente devolvido.");
                        if (qdeDevolvida > it.Qde)
                            throw new InvalidOperationException($"Quantidade a devolver ({qdeDevolvida:N2}) excede o saldo em poder do funcionário ({it.Qde:N2}).");

                        decimal novoSaldo = it.Qde - qdeDevolvida;
                        string novoStatus = novoSaldo <= 0 ? "S" : "P"; // Bug corrigido: quando zera saldo vira 'S'!

                        if (it.CodFerramenta.HasValue && string.Equals(it.Atualizado, "S", StringComparison.OrdinalIgnoreCase))
                        {
                            await conn.ExecuteAsync(
                                "UPDATE fer_ferramentas SET estoque = COALESCE(estoque, 0) + @Qde WHERE codferramenta = @Cod;",
                                new { Qde = qdeDevolvida, Cod = it.CodFerramenta.Value }, tx);
                        }

                        await conn.ExecuteAsync(
                            "UPDATE fer_entrega_itens SET qde = @Saldo, datalimite = @Dt, entrege = @St WHERE codigo = @Id;",
                            new { Saldo = novoSaldo, Dt = dataEntrega.Date, St = novoStatus, Id = it.Codigo }, tx);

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

        // ==================== 6. PERDA DE FERRAMENTAS ====================
        public async Task<List<FerramentaPerda>> ListarPerdasAsync(string filtroFunc = "", string filtroObra = "", int limit = 500)
        {
            const string sql = @"
SELECT p.codferrafunc AS CodFerraFunc, p.codfunc AS CodFunc,
       COALESCE(NULLIF(p.nomefunc, ''), fn.nome, '') AS NomeFunc,
       p.codprop AS CodProp, p.endobra AS EndObra, p.codcliente AS CodCliente,
       p.dataperda AS DataPerda, p.obs AS Obs
FROM fer_perdas p
LEFT JOIN rh_funcionarios fn ON fn.codfunc = p.codfunc
WHERE (@Func = '' OR COALESCE(p.nomefunc, fn.nome, '') LIKE @FuncLike)
  AND (@Obra = '' OR p.endobra LIKE @ObraLike)
ORDER BY p.dataperda DESC, p.codferrafunc DESC
LIMIT @Limit;";
            string fu = (filtroFunc ?? string.Empty).Trim();
            string ob = (filtroObra ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FerramentaPerda>(sql, new
                {
                    Func = fu,
                    FuncLike = "%" + fu + "%",
                    Obra = ob,
                    ObraLike = "%" + ob + "%",
                    Limit = limit
                })).ToList();
            }
        }

        public async Task<List<FerramentaPerdaItem>> ListarItensPerdaAsync(int codFerraPerda)
        {
            const string sql = @"
SELECT i.codigo AS Codigo, i.codferraperda AS CodFerraPerda, i.codferramenta AS CodFerramenta,
       COALESCE(NULLIF(i.descricao, ''), f.descricao, '') AS Descricao,
       COALESCE(NULLIF(i.modelo, ''), f.modelo, '') AS Modelo,
       i.dataperda AS DataPerda, COALESCE(i.atualizado, 'N') AS Atualizado,
       i.obs AS Obs, COALESCE(i.qde, 0) AS Qde
FROM fer_perda_itens i
LEFT JOIN fer_ferramentas f ON f.codferramenta = i.codferramenta
WHERE i.codferraperda = @Cod
ORDER BY i.codigo;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FerramentaPerdaItem>(sql, new { Cod = codFerraPerda })).ToList();
            }
        }

        public async Task<int> SalvarPerdaAsync(FerramentaPerda cab, List<FerramentaPerdaItem> itens, bool baixarEstoqueAlmoxarifado)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (cab.CodFunc.HasValue && string.IsNullOrWhiteSpace(cab.NomeFunc))
                {
                    cab.NomeFunc = await conn.ExecuteScalarAsync<string>(
                        "SELECT nome FROM rh_funcionarios WHERE codfunc = @Cod;",
                        new { Cod = cab.CodFunc.Value });
                }

                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        if (cab.CodFerraFunc <= 0)
                        {
                            const string insCab = @"
INSERT INTO fer_perdas (codfunc, codprop, endobra, codcliente, dataperda, obs, nomefunc)
VALUES (@CodFunc, @CodProp, @EndObra, @CodCliente, @DataPerda, @Obs, @NomeFunc);
SELECT LAST_INSERT_ID();";
                            cab.CodFerraFunc = await conn.ExecuteScalarAsync<int>(insCab, cab, tx);
                        }
                        else
                        {
                            var antigos = (await conn.QueryAsync<FerramentaPerdaItem>(
                                "SELECT codferramenta AS CodFerramenta, COALESCE(qde,0) AS Qde, COALESCE(atualizado,'N') AS Atualizado FROM fer_perda_itens WHERE codferraperda = @Cod;",
                                new { Cod = cab.CodFerraFunc }, tx)).ToList();

                            foreach (var ant in antigos.Where(x => x.CodFerramenta.HasValue && string.Equals(x.Atualizado, "S", StringComparison.OrdinalIgnoreCase)))
                            {
                                await conn.ExecuteAsync(
                                    "UPDATE fer_ferramentas SET estoque = COALESCE(estoque, 0) + @Qde WHERE codferramenta = @Cod;",
                                    new { Qde = ant.Qde, Cod = ant.CodFerramenta.Value }, tx);
                            }

                            const string updCab = @"
UPDATE fer_perdas SET
  codfunc=@CodFunc, codprop=@CodProp, endobra=@EndObra, codcliente=@CodCliente,
  dataperda=@DataPerda, obs=@Obs, nomefunc=@NomeFunc
WHERE codferrafunc=@CodFerraFunc;";
                            await conn.ExecuteAsync(updCab, cab, tx);
                            await conn.ExecuteAsync("DELETE FROM fer_perda_itens WHERE codferraperda = @Cod;", new { Cod = cab.CodFerraFunc }, tx);
                        }

                        const string insItem = @"
INSERT INTO fer_perda_itens
  (codferraperda, codferramenta, descricao, modelo, dataperda, atualizado, obs, qde)
VALUES
  (@CodFerraPerda, @CodFerramenta, @Descricao, @Modelo, @DataPerda, @Atualizado, @Obs, @Qde);";

                        foreach (var it in itens.Where(x => x.CodFerramenta.HasValue && x.CodFerramenta.Value > 0 && x.Qde > 0))
                        {
                            it.CodFerraPerda = cab.CodFerraFunc;
                            it.DataPerda = it.DataPerda ?? cab.DataPerda;
                            it.Atualizado = baixarEstoqueAlmoxarifado ? "S" : "N";
                            await conn.ExecuteAsync(insItem, it, tx);

                            if (baixarEstoqueAlmoxarifado)
                            {
                                await conn.ExecuteAsync(@"
UPDATE fer_ferramentas
SET estoque = COALESCE(estoque, 0) - @Qde,
    dataestragou = COALESCE(@Dt, dataestragou)
WHERE codferramenta = @Cod;",
                                    new { Qde = it.Qde, Dt = it.DataPerda ?? cab.DataPerda, Cod = it.CodFerramenta.Value }, tx);
                            }
                            else
                            {
                                await conn.ExecuteAsync(
                                    "UPDATE fer_ferramentas SET dataestragou = COALESCE(@Dt, dataestragou) WHERE codferramenta = @Cod;",
                                    new { Dt = it.DataPerda ?? cab.DataPerda, Cod = it.CodFerramenta.Value }, tx);
                            }
                        }

                        tx.Commit();
                        return cab.CodFerraFunc;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task ExcluirPerdaAsync(int codFerraPerda)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        var antigos = (await conn.QueryAsync<FerramentaPerdaItem>(
                            "SELECT codferramenta AS CodFerramenta, COALESCE(qde,0) AS Qde, COALESCE(atualizado,'N') AS Atualizado FROM fer_perda_itens WHERE codferraperda = @Cod;",
                            new { Cod = codFerraPerda }, tx)).ToList();

                        foreach (var ant in antigos.Where(x => x.CodFerramenta.HasValue && string.Equals(x.Atualizado, "S", StringComparison.OrdinalIgnoreCase)))
                        {
                            await conn.ExecuteAsync(
                                "UPDATE fer_ferramentas SET estoque = COALESCE(estoque, 0) + @Qde WHERE codferramenta = @Cod;",
                                new { Qde = ant.Qde, Cod = ant.CodFerramenta.Value }, tx);
                        }

                        await conn.ExecuteAsync("DELETE FROM fer_perda_itens WHERE codferraperda = @Cod;", new { Cod = codFerraPerda }, tx);
                        await conn.ExecuteAsync("DELETE FROM fer_perdas WHERE codferrafunc = @Cod;", new { Cod = codFerraPerda }, tx);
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
    }
}
