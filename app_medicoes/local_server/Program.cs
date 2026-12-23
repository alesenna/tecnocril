using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Xml.Linq;
using Dapper;
using MySqlConnector;
using Tecnocril.Services.Security;

namespace Tecnocril.MedicoesLocalServer
{
    internal static class Program
    {
        private static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
        private static readonly string TokenSecret = "TECNOCRIL_LOCAL_MEDICOES_DEV_2026";
        private static string _connStr;
        private static string _webRoot;

        public static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            int port = 5188;
            if (args.Length > 0 && int.TryParse(args[0], out int p) && p > 0) port = p;

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            _webRoot = FindWebRoot(baseDir);
            _connStr = FindConnectionString(baseDir);

            if (string.IsNullOrWhiteSpace(_webRoot))
            {
                Console.WriteLine("ERRO: Pasta app_medicoes\\backend nao encontrada.");
                return 1;
            }
            if (string.IsNullOrWhiteSpace(_connStr))
            {
                Console.WriteLine("ERRO: Connection string 'TecnocrilMySql' nao encontrada em src\\Tecnocril.WinForms\\App.config.");
                return 1;
            }

            var listener = new TcpListener(IPAddress.Any, port);
            try
            {
                listener.Start();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERRO ao iniciar servidor HTTP na porta {port}: {ex.Message}");
                return 1;
            }

