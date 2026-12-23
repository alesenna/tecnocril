using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using MySqlConnector;
using Tecnocril.Services.Security;

namespace Tecnocril.MedicoesLocalServer
{
    internal static class ClienteLocalEndpoints
    {
        private const string ClientSecret = "CLI_TECNOCRIL_LOCAL_MEDICOES_DEV_2026";

        public static async Task EnsureTablesAsync(MySqlConnection conn)
        {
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

        public static async Task<Dictionary<string, object>> RegistrarAsync(string connStr, Dictionary<string, object> body)
        {
            string nome = Str(body, "nome").Trim();
            string email = Str(body, "email").Trim().ToLowerInvariant();
            string tel = Str(body, "telefone").Trim();
            string doc = Str(body, "cpf_cnpj").Trim();
            string cid = Str(body, "cidade").Trim();
            string uf = Str(body, "uf").Trim().ToUpperInvariant();
            if (uf.Length > 2) uf = uf.Substring(0, 2);
            string senha = Str(body, "senha");

            if (nome.Length < 3) throw new ArgumentException("Informe seu nome completo ou razão social.");
            if (!email.Contains("@") || !email.Contains(".")) throw new ArgumentException("Informe um e-mail válido.");
            if (senha.Length < 6) throw new ArgumentException("A senha deve ter pelo menos 6 caracteres.");

            using (var conn = new MySqlConnection(connStr))
            {
                await conn.OpenAsync();
                await EnsureTablesAsync(conn);

                int existe = await conn.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM app_clientes_externos WHERE LOWER(email)=@E;", new { E = email });
                if (existe > 0) throw new ArgumentException("Este e-mail já está cadastrado. Faça login.");

                string hash = PasswordHasher.Hash(senha);
                int id = await conn.ExecuteScalarAsync<int>(@"
INSERT INTO app_clientes_externos (nome, email, telefone, cpf_cnpj, cidade, uf, senha_hash, ativo)
VALUES (@N, @E, @T, @D, @C, @U, @H, 1); SELECT LAST_INSERT_ID();",
                    new { N = nome, E = email, T = tel, D = doc, C = cid, U = uf, H = hash });

                var user = new Dictionary<string, object>
                {
                    ["id"] = id, ["tipo_conta"] = "cliente", ["nome"] = nome, ["email"] = email,
                    ["telefone"] = tel, ["cpf_cnpj"] = doc, ["cidade"] = cid, ["uf"] = uf
                };
                try { await conn.ExecuteAsync("INSERT INTO sys_audit_log (usuario, modulo, acao, detalhes) VALUES (@U, 'App Cliente', 'APP_CLIENTE_CADASTRO', @D);", new { U = email, D = $"Novo cliente cadastrado: {nome}" }); } catch { }
                return new Dictionary<string, object> { ["ok"] = true, ["token"] = IssueToken(id, email), ["user"] = user };
            }
        }

        public static async Task<Dictionary<string, object>> LoginAsync(string connStr, string email, string senha)
        {
            email = (email ?? "").Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
                return new Dictionary<string, object> { ["ok"] = false, ["message"] = "Informe seu e-mail e senha." };

            using (var conn = new MySqlConnection(connStr))
            {
                await conn.OpenAsync();
                await EnsureTablesAsync(conn);

                var row = await conn.QueryFirstOrDefaultAsync(@"
SELECT codigo, nome, email, COALESCE(telefone,'') AS telefone, COALESCE(cpf_cnpj,'') AS cpf_cnpj,
       COALESCE(cidade,'') AS cidade, COALESCE(uf,'') AS uf, senha_hash, ativo
FROM app_clientes_externos WHERE LOWER(email)=@E LIMIT 1;", new { E = email });
                if (row == null || Convert.ToInt32(row.ativo) != 1)
                    return new Dictionary<string, object> { ["ok"] = false, ["message"] = "E-mail ou senha inválidos." };

                if (!PasswordHasher.Verify(senha, (string)row.senha_hash, out _))
                    return new Dictionary<string, object> { ["ok"] = false, ["message"] = "E-mail ou senha inválidos." };

                int id = Convert.ToInt32(row.codigo);
                var user = new Dictionary<string, object>
                {
                    ["id"] = id, ["tipo_conta"] = "cliente", ["nome"] = (string)row.nome, ["email"] = (string)row.email,
                    ["telefone"] = (string)row.telefone, ["cpf_cnpj"] = (string)row.cpf_cnpj,
                    ["cidade"] = (string)row.cidade, ["uf"] = (string)row.uf
                };
                return new Dictionary<string, object> { ["ok"] = true, ["token"] = IssueToken(id, email), ["user"] = user };
            }
        }

        public static async Task<Dictionary<string, object>> RequireClienteAsync(string connStr, string authHeader)
        {
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                return null;
            int cid = VerifyToken(authHeader.Substring(7).Trim());
            if (cid <= 0) return null;

            using (var conn = new MySqlConnection(connStr))
            {
                await conn.OpenAsync();
                await EnsureTablesAsync(conn);
                var row = await conn.QueryFirstOrDefaultAsync(@"
SELECT codigo, nome, email, COALESCE(telefone,'') AS telefone, COALESCE(cpf_cnpj,'') AS cpf_cnpj,
       COALESCE(cidade,'') AS cidade, COALESCE(uf,'') AS uf, ativo
FROM app_clientes_externos WHERE codigo=@Id LIMIT 1;", new { Id = cid });
                if (row == null || Convert.ToInt32(row.ativo) != 1) return null;
                return new Dictionary<string, object>
                {
                    ["id"] = cid, ["tipo_conta"] = "cliente", ["nome"] = (string)row.nome, ["email"] = (string)row.email,
                    ["telefone"] = (string)row.telefone, ["cpf_cnpj"] = (string)row.cpf_cnpj,
                    ["cidade"] = (string)row.cidade, ["uf"] = (string)row.uf
                };
            }
        }

        public static async Task<object> ListarCatalogoAsync(string connStr, string q)
        {
            q = (q ?? "").Trim();
            using (var conn = new MySqlConnection(connStr))
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync(@"
SELECT p.codigomat AS codprod, COALESCE(p.material,'') AS material, COALESCE(p.cor,'') AS cor,
       COALESCE(p.cartela,'') AS cartela, COALESCE(NULLIF(TRIM(p.faixa),''),'N') AS faixa
FROM cad_produtos p
WHERE UPPER(COALESCE(NULLIF(TRIM(p.ativo),''),'SIM')) NOT IN ('NAO','NÃO','N','0')
  AND COALESCE(p.codformulacao, 0) > 0
  AND EXISTS (SELECT 1 FROM prod_formulacoes f WHERE f.codformulacao = p.codformulacao)
  AND COALESCE(p.preco, 0) > 0
  AND NULLIF(TRIM(COALESCE(p.cor, '')), '') IS NOT NULL
  AND UPPER(COALESCE(NULLIF(TRIM(p.faixa), ''), 'N')) = 'N'
  AND (@Q='' OR p.material LIKE @QL OR p.cor LIKE @QL)
ORDER BY p.material LIMIT 100;", new { Q = q, QL = "%" + q + "%" })).Select(ToDict).ToList();
            }
        }

        public static async Task<object> ListarObrasAsync(string connStr, int cid)
        {
            using (var conn = new MySqlConnection(connStr))
            {
                await conn.OpenAsync();
                await EnsureTablesAsync(conn);
                return (await conn.QueryAsync(@"
SELECT o.codigo, o.titulo_obra, o.tipo_imovel, COALESCE(o.cep,'') AS cep, COALESCE(o.endereco,'') AS endereco,
       COALESCE(o.cidade,'') AS cidade, COALESCE(o.uf,'') AS uf, COALESCE(o.obs,'') AS obs,
       o.status, COALESCE(o.total_m2,0) AS total_m2, o.cod_proposta_gerada, COALESCE(o.propn_gerada,'') AS propn_gerada,
       COALESCE(o.valor_orcado_venda,0) AS valor_orcado_venda, o.enviada_em, o.atualizado_em,
       (SELECT COUNT(*) FROM app_cliente_obra_itens i WHERE i.cod_obra_app = o.codigo) AS qtd_lancamentos
FROM app_cliente_obras o WHERE o.cod_cliente_app=@Cid ORDER BY o.atualizado_em DESC, o.codigo DESC;", new { Cid = cid })).Select(ToDict).ToList();
            }
        }

        public static async Task<object> ObterObraAsync(string connStr, int cid, int codObra)
        {
            using (var conn = new MySqlConnection(connStr))
            {
                await conn.OpenAsync();
                await EnsureTablesAsync(conn);
                var obra = await conn.QueryFirstOrDefaultAsync("SELECT * FROM app_cliente_obras WHERE codigo=@Id AND cod_cliente_app=@Cid LIMIT 1;", new { Id = codObra, Cid = cid });
                if (obra == null) throw new Exception("Obra não encontrada.");
                var dets = (await conn.QueryAsync("SELECT * FROM app_cliente_obra_itens WHERE cod_obra_app=@Id ORDER BY codigo;", new { Id = codObra })).Select(ToDict).ToList();
                return new { obra = ToDict(obra), detalhes = dets };
            }
        }

        public static async Task<object> SalvarObraAsync(string connStr, int cid, string email, Dictionary<string, object> body)
        {
            int codObra = Int(body, "codigo");
            string titulo = Str(body, "titulo_obra").Trim();
            if (string.IsNullOrWhiteSpace(titulo)) throw new ArgumentException("Informe o nome/título da obra.");
            string tipo = Str(body, "tipo_imovel").Trim();
            if (string.IsNullOrEmpty(tipo)) tipo = "Residencial";
            string cep = Str(body, "cep").Trim();
            string end = Str(body, "endereco").Trim();
            string cidade = Str(body, "cidade").Trim();
            string uf = Str(body, "uf").Trim().ToUpperInvariant();
            if (uf.Length > 2) uf = uf.Substring(0, 2);
            string obs = Str(body, "obs").Trim();
            bool enviar = Bool(body, "enviar_tecnocril");

            var rawDets = ListOfDicts(body, "detalhes");
            var dets = new List<(int? CodProd, string Nome, string Cor, string Fx, string Loc, decimal C, decimal A, decimal X, decimal Tot, string Obs)>();
            foreach (var d in rawDets)
            {
                int cp = Int(d, "codproduto");
                string fx = Str(d, "faixa").Trim().ToUpperInvariant() == "S" ? "S" : "N";
                decimal c = Dec(d, "comp"), a = Dec(d, "altura"), x = Dec(d, "x");
                if (x == 0) x = 1;
                decimal tot = Math.Round(fx == "S" ? (a * x) : (c * a * x), 4, MidpointRounding.AwayFromZero);
                dets.Add((cp > 0 ? cp : (int?)null, Str(d, "nomeproduto"), Str(d, "cor"), fx, Str(d, "local"), c, a, x, tot, Str(d, "obs")));
            }
            if (enviar && dets.Count == 0)
                throw new ArgumentException("Lance ao menos uma parede/área medida antes de enviar para orçamento.");

            decimal totM2 = Math.Round(dets.Sum(x => x.Tot), 4);
            string st = enviar ? "ENVIADA" : "RASCUNHO";

            using (var conn = new MySqlConnection(connStr))
            {
                await conn.OpenAsync();
                await EnsureTablesAsync(conn);
                using (var tx = conn.BeginTransaction())
                {
                    if (codObra <= 0)
                    {
                        codObra = await conn.ExecuteScalarAsync<int>(@"
INSERT INTO app_cliente_obras (cod_cliente_app, titulo_obra, tipo_imovel, cep, endereco, cidade, uf, obs, status, total_m2, enviada_em)
VALUES (@Cid, @Tit, @Tp, @Cep, @End, @City, @Uf, @Obs, @St, @Tot, @Env); SELECT LAST_INSERT_ID();",
                            new { Cid = cid, Tit = titulo, Tp = tipo, Cep = cep, End = end, City = cidade, Uf = uf, Obs = obs, St = st, Tot = totM2, Env = enviar ? (DateTime?)DateTime.Now : null }, tx);
                    }
                    else
                    {
                        string curSt = await conn.ExecuteScalarAsync<string>("SELECT status FROM app_cliente_obras WHERE codigo=@Id AND cod_cliente_app=@Cid;", new { Id = codObra, Cid = cid }, tx);
                        if (string.Equals(curSt, "PROPOSTA_GERADA", StringComparison.OrdinalIgnoreCase))
                            throw new Exception("Esta obra já gerou proposta oficial e está bloqueada.");

                        await conn.ExecuteAsync(@"
UPDATE app_cliente_obras SET titulo_obra=@Tit, tipo_imovel=@Tp, cep=@Cep, endereco=@End, cidade=@City, uf=@Uf, obs=@Obs, total_m2=@Tot,
  status=CASE WHEN @Env=1 THEN 'ENVIADA' ELSE status END, enviada_em=CASE WHEN @Env=1 THEN NOW() ELSE enviada_em END
WHERE codigo=@Id AND cod_cliente_app=@Cid;",
                            new { Tit = titulo, Tp = tipo, Cep = cep, End = end, City = cidade, Uf = uf, Obs = obs, Tot = totM2, Env = enviar ? 1 : 0, Id = codObra, Cid = cid }, tx);
                    }

                    await conn.ExecuteAsync("DELETE FROM app_cliente_obra_itens WHERE cod_obra_app=@Id;", new { Id = codObra }, tx);
                    foreach (var d in dets)
                    {
                        await conn.ExecuteAsync(@"
INSERT INTO app_cliente_obra_itens (cod_obra_app, codproduto, nomeproduto, cor, faixa, local, comp, altura, x, totalm2, obs)
VALUES (@O, @P, @N, @Cor, @Fx, @Loc, @C, @A, @X, @T, @Obs);",
                            new { O = codObra, P = d.CodProd, N = d.Nome, Cor = d.Cor, Fx = d.Fx, Loc = d.Loc, C = d.C, A = d.A, X = d.X, T = d.Tot, Obs = d.Obs }, tx);
                    }
                    tx.Commit();
                }

                if (enviar)
                {
                    try { await conn.ExecuteAsync("INSERT INTO sys_audit_log (usuario, modulo, acao, detalhes) VALUES (@U, 'App Cliente', 'APP_CLIENTE_ENVIOU_MEDICAO', @D);", new { U = email, D = $"Obra #{codObra} '{titulo}' enviada ({totM2:N2} m²)" }); } catch { }
                }
                return await ObterObraAsync(connStr, cid, codObra);
            }
        }

        public static async Task ExcluirObraAsync(string connStr, int cid, int codObra)
        {
            using (var conn = new MySqlConnection(connStr))
            {
                await conn.OpenAsync();
                string st = await conn.ExecuteScalarAsync<string>("SELECT status FROM app_cliente_obras WHERE codigo=@Id AND cod_cliente_app=@Cid;", new { Id = codObra, Cid = cid });
                if (st == null) throw new Exception("Obra não encontrada.");
                if (string.Equals(st, "PROPOSTA_GERADA", StringComparison.OrdinalIgnoreCase))
                    throw new Exception("Obra já gerou proposta oficial.");
                using (var tx = conn.BeginTransaction())
                {
                    await conn.ExecuteAsync("DELETE FROM app_cliente_obra_itens WHERE cod_obra_app=@Id;", new { Id = codObra }, tx);
                    await conn.ExecuteAsync("DELETE FROM app_cliente_obras WHERE codigo=@Id AND cod_cliente_app=@Cid;", new { Id = codObra, Cid = cid }, tx);
                    tx.Commit();
                }
            }
        }

        public static async Task<object> ListarSolicitacoesEquipeAsync(string connStr, string status)
        {
            string st = (status ?? "ENVIADA").Trim().ToUpperInvariant();
            using (var conn = new MySqlConnection(connStr))
            {
                await conn.OpenAsync();
                await EnsureTablesAsync(conn);
                return (await conn.QueryAsync(@"
SELECT o.codigo, o.titulo_obra, o.tipo_imovel, COALESCE(o.endereco,'') AS endereco,
       COALESCE(o.cidade,'') AS cidade, COALESCE(o.uf,'') AS uf,
       o.status, COALESCE(o.total_m2,0) AS total_m2, COALESCE(o.propn_gerada,'') AS propn_gerada,
       COALESCE(o.valor_orcado_venda,0) AS valor_orcado_venda, COALESCE(o.custo_estimado_mp,0) AS custo_estimado_mp,
       o.enviada_em, o.atualizado_em,
       c.nome AS cliente_nome, c.email AS cliente_email, COALESCE(c.telefone,'') AS cliente_telefone
FROM app_cliente_obras o
INNER JOIN app_clientes_externos c ON c.codigo = o.cod_cliente_app
WHERE (@St='TODAS' OR UPPER(o.status)=@St)
ORDER BY o.enviada_em DESC, o.atualizado_em DESC LIMIT 100;", new { St = st })).Select(ToDict).ToList();
            }
        }

        private static string IssueToken(int cid, string email)
        {
            long exp = DateTimeOffset.UtcNow.AddDays(7).ToUnixTimeSeconds();
            string p = Convert.ToBase64String(Encoding.UTF8.GetBytes($"CLI|{cid}|{email}|{exp}"));
            return $"{p}.{Hmac(p)}";
        }

        private static int VerifyToken(string token)
        {
            var parts = (token ?? "").Split('.');
            if (parts.Length != 2 || !string.Equals(Hmac(parts[0]), parts[1], StringComparison.Ordinal)) return 0;
            try
            {
                var p = Encoding.UTF8.GetString(Convert.FromBase64String(parts[0])).Split('|');
                if (p.Length != 4 || p[0] != "CLI") return 0;
                if (long.Parse(p[3]) < DateTimeOffset.UtcNow.ToUnixTimeSeconds()) return 0;
                return int.Parse(p[1]);
            }
            catch { return 0; }
        }

        private static string Hmac(string data)
        {
            using (var h = new HMACSHA256(Encoding.UTF8.GetBytes(ClientSecret)))
                return Convert.ToBase64String(h.ComputeHash(Encoding.UTF8.GetBytes(data)));
        }

        private static Dictionary<string, object> ToDict(dynamic row)
        {
            var d = new Dictionary<string, object>();
            foreach (var kv in (IDictionary<string, object>)row)
                d[kv.Key] = kv.Value is DateTime dt ? dt.ToString("yyyy-MM-dd HH:mm") : kv.Value;
            return d;
        }
        private static string Str(Dictionary<string, object> d, string k) => d != null && d.TryGetValue(k, out var v) && v != null ? Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture) : "";
        private static int Int(Dictionary<string, object> d, string k) => int.TryParse(Str(d, k), out int n) ? n : 0;
        private static bool Bool(Dictionary<string, object> d, string k) => d != null && d.TryGetValue(k, out var v) && v != null && (v is bool b ? b : (Str(d, k) == "1" || Str(d, k).Equals("true", StringComparison.OrdinalIgnoreCase)));
        private static decimal Dec(Dictionary<string, object> d, string k) => decimal.TryParse(Str(d, k).Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var n) ? n : 0m;
        private static List<Dictionary<string, object>> ListOfDicts(Dictionary<string, object> d, string k)
        {
            var res = new List<Dictionary<string, object>>();
            if (d != null && d.TryGetValue(k, out var v) && v is System.Collections.IEnumerable en)
                foreach (var it in en) if (it is Dictionary<string, object> dict) res.Add(dict);
            return res;
        }
    }
}
