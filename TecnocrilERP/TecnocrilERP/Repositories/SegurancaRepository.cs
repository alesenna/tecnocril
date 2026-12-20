using System;
using System.Collections.Generic;
using MySqlConnector;
using TecnocrilERP.Data;
using TecnocrilERP.Models;

namespace TecnocrilERP.Repositories
{
    public class SegurancaRepository
    {
        public UsuarioSistema BuscarUsuarioPorLogin(string login)
        {
            const string sql = "SELECT codacesso, usuario, senha, nivel, codnivel FROM sys_usuarios WHERE UPPER(TRIM(usuario)) = UPPER(TRIM(@u)) LIMIT 1;";
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@u", login ?? "");
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    return new UsuarioSistema
                    {
                        CodAcesso = DbConnectionFactory.GetInt(r, "codacesso"),
                        Usuario = DbConnectionFactory.GetStr(r, "usuario"),
                        Senha = DbConnectionFactory.GetStr(r, "senha"),
                        Nivel = DbConnectionFactory.GetStr(r, "nivel"),
                        CodNivel = DbConnectionFactory.GetNullableInt(r, "codnivel")
                    };
                }
            }
        }

        public void AtualizarSenha(int codAcesso, string senhaHash)
        {
            const string sql = "UPDATE sys_usuarios SET senha = @s WHERE codacesso = @id;";
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@s", senhaHash);
                cmd.Parameters.AddWithValue("@id", codAcesso);
                cmd.ExecuteNonQuery();
            }
        }

        public List<UsuarioSistema> ListarUsuarios(string filtro = "")
        {
            var list = new List<UsuarioSistema>();
            string sql = "SELECT codacesso, usuario, senha, nivel, codnivel FROM sys_usuarios";
            if (!string.IsNullOrWhiteSpace(filtro))
                sql += " WHERE usuario LIKE @f OR nivel LIKE @f";
            sql += " ORDER BY usuario;";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                if (!string.IsNullOrWhiteSpace(filtro))
                    cmd.Parameters.AddWithValue("@f", "%" + filtro.Trim() + "%");
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new UsuarioSistema
                        {
                            CodAcesso = DbConnectionFactory.GetInt(r, "codacesso"),
                            Usuario = DbConnectionFactory.GetStr(r, "usuario"),
                            Senha = DbConnectionFactory.GetStr(r, "senha"),
                            Nivel = DbConnectionFactory.GetStr(r, "nivel"),
                            CodNivel = DbConnectionFactory.GetNullableInt(r, "codnivel")
                        });
                    }
                }
            }
            return list;
        }

        public int InserirUsuario(UsuarioSistema u)
        {
            const string sql = "INSERT INTO sys_usuarios (usuario, senha, nivel, codnivel) VALUES (@u, @s, @n, @cn); SELECT LAST_INSERT_ID();";
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@u", u.Usuario.Trim());
                cmd.Parameters.AddWithValue("@s", u.Senha);
                cmd.Parameters.AddWithValue("@n", DbConnectionFactory.DbNullIfEmpty(u.Nivel));
                cmd.Parameters.AddWithValue("@cn", (object)u.CodNivel ?? DBNull.Value);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void AtualizarUsuario(UsuarioSistema u, bool atualizarSenha)
        {
            string sql = atualizarSenha
                ? "UPDATE sys_usuarios SET usuario=@u, senha=@s, nivel=@n, codnivel=@cn WHERE codacesso=@id;"
                : "UPDATE sys_usuarios SET usuario=@u, nivel=@n, codnivel=@cn WHERE codacesso=@id;";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@u", u.Usuario.Trim());
                if (atualizarSenha) cmd.Parameters.AddWithValue("@s", u.Senha);
                cmd.Parameters.AddWithValue("@n", DbConnectionFactory.DbNullIfEmpty(u.Nivel));
                cmd.Parameters.AddWithValue("@cn", (object)u.CodNivel ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", u.CodAcesso);
                cmd.ExecuteNonQuery();
            }
        }

        public void ExcluirUsuario(int codAcesso)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand("DELETE FROM sys_usuarios WHERE codacesso=@id;", conn))
            {
                cmd.Parameters.AddWithValue("@id", codAcesso);
                cmd.ExecuteNonQuery();
            }
        }

        public NivelAcesso ObterNivel(int codNivel)
        {
            const string sql = "SELECT * FROM sys_niveis WHERE codnivel = @id LIMIT 1;";
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", codNivel);
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? MapNivel(r) : null;
            }
        }

        public List<NivelAcesso> ListarNiveis(string filtro = "")
        {
            var list = new List<NivelAcesso>();
            string sql = "SELECT * FROM sys_niveis";
            if (!string.IsNullOrWhiteSpace(filtro)) sql += " WHERE descricao LIKE @f";
            sql += " ORDER BY codnivel;";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                if (!string.IsNullOrWhiteSpace(filtro))
                    cmd.Parameters.AddWithValue("@f", "%" + filtro.Trim() + "%");
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(MapNivel(r));
            }
            return list;
        }

        public int SalvarNivel(NivelAcesso n)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            {
                if (n.CodNivel <= 0)
                {
                    const string ins = @"INSERT INTO sys_niveis
                        (descricao, cadastro, proposta, creceber, cpagar, utilitario, produtividade, estoque, consumo, formulacao, financeiro, folha)
                        VALUES (@d, @cad, @prop, @cr, @cp, @ut, @prod, @est, @cons, @form, @fin, @fol); SELECT LAST_INSERT_ID();";
                    using (var cmd = new MySqlCommand(ins, conn))
                    {
                        BindNivelParams(cmd, n);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                else
                {
                    const string upd = @"UPDATE sys_niveis SET
                        descricao=@d, cadastro=@cad, proposta=@prop, creceber=@cr, cpagar=@cp, utilitario=@ut,
                        produtividade=@prod, estoque=@est, consumo=@cons, formulacao=@form, financeiro=@fin, folha=@fol
                        WHERE codnivel=@id;";
                    using (var cmd = new MySqlCommand(upd, conn))
                    {
                        BindNivelParams(cmd, n);
                        cmd.Parameters.AddWithValue("@id", n.CodNivel);
                        cmd.ExecuteNonQuery();
                        return n.CodNivel;
                    }
                }
            }
        }

        public void ExcluirNivel(int codNivel)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand("DELETE FROM sys_niveis WHERE codnivel=@id;", conn))
            {
                cmd.Parameters.AddWithValue("@id", codNivel);
                cmd.ExecuteNonQuery();
            }
        }

        public void RegistrarAudit(string usuario, string modulo, string acao, string detalhes = null)
        {
            try
            {
                const string sql = "INSERT INTO sys_audit_log (usuario, modulo, acao, detalhes) VALUES (@u, @m, @a, @d);";
                using (var conn = DbConnectionFactory.CreateOpenConnection())
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@u", DbConnectionFactory.DbNullIfEmpty(usuario));
                    cmd.Parameters.AddWithValue("@m", DbConnectionFactory.DbNullIfEmpty(modulo));
                    cmd.Parameters.AddWithValue("@a", acao ?? "");
                    cmd.Parameters.AddWithValue("@d", DbConnectionFactory.DbNullIfEmpty(detalhes));
                    cmd.ExecuteNonQuery();
                }
            }
            catch
            {
                // Nao interrompe operacao principal se auditoria falhar
            }
        }

        public List<AuditLogItem> ListarAudit(DateTime? de, DateTime? ate, string usuario, string modulo, int limit = 500)
        {
            var list = new List<AuditLogItem>();
            var where = new List<string>();
            if (de.HasValue) where.Add("data_hora >= @de");
            if (ate.HasValue) where.Add("data_hora <= @ate");
            if (!string.IsNullOrWhiteSpace(usuario)) where.Add("usuario LIKE @u");
            if (!string.IsNullOrWhiteSpace(modulo)) where.Add("modulo LIKE @m");

            string sql = "SELECT id, data_hora, usuario, modulo, acao, detalhes FROM sys_audit_log";
            if (where.Count > 0) sql += " WHERE " + string.Join(" AND ", where);
            sql += $" ORDER BY id DESC LIMIT {limit};";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                if (de.HasValue) cmd.Parameters.AddWithValue("@de", de.Value.Date);
                if (ate.HasValue) cmd.Parameters.AddWithValue("@ate", ate.Value.Date.AddDays(1).AddSeconds(-1));
                if (!string.IsNullOrWhiteSpace(usuario)) cmd.Parameters.AddWithValue("@u", "%" + usuario.Trim() + "%");
                if (!string.IsNullOrWhiteSpace(modulo)) cmd.Parameters.AddWithValue("@m", "%" + modulo.Trim() + "%");
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new AuditLogItem
                        {
                            Id = r.GetInt64(r.GetOrdinal("id")),
                            DataHora = r.GetDateTime(r.GetOrdinal("data_hora")),
                            Usuario = DbConnectionFactory.GetStr(r, "usuario"),
                            Modulo = DbConnectionFactory.GetStr(r, "modulo"),
                            Acao = DbConnectionFactory.GetStr(r, "acao"),
                            Detalhes = DbConnectionFactory.GetStr(r, "detalhes")
                        });
                    }
                }
            }
            return list;
        }

        public Dictionary<string, long> ObterResumoDashboard()
        {
            var dict = new Dictionary<string, long>();
            var queries = new[]
            {
                new[] { "Clientes", "SELECT COUNT(*) FROM cad_clientes" },
                new[] { "Fornecedores", "SELECT COUNT(*) FROM cad_fornecedores" },
                new[] { "Produtos", "SELECT COUNT(*) FROM cad_produtos" },
                new[] { "Cores", "SELECT COUNT(*) FROM cad_cores" },
                new[] { "Funcionarios", "SELECT COUNT(*) FROM rh_funcionarios" },
                new[] { "Propostas", "SELECT COUNT(*) FROM com_propostas" },
                new[] { "PedidosOS", "SELECT COUNT(*) FROM com_pedidos" },
                new[] { "ContasReceber", "SELECT COUNT(*) FROM fin_contas_receber" },
                new[] { "ContasPagar", "SELECT COUNT(*) FROM fin_contas_pagar" },
                new[] { "ControleHoras", "SELECT COUNT(*) FROM rh_controle_horas" }
            };

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            {
                foreach (var q in queries)
                {
                    try
                    {
                        using (var cmd = new MySqlCommand(q[1], conn))
                            dict[q[0]] = Convert.ToInt64(cmd.ExecuteScalar());
                    }
                    catch
                    {
                        dict[q[0]] = 0;
                    }
                }
            }
            return dict;
        }

        private static NivelAcesso MapNivel(MySqlDataReader r)
        {
            return new NivelAcesso
            {
                CodNivel = DbConnectionFactory.GetInt(r, "codnivel"),
                Descricao = DbConnectionFactory.GetStr(r, "descricao"),
                Cadastro = DbConnectionFactory.GetBool(r, "cadastro"),
                Proposta = DbConnectionFactory.GetBool(r, "proposta"),
                CReceber = DbConnectionFactory.GetBool(r, "creceber"),
                CPagar = DbConnectionFactory.GetBool(r, "cpagar"),
                Utilitario = DbConnectionFactory.GetBool(r, "utilitario"),
                Produtividade = DbConnectionFactory.GetBool(r, "produtividade"),
                Estoque = DbConnectionFactory.GetBool(r, "estoque"),
                Consumo = DbConnectionFactory.GetBool(r, "consumo"),
                Formulacao = DbConnectionFactory.GetBool(r, "formulacao"),
                Financeiro = DbConnectionFactory.GetBool(r, "financeiro"),
                Folha = DbConnectionFactory.GetBool(r, "folha")
            };
        }

        private static void BindNivelParams(MySqlCommand cmd, NivelAcesso n)
        {
            cmd.Parameters.AddWithValue("@d", n.Descricao.Trim());
            cmd.Parameters.AddWithValue("@cad", n.Cadastro ? 1 : 0);
            cmd.Parameters.AddWithValue("@prop", n.Proposta ? 1 : 0);
            cmd.Parameters.AddWithValue("@cr", n.CReceber ? 1 : 0);
            cmd.Parameters.AddWithValue("@cp", n.CPagar ? 1 : 0);
            cmd.Parameters.AddWithValue("@ut", n.Utilitario ? 1 : 0);
            cmd.Parameters.AddWithValue("@prod", n.Produtividade ? 1 : 0);
            cmd.Parameters.AddWithValue("@est", n.Estoque ? 1 : 0);
            cmd.Parameters.AddWithValue("@cons", n.Consumo ? 1 : 0);
            cmd.Parameters.AddWithValue("@form", n.Formulacao ? 1 : 0);
            cmd.Parameters.AddWithValue("@fin", n.Financeiro ? 1 : 0);
            cmd.Parameters.AddWithValue("@fol", n.Folha ? 1 : 0);
        }
    }
}
