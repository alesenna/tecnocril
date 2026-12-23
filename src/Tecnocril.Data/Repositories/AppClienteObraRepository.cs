using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using MySqlConnector;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class AppClienteObraRepository
    {
        private readonly DbConnectionFactory _factory;

        public AppClienteObraRepository(DbConnectionFactory factory) => _factory = factory;

        private sealed class ProdFormulaSqlRow
        {
            public int CodProd { get; set; }
            public string Material { get; set; }
            public string Cor { get; set; }
            public string Cartela { get; set; }
            public string Faixa { get; set; }
            public decimal Preco { get; set; }
            public decimal KgrM2 { get; set; }
            public decimal DiaHomem { get; set; }
            public int? CodFormulacao { get; set; }
        }

        private sealed class FormulacaoCabSqlRow
        {
            public int CodFormulacao { get; set; }
            public string DescricaoProduto { get; set; }
            public decimal Traco { get; set; }
            public decimal ValorCustoProd { get; set; }
        }

        private sealed class FormulacaoMpSqlRow
        {
            public int CodMateriaPrima { get; set; }
            public string NomeMateriaP { get; set; }
            public string Unidade { get; set; }
            public decimal Quantidade { get; set; }
            public decimal PrecoUnit { get; set; }
            public decimal Estoque { get; set; }
        }

        public async Task GarantirTabelasAsync()
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync(@"
CREATE TABLE IF NOT EXISTS app_clientes_externos (
    codigo INT NOT NULL AUTO_INCREMENT,
    nome VARCHAR(150) NOT NULL,
    email VARCHAR(150) NOT NULL,
    telefone VARCHAR(30) NULL,
    cpf_cnpj VARCHAR(25) NULL,
    cidade VARCHAR(100) NULL,
    uf VARCHAR(2) NULL,
    senha_hash VARCHAR(255) NOT NULL,
    cod_cliente_erp INT NULL,
    ativo TINYINT(1) NOT NULL DEFAULT 1,
    criado_em DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (codigo),
    UNIQUE KEY uq_app_cli_email (email)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS app_cliente_obras (
    codigo INT NOT NULL AUTO_INCREMENT,
    cod_cliente_app INT NOT NULL,
    titulo_obra VARCHAR(150) NOT NULL,
    tipo_imovel VARCHAR(40) NOT NULL DEFAULT 'Residencial',
    cep VARCHAR(15) NULL,
    endereco VARCHAR(220) NULL,
    cidade VARCHAR(100) NULL,
    uf VARCHAR(2) NULL,
    obs TEXT NULL,
    status VARCHAR(25) NOT NULL DEFAULT 'RASCUNHO',
    total_m2 DECIMAL(15,4) NOT NULL DEFAULT 0,
    cod_proposta_gerada INT NULL,
    propn_gerada VARCHAR(30) NULL,
    valor_orcado_venda DECIMAL(15,2) NOT NULL DEFAULT 0,
    custo_estimado_mp DECIMAL(15,2) NOT NULL DEFAULT 0,
    enviada_em DATETIME NULL,
    atualizado_em DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (codigo),
    KEY idx_app_cli_obra_cli (cod_cliente_app),
    KEY idx_app_cli_obra_status (status)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS app_cliente_obra_itens (
    codigo INT NOT NULL AUTO_INCREMENT,
    cod_obra_app INT NOT NULL,
    codproduto INT NULL,
    nomeproduto VARCHAR(150) NOT NULL DEFAULT '',
    cor VARCHAR(100) NOT NULL DEFAULT '',
    faixa VARCHAR(2) NOT NULL DEFAULT 'N',
    local VARCHAR(120) NOT NULL DEFAULT '',
    comp DECIMAL(15,4) NOT NULL DEFAULT 0,
    altura DECIMAL(15,4) NOT NULL DEFAULT 0,
    x DECIMAL(15,4) NOT NULL DEFAULT 1,
    totalm2 DECIMAL(15,4) NOT NULL DEFAULT 0,
    obs VARCHAR(255) NULL,
    PRIMARY KEY (codigo),
    KEY idx_app_cli_it_obra (cod_obra_app)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;");
            }
        }

        public async Task<List<AppClienteObraRow>> ListarSolicitacoesAsync(string status = "TODAS", string filtro = "")
        {
            await GarantirTabelasAsync();
            string st = (status ?? "TODAS").Trim().ToUpperInvariant();
            string f = (filtro ?? string.Empty).Trim();
            const string sql = @"
SELECT o.codigo AS Codigo, o.cod_cliente_app AS CodClienteApp,
       c.nome AS ClienteNome, c.email AS ClienteEmail,
       COALESCE(c.telefone, '') AS ClienteTelefone, COALESCE(c.cpf_cnpj, '') AS ClienteCpfCnpj,
       c.cod_cliente_erp AS CodClienteErp,
       o.titulo_obra AS TituloObra, o.tipo_imovel AS TipoImovel,
       COALESCE(o.cep, '') AS Cep, COALESCE(o.endereco, '') AS Endereco,
       COALESCE(o.cidade, '') AS Cidade, COALESCE(o.uf, '') AS Uf,
       COALESCE(o.obs, '') AS Obs, UPPER(COALESCE(o.status, 'RASCUNHO')) AS Status,
       COALESCE(o.total_m2, 0) AS TotalM2,
       CAST((SELECT COUNT(*) FROM app_cliente_obra_itens i WHERE i.cod_obra_app = o.codigo) AS SIGNED) AS QtdeLancamentos,
       o.cod_proposta_gerada AS CodPropostaGerada, COALESCE(o.propn_gerada, '') AS PropNGerada,
       COALESCE(o.valor_orcado_venda, 0) AS ValorOrcadoVenda,
       COALESCE(o.custo_estimado_mp, 0) AS CustoEstimadoMp,
       o.enviada_em AS EnviadaEm, o.atualizado_em AS AtualizadoEm
FROM app_cliente_obras o
INNER JOIN app_clientes_externos c ON c.codigo = o.cod_cliente_app
WHERE (@St = 'TODAS' OR UPPER(o.status) = @St)
  AND (@F = '' OR o.titulo_obra LIKE @FL OR c.nome LIKE @FL OR c.email LIKE @FL OR o.cidade LIKE @FL OR CAST(o.codigo AS CHAR) = @F)
ORDER BY CASE UPPER(o.status) WHEN 'ENVIADA' THEN 0 WHEN 'ORCADA' THEN 1 WHEN 'RASCUNHO' THEN 2 ELSE 3 END,
         o.enviada_em DESC, o.atualizado_em DESC;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<AppClienteObraRow>(sql, new { St = st, F = f, FL = "%" + f + "%" })).ToList();
            }
        }

        /// <summary>
        /// Abre a medição do cliente e calcula o custo real da obra explodindo Produto (cad_produtos)
        /// e Formulação (prod_formulacoes -> prod_formulacao_itens -> prod_materias_primas).
        /// </summary>
        public async Task<AppCalculoObraResult> CalcularCustoPorFormulacaoAsync(
            int codObraApp,
            decimal diariaMaoObra = 180m,
            decimal encargosPct = 70m,
            decimal despesasExtrasPct = 10m,
            decimal margemAlvoPct = 35m)
        {
            await GarantirTabelasAsync();
            var res = new AppCalculoObraResult();

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var todas = await ListarSolicitacoesAsync("TODAS", codObraApp.ToString());
                res.Obra = todas.FirstOrDefault(x => x.Codigo == codObraApp);
                if (res.Obra == null) return null;

                res.ItensMedidos = (await conn.QueryAsync<AppClienteObraItemRow>(@"
SELECT codigo AS Codigo, cod_obra_app AS CodObraApp, codproduto AS CodProduto,
       COALESCE(nomeproduto, '') AS NomeProduto, COALESCE(cor, '') AS Cor,
       COALESCE(NULLIF(TRIM(faixa), ''), 'N') AS Faixa, COALESCE(local, '') AS Local,
       COALESCE(comp, 0) AS Comp, COALESCE(altura, 0) AS Altura, COALESCE(x, 1) AS X,
       COALESCE(totalm2, 0) AS TotalM2, COALESCE(obs, '') AS Obs
FROM app_cliente_obra_itens
WHERE cod_obra_app = @Id
ORDER BY codigo;", new { Id = codObraApp })).ToList();

                var mpMap = new Dictionary<int, AppCustoMateriaPrimaRow>();

                foreach (var grp in res.ItensMedidos.GroupBy(i => i.CodProduto ?? 0))
                {
                    int codProd = grp.Key;
                    decimal m2 = Math.Round(grp.Sum(x => x.TotalM2), 4);
                    var first = grp.First();

                    ProdFormulaSqlRow cad = null;
                    if (codProd > 0)
                    {
                        cad = await conn.QueryFirstOrDefaultAsync<ProdFormulaSqlRow>(@"
SELECT codigomat AS CodProd, COALESCE(material,'') AS Material, COALESCE(cor,'') AS Cor,
       COALESCE(cartela,'') AS Cartela, COALESCE(NULLIF(TRIM(faixa),''),'N') AS Faixa,
       COALESCE(preco,0) AS Preco, COALESCE(kgrm2,0) AS KgrM2, COALESCE(diahomem,0) AS DiaHomem,
       codformulacao AS CodFormulacao
FROM cad_produtos WHERE codigomat = @Id LIMIT 1;", new { Id = codProd });
                    }

                    decimal kgrM2 = cad != null && cad.KgrM2 > 0 ? cad.KgrM2 : 0m;
                    decimal kgNec = Math.Round(m2 * kgrM2, 2);
                    decimal precoVenda = cad?.Preco ?? 0m;
                    decimal diaHomemProd = cad?.DiaHomem ?? 0m;
                    decimal diasHomem = diaHomemProd > 0 ? Math.Round(m2 / diaHomemProd, 2) : 0m;

                    int? codForm = cad?.CodFormulacao;
                    FormulacaoCabSqlRow formCab = null;
                    if (codForm.HasValue && codForm.Value > 0)
                    {
                        formCab = await conn.QueryFirstOrDefaultAsync<FormulacaoCabSqlRow>(@"
SELECT codformulacao AS CodFormulacao, COALESCE(descricaoproduto,'') AS DescricaoProduto,
       COALESCE(traco,0) AS Traco, COALESCE(valorcustoprod,0) AS ValorCustoProd
FROM prod_formulacoes WHERE codformulacao = @Id LIMIT 1;", new { Id = codForm.Value });
                    }
                    if (formCab == null && codProd > 0)
                    {
                        formCab = await conn.QueryFirstOrDefaultAsync<FormulacaoCabSqlRow>(@"
SELECT codformulacao AS CodFormulacao, COALESCE(descricaoproduto,'') AS DescricaoProduto,
       COALESCE(traco,0) AS Traco, COALESCE(valorcustoprod,0) AS ValorCustoProd
FROM prod_formulacoes WHERE codproduto = @Id ORDER BY codformulacao DESC LIMIT 1;", new { Id = codProd });
                    }

                    decimal custoTotalMpProd = 0m;
                    decimal custoKg = 0m;
                    if (formCab != null && kgNec > 0)
                    {
                        var mpItens = (await conn.QueryAsync<FormulacaoMpSqlRow>(@"
SELECT i.codmateriaprima AS CodMateriaPrima,
       COALESCE(NULLIF(mp.descricao,''), i.nomemateriap, '') AS NomeMateriaP,
       COALESCE(NULLIF(mp.unidade,''), i.unidade, 'KG') AS Unidade,
       COALESCE(i.quantidade, 0) AS Quantidade,
       COALESCE(NULLIF(mp.valortotalproduto, 0), mp.preco, 0) AS PrecoUnit,
       COALESCE(mp.estoque, 0) AS Estoque
FROM prod_formulacao_itens i
LEFT JOIN prod_materias_primas mp ON mp.codmateriaprima = i.codmateriaprima
WHERE i.codformulacao = @Id
ORDER BY i.codprodform;", new { Id = formCab.CodFormulacao })).ToList();

                        if (mpItens.Count > 0 && formCab.Traco > 0)
                        {
                            foreach (var mp in mpItens)
                            {
                                decimal qtdMp = Math.Round((mp.Quantidade * kgNec) / formCab.Traco, 4, MidpointRounding.AwayFromZero);
                                decimal custoItem = Math.Round(qtdMp * mp.PrecoUnit, 2, MidpointRounding.AwayFromZero);
                                custoTotalMpProd += custoItem;

                                if (!mpMap.TryGetValue(mp.CodMateriaPrima, out var agg))
                                {
                                    agg = new AppCustoMateriaPrimaRow
                                    {
                                        CodMateriaPrima = mp.CodMateriaPrima,
                                        NomeMateriaPrima = mp.NomeMateriaP,
                                        Unidade = mp.Unidade,
                                        CustoUnitario = mp.PrecoUnit,
                                        EstoqueAtual = mp.Estoque
                                    };
                                    mpMap[mp.CodMateriaPrima] = agg;
                                }
                                agg.QtdeNecessaria = Math.Round(agg.QtdeNecessaria + qtdMp, 4);
                                agg.CustoTotal = Math.Round(agg.CustoTotal + custoItem, 2);
                            }
                        }

                        if (custoTotalMpProd <= 0 && formCab.ValorCustoProd > 0)
                        {
                            custoTotalMpProd = Math.Round(kgNec * formCab.ValorCustoProd, 2);
                        }
                        custoKg = kgNec > 0 ? Math.Round(custoTotalMpProd / kgNec, 2) : formCab.ValorCustoProd;
                    }

                    res.ProdutosCusto.Add(new AppCustoProdutoRow
                    {
                        CodProduto = codProd,
                        Material = cad != null && !string.IsNullOrWhiteSpace(cad.Material) ? cad.Material : first.NomeProduto,
                        Cor = !string.IsNullOrWhiteSpace(first.Cor) ? first.Cor : (cad?.Cor ?? string.Empty),
                        Faixa = cad?.Faixa ?? first.Faixa,
                        TotalM2 = m2,
                        KgrM2 = kgrM2,
                        KgNecessarios = kgNec,
                        CodFormulacao = formCab?.CodFormulacao,
                        NomeFormulacao = formCab != null ? $"#{formCab.CodFormulacao} - {formCab.DescricaoProduto}" : "(Sem formulação vinculada)",
                        CustoKgFormulacao = custoKg,
                        CustoTotalMp = Math.Round(custoTotalMpProd, 2),
                        DiaHomemProd = diaHomemProd,
                        DiasHomemEstimados = diasHomem,
                        PrecoVendaM2 = precoVenda,
                        ValorVendaTabela = Math.Round(m2 * precoVenda, 2)
                    });
                }

                res.MateriasPrimas = mpMap.Values.OrderByDescending(x => x.CustoTotal).ToList();
                res.TotalM2 = Math.Round(res.ProdutosCusto.Sum(x => x.TotalM2), 4);
                res.TotalKg = Math.Round(res.ProdutosCusto.Sum(x => x.KgNecessarios), 2);
                res.CustoTotalMp = Math.Round(res.ProdutosCusto.Sum(x => x.CustoTotalMp), 2);
                res.TotalDiasHomem = Math.Round(res.ProdutosCusto.Sum(x => x.DiasHomemEstimados), 2);
                res.CustoMaoObraBase = Math.Round(res.TotalDiasHomem * Math.Max(0m, diariaMaoObra), 2);
                res.CustoEncargos = Math.Round(res.CustoMaoObraBase * (Math.Max(0m, encargosPct) / 100m), 2);
                decimal subCusto = res.CustoTotalMp + res.CustoMaoObraBase + res.CustoEncargos;
                res.CustoDespesasExtras = Math.Round(subCusto * (Math.Max(0m, despesasExtrasPct) / 100m), 2);
                res.CustoTotalObra = Math.Round(subCusto + res.CustoDespesasExtras, 2);
                res.VendaPorTabela = Math.Round(res.ProdutosCusto.Sum(x => x.ValorVendaTabela), 2);

                decimal fatorMargem = 1m - (Math.Min(85m, Math.Max(0m, margemAlvoPct)) / 100m);
                res.VendaSugeridaMargem = fatorMargem > 0 ? Math.Round(res.CustoTotalObra / fatorMargem, 2) : res.CustoTotalObra;

                return res;
            }
        }

        public async Task SalvarAnaliseOrcamentoAsync(int codObraApp, string status, decimal valorVenda, decimal custoMp)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync(@"
UPDATE app_cliente_obras
SET status = @St, valor_orcado_venda = @Val, custo_estimado_mp = @Custo
WHERE codigo = @Id;", new { St = status, Val = valorVenda, Custo = custoMp, Id = codObraApp });
            }
        }

        /// <summary>
        /// Converte a solicitação medida pelo cliente no App em uma Proposta Oficial (`com_propostas` + `com_proposta_itens`),
        /// cadastrando/vinculando o cliente em `cad_clientes` automaticamente.
        /// </summary>
        public async Task<(int CodProposta, string PropN)> GerarPropostaOficialAsync(
            AppCalculoObraResult calc,
            string vendedorNome,
            int? codVendedor,
            bool usarPrecoSugeridoMargem,
            string usuarioLogin)
        {
            if (calc?.Obra == null) throw new InvalidOperationException("Solicitação inválida.");
            if (calc.ProdutosCusto.Count == 0) throw new InvalidOperationException("Não há itens medidos para gerar a proposta.");

            var seqRepo = new SequenciadorRepository(_factory);
            long seq = await seqRepo.ProximoValorAsync("codnproposta", "tabcodigos.DB", "Proposta gerada via App Cliente");
            string propN = $"{seq}/{DateTime.Today.Year}";

            decimal fatorAjuste = 1m;
            if (usarPrecoSugeridoMargem && calc.VendaPorTabela > 0 && calc.VendaSugeridaMargem > 0)
                fatorAjuste = calc.VendaSugeridaMargem / calc.VendaPorTabela;

            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        var o = calc.Obra;
                        int? codClienteErp = o.CodClienteErp;

                        // 1. Localiza ou cria cliente em cad_clientes
                        if (!codClienteErp.HasValue || codClienteErp.Value <= 0)
                        {
                            codClienteErp = await conn.ExecuteScalarAsync<int?>(@"
SELECT codigo FROM cad_clientes
WHERE (NULLIF(TRIM(@Email),'') IS NOT NULL AND LOWER(TRIM(email)) = LOWER(TRIM(@Email)))
   OR UPPER(TRIM(razaosocial)) = UPPER(TRIM(@Nome))
LIMIT 1;", new { Email = o.ClienteEmail, Nome = o.ClienteNome }, tx);
                        }
                        if (!codClienteErp.HasValue || codClienteErp.Value <= 0)
                        {
                            codClienteErp = await conn.ExecuteScalarAsync<int>(@"
INSERT INTO cad_clientes (razaosocial, nomefantasia, endereco, cidade, estado, cep, telefone, email, cgc, datacadastro, obs, vendedor, codvendedor)
VALUES (@Nome, @Nome, @End, @Cid, @Uf, @Cep, @Tel, @Email, @Doc, CURDATE(), 'Cadastrado automaticamente via App Android Play Store', @Vend, @CodVend);
SELECT LAST_INSERT_ID();",
                                new
                                {
                                    Nome = o.ClienteNome, End = o.Endereco, Cid = o.Cidade, Uf = o.Uf,
                                    Cep = o.Cep, Tel = o.ClienteTelefone, Email = o.ClienteEmail, Doc = o.ClienteCpfCnpj,
                                    Vend = vendedorNome ?? string.Empty, CodVend = codVendedor
                                }, tx);

                            await conn.ExecuteAsync(
                                "UPDATE app_clientes_externos SET cod_cliente_erp = @Erp WHERE codigo = @Id;",
                                new { Erp = codClienteErp, Id = o.CodClienteApp }, tx);
                        }

                        // 2. Monta resumo do memorial enviado pelo cliente
                        var sbObs = new StringBuilder();
                        sbObs.AppendLine($"Proposta gerada a partir da medição enviada pelo cliente via App Android (Solicitação #{o.Codigo}).");
                        if (!string.IsNullOrWhiteSpace(o.Obs)) sbObs.AppendLine($"Obs. Cliente: {o.Obs}");
                        sbObs.AppendLine($"Custo Estimado MP/Formulação: R$ {calc.CustoTotalMp:N2} | Custo Total Obra: R$ {calc.CustoTotalObra:N2}.");
                        sbObs.AppendLine("Resumo dos locais medidos:");
                        foreach (var it in calc.ItensMedidos.Take(30))
                            sbObs.AppendLine($"- {it.Local} | {it.NomeProduto}: {it.TotalM2:N2} {(it.Faixa == "S" ? "M" : "m²")}");

                        string endCompleto = string.Join(" - ", new[] { o.Endereco, o.Cidade, o.Uf }.Where(s => !string.IsNullOrWhiteSpace(s)));
                        decimal totalVendaFinal = 0m;
                        var itensInsert = new List<(AppCustoProdutoRow Prod, decimal PrecoUnit, decimal TotalProd)>();
                        foreach (var p in calc.ProdutosCusto)
                        {
                            decimal precoU = p.PrecoVendaM2 > 0
                                ? Math.Round(p.PrecoVendaM2 * fatorAjuste, 2)
                                : (p.TotalM2 > 0 ? Math.Round((p.CustoTotalMp * 1.6m) / p.TotalM2, 2) : 0m);
                            decimal totP = Math.Round(p.TotalM2 * precoU, 2);
                            totalVendaFinal += totP;
                            itensInsert.Add((p, precoU, totP));
                        }

                        // 3. Insere em com_propostas
                        int codProp = await conn.ExecuteScalarAsync<int>(@"
INSERT INTO com_propostas
  (data, propn, vendedor, codvendedor, obra, razaosocial, endereco, cgc, cep, telefone, email,
   codcliente, valorbruto, fechado, emissor, tratamento, outrosped, origem_arquivo)
VALUES
  (CURDATE(), @PropN, @Vend, @CodVend, @Obra, @Razao, @End, @Doc, @Cep, @Tel, @Email,
   @CodCli, @ValBruto, 'NA', @Emissor, 'À', @Obs, 0);
SELECT LAST_INSERT_ID();",
                            new
                            {
                                PropN = propN, Vend = vendedorNome ?? string.Empty, CodVend = codVendedor,
                                Obra = $"{o.TituloObra} ({o.TipoImovel})", Razao = o.ClienteNome, End = endCompleto,
                                Doc = o.ClienteCpfCnpj, Cep = o.Cep, Tel = o.ClienteTelefone, Email = o.ClienteEmail,
                                CodCli = codClienteErp, ValBruto = Math.Round(totalVendaFinal, 2),
                                Emissor = usuarioLogin ?? "ERP", Obs = sbObs.ToString()
                            }, tx);

                        // 4. Insere em com_proposta_itens
                        const string insItem = @"
INSERT INTO com_proposta_itens
  (codproposta, codprod, material, metros, cor, preco, kgrm2, totalprod, totalkilos, unid, origem_arquivo)
VALUES
  (@CodProp, @CodProd, @Mat, @Metros, @Cor, @Preco, @KgrM2, @TotalProd, @TotalKilos, @Unid, 0);";
                        foreach (var x in itensInsert)
                        {
                            await conn.ExecuteAsync(insItem, new
                            {
                                CodProp = codProp,
                                CodProd = x.Prod.CodProduto > 0 ? x.Prod.CodProduto : (int?)null,
                                Mat = x.Prod.Material,
                                Metros = Math.Round(x.Prod.TotalM2, 2),
                                Cor = x.Prod.Cor,
                                Preco = x.PrecoUnit,
                                KgrM2 = x.Prod.KgrM2,
                                TotalProd = x.TotalProd,
                                TotalKilos = x.Prod.KgNecessarios,
                                Unid = x.Prod.Unid
                            }, tx);
                        }

                        // 5. Atualiza solicitação do cliente para PROPOSTA_GERADA (reflete na hora no App do cliente!)
                        await conn.ExecuteAsync(@"
UPDATE app_cliente_obras
SET status = 'PROPOSTA_GERADA', cod_proposta_gerada = @Cp, propn_gerada = @Pn,
    valor_orcado_venda = @Val, custo_estimado_mp = @Mp
WHERE codigo = @Id;",
                            new { Cp = codProp, Pn = propN, Val = Math.Round(totalVendaFinal, 2), Mp = calc.CustoTotalMp, Id = o.Codigo }, tx);

                        tx.Commit();
                        return (codProp, propN);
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
