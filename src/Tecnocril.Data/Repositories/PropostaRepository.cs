using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class PropostaRepository
    {
        private readonly DbConnectionFactory _factory;

        public PropostaRepository(DbConnectionFactory factory) => _factory = factory;

        private const string SelectPropostaCols = @"
codigo AS Codigo, data AS Data, propn AS PropN, vendedor AS Vendedor, obra AS Obra,
razaosocial AS RazaoSocial, endereco AS Endereco, cgc AS Cgc, insc AS Insc, cep AS Cep,
telefone AS Telefone, contato AS Contato, outros AS Outros, tipoped AS TipoPed,
COALESCE(valorbruto, 0) AS ValorBruto, nfnumero AS NfNumero, codcliente AS CodCliente,
fechado AS Fechado, engenheiro AS Engenheiro, telenge AS TelEnge, celular AS Celular,
inicioobra AS InicioObra, obsservico AS ObsServico, emissor AS Emissor,
COALESCE(valorliquido, 0) AS ValorLiquido, pedidon AS PedidoN,
COALESCE(saloficial, 0) AS SalOficial, outrosped AS OutrosPed,
COALESCE(consfinal, 0) AS ConsFinal, codvendedor AS CodVendedor,
obsprop1 AS ObsProp1, obsprop2 AS ObsProp2, obsprop3 AS ObsProp3,
email AS Email, copiaemail AS CopiaEmail, titulo AS Titulo, texto AS Texto, anexos AS Anexos,
obsprop5 AS ObsProp5, obsprop6 AS ObsProp6, obsprop7 AS ObsProp7,
tratamento AS Tratamento, apilido AS Apilido, posidep AS PosiDep,
COALESCE(origem_arquivo, 0) AS OrigemArquivo";

        public async Task<List<Proposta>> ListarAsync(
            string filtroPropN = "",
            string filtroObra = "",
            string filtroRazao = "",
            DateTime? dataDe = null,
            DateTime? dataAte = null,
            string filtroStatus = "TODAS",
            bool incluirArquivo = false,
            int limit = 500)
        {
            var sql = $@"
SELECT {SelectPropostaCols}
FROM com_propostas
WHERE COALESCE(consfinal, 0) = 0
  AND (@IncluirArquivo = 1 OR COALESCE(origem_arquivo, 0) = 0)
  AND (@PropN = '' OR propn LIKE @PropNLike)
  AND (@Obra = '' OR obra LIKE @ObraLike)
  AND (@Razao = '' OR razaosocial LIKE @RazaoLike)
  AND (@DataDe IS NULL OR data >= @DataDe)
  AND (@DataAte IS NULL OR data <= @DataAte)
  AND (
      @Status = 'TODAS'
      OR (@Status = 'NAO_APROVADAS' AND (fechado IS NULL OR fechado = '' OR UPPER(fechado) = 'NA'))
      OR (@Status = 'APROVADAS' AND UPPER(COALESCE(fechado, '')) IN ('AC', 'AS'))
  )
ORDER BY codigo DESC
LIMIT @Limit;";

            string pn = (filtroPropN ?? string.Empty).Trim();
            string ob = (filtroObra ?? string.Empty).Trim();
            string rz = (filtroRazao ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var rows = await conn.QueryAsync<Proposta>(sql, new
                {
                    IncluirArquivo = incluirArquivo ? 1 : 0,
                    PropN = pn, PropNLike = "%" + pn + "%",
                    Obra = ob, ObraLike = "%" + ob + "%",
                    Razao = rz, RazaoLike = "%" + rz + "%",
                    DataDe = dataDe?.Date,
                    DataAte = dataAte?.Date,
                    Status = filtroStatus ?? "TODAS",
                    Limit = limit
                });
                return rows.ToList();
            }
        }

        public async Task<Proposta> ObterPorIdAsync(int codigo)
        {
            string sql = $"SELECT {SelectPropostaCols} FROM com_propostas WHERE codigo = @Id LIMIT 1;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.QueryFirstOrDefaultAsync<Proposta>(sql, new { Id = codigo });
            }
        }

        public async Task<bool> ExistePropNAsync(string propN, int ignorarCodigo = 0)
        {
            const string sql = "SELECT COUNT(1) FROM com_propostas WHERE propn = @PropN AND codigo <> @Ignorar;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.ExecuteScalarAsync<int>(sql, new { PropN = (propN ?? string.Empty).Trim(), Ignorar = ignorarCodigo }) > 0;
            }
        }

        public async Task<bool> ExisteOrdemServicoAsync(string propN)
        {
            if (string.IsNullOrWhiteSpace(propN)) return false;
            const string sql = "SELECT COUNT(1) FROM com_pedidos WHERE propn = @PropN;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.ExecuteScalarAsync<int>(sql, new { PropN = propN.Trim() }) > 0;
            }
        }

        public async Task<int> SalvarAsync(Proposta p, IEnumerable<PropostaItem> itens)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    if (p.Codigo <= 0)
                    {
                        const string sqlIns = @"
INSERT INTO com_propostas
  (data, propn, vendedor, obra, razaosocial, endereco, cgc, insc, cep, telefone, contato, outros,
   valorbruto, codcliente, fechado, emissor, valorliquido, saloficial, outrosped, consfinal, codvendedor,
   obsprop1, obsprop2, obsprop3, email, copiaemail, titulo, texto, anexos,
   obsprop5, obsprop6, obsprop7, tratamento, origem_arquivo)
VALUES
  (@Data, @PropN, @Vendedor, @Obra, @RazaoSocial, @Endereco, @Cgc, @Insc, @Cep, @Telefone, @Contato, @Outros,
   @ValorBruto, @CodCliente, @Fechado, @Emissor, @ValorLiquido, @SalOficial, @OutrosPed, 0, @CodVendedor,
   @ObsProp1, @ObsProp2, @ObsProp3, @Email, @CopiaEmail, @Titulo, @Texto, @Anexos,
   @ObsProp5, @ObsProp6, @ObsProp7, @Tratamento, 0);
SELECT LAST_INSERT_ID();";
                        p.Codigo = await conn.ExecuteScalarAsync<int>(sqlIns, p, tx);
                    }
                    else
                    {
                        const string sqlUpd = @"
UPDATE com_propostas SET
  data=@Data, propn=@PropN, vendedor=@Vendedor, obra=@Obra, razaosocial=@RazaoSocial, endereco=@Endereco,
  cgc=@Cgc, insc=@Insc, cep=@Cep, telefone=@Telefone, contato=@Contato, outros=@Outros,
  valorbruto=@ValorBruto, codcliente=@CodCliente, fechado=@Fechado, emissor=@Emissor,
  valorliquido=@ValorLiquido, saloficial=@SalOficial, outrosped=@OutrosPed, codvendedor=@CodVendedor,
  obsprop1=@ObsProp1, obsprop2=@ObsProp2, obsprop3=@ObsProp3, email=@Email, copiaemail=@CopiaEmail,
  titulo=@Titulo, texto=@Texto, anexos=@Anexos, obsprop5=@ObsProp5, obsprop6=@ObsProp6,
  obsprop7=@ObsProp7, tratamento=@Tratamento
WHERE codigo=@Codigo;";
                        await conn.ExecuteAsync(sqlUpd, p, tx);
                    }

                    if (itens != null)
                    {
                        await conn.ExecuteAsync("DELETE FROM com_proposta_itens WHERE codproposta = @Cod;", new { Cod = p.Codigo }, tx);
                        const string sqlItem = @"
INSERT INTO com_proposta_itens
  (codproposta, codcor, material, metros, cor, cartela, preco, kgrm2, totalprod, totalkilos, valorunikilo, codprod, unid, unidpedido, origem_arquivo)
VALUES
  (@CodProposta, @CodCor, @Material, @Metros, @Cor, @Cartela, @Preco, @KgrM2, @TotalProd, @TotalKilos, @ValorUniKilo, @CodProd, @Unid, @UnidPedido, 0);";
                        foreach (var item in itens)
                        {
                            item.CodProposta = p.Codigo;
                            item.Recalcular();
                            await conn.ExecuteAsync(sqlItem, item, tx);
                        }
                    }

                    tx.Commit();
                    return p.Codigo;
                }
            }
        }

        public async Task ExcluirAsync(int codProposta)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    await conn.ExecuteAsync("DELETE FROM com_proposta_itens WHERE codproposta = @Id;", new { Id = codProposta }, tx);
                    await conn.ExecuteAsync("DELETE FROM com_proposta_fotos WHERE codproposta = @Id;", new { Id = codProposta }, tx);
                    await conn.ExecuteAsync("DELETE FROM com_propostas WHERE codigo = @Id;", new { Id = codProposta }, tx);
                    tx.Commit();
                }
            }
        }

        public async Task<List<PropostaItem>> ListarItensAsync(int codProposta)
        {
            const string sql = @"
SELECT codigomat AS CodigoMat, COALESCE(codproposta, 0) AS CodProposta, codcor AS CodCor,
       material AS Material, COALESCE(metros, 0) AS Metros, cor AS Cor, cartela AS Cartela,
       COALESCE(preco, 0) AS Preco, COALESCE(kgrm2, 0) AS KgrM2, COALESCE(totalprod, 0) AS TotalProd,
       COALESCE(totalkilos, 0) AS TotalKilos, COALESCE(valorunikilo, 0) AS ValorUniKilo,
       codprod AS CodProd, unid AS Unid, unidpedido AS UnidPedido,
       COALESCE(origem_arquivo, 0) AS OrigemArquivo
FROM com_proposta_itens
WHERE codproposta = @Cod
ORDER BY codigomat;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var rows = (await conn.QueryAsync<PropostaItem>(sql, new { Cod = codProposta })).ToList();
                foreach (var r in rows) r.Recalcular();
                return rows;
            }
        }

        // --- Fotos Tecnicas ---
        public async Task<List<PropostaFoto>> ListarFotosAsync(int codProposta)
        {
            const string sql = @"
SELECT codigo AS Codigo, COALESCE(codproposta, 0) AS CodProposta,
       imagem AS Imagem, imagemole AS ImagemOle, obs AS Obs
FROM com_proposta_fotos
WHERE codproposta = @Cod
ORDER BY codigo;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<PropostaFoto>(sql, new { Cod = codProposta })).ToList();
            }
        }

        public async Task<int> SalvarFotoAsync(PropostaFoto foto)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (foto.Codigo <= 0)
                {
                    const string sql = @"
INSERT INTO com_proposta_fotos (codproposta, imagem, imagemole, obs)
VALUES (@CodProposta, @Imagem, @ImagemOle, @Obs);
SELECT LAST_INSERT_ID();";
                    return await conn.ExecuteScalarAsync<int>(sql, foto);
                }
                await conn.ExecuteAsync("UPDATE com_proposta_fotos SET obs = @Obs, imagem = @Imagem, imagemole = @ImagemOle WHERE codigo = @Codigo;", foto);
                return foto.Codigo;
            }
        }

        public async Task ExcluirFotoAsync(int codigoFoto)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM com_proposta_fotos WHERE codigo = @Id;", new { Id = codigoFoto });
            }
        }

        // --- Observacoes Padrao (com_proposta_obs_padrao / ObsProposta) ---
        public async Task<List<PropostaObsPadrao>> ListarObsPadraoAsync()
        {
            const string sql = @"
SELECT codigo AS Codigo, item1 AS Item1, item2 AS Item2, item4 AS Item4,
       item5 AS Item5, item6 AS Item6, item7 AS Item7
FROM com_proposta_obs_padrao
ORDER BY codigo;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<PropostaObsPadrao>(sql)).ToList();
            }
        }

        public async Task<int> SalvarObsPadraoAsync(PropostaObsPadrao obs)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (obs.Codigo <= 0)
                {
                    const string sql = @"
INSERT INTO com_proposta_obs_padrao (item1, item2, item4, item5, item6, item7)
VALUES (@Item1, @Item2, @Item4, @Item5, @Item6, @Item7);
SELECT LAST_INSERT_ID();";
                    return await conn.ExecuteScalarAsync<int>(sql, obs);
                }
                const string sqlUpd = @"
UPDATE com_proposta_obs_padrao SET
  item1=@Item1, item2=@Item2, item4=@Item4, item5=@Item5, item6=@Item6, item7=@Item7
WHERE codigo=@Codigo;";
                await conn.ExecuteAsync(sqlUpd, obs);
                return obs.Codigo;
            }
        }

        public async Task ExcluirObsPadraoAsync(int codigo)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM com_proposta_obs_padrao WHERE codigo = @Id;", new { Id = codigo });
            }
        }
    }
}