            string localIp = Dns.GetHostAddresses(Dns.GetHostName())
                .FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a))?.ToString() ?? "127.0.0.1";

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=================================================================");
            Console.WriteLine("  TECNOCRIL — SERVIDOR LOCAL DO APP ANDROID DE MEDICOES");
            Console.WriteLine("=================================================================");
            Console.ResetColor();
            Console.WriteLine($"  Navegador (PC)     : http://localhost:{port}/");
            Console.WriteLine($"  Emulador Android   : http://10.0.2.2:{port}/");
            Console.WriteLine($"  Celular (Wi-Fi)    : http://{localIp}:{port}/");
            Console.WriteLine($"  Pasta Web/Mobile   : {_webRoot}");
            Console.WriteLine("  Pressione CTRL+C para encerrar.");
            Console.WriteLine();

            while (true)
            {
                try
                {
                    var client = listener.AcceptTcpClient();
                    Task.Run(() => HandleClientAsync(client));
                }
                catch
                {
                    break;
                }
            }
            return 0;
        }

        private sealed class SimpleHttpRequest
        {
            public string Method { get; set; } = "GET";
            public string Path { get; set; } = "/";
            public string RawQuery { get; set; } = "";
            public Dictionary<string, string> Query { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            public Dictionary<string, string> Headers { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            public string Body { get; set; } = "";
            public string GetQuery(string key) => Query.TryGetValue(key, out var v) ? v : null;
            public string GetHeader(string key) => Headers.TryGetValue(key, out var v) ? v : null;
        }

        private static async Task HandleClientAsync(TcpClient client)
        {
            using (client)
            using (var stream = client.GetStream())
            {
                stream.ReadTimeout = 10000;
                stream.WriteTimeout = 10000;
                string origin = "*";
                try
                {
                    var req = await ReadHttpRequestAsync(stream);
                    if (req == null) return;

                    origin = req.GetHeader("Origin");
                    if (string.IsNullOrEmpty(origin)) origin = "*";

                    if (req.Method.Equals("OPTIONS", StringComparison.OrdinalIgnoreCase))
                    {
                        await WriteRawResponseAsync(stream, 204, "No Content", "text/plain", Array.Empty<byte>(), origin);
                        return;
                    }

                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {req.Method} {req.Path}{(string.IsNullOrEmpty(req.RawQuery) ? "" : "?" + req.RawQuery)}");

                    if (req.Path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase))
                        await RouteApiAsync(req, stream, origin, req.Path.ToLowerInvariant());
                    else
                        await ServeStaticFileAsync(stream, origin, req.Path);
                }
                catch (Exception ex)
                {
                    try { await WriteJsonAsync(stream, origin, 500, new { ok = false, message = ex.Message }); } catch { }
                }
            }
        }

        private static async Task<SimpleHttpRequest> ReadHttpRequestAsync(NetworkStream stream)
        {
            var buf = new MemoryStream();
            var chunk = new byte[4096];
            int headerEnd = -1;

            while (headerEnd < 0)
            {
                int n = await stream.ReadAsync(chunk, 0, chunk.Length);
                if (n <= 0) return null;
                buf.Write(chunk, 0, n);
                byte[] arr = buf.ToArray();
                headerEnd = FindHeaderEnd(arr);
                if (arr.Length > 65536 && headerEnd < 0) return null;
            }

            byte[] all = buf.ToArray();
            string headerText = Encoding.UTF8.GetString(all, 0, headerEnd);
            string[] lines = headerText.Split(new[] { "\r\n" }, StringSplitOptions.None);
            if (lines.Length == 0) return null;

            string[] reqLine = lines[0].Split(' ');
            if (reqLine.Length < 2) return null;

            var req = new SimpleHttpRequest { Method = reqLine[0].Trim().ToUpperInvariant() };
            string target = reqLine[1];
            int qIdx = target.IndexOf('?');
            if (qIdx >= 0)
            {
                req.Path = Uri.UnescapeDataString(target.Substring(0, qIdx));
                req.RawQuery = target.Substring(qIdx + 1);
                foreach (var pair in req.RawQuery.Split(new[] { '&' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    int eq = pair.IndexOf('=');
                    string k = Uri.UnescapeDataString((eq >= 0 ? pair.Substring(0, eq) : pair).Replace('+', ' '));
                    string v = eq >= 0 ? Uri.UnescapeDataString(pair.Substring(eq + 1).Replace('+', ' ')) : "";
                    req.Query[k] = v;
                }
            }
            else
            {
                req.Path = Uri.UnescapeDataString(target);
            }

            for (int i = 1; i < lines.Length; i++)
            {
                int col = lines[i].IndexOf(':');
                if (col > 0)
                    req.Headers[lines[i].Substring(0, col).Trim()] = lines[i].Substring(col + 1).Trim();
            }

            int bodyStart = headerEnd + 4;
            int contentLen = 0;
            int.TryParse(req.GetHeader("Content-Length") ?? "0", out contentLen);
            if (contentLen > 0)
            {
                var bodyMs = new MemoryStream();
                int already = all.Length - bodyStart;
                if (already > 0) bodyMs.Write(all, bodyStart, Math.Min(already, contentLen));
                while (bodyMs.Length < contentLen)
                {
                    int remain = contentLen - (int)bodyMs.Length;
                    int n = await stream.ReadAsync(chunk, 0, Math.Min(chunk.Length, remain));
                    if (n <= 0) break;
                    bodyMs.Write(chunk, 0, n);
                }
                req.Body = Encoding.UTF8.GetString(bodyMs.ToArray());
            }
            return req;
        }

        private static int FindHeaderEnd(byte[] arr)
        {
            for (int i = 0; i <= arr.Length - 4; i++)
                if (arr[i] == 13 && arr[i + 1] == 10 && arr[i + 2] == 13 && arr[i + 3] == 10)
                    return i;
            return -1;
        }

        private static async Task RouteApiAsync(SimpleHttpRequest req, NetworkStream stream, string origin, string path)
        {
            if (path == "/api/login.php")
            {
                var body = ReadJsonBody(req);
                string usuario = Str(body, "usuario").Trim();
                string senha = Str(body, "senha");
                var result = await LoginAsync(usuario, senha);
                int status = (bool)result["ok"] ? 200 : ((string)result["code"] == "FORBIDDEN" ? 403 : 401);
                await WriteJsonAsync(stream, origin, status, result);
                return;
            }
            if (path == "/api/cliente_auth.php")
            {
                var body = ReadJsonBody(req);
                string act = Str(body, "action").Trim().ToLowerInvariant();
                if (act == "register")
                {
                    var resReg = await ClienteLocalEndpoints.RegistrarAsync(_connStr, body);
                    await WriteJsonAsync(stream, origin, 200, resReg);
                    return;
                }
                var resCli = await ClienteLocalEndpoints.LoginAsync(_connStr, Str(body, "email"), Str(body, "senha"));
                await WriteJsonAsync(stream, origin, (bool)resCli["ok"] ? 200 : 401, resCli);
                return;
            }
            if (path == "/api/cliente_obras.php")
            {
                var cli = await ClienteLocalEndpoints.RequireClienteAsync(_connStr, req.GetHeader("Authorization"));
                if (cli == null)
                {
                    await WriteJsonAsync(stream, origin, 401, new { ok = false, code = "UNAUTHORIZED", message = "Sessão de cliente expirada. Entre novamente." });
                    return;
                }
                int cid = (int)cli["id"];
                string email = (string)cli["email"];
                string act = (req.GetQuery("action") ?? "").Trim().ToLowerInvariant();
                if (req.Method == "GET" && act == "catalogo")
                {
                    await WriteJsonAsync(stream, origin, 200, new { ok = true, data = await ClienteLocalEndpoints.ListarCatalogoAsync(_connStr, req.GetQuery("q") ?? "") });
                    return;
                }
                if (req.Method == "GET")
                {
                    if (int.TryParse(req.GetQuery("id"), out int oid) && oid > 0)
                    {
                        await WriteJsonAsync(stream, origin, 200, new { ok = true, data = await ClienteLocalEndpoints.ObterObraAsync(_connStr, cid, oid) });
                        return;
                    }
                    await WriteJsonAsync(stream, origin, 200, new { ok = true, user = cli, data = await ClienteLocalEndpoints.ListarObrasAsync(_connStr, cid) });
                    return;
                }
                if (req.Method == "POST" || req.Method == "PUT")
                {
                    var body = ReadJsonBody(req);
                    var data = await ClienteLocalEndpoints.SalvarObraAsync(_connStr, cid, email, body);
                    bool env = Bool(body, "enviar_tecnocril");
                    await WriteJsonAsync(stream, origin, 200, new
                    {
                        ok = true,
                        message = env ? "Obra e medição enviadas para a Tecnocril! Em breve você receberá seu orçamento." : "Rascunho da obra salvo!",
                        data
                    });
                    return;
                }
                if (req.Method == "DELETE")
                {
                    int.TryParse(req.GetQuery("id"), out int oid);
                    await ClienteLocalEndpoints.ExcluirObraAsync(_connStr, cid, oid);
                    await WriteJsonAsync(stream, origin, 200, new { ok = true, message = "Obra excluída." });
                    return;
                }
            }

            var user = await RequireUserAsync(req);
            if (user == null)
            {
                await WriteJsonAsync(stream, origin, 401, new { ok = false, code = "UNAUTHORIZED", message = "Sessão expirada. Faça login novamente." });
                return;
            }
            string login = (string)user["login"];

            if (path == "/api/me.php")
            {
                await WriteJsonAsync(stream, origin, 200, new { ok = true, user });
                return;
            }
            if (path == "/api/dashboard.php")
            {
                string st = req.GetQuery("status") ?? "ANDAMENTO";
                string q = req.GetQuery("q") ?? "";
                var data = await GetDashboardAsync(st, q);
                await WriteJsonAsync(stream, origin, 200, new { ok = true, user, data });
                return;
            }
            if (path == "/api/obras.php")
            {
                if (int.TryParse(req.GetQuery("codproposta"), out int cp) && cp > 0)
                {
                    await WriteJsonAsync(stream, origin, 200, new { ok = true, data = await ObterMateriaisObraAsync(cp) });
                    return;
                }
                await WriteJsonAsync(stream, origin, 200, new { ok = true, data = await ListarObrasPedidosAsync(req.GetQuery("q") ?? "") });
                return;
            }
            if (path == "/api/medicoes.php")
            {
                if (req.Method == "GET")
                {
                    if (int.TryParse(req.GetQuery("id"), out int id) && id > 0)
                    {
                        await WriteJsonAsync(stream, origin, 200, new { ok = true, data = await ObterMedicaoObraAsync(id) });
                        return;
                    }
                    int? cp = int.TryParse(req.GetQuery("codproposta"), out int v) && v > 0 ? v : (int?)null;
                    await WriteJsonAsync(stream, origin, 200, new { ok = true, data = await ListarMedicoesObraAsync(cp, req.GetQuery("q") ?? "") });
                    return;
                }
                if (req.Method == "POST" || req.Method == "PUT")
                {
                    var body = ReadJsonBody(req);
                    var salva = await SalvarMedicaoObraAsync(body, login);
                    await WriteJsonAsync(stream, origin, 200, new { ok = true, message = "Medição salva e evolução da obra atualizada!", data = salva });
                    return;
                }
                if (req.Method == "DELETE")
                {
                    int.TryParse(req.GetQuery("id"), out int id);
                    await ExcluirMedicaoObraAsync(id, login);
                    await WriteJsonAsync(stream, origin, 200, new { ok = true, message = "Medição excluída com sucesso." });
                    return;
                }
            }
            if (path == "/api/propostas.php")
            {
                if (req.Method == "GET")
                {
                    if (int.TryParse(req.GetQuery("id"), out int id) && id > 0)
                    {
                        await WriteJsonAsync(stream, origin, 200, new { ok = true, data = await ObterMedicaoPropostaAsync(id) });
                        return;
                    }
                    await WriteJsonAsync(stream, origin, 200, new { ok = true, data = await ListarPropostasAsync(req.GetQuery("q") ?? "", req.GetQuery("status") ?? "TODAS") });
                    return;
                }
                if (req.Method == "POST")
                {
                    var body = ReadJsonBody(req);
                    var resProp = await SalvarMedicaoPropostaAsync(body, login);
                    bool apl = Bool(body, "aplicar_na_proposta");
                    await WriteJsonAsync(stream, origin, 200, new
                    {
                        ok = true,
                        message = apl ? "Medição salva e metragens aplicadas na Proposta!" : "Memorial de medição salvo!",
                        data = resProp
                    });
                    return;
                }
            }
            if (path == "/api/produtos.php")
            {
                await WriteJsonAsync(stream, origin, 200, new { ok = true, data = await BuscarProdutosAsync(req.GetQuery("q") ?? "") });
                return;
            }
            if (path == "/api/solicitacoes.php")
            {
                await WriteJsonAsync(stream, origin, 200, new { ok = true, data = await ClienteLocalEndpoints.ListarSolicitacoesEquipeAsync(_connStr, req.GetQuery("status") ?? "ENVIADA") });
                return;
            }

            await WriteJsonAsync(stream, origin, 404, new { ok = false, message = "Endpoint não encontrado." });
        }

        // ======================== AUTH ============================
        private static bool DetectMaster(string p)
        {
            string u = (p ?? "").Trim().ToUpperInvariant();
            return u.Contains("NÍVEL 0") || u.Contains("NIVEL 0") || u.Contains("TOTAL") || u.Contains("MASTER");
        }

        private static async Task<Dictionary<string, object>> LoginAsync(string login, string senha)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(senha))
                return new Dictionary<string, object> { ["ok"] = false, ["code"] = "VALIDATION", ["message"] = "Informe usuário e senha." };

            using (var conn = new MySqlConnection(_connStr))
            {
                await conn.OpenAsync();
                var row = await conn.QueryFirstOrDefaultAsync(@"
SELECT u.codacesso, u.usuario, u.senha, u.nivel, u.codnivel,
       n.descricao AS perfil_descricao, n.proposta, n.consumo, n.produtividade
FROM sys_usuarios u
LEFT JOIN sys_niveis n ON n.codnivel = u.codnivel
WHERE UPPER(TRIM(u.usuario)) = UPPER(TRIM(@Login))
LIMIT 1;", new { Login = login });

                if (row == null)
                    return new Dictionary<string, object> { ["ok"] = false, ["code"] = "INVALID", ["message"] = "Usuário ou senha inválidos." };

                string stored = (string)(row.senha ?? "");
                int uid = Convert.ToInt32(row.codacesso);
                string ulogin = ((string)(row.usuario ?? "")).Trim();
                if (string.IsNullOrWhiteSpace(stored))
                    return new Dictionary<string, object> { ["ok"] = false, ["code"] = "NO_PASSWORD", ["message"] = "Usuário sem senha definida no ERP." };

                if (!PasswordHasher.Verify(senha, stored, out bool needsRehash))
                    return new Dictionary<string, object> { ["ok"] = false, ["code"] = "INVALID", ["message"] = "Usuário ou senha inválidos." };

                if (needsRehash)
                {
                    try { await conn.ExecuteAsync("UPDATE sys_usuarios SET senha = @H WHERE codacesso = @Id;", new { H = PasswordHasher.Hash(senha), Id = uid }); } catch { }
                }

                string perfil = ((string)(row.perfil_descricao ?? "")).Trim();
                if (string.IsNullOrEmpty(perfil)) perfil = ((string)(row.nivel ?? "Usuário")).Trim();
                bool isMaster = DetectMaster(perfil) || DetectMaster((string)(row.nivel ?? ""));
                bool podeProp = isMaster || Convert.ToInt32(row.proposta ?? 0) == 1;
                bool podeCons = isMaster || Convert.ToInt32(row.consumo ?? 0) == 1;
                bool podeProd = isMaster || Convert.ToInt32(row.produtividade ?? 0) == 1;

                if (!isMaster && !podeProp && !podeCons)
                {
                    return new Dictionary<string, object>
                    {
                        ["ok"] = false,
                        ["code"] = "FORBIDDEN",
                        ["message"] = "Acesso negado. Seu perfil precisa ter permissão em 'Comercial / Propostas' ou 'Consumo / Medições'."
                    };
                }

                var userObj = new Dictionary<string, object>
                {
                    ["id"] = uid,
                    ["login"] = ulogin,
                    ["codnivel"] = row.codnivel == null ? null : (object)Convert.ToInt32(row.codnivel),
                    ["perfil"] = perfil,
                    ["is_master"] = isMaster,
                    ["permissoes"] = new Dictionary<string, object> { ["proposta"] = podeProp, ["consumo"] = podeCons, ["produtividade"] = podeProd }
                };

                try { await conn.ExecuteAsync("INSERT INTO sys_audit_log (usuario, modulo, acao, detalhes) VALUES (@U, 'App Medições', 'LOGIN_APP_LOCAL', @D);", new { U = ulogin, D = $"Login local | Perfil: {perfil}" }); } catch { }

                return new Dictionary<string, object>
                {
                    ["ok"] = true,
                    ["code"] = "OK",
                    ["token"] = IssueToken(uid, ulogin),
                    ["user"] = userObj
                };
            }
        }

        private static async Task<Dictionary<string, object>> RequireUserAsync(SimpleHttpRequest req)
        {
            string auth = req.GetHeader("Authorization") ?? "";
            if (!auth.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)) return null;
            string token = auth.Substring(7).Trim();
            int uid = VerifyToken(token);
            if (uid <= 0) return null;

            using (var conn = new MySqlConnection(_connStr))
            {
                await conn.OpenAsync();
                var row = await conn.QueryFirstOrDefaultAsync(@"
SELECT u.codacesso, u.usuario, u.nivel, u.codnivel,
       n.descricao AS perfil_descricao, n.proposta, n.consumo, n.produtividade
FROM sys_usuarios u LEFT JOIN sys_niveis n ON n.codnivel = u.codnivel
WHERE u.codacesso = @Id LIMIT 1;", new { Id = uid });
                if (row == null) return null;

                string perfil = ((string)(row.perfil_descricao ?? "")).Trim();
                if (string.IsNullOrEmpty(perfil)) perfil = ((string)(row.nivel ?? "Usuário")).Trim();
                bool isMaster = DetectMaster(perfil) || DetectMaster((string)(row.nivel ?? ""));
                bool podeProp = isMaster || Convert.ToInt32(row.proposta ?? 0) == 1;
                bool podeCons = isMaster || Convert.ToInt32(row.consumo ?? 0) == 1;
                bool podeProd = isMaster || Convert.ToInt32(row.produtividade ?? 0) == 1;
                if (!isMaster && !podeProp && !podeCons) return null;

                return new Dictionary<string, object>
                {
                    ["id"] = uid,
                    ["login"] = ((string)(row.usuario ?? "")).Trim(),
                    ["perfil"] = perfil,
                    ["is_master"] = isMaster,
                    ["permissoes"] = new Dictionary<string, object> { ["proposta"] = podeProp, ["consumo"] = podeCons, ["produtividade"] = podeProd }
                };
            }
        }

        private static string IssueToken(int uid, string sub)
        {
            long exp = DateTimeOffset.UtcNow.AddDays(7).ToUnixTimeSeconds();
            string payload = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{uid}|{sub}|{exp}"));
            string sig = Hmac(payload);
            return $"{payload}.{sig}";
        }

        private static int VerifyToken(string token)
        {
            var parts = (token ?? "").Split('.');
            if (parts.Length != 2) return 0;
            if (!string.Equals(Hmac(parts[0]), parts[1], StringComparison.Ordinal)) return 0;
            try
            {
                var p = Encoding.UTF8.GetString(Convert.FromBase64String(parts[0])).Split('|');
                if (p.Length != 3) return 0;
                if (long.Parse(p[2]) < DateTimeOffset.UtcNow.ToUnixTimeSeconds()) return 0;
                return int.Parse(p[0]);
            }
            catch { return 0; }
        }

        private static string Hmac(string data)
        {
            using (var h = new HMACSHA256(Encoding.UTF8.GetBytes(TokenSecret)))
                return Convert.ToBase64String(h.ComputeHash(Encoding.UTF8.GetBytes(data)));
        }

        // ======================== NEGÓCIO (ESPELHO DO MedicaoService.php) ============================
        private static async Task EnsurePropostaTablesAsync(MySqlConnection conn)
        {
            await conn.ExecuteAsync(@"
CREATE TABLE IF NOT EXISTS app_proposta_medicoes (
    codigo INT NOT NULL AUTO_INCREMENT,
    codproposta INT NOT NULL,
    propn VARCHAR(30) NULL,
    data DATE NOT NULL,
    mednumero INT NOT NULL DEFAULT 1,
    tipo VARCHAR(2) NOT NULL DEFAULT 'O',
    quantm2total DECIMAL(15,4) NOT NULL DEFAULT 0,
    obs TEXT NULL,
    aplicada_proposta TINYINT(1) NOT NULL DEFAULT 0,
    aplicada_em DATETIME NULL,
    usuario VARCHAR(60) NULL,
    atualizado_em DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (codigo),
    KEY idx_app_prop_med_prop (codproposta)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS app_proposta_medicao_itens (
    codigo INT NOT NULL AUTO_INCREMENT,
    codmed INT NOT NULL,
    codproposta INT NOT NULL,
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
    KEY idx_app_prop_med_it_med (codmed)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;");
        }

        private static decimal CalcM2(decimal comp, decimal alt, decimal x, string faixa)
        {
            bool fx = string.Equals((faixa ?? "N").Trim(), "S", StringComparison.OrdinalIgnoreCase);
            return Math.Round(fx ? (alt * x) : (comp * alt * x), 4, MidpointRounding.AwayFromZero);
        }

        private static async Task<object> GetDashboardAsync(string status, string busca)
        {
            string st = (status ?? "ANDAMENTO").Trim().ToUpperInvariant();
            if (st != "ANDAMENTO" && st != "PARADA" && st != "FECHADA" && st != "TODAS") st = "ANDAMENTO";
            string q = (busca ?? "").Trim();
            string qLike = "%" + q + "%";

            using (var conn = new MySqlConnection(_connStr))
            {
                await conn.OpenAsync();
                await EnsurePropostaTablesAsync(conn);

                var raw = (await conn.QueryAsync(@"
SELECT o.codigo, COALESCE(o.obra,'') AS obra, COALESCE(o.endereco,'') AS endereco,
       o.datainicio, o.datatermino,
       UPPER(COALESCE(NULLIF(TRIM(o.posicao),''), 'ANDAMENTO')) AS posicao,
       COALESCE(o.previsao,0) AS previsao_salva, COALESCE(o.metragemfinal,0) AS metragem_salva,
       COALESCE(o.porcmedido,0) AS porcmedido_salva, COALESCE(o.kgrm2,0) AS kgrm2, COALESCE(o.prodm2dia,0) AS prodm2dia,
       COALESCE((SELECT GROUP_CONCAT(DISTINCT COALESCE(NULLIF(fp.nproposta,''), p.propn) SEPARATOR ', ') FROM obra_fechamento_propostas fp LEFT JOIN com_pedidos p ON p.codigo = fp.codprop WHERE fp.codfechaobra = o.codigo), '') AS propostas_texto,
       (SELECT MIN(fp.codprop) FROM obra_fechamento_propostas fp WHERE fp.codfechaobra = o.codigo) AS codprop_principal,
       COALESCE((SELECT SUM(COALESCE(pi.metros,0)) FROM obra_fechamento_propostas fp INNER JOIN com_pedido_itens pi ON pi.codproposta = fp.codprop WHERE fp.codfechaobra = o.codigo), 0) AS previsao_real,
       COALESCE((SELECT SUM(COALESCE(r.quantm2,0)) FROM obra_fechamento_propostas fp INNER JOIN obra_medicoes m ON m.codproposta = fp.codprop AND COALESCE(m.origem_arquivo,0)=0 INNER JOIN obra_medicao_resumos r ON r.codmed = m.codigo WHERE fp.codfechaobra = o.codigo), 0) AS medido_real,
       COALESCE((SELECT COUNT(DISTINCT m.codigo) FROM obra_fechamento_propostas fp INNER JOIN obra_medicoes m ON m.codproposta = fp.codprop AND COALESCE(m.origem_arquivo,0)=0 WHERE fp.codfechaobra = o.codigo), 0) AS qtd_medicoes,
       (SELECT MAX(m.data) FROM obra_fechamento_propostas fp INNER JOIN obra_medicoes m ON m.codproposta = fp.codprop AND COALESCE(m.origem_arquivo,0)=0 WHERE fp.codfechaobra = o.codigo) AS ultima_medicao
FROM obra_fechamentos o
WHERE COALESCE(o.origem_arquivo,0)=0
  AND (@St='TODAS' OR UPPER(COALESCE(NULLIF(TRIM(o.posicao),''),'ANDAMENTO'))=@St)
  AND (@Q='' OR o.obra LIKE @QL OR o.endereco LIKE @QL OR CAST(o.codigo AS CHAR)=@Q)
ORDER BY CASE UPPER(COALESCE(NULLIF(TRIM(o.posicao),''),'ANDAMENTO')) WHEN 'ANDAMENTO' THEN 0 WHEN 'PARADA' THEN 1 ELSE 2 END, ultima_medicao DESC, o.codigo DESC
LIMIT 120;", new { St = st, Q = q, QL = qLike })).ToList();

                var obras = new List<Dictionary<string, object>>();
                decimal totPrev = 0, totMed = 0;
                int alertas = 0;
                foreach (var r in raw)
                {
                    decimal prev = Convert.ToDecimal(r.previsao_real) > 0 ? Convert.ToDecimal(r.previsao_real) : Convert.ToDecimal(r.previsao_salva);
                    decimal med = Convert.ToDecimal(r.medido_real) > 0 ? Convert.ToDecimal(r.medido_real) : Convert.ToDecimal(r.metragem_salva);
                    decimal pct = prev > 0 ? Math.Round(med * 100m / prev, 1) : Convert.ToDecimal(r.porcmedido_salva);
                    if ((string)r.posicao == "ANDAMENTO")
                    {
                        totPrev += prev; totMed += med;
                        if (prev > 0 && pct > 105m) alertas++;
                    }
                    obras.Add(new Dictionary<string, object>
                    {
                        ["codigo"] = Convert.ToInt32(r.codigo),
                        ["obra"] = (string)r.obra,
                        ["endereco"] = (string)r.endereco,
                        ["posicao"] = (string)r.posicao,
                        ["propostas_texto"] = (string)r.propostas_texto,
                        ["codprop_principal"] = r.codprop_principal == null ? null : (object)Convert.ToInt32(r.codprop_principal),
                        ["previsao_m2"] = Math.Round(prev, 2),
                        ["medido_m2"] = Math.Round(med, 2),
                        ["saldo_m2"] = Math.Round(med - prev, 2),
                        ["porc_medido"] = pct,
                        ["qtd_medicoes"] = Convert.ToInt32(r.qtd_medicoes),
                        ["ultima_medicao"] = FormatIsoDate(r.ultima_medicao)
                    });
                }

                var kpi = await conn.QueryFirstAsync(@"
SELECT
  (SELECT COUNT(*) FROM obra_fechamentos WHERE COALESCE(origem_arquivo,0)=0 AND UPPER(COALESCE(NULLIF(TRIM(posicao),''),'ANDAMENTO'))='ANDAMENTO') AS obras_andamento,
  (SELECT COUNT(*) FROM com_propostas WHERE COALESCE(origem_arquivo,0)=0 AND UPPER(COALESCE(NULLIF(TRIM(fechado),''),'NA'))='NA') AS propostas_abertas,
  (SELECT COUNT(*) FROM obra_medicoes WHERE COALESCE(origem_arquivo,0)=0 AND data >= DATE_SUB(CURDATE(), INTERVAL 30 DAY)) AS medicoes_30d;");

                var rec = (await conn.QueryAsync(@"
SELECT m.codigo, m.data, m.mednumero, m.fatparfinal, COALESCE(m.quantm2total,0) AS quantm2total,
       COALESCE(m.faturada,'NÃO FATURADA') AS faturada, m.codproposta,
       COALESCE(p.propn,'') AS propn, COALESCE(p.obra,'') AS obra, COALESCE(p.razaosocial,'') AS cliente
FROM obra_medicoes m LEFT JOIN com_pedidos p ON p.codigo = m.codproposta
WHERE COALESCE(m.origem_arquivo,0)=0
ORDER BY m.data DESC, m.codigo DESC LIMIT 10;")).Select(RowToDict).ToList();

                return new
                {
                    kpis = new
                    {
                        obras_andamento = Convert.ToInt32(kpi.obras_andamento),
                        propostas_abertas = Convert.ToInt32(kpi.propostas_abertas),
                        medicoes_30d = Convert.ToInt32(kpi.medicoes_30d),
                        total_previsto_m2 = Math.Round(totPrev, 2),
                        total_medido_m2 = Math.Round(totMed, 2),
                        saldo_m2 = Math.Round(totMed - totPrev, 2),
                        porc_geral = totPrev > 0 ? Math.Round(totMed * 100m / totPrev, 1) : 0m,
                        alertas_acima_previsto = alertas
                    },
                    obras,
                    chart_obras = obras.Where(o => Convert.ToDecimal(o["previsao_m2"]) > 0 || Convert.ToDecimal(o["medido_m2"]) > 0).Take(8).ToList(),
                    medicoes_recentes = rec
                };
            }
        }

        private static async Task<object> ListarObrasPedidosAsync(string busca)
        {
            string q = (busca ?? "").Trim();
            using (var conn = new MySqlConnection(_connStr))
            {
                await conn.OpenAsync();
                var rows = (await conn.QueryAsync(@"
SELECT p.codigo, COALESCE(p.propn,'') AS propn, p.pedidon, COALESCE(p.razaosocial,'') AS cliente,
       COALESCE(p.obra,'') AS obra, COALESCE(p.vendedor,'') AS vendedor,
       COALESCE((SELECT SUM(COALESCE(pi.metros,0)) FROM com_pedido_itens pi WHERE pi.codproposta = p.codigo), 0) AS previsto_m2,
       COALESCE((SELECT SUM(COALESCE(r.quantm2,0)) FROM obra_medicoes m INNER JOIN obra_medicao_resumos r ON r.codmed = m.codigo WHERE m.codproposta = p.codigo AND COALESCE(m.origem_arquivo,0)=0), 0) AS medido_m2,
       COALESCE((SELECT MAX(COALESCE(m.mednumero,0)) FROM obra_medicoes m WHERE m.codproposta = p.codigo), 0) AS ultima_med_num,
       (SELECT UPPER(COALESCE(NULLIF(TRIM(f.posicao),''),'ANDAMENTO')) FROM obra_fechamento_propostas fp INNER JOIN obra_fechamentos f ON f.codigo = fp.codfechaobra WHERE fp.codprop = p.codigo LIMIT 1) AS posicao_obra
FROM com_pedidos p
WHERE COALESCE(p.origem_arquivo,0)=0 AND COALESCE(p.consfinal,0)=0
  AND (@Q='' OR p.propn LIKE @QL OR p.obra LIKE @QL OR p.razaosocial LIKE @QL OR CAST(p.codigo AS CHAR)=@Q)
ORDER BY p.codigo DESC LIMIT 150;", new { Q = q, QL = "%" + q + "%" })).Select(r =>
                {
                    decimal prev = Convert.ToDecimal(r.previsto_m2);
                    decimal med = Convert.ToDecimal(r.medido_m2);
                    return new Dictionary<string, object>
                    {
                        ["codigo"] = Convert.ToInt32(r.codigo),
                        ["propn"] = (string)r.propn,
                        ["cliente"] = (string)r.cliente,
                        ["obra"] = (string)r.obra,
                        ["vendedor"] = (string)r.vendedor,
                        ["previsto_m2"] = Math.Round(prev, 2),
                        ["medido_m2"] = Math.Round(med, 2),
                        ["porc_medido"] = prev > 0 ? Math.Round(med * 100m / prev, 1) : 0m,
                        ["proximo_med_num"] = Convert.ToInt32(r.ultima_med_num) + 1,
                        ["posicao_obra"] = (string)(r.posicao_obra ?? "OBRA")
                    };
                }).ToList();
                return rows;
            }
        }

        private static async Task<object> ObterMateriaisObraAsync(int codProposta)
        {
            using (var conn = new MySqlConnection(_connStr))
            {
                await conn.OpenAsync();
                var cab = await conn.QueryFirstOrDefaultAsync(@"
SELECT p.codigo, COALESCE(p.propn,'') AS propn, p.pedidon, COALESCE(p.razaosocial,'') AS cliente,
       COALESCE(p.obra,'') AS obra, COALESCE(p.vendedor,'') AS vendedor,
       COALESCE((SELECT MAX(COALESCE(m.mednumero,0)) FROM obra_medicoes m WHERE m.codproposta = p.codigo), 0) AS ultima_med_num
FROM com_pedidos p WHERE p.codigo = @Cod LIMIT 1;", new { Cod = codProposta });
                if (cab == null) throw new Exception($"Obra/Pedido #{codProposta} não encontrado.");

                var mats = (await conn.QueryAsync(@"
SELECT pi.codigomat, pi.codprod, COALESCE(NULLIF(pi.material,''), pr.material, '') AS material,
       COALESCE(pi.cor,'') AS cor, COALESCE(pi.metros,0) AS metros, COALESCE(NULLIF(pi.unid,''),'m²') AS unid,
       COALESCE(NULLIF(TRIM(pr.faixa),''),'N') AS faixa, COALESCE(pi.preco, pr.preco, 0) AS preco
FROM com_pedido_itens pi LEFT JOIN cad_produtos pr ON pr.codigomat = pi.codprod
WHERE pi.codproposta = @Cod ORDER BY pi.codigomat;", new { Cod = codProposta })).Select(RowToDict).ToList();

                var locs = (await conn.QueryAsync<string>(@"
SELECT DISTINCT TRIM(local) FROM obra_medicao_detalhes
WHERE codprop = @Cod AND local IS NOT NULL AND TRIM(local) <> '' ORDER BY 1 LIMIT 50;", new { Cod = codProposta })).ToList();

                return new
                {
                    obra = RowToDict(cab),
                    proximo_med_num = Convert.ToInt32(cab.ultima_med_num) + 1,
                    materiais = mats,
                    locais_sugeridos = locs
                };
            }
        }

        private static async Task<object> ListarMedicoesObraAsync(int? codProp, string busca)
        {
            string q = (busca ?? "").Trim();
            using (var conn = new MySqlConnection(_connStr))
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync(@"
SELECT m.codigo, m.data, COALESCE(m.fatparfinal,'P') AS fatparfinal, COALESCE(m.codproposta,0) AS codproposta,
       m.mednumero, COALESCE(m.quantm2total,0) AS quantm2total, COALESCE(m.acumtotal,0) AS acumtotal,
       COALESCE(m.prevtotal,0) AS prevtotal, COALESCE(m.saldototal,0) AS saldototal,
       COALESCE(NULLIF(TRIM(m.faturada),''), 'NÃO FATURADA') AS faturada,
       COALESCE(p.propn,'') AS propn, COALESCE(p.razaosocial,'') AS cliente, COALESCE(p.obra,'') AS obra
FROM obra_medicoes m LEFT JOIN com_pedidos p ON p.codigo = m.codproposta
WHERE COALESCE(m.origem_arquivo,0)=0
  AND (@Cp IS NULL OR m.codproposta = @Cp)
  AND (@Q='' OR p.propn LIKE @QL OR p.obra LIKE @QL OR p.razaosocial LIKE @QL OR CAST(COALESCE(m.mednumero,0) AS CHAR)=@Q)
ORDER BY m.data DESC, m.codigo DESC LIMIT 100;", new { Cp = codProp, Q = q, QL = "%" + q + "%" })).Select(RowToDict).ToList();
            }
        }

        private static async Task<object> ObterMedicaoObraAsync(int codigo)
        {
            using (var conn = new MySqlConnection(_connStr))
            {
                await conn.OpenAsync();
                var cab = await conn.QueryFirstOrDefaultAsync(@"
SELECT m.codigo, m.data, COALESCE(m.fatparfinal,'P') AS fatparfinal, COALESCE(m.codproposta,0) AS codproposta,
       m.mednumero, COALESCE(m.quantm2total,0) AS quantm2total, COALESCE(m.acumtotal,0) AS acumtotal,
       COALESCE(m.prevtotal,0) AS prevtotal, COALESCE(m.saldototal,0) AS saldototal, COALESCE(m.obs,'') AS obs,
       COALESCE(NULLIF(TRIM(m.faturada),''), 'NÃO FATURADA') AS faturada,
       COALESCE(p.propn,'') AS propn, COALESCE(p.razaosocial,'') AS cliente, COALESCE(p.obra,'') AS obra, COALESCE(p.vendedor,'') AS vendedor
FROM obra_medicoes m LEFT JOIN com_pedidos p ON p.codigo = m.codproposta
WHERE m.codigo = @Id LIMIT 1;", new { Id = codigo });
                if (cab == null) throw new Exception($"Medição #{codigo} não encontrada.");

                var dets = (await conn.QueryAsync(@"
SELECT d.codigo, d.codmed, d.codproduto, COALESCE(d.comp,0) AS comp, COALESCE(d.altura,0) AS altura,
       COALESCE(d.x,1) AS x, COALESCE(d.totalm2,0) AS totalm2, COALESCE(d.obs,'') AS obs, COALESCE(d.local,'') AS local,
       COALESCE(pr.material,'') AS nomeproduto, COALESCE(NULLIF(TRIM(pr.faixa),''),'N') AS faixa
FROM obra_medicao_detalhes d LEFT JOIN cad_produtos pr ON pr.codigomat = d.codproduto
WHERE d.codmed = @Id ORDER BY d.codigo;", new { Id = codigo })).Select(RowToDict).ToList();

                var ress = (await conn.QueryAsync(@"
SELECT codigo, codmed, codprod, COALESCE(quantm2,0) AS quantm2, COALESCE(NULLIF(uni,''),'m²') AS uni,
       COALESCE(descricao,'') AS descricao, COALESCE(acumulado,0) AS acumulado, COALESCE(previsao,0) AS previsao, COALESCE(saldo,0) AS saldo
FROM obra_medicao_resumos WHERE codmed = @Id ORDER BY codigo;", new { Id = codigo })).Select(RowToDict).ToList();

                int cp = Convert.ToInt32(cab.codproposta);
                dynamic extra = cp > 0 ? await ObterMateriaisObraAsync(cp) : null;

                return new
                {
                    medicao = RowToDict(cab),
                    detalhes = dets,
                    resumos = ress,
                    materiais = extra != null ? extra.materiais : new List<object>(),
                    locais_sugeridos = extra != null ? extra.locais_sugeridos : new List<string>()
                };
            }
        }

        private static async Task<object> SalvarMedicaoObraAsync(Dictionary<string, object> body, string usuario)
        {
            int codigo = Int(body, "codigo");
            int codProp = Int(body, "codproposta");
            if (codProp <= 0) throw new Exception("Selecione uma Proposta / Obra válida.");
            string data = Str(body, "data");
            if (string.IsNullOrWhiteSpace(data)) data = DateTime.Today.ToString("yyyy-MM-dd");
            string tipo = Str(body, "fatparfinal").Trim().ToUpperInvariant();
            if (tipo != "P" && tipo != "F" && tipo != "A" && tipo != "O") tipo = "P";
            int medNum = Int(body, "mednumero");
            string obs = Str(body, "obs");
            var rawDets = ListOfDicts(body, "detalhes");

            using (var conn = new MySqlConnection(_connStr))
            {
                await conn.OpenAsync();
                if (codigo > 0)
                {
                    string fat = await conn.ExecuteScalarAsync<string>("SELECT COALESCE(faturada,'') FROM obra_medicoes WHERE codigo=@Id;", new { Id = codigo });
                    if (string.Equals((fat ?? "").Trim(), "FATURADA", StringComparison.OrdinalIgnoreCase))
                        throw new Exception("Esta medição já está FATURADA e não pode ser alterada.");
                }
                if (medNum <= 0)
                    medNum = await conn.ExecuteScalarAsync<int>("SELECT COALESCE(MAX(mednumero),0)+1 FROM obra_medicoes WHERE codproposta=@Cp;", new { Cp = codProp });

                var prevMap = (await conn.QueryAsync("SELECT codprod, SUM(COALESCE(metros,0)) AS tot FROM com_pedido_itens WHERE codproposta=@Cp AND codprod IS NOT NULL GROUP BY codprod;", new { Cp = codProp }))
                    .ToDictionary(r => Convert.ToInt32(r.codprod), r => Convert.ToDecimal(r.tot));
                var antMap = (await conn.QueryAsync(@"
SELECT r.codprod, SUM(COALESCE(r.quantm2,0)) AS tot FROM obra_medicao_resumos r INNER JOIN obra_medicoes m ON m.codigo=r.codmed
WHERE m.codproposta=@Cp AND m.codigo<>@Cm AND COALESCE(m.mednumero,0)<@Mn AND r.codprod IS NOT NULL GROUP BY r.codprod;",
                    new { Cp = codProp, Cm = codigo, Mn = medNum }))
                    .ToDictionary(r => Convert.ToInt32(r.codprod), r => Convert.ToDecimal(r.tot));

                var dets = new List<(int? CodProd, string Nome, string Faixa, decimal Comp, decimal Alt, decimal X, decimal Tot, string Local, string Obs)>();
                foreach (var d in rawDets)
                {
                    int cp = Int(d, "codproduto");
                    string fx = Str(d, "faixa").Trim().ToUpperInvariant() == "S" ? "S" : "N";
                    decimal c = Dec(d, "comp"), a = Dec(d, "altura"), x = Dec(d, "x");
                    if (x == 0) x = 1;
                    dets.Add((cp > 0 ? cp : (int?)null, Str(d, "nomeproduto"), fx, c, a, x, CalcM2(c, a, x, fx), Str(d, "local"), Str(d, "obs")));
                }

                decimal qTotal = Math.Round(dets.Sum(x => x.Tot), 4);
                var resumos = dets.GroupBy(x => x.CodProd ?? 0).Select(g =>
                {
                    decimal qm2 = Math.Round(g.Sum(i => i.Tot), 4);
                    decimal prev = g.Key > 0 && prevMap.TryGetValue(g.Key, out var pv) ? Math.Round(pv, 4) : 0m;
                    decimal ant = g.Key > 0 && antMap.TryGetValue(g.Key, out var an) ? an : 0m;
                    decimal acum = Math.Round(ant + qm2, 4);
                    return new
                    {
                        CodProd = g.Key > 0 ? g.Key : (int?)null,
                        QuantM2 = qm2,
                        Uni = g.First().Faixa == "S" ? "M" : "m²",
                        Descricao = g.First().Nome,
                        Acumulado = acum,
                        Previsao = prev,
                        Saldo = Math.Round(acum - prev, 4)
                    };
                }).ToList();

                decimal acumTot = resumos.Sum(x => x.Acumulado);
                decimal prevTot = resumos.Sum(x => x.Previsao);
                decimal saldoTot = Math.Round(acumTot - prevTot, 4);
                string faturada = tipo == "A" ? "A EXECUTAR" : "NÃO FATURADA";

                using (var tx = conn.BeginTransaction())
                {
                    if (codigo <= 0)
                    {
                        codigo = await conn.ExecuteScalarAsync<int>(@"
INSERT INTO obra_medicoes (data, fatparfinal, codproposta, mednumero, quantm2total, acumtotal, prevtotal, saldototal, obs, faturada, origem_arquivo)
VALUES (@Dt, @Tp, @Cp, @Mn, @Qt, @Ac, @Pr, @Sa, @Obs, @Fat, 0); SELECT LAST_INSERT_ID();",
                            new { Dt = data, Tp = tipo, Cp = codProp, Mn = medNum, Qt = qTotal, Ac = acumTot, Pr = prevTot, Sa = saldoTot, Obs = obs, Fat = faturada }, tx);
                    }
                    else
                    {
                        await conn.ExecuteAsync(@"
UPDATE obra_medicoes SET data=@Dt, fatparfinal=@Tp, codproposta=@Cp, mednumero=@Mn, quantm2total=@Qt, acumtotal=@Ac, prevtotal=@Pr, saldototal=@Sa, obs=@Obs, faturada=@Fat WHERE codigo=@Id;",
                            new { Dt = data, Tp = tipo, Cp = codProp, Mn = medNum, Qt = qTotal, Ac = acumTot, Pr = prevTot, Sa = saldoTot, Obs = obs, Fat = faturada, Id = codigo }, tx);
                    }

                    await conn.ExecuteAsync("DELETE FROM obra_medicao_detalhes WHERE codmed=@Id;", new { Id = codigo }, tx);
                    foreach (var d in dets)
                    {
                        await conn.ExecuteAsync(@"
INSERT INTO obra_medicao_detalhes (codmed, codproduto, comp, altura, x, totalm2, obs, local, codprop, origem_arquivo)
VALUES (@Cm, @Cp, @C, @A, @X, @T, @O, @L, @P, 0);",
                            new { Cm = codigo, Cp = d.CodProd, C = d.Comp, A = d.Alt, X = d.X, T = d.Tot, O = d.Obs, L = d.Local, P = codProp }, tx);
                    }

                    await conn.ExecuteAsync("DELETE FROM obra_medicao_resumos WHERE codmed=@Id;", new { Id = codigo }, tx);
                    foreach (var r in resumos)
                    {
                        await conn.ExecuteAsync(@"
INSERT INTO obra_medicao_resumos (codmed, codprod, quantm2, uni, descricao, acumulado, previsao, saldo, origem_arquivo)
VALUES (@Cm, @Cp, @Q, @U, @D, @A, @P, @S, 0);",
                            new { Cm = codigo, Cp = r.CodProd, Q = r.QuantM2, U = r.Uni, D = r.Descricao, A = r.Acumulado, P = r.Previsao, S = r.Saldo }, tx);
                    }

                    await SincronizarFechamentoAsync(conn, tx, codProp);
                    tx.Commit();
                }

                try { await conn.ExecuteAsync("INSERT INTO sys_audit_log (usuario, modulo, acao, detalhes) VALUES (@U, 'App Medições', 'APP_MEDICAO_SALVA', @D);", new { U = usuario, D = $"Medição Nº {medNum} (Cód {codigo}) | Total {qTotal:N2} m²" }); } catch { }
                return await ObterMedicaoObraAsync(codigo);
            }
        }

        private static async Task ExcluirMedicaoObraAsync(int codigo, string usuario)
        {
            using (var conn = new MySqlConnection(_connStr))
            {
                await conn.OpenAsync();
                var row = await conn.QueryFirstOrDefaultAsync("SELECT codproposta, mednumero, COALESCE(faturada,'') AS faturada FROM obra_medicoes WHERE codigo=@Id;", new { Id = codigo });
                if (row == null) throw new Exception("Medição não encontrada.");
                if (string.Equals(((string)row.faturada).Trim(), "FATURADA", StringComparison.OrdinalIgnoreCase))
                    throw new Exception("Esta medição já está FATURADA e não pode ser excluída.");
                int cp = Convert.ToInt32(row.codproposta);
                using (var tx = conn.BeginTransaction())
                {
                    await conn.ExecuteAsync("DELETE FROM obra_medicao_detalhes WHERE codmed=@Id;", new { Id = codigo }, tx);
                    await conn.ExecuteAsync("DELETE FROM obra_medicao_resumos WHERE codmed=@Id;", new { Id = codigo }, tx);
                    await conn.ExecuteAsync("DELETE FROM obra_medicoes WHERE codigo=@Id;", new { Id = codigo }, tx);
                    if (cp > 0) await SincronizarFechamentoAsync(conn, tx, cp);
                    tx.Commit();
                }
                try { await conn.ExecuteAsync("INSERT INTO sys_audit_log (usuario, modulo, acao, detalhes) VALUES (@U, 'App Medições', 'APP_MEDICAO_EXCLUIDA', @D);", new { U = usuario, D = $"Medição #{codigo} excluída" }); } catch { }
            }
        }

        private static async Task SincronizarFechamentoAsync(MySqlConnection conn, MySqlTransaction tx, int codProp)
        {
            var ids = (await conn.QueryAsync<int>("SELECT DISTINCT codfechaobra FROM obra_fechamento_propostas WHERE codprop=@Cp;", new { Cp = codProp }, tx)).ToList();
            foreach (int fid in ids)
            {
                var s = await conn.QueryFirstOrDefaultAsync(@"
SELECT
  COALESCE((SELECT SUM(COALESCE(pi.metros,0)) FROM obra_fechamento_propostas fp INNER JOIN com_pedido_itens pi ON pi.codproposta = fp.codprop WHERE fp.codfechaobra=@F), 0) AS prev_m2,
  COALESCE((SELECT SUM(COALESCE(r.quantm2,0)) FROM obra_fechamento_propostas fp INNER JOIN obra_medicoes m ON m.codproposta = fp.codprop AND COALESCE(m.origem_arquivo,0)=0 INNER JOIN obra_medicao_resumos r ON r.codmed = m.codigo WHERE fp.codfechaobra=@F), 0) AS med_m2,
  COALESCE(consumomat,0) AS cons
FROM obra_fechamentos WHERE codigo=@F;", new { F = fid }, tx);
                if (s == null) continue;
                decimal prev = Math.Round(Convert.ToDecimal(s.prev_m2), 4);
                decimal med = Math.Round(Convert.ToDecimal(s.med_m2), 4);
                decimal porc = prev > 0 ? Math.Round(med * 100m / prev, 2) : 0m;
                decimal kg = med > 0 ? Math.Round(Convert.ToDecimal(s.cons) / med, 2) : 0m;
                await conn.ExecuteAsync(@"
UPDATE obra_fechamentos
SET metragemfinal=@Med, previsao=CASE WHEN @Prev>0 THEN @Prev ELSE previsao END, porcmedido=@Porc, kgrm2=CASE WHEN @Med>0 THEN @Kg ELSE kgrm2 END
WHERE codigo=@Id;", new { Med = med, Prev = prev, Porc = porc, Kg = kg, Id = fid }, tx);
            }
        }

        private static async Task<object> ListarPropostasAsync(string busca, string status)
        {
            string q = (busca ?? "").Trim();
            string st = (status ?? "TODAS").Trim().ToUpperInvariant();
            using (var conn = new MySqlConnection(_connStr))
            {
                await conn.OpenAsync();
                await EnsurePropostaTablesAsync(conn);
                return (await conn.QueryAsync(@"
SELECT p.codigo, COALESCE(p.propn,'') AS propn, p.data, COALESCE(p.razaosocial,'') AS cliente,
       COALESCE(p.obra,'') AS obra, COALESCE(p.vendedor,'') AS vendedor,
       COALESCE(NULLIF(TRIM(p.fechado),''),'NA') AS fechado, COALESCE(p.valorbruto,0) AS valorbruto,
       COALESCE((SELECT SUM(COALESCE(i.metros,0)) FROM com_proposta_itens i WHERE i.codproposta=p.codigo),0) AS total_m2_proposta,
       COALESCE((SELECT COUNT(*) FROM com_proposta_itens i WHERE i.codproposta=p.codigo),0) AS qtd_itens,
       (SELECT ped.codigo FROM com_pedidos ped WHERE ped.propn=p.propn AND COALESCE(ped.origem_arquivo,0)=0 AND COALESCE(ped.consfinal,0)=0 ORDER BY ped.codigo DESC LIMIT 1) AS cod_pedido_obra,
       (SELECT MAX(am.codigo) FROM app_proposta_medicoes am WHERE am.codproposta=p.codigo) AS cod_medicao_app,
       COALESCE((SELECT am.quantm2total FROM app_proposta_medicoes am WHERE am.codproposta=p.codigo ORDER BY am.codigo DESC LIMIT 1),0) AS medido_app_m2
FROM com_propostas p
WHERE COALESCE(p.origem_arquivo,0)=0
  AND (@St='TODAS' OR (@St='ABERTAS' AND UPPER(COALESCE(NULLIF(TRIM(p.fechado),''),'NA'))='NA') OR (@St='APROVADAS' AND UPPER(COALESCE(NULLIF(TRIM(p.fechado),''),'NA'))<>'NA'))
  AND (@Q='' OR p.propn LIKE @QL OR p.obra LIKE @QL OR p.razaosocial LIKE @QL OR CAST(p.codigo AS CHAR)=@Q)
ORDER BY p.codigo DESC LIMIT 120;", new { St = st, Q = q, QL = "%" + q + "%" })).Select(RowToDict).ToList();
            }
        }

        private static async Task<object> ObterMedicaoPropostaAsync(int codProp)
        {
            using (var conn = new MySqlConnection(_connStr))
            {
                await conn.OpenAsync();
                await EnsurePropostaTablesAsync(conn);
                var prop = await conn.QueryFirstOrDefaultAsync(@"
SELECT p.codigo, COALESCE(p.propn,'') AS propn, p.data, COALESCE(p.razaosocial,'') AS cliente,
       COALESCE(p.obra,'') AS obra, COALESCE(p.endereco,'') AS endereco, COALESCE(p.vendedor,'') AS vendedor,
       COALESCE(NULLIF(TRIM(p.fechado),''),'NA') AS fechado, COALESCE(p.valorbruto,0) AS valorbruto
FROM com_propostas p WHERE p.codigo=@Id LIMIT 1;", new { Id = codProp });
                if (prop == null) throw new Exception($"Proposta #{codProp} não encontrada.");

                var mats = (await conn.QueryAsync(@"
SELECT i.codigomat, i.codprod, COALESCE(NULLIF(i.material,''), pr.material, '') AS material,
       COALESCE(i.cor,'') AS cor, COALESCE(i.metros,0) AS metros, COALESCE(i.preco, pr.preco, 0) AS preco,
       COALESCE(NULLIF(i.unid,''),'m²') AS unid, COALESCE(NULLIF(TRIM(pr.faixa),''),'N') AS faixa
FROM com_proposta_itens i LEFT JOIN cad_produtos pr ON pr.codigomat = i.codprod
WHERE i.codproposta=@Id ORDER BY i.codigomat;", new { Id = codProp })).Select(RowToDict).ToList();

                var med = await conn.QueryFirstOrDefaultAsync("SELECT * FROM app_proposta_medicoes WHERE codproposta=@Id ORDER BY codigo DESC LIMIT 1;", new { Id = codProp });
                var dets = med != null
                    ? (await conn.QueryAsync("SELECT * FROM app_proposta_medicao_itens WHERE codmed=@Cm ORDER BY codigo;", new { Cm = Convert.ToInt32(med.codigo) })).Select(RowToDict).ToList()
                    : new List<Dictionary<string, object>>();

                return new { proposta = RowToDict(prop), materiais = mats, medicao = med != null ? RowToDict(med) : null, detalhes = dets };
            }
        }

        private static async Task<object> SalvarMedicaoPropostaAsync(Dictionary<string, object> body, string usuario)
        {
            int codProp = Int(body, "codproposta");
            int codMed = Int(body, "codmed");
            string data = Str(body, "data");
            if (string.IsNullOrWhiteSpace(data)) data = DateTime.Today.ToString("yyyy-MM-dd");
            string obs = Str(body, "obs");
            bool aplicar = Bool(body, "aplicar_na_proposta");
            var rawDets = ListOfDicts(body, "detalhes");

            using (var conn = new MySqlConnection(_connStr))
            {
                await conn.OpenAsync();
                await EnsurePropostaTablesAsync(conn);
                string propn = await conn.ExecuteScalarAsync<string>("SELECT COALESCE(propn,'') FROM com_propostas WHERE codigo=@Id;", new { Id = codProp }) ?? "";

                var dets = new List<(int? CodProd, string Nome, string Cor, string Faixa, string Local, decimal Comp, decimal Alt, decimal X, decimal Tot, string Obs)>();
                foreach (var d in rawDets)
                {
                    int cp = Int(d, "codproduto");
                    string fx = Str(d, "faixa").Trim().ToUpperInvariant() == "S" ? "S" : "N";
                    decimal c = Dec(d, "comp"), a = Dec(d, "altura"), x = Dec(d, "x");
                    if (x == 0) x = 1;
                    dets.Add((cp > 0 ? cp : (int?)null, Str(d, "nomeproduto"), Str(d, "cor"), fx, Str(d, "local"), c, a, x, CalcM2(c, a, x, fx), Str(d, "obs")));
                }
                decimal totM2 = Math.Round(dets.Sum(x => x.Tot), 4);

                using (var tx = conn.BeginTransaction())
                {
                    if (codMed <= 0)
                        codMed = await conn.ExecuteScalarAsync<int>("SELECT COALESCE(MAX(codigo),0) FROM app_proposta_medicoes WHERE codproposta=@Cp;", new { Cp = codProp }, tx);

                    if (codMed <= 0)
                    {
                        codMed = await conn.ExecuteScalarAsync<int>(@"
INSERT INTO app_proposta_medicoes (codproposta, propn, data, mednumero, tipo, quantm2total, obs, aplicada_proposta, aplicada_em, usuario)
VALUES (@Cp, @Pn, @Dt, 1, 'O', @Tot, @Obs, @Apl, @AplEm, @U); SELECT LAST_INSERT_ID();",
                            new { Cp = codProp, Pn = propn, Dt = data, Tot = totM2, Obs = obs, Apl = aplicar ? 1 : 0, AplEm = aplicar ? (DateTime?)DateTime.Now : null, U = usuario }, tx);
                    }
                    else
                    {
                        await conn.ExecuteAsync(@"
UPDATE app_proposta_medicoes SET data=@Dt, quantm2total=@Tot, obs=@Obs, usuario=@U,
  aplicada_proposta=CASE WHEN @Apl=1 THEN 1 ELSE aplicada_proposta END,
  aplicada_em=CASE WHEN @Apl=1 THEN NOW() ELSE aplicada_em END
WHERE codigo=@Id;", new { Dt = data, Tot = totM2, Obs = obs, U = usuario, Apl = aplicar ? 1 : 0, Id = codMed }, tx);
                    }

                    await conn.ExecuteAsync("DELETE FROM app_proposta_medicao_itens WHERE codmed=@Cm;", new { Cm = codMed }, tx);
                    foreach (var d in dets)
                    {
                        await conn.ExecuteAsync(@"
INSERT INTO app_proposta_medicao_itens (codmed, codproposta, codproduto, nomeproduto, cor, faixa, local, comp, altura, x, totalm2, obs)
VALUES (@Cm, @Cp, @Prod, @Nome, @Cor, @Fx, @Loc, @C, @A, @X, @Tot, @Obs);",
                            new { Cm = codMed, Cp = codProp, Prod = d.CodProd, Nome = d.Nome, Cor = d.Cor, Fx = d.Faixa, Loc = d.Local, C = d.Comp, A = d.Alt, X = d.X, Tot = d.Tot, Obs = d.Obs }, tx);
                    }

                    if (aplicar)
                    {
                        foreach (var g in dets.Where(x => x.CodProd.HasValue).GroupBy(x => x.CodProd.Value))
                        {
                            decimal m2 = Math.Round(g.Sum(x => x.Tot), 2);
                            var item = await conn.QueryFirstOrDefaultAsync("SELECT codigomat, COALESCE(preco,0) AS preco, COALESCE(kgrm2,0) AS kgrm2 FROM com_proposta_itens WHERE codproposta=@Cp AND codprod=@P LIMIT 1;", new { Cp = codProp, P = g.Key }, tx);
                            if (item != null)
                            {
                                decimal pr = Convert.ToDecimal(item.preco), kg = Convert.ToDecimal(item.kgrm2);
                                await conn.ExecuteAsync("UPDATE com_proposta_itens SET metros=@M2, totalprod=@Tp, totalkilos=@Tk WHERE codigomat=@Id;",
                                    new { M2 = m2, Tp = Math.Round(m2 * pr, 2), Tk = Math.Round(m2 * kg, 2), Id = Convert.ToInt32(item.codigomat) }, tx);
                            }
                            else
                            {
                                var cad = await conn.QueryFirstOrDefaultAsync("SELECT material, COALESCE(preco,0) AS preco, COALESCE(kgrm2,0) AS kgrm2, COALESCE(cor,'') AS cor, COALESCE(cartela,'') AS cartela FROM cad_produtos WHERE codigomat=@P LIMIT 1;", new { P = g.Key }, tx);
                                if (cad != null)
                                {
                                    decimal pr = Convert.ToDecimal(cad.preco), kg = Convert.ToDecimal(cad.kgrm2);
                                    await conn.ExecuteAsync(@"
INSERT INTO com_proposta_itens (codproposta, codprod, material, metros, cor, cartela, preco, kgrm2, totalprod, totalkilos, unid, origem_arquivo)
VALUES (@Cp, @P, @Mat, @M2, @Cor, @Cart, @Pr, @Kg, @Tp, @Tk, @Un, 0);",
                                        new { Cp = codProp, P = g.Key, Mat = (string)cad.material, M2 = m2, Cor = (string)cad.cor, Cart = (string)cad.cartela, Pr = pr, Kg = kg, Tp = Math.Round(m2 * pr, 2), Tk = Math.Round(m2 * kg, 2), Un = g.First().Faixa == "S" ? "M" : "m²" }, tx);
                                }
                            }
                        }
                        await conn.ExecuteAsync("UPDATE com_propostas SET valorbruto=COALESCE((SELECT SUM(COALESCE(totalprod,0)) FROM com_proposta_itens WHERE codproposta=@Cp),0) WHERE codigo=@Cp;", new { Cp = codProp }, tx);
                    }
                    tx.Commit();
                }

                return await ObterMedicaoPropostaAsync(codProp);
            }
        }

        private static async Task<object> BuscarProdutosAsync(string busca)
        {
            string q = (busca ?? "").Trim();
            using (var conn = new MySqlConnection(_connStr))
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync(@"
SELECT p.codigomat AS codprod, COALESCE(p.material,'') AS material, COALESCE(p.cor,'') AS cor,
       COALESCE(p.preco,0) AS preco, COALESCE(NULLIF(TRIM(p.faixa),''),'N') AS faixa
FROM cad_produtos p
WHERE UPPER(COALESCE(NULLIF(TRIM(p.ativo),''),'SIM')) NOT IN ('NAO','NÃO','N','0')
  AND COALESCE(p.codformulacao, 0) > 0
  AND EXISTS (SELECT 1 FROM prod_formulacoes f WHERE f.codformulacao = p.codformulacao)
  AND COALESCE(p.preco, 0) > 0
  AND NULLIF(TRIM(COALESCE(p.cor, '')), '') IS NOT NULL
  AND UPPER(COALESCE(NULLIF(TRIM(p.faixa), ''), 'N')) = 'N'
  AND (@Q='' OR p.material LIKE @QL OR p.cor LIKE @QL OR CAST(p.codigomat AS CHAR)=@Q)
ORDER BY p.material LIMIT 60;", new { Q = q, QL = "%" + q + "%" })).Select(RowToDict).ToList();
            }
        }

        // ======================== HELPERS HTTP / ARQUIVOS ============================
        private static async Task ServeStaticFileAsync(NetworkStream stream, string origin, string path)
        {
            string rel = path == "/" ? "index.html" : path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            if (rel.Contains("..") || rel.EndsWith(".php", StringComparison.OrdinalIgnoreCase) || rel.StartsWith("app\\", StringComparison.OrdinalIgnoreCase))
            {
                await WriteRawResponseAsync(stream, 403, "Forbidden", "text/plain", Encoding.UTF8.GetBytes("Forbidden"), origin);
                return;
            }
            string full = Path.Combine(_webRoot, rel);
            if (!File.Exists(full))
            {
                await WriteRawResponseAsync(stream, 404, "Not Found", "text/plain", Encoding.UTF8.GetBytes("Not Found"), origin);
                return;
            }
            string ext = Path.GetExtension(full).ToLowerInvariant();
            string ct = ext == ".html" ? "text/html; charset=utf-8"
                : ext == ".css" ? "text/css; charset=utf-8"
                : ext == ".js" ? "application/javascript; charset=utf-8"
                : ext == ".webmanifest" || ext == ".json" ? "application/manifest+json; charset=utf-8"
                : ext == ".png" ? "image/png"
                : ext == ".jpg" || ext == ".jpeg" ? "image/jpeg"
                : "application/octet-stream";
            byte[] bytes = File.ReadAllBytes(full);
            await WriteRawResponseAsync(stream, 200, "OK", ct, bytes, origin);
        }

        private static async Task WriteJsonAsync(NetworkStream stream, string origin, int status, object payload)
        {
            string reason = status == 200 ? "OK" : status == 401 ? "Unauthorized" : status == 403 ? "Forbidden" : status == 404 ? "Not Found" : "Error";
            byte[] bytes = Encoding.UTF8.GetBytes(Json.Serialize(payload));
            await WriteRawResponseAsync(stream, status, reason, "application/json; charset=utf-8", bytes, origin);
        }

        private static async Task WriteRawResponseAsync(NetworkStream stream, int status, string reason, string contentType, byte[] body, string origin)
        {
            var sb = new StringBuilder();
            sb.Append($"HTTP/1.1 {status} {reason}\r\n");
            sb.Append($"Content-Type: {contentType}\r\n");
            sb.Append($"Content-Length: {body.Length}\r\n");
            sb.Append($"Access-Control-Allow-Origin: {origin}\r\n");
            sb.Append("Access-Control-Allow-Methods: GET, POST, PUT, DELETE, OPTIONS\r\n");
            sb.Append("Access-Control-Allow-Headers: Content-Type, Authorization, X-Requested-With\r\n");
            sb.Append("Cache-Control: no-store\r\n");
            sb.Append("Connection: close\r\n\r\n");
            byte[] hdr = Encoding.UTF8.GetBytes(sb.ToString());
            await stream.WriteAsync(hdr, 0, hdr.Length);
            if (body.Length > 0) await stream.WriteAsync(body, 0, body.Length);
            await stream.FlushAsync();
        }

        private static Dictionary<string, object> ReadJsonBody(SimpleHttpRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Body)) return new Dictionary<string, object>();
            return Json.Deserialize<Dictionary<string, object>>(req.Body) ?? new Dictionary<string, object>();
        }

        private static Dictionary<string, object> RowToDict(dynamic row)
        {
            var d = new Dictionary<string, object>();
            foreach (var kv in (IDictionary<string, object>)row)
            {
                d[kv.Key] = kv.Value is DateTime dt ? dt.ToString("yyyy-MM-dd") : kv.Value;
            }
            return d;
        }

        private static string FormatIsoDate(object val) => val is DateTime dt ? dt.ToString("yyyy-MM-dd") : null;
        private static string Str(Dictionary<string, object> d, string k) => d != null && d.TryGetValue(k, out var v) && v != null ? Convert.ToString(v, CultureInfo.InvariantCulture) : "";
        private static int Int(Dictionary<string, object> d, string k) => int.TryParse(Str(d, k), out int n) ? n : 0;
        private static bool Bool(Dictionary<string, object> d, string k) => d != null && d.TryGetValue(k, out var v) && v != null && (v is bool b ? b : (Str(d, k) == "1" || Str(d, k).Equals("true", StringComparison.OrdinalIgnoreCase)));
        private static decimal Dec(Dictionary<string, object> d, string k) => decimal.TryParse(Str(d, k).Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var n) ? n : 0m;
        private static List<Dictionary<string, object>> ListOfDicts(Dictionary<string, object> d, string k)
        {
            var res = new List<Dictionary<string, object>>();
            if (d == null || !d.TryGetValue(k, out var v) || v == null) return res;
            if (v is System.Collections.IEnumerable en)
                foreach (var item in en)
                    if (item is Dictionary<string, object> dict) res.Add(dict);
            return res;
        }

        private static string FindWebRoot(string startDir)
        {
            var dir = new DirectoryInfo(startDir);
            for (int i = 0; i < 8 && dir != null; i++, dir = dir.Parent)
            {
                string cand = Path.Combine(dir.FullName, "backend");
                if (File.Exists(Path.Combine(cand, "index.html"))) return cand;
                string cand2 = Path.Combine(dir.FullName, "app_medicoes", "backend");
                if (File.Exists(Path.Combine(cand2, "index.html"))) return cand2;
            }
            return null;
        }

        private static string FindConnectionString(string startDir)
        {
            var dir = new DirectoryInfo(startDir);
            for (int i = 0; i < 8 && dir != null; i++, dir = dir.Parent)
            {
                string cfg = Path.Combine(dir.FullName, "src", "Tecnocril.WinForms", "App.config");
                if (File.Exists(cfg))
                {
                    var doc = XDocument.Load(cfg);
                    var add = doc.Descendants("add").FirstOrDefault(x => (string)x.Attribute("name") == "TecnocrilMySql");
                    if (add != null) return (string)add.Attribute("connectionString");
                }
            }
            return null;
        }
    }
}
