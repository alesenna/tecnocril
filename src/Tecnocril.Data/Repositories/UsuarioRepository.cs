using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class UsuarioRepository
    {
        private readonly DbConnectionFactory _factory;
        private readonly PerfilAcessoRepository _perfilRepo;

        public UsuarioRepository(DbConnectionFactory factory)
        {
            _factory = factory;
            _perfilRepo = new PerfilAcessoRepository(factory);
        }

        public async Task<Usuario> BuscarPorLoginAsync(string login)
        {
            const string sql = @"
SELECT codacesso AS CodAcesso, usuario AS Login, senha AS Senha,
       nivel AS NivelDescricao, codnivel AS CodNivel
FROM sys_usuarios
WHERE UPPER(TRIM(usuario)) = UPPER(TRIM(@Login))
LIMIT 1;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var u = await conn.QueryFirstOrDefaultAsync<Usuario>(sql, new { Login = login ?? string.Empty });
                if (u != null && u.CodNivel.HasValue)
                    u.Perfil = await _perfilRepo.ObterPorIdAsync(u.CodNivel.Value);
                return u;
            }
        }

        public async Task<List<Usuario>> ListarAsync(string filtro = "")
        {
            const string sql = @"
SELECT codacesso AS CodAcesso, usuario AS Login, senha AS Senha,
       nivel AS NivelDescricao, codnivel AS CodNivel
FROM sys_usuarios
WHERE (@Filtro = '' OR usuario LIKE @Like OR nivel LIKE @Like)
ORDER BY usuario;";
            string f = (filtro ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var rows = await conn.QueryAsync<Usuario>(sql, new { Filtro = f, Like = "%" + f + "%" });
                return rows.ToList();
            }
        }

        public async Task<int> InserirAsync(Usuario u)
        {
            const string sql = @"
INSERT INTO sys_usuarios (usuario, senha, nivel, codnivel)
VALUES (@Login, @Senha, @NivelDescricao, @CodNivel);
SELECT LAST_INSERT_ID();";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return await conn.ExecuteScalarAsync<int>(sql, u);
            }
        }

        public async Task AtualizarAsync(Usuario u, bool atualizarSenha)
        {
            string sql = atualizarSenha
                ? "UPDATE sys_usuarios SET usuario=@Login, senha=@Senha, nivel=@NivelDescricao, codnivel=@CodNivel WHERE codacesso=@CodAcesso;"
                : "UPDATE sys_usuarios SET usuario=@Login, nivel=@NivelDescricao, codnivel=@CodNivel WHERE codacesso=@CodAcesso;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync(sql, u);
            }
        }

        public async Task AtualizarSenhaAsync(int codAcesso, string senhaHash)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("UPDATE sys_usuarios SET senha=@Senha WHERE codacesso=@Id;", new { Senha = senhaHash, Id = codAcesso });
            }
        }

        public async Task ExcluirAsync(int codAcesso)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM sys_usuarios WHERE codacesso=@Id;", new { Id = codAcesso });
            }
        }

        public async Task GravarLogAsync(string usuario, string modulo, string acao, string detalhes = null)
        {
            try
            {
                const string sql = "INSERT INTO sys_audit_log (usuario, modulo, acao, detalhes) VALUES (@Usuario, @Modulo, @Acao, @Detalhes);";
                using (var conn = _factory.CreateConnection())
                {
                    await conn.OpenAsync();
                    await conn.ExecuteAsync(sql, new { Usuario = usuario, Modulo = modulo, Acao = acao, Detalhes = detalhes });
                }
            }
            catch { }
        }

        public Task RegistrarAuditAsync(string usuario, string acao, string entidade, string registroId, string detalhes) =>
            GravarLogAsync(usuario, entidade, $"{acao}#{registroId}", detalhes);
    }
}
