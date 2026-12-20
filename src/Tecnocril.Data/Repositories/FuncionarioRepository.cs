using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Tecnocril.Domain.Entities;

namespace Tecnocril.Data.Repositories
{
    public sealed class FuncionarioRepository
    {
        private readonly DbConnectionFactory _factory;
        private static bool _cpfColumnChecked;

        public FuncionarioRepository(DbConnectionFactory factory) => _factory = factory;

        private static async Task EnsureCpfColumnLengthAsync(MySqlConnector.MySqlConnection conn)
        {
            if (_cpfColumnChecked) return;
            _cpfColumnChecked = true;
            try
            {
                await conn.ExecuteAsync("ALTER TABLE rh_funcionarios MODIFY COLUMN cpf VARCHAR(18) NULL;");
            }
            catch { }
        }

        public async Task<List<Funcionario>> ListarAsync(string filtro = "", bool somenteAtivos = false, int limit = 500)
        {
            const string sql = @"
SELECT codfunc AS CodFunc, nome AS Nome, cpf AS Cpf, rg AS Rg, orgaoemissor AS OrgaoEmissor,
       dataemissao AS DataEmissao, ufemissor AS UfEmissor, tipologradouro AS TipoLogradouro,
       endresid AS EndResid, numero AS Numero, comp AS Comp, bairro AS Bairro, cep AS Cep,
       cidade AS Cidade, uf AS Uf, email AS Email, tel AS Tel, celular AS Celular,
       dataadmissao AS DataAdmissao, datademissao AS DataDemissao, data_nascimento AS DataNascimento,
       tipofunc AS TipoFunc, comissionado AS Comissionado, comissao AS Comissao,
       numctps AS NumCtps, seriectps AS SerieCtps, numpis AS NumPis, obsfunc AS ObsFunc,
       setor AS Setor, funcao AS Funcao, atividade AS Atividade, horastrabalhadas AS HorasTrabalhadas,
       salhora AS SalHora, chapa AS Chapa, ativo AS Ativo, posicao AS Posicao, salfamilia AS SalFamilia,
       conta01 AS Conta01, conta02 AS Conta02, valetransporte AS ValeTransporte,
       filiadosindicato AS FiliadoSindicato, valor_sindicato AS ValorSindicato, status AS Status,
       filhode AS FilhoDe, nacionalidade AS Nacionalidade, grauescolaridade AS GrauEscolaridade
FROM rh_funcionarios
WHERE (@Filtro = '' OR nome LIKE @Like OR cpf LIKE @Like OR chapa LIKE @Like OR funcao LIKE @Like OR setor LIKE @Like)
  AND (@SomenteAtivos = 0 OR (datademissao IS NULL AND UPPER(COALESCE(ativo, 'ATIVO')) NOT LIKE '%INAT%' AND UPPER(COALESCE(ativo, 'ATIVO')) NOT LIKE '%DEMIT%'))
ORDER BY nome
LIMIT @Limit;";
            string f = (filtro ?? string.Empty).Trim();
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                var rows = await conn.QueryAsync<Funcionario>(sql, new { Filtro = f, Like = "%" + f + "%", SomenteAtivos = somenteAtivos ? 1 : 0, Limit = limit });
                return rows.ToList();
            }
        }

        public async Task<int> InserirAsync(Funcionario f)
        {
            const string sql = @"
INSERT INTO rh_funcionarios
  (nome, cpf, rg, orgaoemissor, dataemissao, ufemissor, tipologradouro, endresid, numero, comp,
   bairro, cep, cidade, uf, email, tel, celular, dataadmissao, datademissao, data_nascimento,
   tipofunc, comissionado, comissao, numctps, seriectps, numpis, obsfunc, setor, funcao, atividade,
   horastrabalhadas, salhora, chapa, ativo, posicao, salfamilia, conta01, conta02,
   valetransporte, filiadosindicato, valor_sindicato, status, filhode, nacionalidade, grauescolaridade)
VALUES
  (@Nome, @Cpf, @Rg, @OrgaoEmissor, @DataEmissao, @UfEmissor, @TipoLogradouro, @EndResid, @Numero, @Comp,
   @Bairro, @Cep, @Cidade, @Uf, @Email, @Tel, @Celular, @DataAdmissao, @DataDemissao, @DataNascimento,
   @TipoFunc, @Comissionado, @Comissao, @NumCtps, @SerieCtps, @NumPis, @ObsFunc, @Setor, @Funcao, @Atividade,
   @HorasTrabalhadas, @SalHora, @Chapa, @Ativo, @Posicao, @SalFamilia, @Conta01, @Conta02,
   @ValeTransporte, @FiliadoSindicato, @ValorSindicato, @Status, @FilhoDe, @Nacionalidade, @GrauEscolaridade);
SELECT LAST_INSERT_ID();";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await EnsureCpfColumnLengthAsync(conn);
                return await conn.ExecuteScalarAsync<int>(sql, f);
            }
        }

        public async Task AtualizarAsync(Funcionario f)
        {
            const string sql = @"
UPDATE rh_funcionarios SET
  nome=@Nome, cpf=@Cpf, rg=@Rg, orgaoemissor=@OrgaoEmissor, dataemissao=@DataEmissao, ufemissor=@UfEmissor,
  tipologradouro=@TipoLogradouro, endresid=@EndResid, numero=@Numero, comp=@Comp, bairro=@Bairro, cep=@Cep,
  cidade=@Cidade, uf=@Uf, email=@Email, tel=@Tel, celular=@Celular, dataadmissao=@DataAdmissao,
  datademissao=@DataDemissao, data_nascimento=@DataNascimento, tipofunc=@TipoFunc, comissionado=@Comissionado,
  comissao=@Comissao, numctps=@NumCtps, seriectps=@SerieCtps, numpis=@NumPis, obsfunc=@ObsFunc,
  setor=@Setor, funcao=@Funcao, atividade=@Atividade, horastrabalhadas=@HorasTrabalhadas, salhora=@SalHora,
  chapa=@Chapa, ativo=@Ativo, posicao=@Posicao, salfamilia=@SalFamilia, conta01=@Conta01, conta02=@Conta02,
  valetransporte=@ValeTransporte, filiadosindicato=@FiliadoSindicato, valor_sindicato=@ValorSindicato,
  status=@Status, filhode=@FilhoDe, nacionalidade=@Nacionalidade, grauescolaridade=@GrauEscolaridade
WHERE codfunc=@CodFunc;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await EnsureCpfColumnLengthAsync(conn);
                await conn.ExecuteAsync(sql, f);
            }
        }

        public async Task ExcluirAsync(int codFunc)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM rh_funcionarios WHERE codfunc=@Id;", new { Id = codFunc });
            }
        }

        // Dependentes
        public async Task<List<FuncionarioDependente>> ListarDependentesAsync(int codFunc)
        {
            const string sql = "SELECT coddependente AS CodDependente, codfunc AS CodFunc, nome AS Nome, datanasc AS DataNasc, sexo AS Sexo FROM rh_funcionario_dependentes WHERE codfunc=@Id ORDER BY nome;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FuncionarioDependente>(sql, new { Id = codFunc })).ToList();
            }
        }

        public async Task AdicionarDependenteAsync(FuncionarioDependente d)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("INSERT INTO rh_funcionario_dependentes (codfunc, nome, datanasc, sexo) VALUES (@CodFunc, @Nome, @DataNasc, @Sexo);", d);
            }
        }

        public async Task RemoverDependenteAsync(int codDependente)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM rh_funcionario_dependentes WHERE coddependente=@Id;", new { Id = codDependente });
            }
        }

        // Especialidades
        public async Task<List<FuncionarioEspecialidade>> ListarEspecialidadesAsync(int codFunc)
        {
            const string sql = "SELECT codigo AS Codigo, codfunc AS CodFunc, descricao AS Descricao FROM rh_funcionario_especialidades WHERE codfunc=@Id ORDER BY descricao;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FuncionarioEspecialidade>(sql, new { Id = codFunc })).ToList();
            }
        }

        public async Task AdicionarEspecialidadeAsync(int codFunc, string descricao)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("INSERT INTO rh_funcionario_especialidades (codfunc, descricao) VALUES (@CodFunc, @Descricao);", new { CodFunc = codFunc, Descricao = descricao });
            }
        }

        public async Task RemoverEspecialidadeAsync(int codigo)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM rh_funcionario_especialidades WHERE codigo=@Id;", new { Id = codigo });
            }
        }

        // Ocorrencias
        public async Task<List<FuncionarioOcorrencia>> ListarOcorrenciasAsync(int codFunc)
        {
            const string sql = "SELECT codigo AS Codigo, codfunc AS CodFunc, data AS Data, tipo AS Tipo, descricao AS Descricao FROM rh_funcionario_ocorrencias WHERE codfunc=@Id ORDER BY data DESC, codigo DESC;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FuncionarioOcorrencia>(sql, new { Id = codFunc })).ToList();
            }
        }

        public async Task AdicionarOcorrenciaAsync(FuncionarioOcorrencia o)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("INSERT INTO rh_funcionario_ocorrencias (codfunc, data, tipo, descricao) VALUES (@CodFunc, @Data, @Tipo, @Descricao);", o);
            }
        }

        public async Task RemoverOcorrenciaAsync(int codigo)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM rh_funcionario_ocorrencias WHERE codigo=@Id;", new { Id = codigo });
            }
        }

        // Cargos / Funcoes
        public async Task<List<FuncaoCargo>> ListarFuncoesAsync()
        {
            const string sql = "SELECT codfuncao AS CodFuncao, codigofuncao AS CodigoFuncao, descricao AS Descricao, valorhora AS ValorHora, obs AS Obs FROM rh_funcoes ORDER BY descricao;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<FuncaoCargo>(sql)).ToList();
            }
        }

        public async Task<int> SalvarFuncaoAsync(FuncaoCargo f)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (f.CodFuncao <= 0)
                    return await conn.ExecuteScalarAsync<int>("INSERT INTO rh_funcoes (codigofuncao, descricao, valorhora, obs) VALUES (@CodigoFuncao, @Descricao, @ValorHora, @Obs); SELECT LAST_INSERT_ID();", f);
                await conn.ExecuteAsync("UPDATE rh_funcoes SET codigofuncao=@CodigoFuncao, descricao=@Descricao, valorhora=@ValorHora, obs=@Obs WHERE codfuncao=@CodFuncao;", f);
                return f.CodFuncao;
            }
        }

        public async Task ExcluirFuncaoAsync(int codFuncao)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM rh_funcoes WHERE codfuncao=@Id;", new { Id = codFuncao });
            }
        }

        // Setores
        public async Task<List<SetorEmpresa>> ListarSetoresAsync()
        {
            const string sql = "SELECT codsetor AS CodSetor, codigosetor AS CodigoSetor, descricao AS Descricao, obs AS Obs FROM rh_setores ORDER BY descricao;";
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                return (await conn.QueryAsync<SetorEmpresa>(sql)).ToList();
            }
        }

        public async Task<int> SalvarSetorAsync(SetorEmpresa s)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                if (s.CodSetor <= 0)
                    return await conn.ExecuteScalarAsync<int>("INSERT INTO rh_setores (codigosetor, descricao, obs) VALUES (@CodigoSetor, @Descricao, @Obs); SELECT LAST_INSERT_ID();", s);
                await conn.ExecuteAsync("UPDATE rh_setores SET codigosetor=@CodigoSetor, descricao=@Descricao, obs=@Obs WHERE codsetor=@CodSetor;", s);
                return s.CodSetor;
            }
        }

        public async Task ExcluirSetorAsync(int codSetor)
        {
            using (var conn = _factory.CreateConnection())
            {
                await conn.OpenAsync();
                await conn.ExecuteAsync("DELETE FROM rh_setores WHERE codsetor=@Id;", new { Id = codSetor });
            }
        }
    }
}
