using System;
using System.Collections.Generic;
using MySqlConnector;
using TecnocrilERP.Data;
using TecnocrilERP.Models;

namespace TecnocrilERP.Repositories
{
    public class FuncionarioRepository
    {
        private static bool _cpfColumnChecked;

        private static void EnsureCpfColumnLength(MySqlConnection conn)
        {
            if (_cpfColumnChecked) return;
            _cpfColumnChecked = true;
            try
            {
                using (var cmd = new MySqlCommand("ALTER TABLE rh_funcionarios MODIFY COLUMN cpf VARCHAR(18) NULL;", conn))
                    cmd.ExecuteNonQuery();
            }
            catch { /* ignora se nao tiver privilegio DDL */ }
        }

        public List<Funcionario> Listar(string filtro = "", bool somenteAtivos = false, int limit = 500)
        {
            var list = new List<Funcionario>();
            var where = new List<string>();
            if (!string.IsNullOrWhiteSpace(filtro))
                where.Add("(nome LIKE @f OR cpf LIKE @f OR chapa LIKE @f OR funcao LIKE @f OR setor LIKE @f)");
            if (somenteAtivos)
                where.Add("(datademissao IS NULL AND UPPER(COALESCE(ativo, 'ATIVO')) NOT LIKE '%INAT%' AND UPPER(COALESCE(ativo, 'ATIVO')) NOT LIKE '%DEMIT%')");

            string sql = "SELECT * FROM rh_funcionarios";
            if (where.Count > 0) sql += " WHERE " + string.Join(" AND ", where);
            sql += $" ORDER BY nome LIMIT {limit};";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                if (!string.IsNullOrWhiteSpace(filtro))
                    cmd.Parameters.AddWithValue("@f", "%" + filtro.Trim() + "%");
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public int Salvar(Funcionario f)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            {
                EnsureCpfColumnLength(conn);
                if (f.CodFunc <= 0)
                {
                    const string sql = @"INSERT INTO rh_funcionarios
                        (nome, cpf, rg, orgaoemissor, dataemissao, ufemissor, tipologradouro, endresid, numero, comp,
                         bairro, cep, cidade, uf, email, tel, celular, dataadmissao, datademissao, data_nascimento,
                         tipofunc, comissionado, comissao, numctps, seriectps, numpis, obsfunc, setor, funcao, atividade,
                         horastrabalhadas, salhora, chapa, ativo, posicao, salfamilia, conta01, conta02,
                         valetransporte, filiadosindicato, valor_sindicato, status, filhode, nacionalidade, grauescolaridade)
                        VALUES
                        (@nome, @cpf, @rg, @org, @dtem, @ufe, @tplog, @end, @num, @comp,
                         @bai, @cep, @cid, @uf, @email, @tel, @cel, @dtadm, @dtdem, @dtnasc,
                         @tpfunc, @comiss, @com, @ctps, @serie, @pis, @obs, @setor, @funcao, @ativ,
                         @horas, @salh, @chapa, @ativo, @pos, @salfam, @c1, @c2,
                         @vt, @sind, @vsind, @status, @filho, @nac, @esc);
                        SELECT LAST_INSERT_ID();";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        Bind(cmd, f);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                else
                {
                    const string sql = @"UPDATE rh_funcionarios SET
                        nome=@nome, cpf=@cpf, rg=@rg, orgaoemissor=@org, dataemissao=@dtem, ufemissor=@ufe,
                        tipologradouro=@tplog, endresid=@end, numero=@num, comp=@comp, bairro=@bai, cep=@cep,
                        cidade=@cid, uf=@uf, email=@email, tel=@tel, celular=@cel, dataadmissao=@dtadm,
                        datademissao=@dtdem, data_nascimento=@dtnasc, tipofunc=@tpfunc, comissionado=@comiss,
                        comissao=@com, numctps=@ctps, seriectps=@serie, numpis=@pis, obsfunc=@obs, setor=@setor,
                        funcao=@funcao, atividade=@ativ, horastrabalhadas=@horas, salhora=@salh, chapa=@chapa,
                        ativo=@ativo, posicao=@pos, salfamilia=@salfam, conta01=@c1, conta02=@c2,
                        valetransporte=@vt, filiadosindicato=@sind, valor_sindicato=@vsind, status=@status,
                        filhode=@filho, nacionalidade=@nac, grauescolaridade=@esc
                        WHERE codfunc=@id;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        Bind(cmd, f);
                        cmd.Parameters.AddWithValue("@id", f.CodFunc);
                        cmd.ExecuteNonQuery();
                        return f.CodFunc;
                    }
                }
            }
        }

        public void Excluir(int codFunc)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand("DELETE FROM rh_funcionarios WHERE codfunc=@id;", conn))
            {
                cmd.Parameters.AddWithValue("@id", codFunc);
                cmd.ExecuteNonQuery();
            }
        }

        // --- Dependentes ---
        public List<FuncionarioDependente> ListarDependentes(int codFunc)
        {
            var list = new List<FuncionarioDependente>();
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand("SELECT * FROM rh_funcionario_dependentes WHERE codfunc=@id ORDER BY nome;", conn))
            {
                cmd.Parameters.AddWithValue("@id", codFunc);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new FuncionarioDependente
                        {
                            CodDependente = DbConnectionFactory.GetInt(r, "coddependente"),
                            CodFunc = DbConnectionFactory.GetInt(r, "codfunc"),
                            Nome = DbConnectionFactory.GetStr(r, "nome"),
                            DataNasc = DbConnectionFactory.GetNullableDate(r, "datanasc"),
                            Sexo = DbConnectionFactory.GetStr(r, "sexo")
                        });
                    }
                }
            }
            return list;
        }

        public void AdicionarDependente(FuncionarioDependente d)
        {
            const string sql = "INSERT INTO rh_funcionario_dependentes (codfunc, nome, datanasc, sexo) VALUES (@cf, @n, @dn, @s);";
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@cf", d.CodFunc);
                cmd.Parameters.AddWithValue("@n", d.Nome.Trim());
                cmd.Parameters.AddWithValue("@dn", (object)d.DataNasc ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@s", DbConnectionFactory.DbNullIfEmpty(d.Sexo));
                cmd.ExecuteNonQuery();
            }
        }

        public void RemoverDependente(int codDependente)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand("DELETE FROM rh_funcionario_dependentes WHERE coddependente=@id;", conn))
            {
                cmd.Parameters.AddWithValue("@id", codDependente);
                cmd.ExecuteNonQuery();
            }
        }

        // --- Especialidades ---
        public List<FuncionarioEspecialidade> ListarEspecialidades(int codFunc)
        {
            var list = new List<FuncionarioEspecialidade>();
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand("SELECT * FROM rh_funcionario_especialidades WHERE codfunc=@id ORDER BY descricao;", conn))
            {
                cmd.Parameters.AddWithValue("@id", codFunc);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new FuncionarioEspecialidade
                        {
                            Codigo = DbConnectionFactory.GetInt(r, "codigo"),
                            CodFunc = DbConnectionFactory.GetInt(r, "codfunc"),
                            Descricao = DbConnectionFactory.GetStr(r, "descricao")
                        });
                    }
                }
            }
            return list;
        }

        public void AdicionarEspecialidade(int codFunc, string descricao)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand("INSERT INTO rh_funcionario_especialidades (codfunc, descricao) VALUES (@cf, @d);", conn))
            {
                cmd.Parameters.AddWithValue("@cf", codFunc);
                cmd.Parameters.AddWithValue("@d", descricao.Trim());
                cmd.ExecuteNonQuery();
            }
        }

        public void RemoverEspecialidade(int codigo)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand("DELETE FROM rh_funcionario_especialidades WHERE codigo=@id;", conn))
            {
                cmd.Parameters.AddWithValue("@id", codigo);
                cmd.ExecuteNonQuery();
            }
        }

        // --- Ocorrencias ---
        public List<FuncionarioOcorrencia> ListarOcorrencias(int codFunc)
        {
            var list = new List<FuncionarioOcorrencia>();
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand("SELECT * FROM rh_funcionario_ocorrencias WHERE codfunc=@id ORDER BY data DESC, codigo DESC;", conn))
            {
                cmd.Parameters.AddWithValue("@id", codFunc);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new FuncionarioOcorrencia
                        {
                            Codigo = DbConnectionFactory.GetInt(r, "codigo"),
                            CodFunc = DbConnectionFactory.GetInt(r, "codfunc"),
                            Data = DbConnectionFactory.GetNullableDate(r, "data"),
                            Tipo = DbConnectionFactory.GetStr(r, "tipo"),
                            Descricao = DbConnectionFactory.GetStr(r, "descricao")
                        });
                    }
                }
            }
            return list;
        }

        public void AdicionarOcorrencia(FuncionarioOcorrencia o)
        {
            const string sql = "INSERT INTO rh_funcionario_ocorrencias (codfunc, data, tipo, descricao) VALUES (@cf, @dt, @tp, @d);";
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@cf", o.CodFunc);
                cmd.Parameters.AddWithValue("@dt", (object)o.Data ?? DateTime.Today);
                cmd.Parameters.AddWithValue("@tp", DbConnectionFactory.DbNullIfEmpty(o.Tipo));
                cmd.Parameters.AddWithValue("@d", o.Descricao.Trim());
                cmd.ExecuteNonQuery();
            }
        }

        public void RemoverOcorrencia(int codigo)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand("DELETE FROM rh_funcionario_ocorrencias WHERE codigo=@id;", conn))
            {
                cmd.Parameters.AddWithValue("@id", codigo);
                cmd.ExecuteNonQuery();
            }
        }

        // --- Cargos / Funcoes ---
        public List<FuncaoCargo> ListarFuncoes(string filtro = "")
        {
            var list = new List<FuncaoCargo>();
            string sql = "SELECT * FROM rh_funcoes";
            if (!string.IsNullOrWhiteSpace(filtro)) sql += " WHERE descricao LIKE @f OR codigofuncao LIKE @f";
            sql += " ORDER BY descricao;";
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                if (!string.IsNullOrWhiteSpace(filtro)) cmd.Parameters.AddWithValue("@f", "%" + filtro.Trim() + "%");
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new FuncaoCargo
                        {
                            CodFuncao = DbConnectionFactory.GetInt(r, "codfuncao"),
                            CodigoFuncao = DbConnectionFactory.GetStr(r, "codigofuncao"),
                            Descricao = DbConnectionFactory.GetStr(r, "descricao"),
                            ValorHora = DbConnectionFactory.GetDec(r, "valorhora"),
                            Obs = DbConnectionFactory.GetStr(r, "obs")
                        });
                    }
                }
            }
            return list;
        }

        public int SalvarFuncao(FuncaoCargo f)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            {
                if (f.CodFuncao <= 0)
                {
                    const string sql = "INSERT INTO rh_funcoes (codigofuncao, descricao, valorhora, obs) VALUES (@cf, @d, @vh, @o); SELECT LAST_INSERT_ID();";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@cf", DbConnectionFactory.DbNullIfEmpty(f.CodigoFuncao));
                        cmd.Parameters.AddWithValue("@d", f.Descricao.Trim());
                        cmd.Parameters.AddWithValue("@vh", f.ValorHora);
                        cmd.Parameters.AddWithValue("@o", DbConnectionFactory.DbNullIfEmpty(f.Obs));
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                else
                {
                    const string sql = "UPDATE rh_funcoes SET codigofuncao=@cf, descricao=@d, valorhora=@vh, obs=@o WHERE codfuncao=@id;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@cf", DbConnectionFactory.DbNullIfEmpty(f.CodigoFuncao));
                        cmd.Parameters.AddWithValue("@d", f.Descricao.Trim());
                        cmd.Parameters.AddWithValue("@vh", f.ValorHora);
                        cmd.Parameters.AddWithValue("@o", DbConnectionFactory.DbNullIfEmpty(f.Obs));
                        cmd.Parameters.AddWithValue("@id", f.CodFuncao);
                        cmd.ExecuteNonQuery();
                        return f.CodFuncao;
                    }
                }
            }
        }

        public void ExcluirFuncao(int codFuncao)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand("DELETE FROM rh_funcoes WHERE codfuncao=@id;", conn))
            {
                cmd.Parameters.AddWithValue("@id", codFuncao);
                cmd.ExecuteNonQuery();
            }
        }

        // --- Setores ---
        public List<SetorEmpresa> ListarSetores(string filtro = "")
        {
            var list = new List<SetorEmpresa>();
            string sql = "SELECT * FROM rh_setores";
            if (!string.IsNullOrWhiteSpace(filtro)) sql += " WHERE descricao LIKE @f OR codigosetor LIKE @f";
            sql += " ORDER BY descricao;";
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                if (!string.IsNullOrWhiteSpace(filtro)) cmd.Parameters.AddWithValue("@f", "%" + filtro.Trim() + "%");
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new SetorEmpresa
                        {
                            CodSetor = DbConnectionFactory.GetInt(r, "codsetor"),
                            CodigoSetor = DbConnectionFactory.GetStr(r, "codigosetor"),
                            Descricao = DbConnectionFactory.GetStr(r, "descricao"),
                            Obs = DbConnectionFactory.GetStr(r, "obs")
                        });
                    }
                }
            }
            return list;
        }

        public int SalvarSetor(SetorEmpresa s)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            {
                if (s.CodSetor <= 0)
                {
                    const string sql = "INSERT INTO rh_setores (codigosetor, descricao, obs) VALUES (@cs, @d, @o); SELECT LAST_INSERT_ID();";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@cs", DbConnectionFactory.DbNullIfEmpty(s.CodigoSetor));
                        cmd.Parameters.AddWithValue("@d", s.Descricao.Trim());
                        cmd.Parameters.AddWithValue("@o", DbConnectionFactory.DbNullIfEmpty(s.Obs));
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                else
                {
                    const string sql = "UPDATE rh_setores SET codigosetor=@cs, descricao=@d, obs=@o WHERE codsetor=@id;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@cs", DbConnectionFactory.DbNullIfEmpty(s.CodigoSetor));
                        cmd.Parameters.AddWithValue("@d", s.Descricao.Trim());
                        cmd.Parameters.AddWithValue("@o", DbConnectionFactory.DbNullIfEmpty(s.Obs));
                        cmd.Parameters.AddWithValue("@id", s.CodSetor);
                        cmd.ExecuteNonQuery();
                        return s.CodSetor;
                    }
                }
            }
        }

        public void ExcluirSetor(int codSetor)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand("DELETE FROM rh_setores WHERE codsetor=@id;", conn))
            {
                cmd.Parameters.AddWithValue("@id", codSetor);
                cmd.ExecuteNonQuery();
            }
        }

        private static Funcionario Map(MySqlDataReader r) => new Funcionario
        {
            CodFunc = DbConnectionFactory.GetInt(r, "codfunc"),
            Nome = DbConnectionFactory.GetStr(r, "nome"),
            Cpf = DbConnectionFactory.GetStr(r, "cpf"),
            Rg = DbConnectionFactory.GetStr(r, "rg"),
            OrgaoEmissor = DbConnectionFactory.GetStr(r, "orgaoemissor"),
            DataEmissao = DbConnectionFactory.GetNullableDate(r, "dataemissao"),
            UfEmissor = DbConnectionFactory.GetStr(r, "ufemissor"),
            TipoLogradouro = DbConnectionFactory.GetStr(r, "tipologradouro"),
            EndResid = DbConnectionFactory.GetStr(r, "endresid"),
            Numero = DbConnectionFactory.GetStr(r, "numero"),
            Comp = DbConnectionFactory.GetStr(r, "comp"),
            Bairro = DbConnectionFactory.GetStr(r, "bairro"),
            Cep = DbConnectionFactory.GetStr(r, "cep"),
            Cidade = DbConnectionFactory.GetStr(r, "cidade"),
            Uf = DbConnectionFactory.GetStr(r, "uf"),
            Email = DbConnectionFactory.GetStr(r, "email"),
            Tel = DbConnectionFactory.GetStr(r, "tel"),
            Celular = DbConnectionFactory.GetStr(r, "celular"),
            DataAdmissao = DbConnectionFactory.GetNullableDate(r, "dataadmissao"),
            DataDemissao = DbConnectionFactory.GetNullableDate(r, "datademissao"),
            DataNascimento = DbConnectionFactory.GetNullableDate(r, "data_nascimento"),
            TipoFunc = DbConnectionFactory.GetStr(r, "tipofunc"),
            Comissionado = DbConnectionFactory.GetStr(r, "comissionado"),
            Comissao = DbConnectionFactory.GetDec(r, "comissao"),
            NumCtps = DbConnectionFactory.GetStr(r, "numctps"),
            SerieCtps = DbConnectionFactory.GetStr(r, "seriectps"),
            NumPis = DbConnectionFactory.GetStr(r, "numpis"),
            ObsFunc = DbConnectionFactory.GetStr(r, "obsfunc"),
            Setor = DbConnectionFactory.GetStr(r, "setor"),
            Funcao = DbConnectionFactory.GetStr(r, "funcao"),
            Atividade = DbConnectionFactory.GetStr(r, "atividade"),
            HorasTrabalhadas = DbConnectionFactory.GetStr(r, "horastrabalhadas"),
            SalHora = DbConnectionFactory.GetDec(r, "salhora"),
            Chapa = DbConnectionFactory.GetStr(r, "chapa"),
            Ativo = DbConnectionFactory.GetStr(r, "ativo"),
            Posicao = DbConnectionFactory.GetStr(r, "posicao"),
            SalFamilia = DbConnectionFactory.GetInt(r, "salfamilia"),
            Conta01 = DbConnectionFactory.GetStr(r, "conta01"),
            Conta02 = DbConnectionFactory.GetStr(r, "conta02"),
            ValeTransporte = DbConnectionFactory.GetStr(r, "valetransporte"),
            FiliadoSindicato = DbConnectionFactory.GetStr(r, "filiadosindicato"),
            ValorSindicato = DbConnectionFactory.GetDec(r, "valor_sindicato"),
            Status = DbConnectionFactory.GetStr(r, "status"),
            FilhoDe = DbConnectionFactory.GetStr(r, "filhode"),
            Nacionalidade = DbConnectionFactory.GetStr(r, "nacionalidade"),
            GrauEscolaridade = DbConnectionFactory.GetStr(r, "grauescolaridade")
        };

        private static void Bind(MySqlCommand cmd, Funcionario f)
        {
            cmd.Parameters.AddWithValue("@nome", DbConnectionFactory.DbNullIfEmpty(f.Nome));
            cmd.Parameters.AddWithValue("@cpf", DbConnectionFactory.DbNullIfEmpty(f.Cpf));
            cmd.Parameters.AddWithValue("@rg", DbConnectionFactory.DbNullIfEmpty(f.Rg));
            cmd.Parameters.AddWithValue("@org", DbConnectionFactory.DbNullIfEmpty(f.OrgaoEmissor));
            cmd.Parameters.AddWithValue("@dtem", (object)f.DataEmissao ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ufe", DbConnectionFactory.DbNullIfEmpty(f.UfEmissor));
            cmd.Parameters.AddWithValue("@tplog", DbConnectionFactory.DbNullIfEmpty(f.TipoLogradouro));
            cmd.Parameters.AddWithValue("@end", DbConnectionFactory.DbNullIfEmpty(f.EndResid));
            cmd.Parameters.AddWithValue("@num", DbConnectionFactory.DbNullIfEmpty(f.Numero));
            cmd.Parameters.AddWithValue("@comp", DbConnectionFactory.DbNullIfEmpty(f.Comp));
            cmd.Parameters.AddWithValue("@bai", DbConnectionFactory.DbNullIfEmpty(f.Bairro));
            cmd.Parameters.AddWithValue("@cep", DbConnectionFactory.DbNullIfEmpty(f.Cep));
            cmd.Parameters.AddWithValue("@cid", DbConnectionFactory.DbNullIfEmpty(f.Cidade));
            cmd.Parameters.AddWithValue("@uf", DbConnectionFactory.DbNullIfEmpty(f.Uf));
            cmd.Parameters.AddWithValue("@email", DbConnectionFactory.DbNullIfEmpty(f.Email));
            cmd.Parameters.AddWithValue("@tel", DbConnectionFactory.DbNullIfEmpty(f.Tel));
            cmd.Parameters.AddWithValue("@cel", DbConnectionFactory.DbNullIfEmpty(f.Celular));
            cmd.Parameters.AddWithValue("@dtadm", (object)f.DataAdmissao ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@dtdem", (object)f.DataDemissao ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@dtnasc", (object)f.DataNascimento ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@tpfunc", DbConnectionFactory.DbNullIfEmpty(f.TipoFunc));
            cmd.Parameters.AddWithValue("@comiss", DbConnectionFactory.DbNullIfEmpty(f.Comissionado));
            cmd.Parameters.AddWithValue("@com", f.Comissao);
            cmd.Parameters.AddWithValue("@ctps", DbConnectionFactory.DbNullIfEmpty(f.NumCtps));
            cmd.Parameters.AddWithValue("@serie", DbConnectionFactory.DbNullIfEmpty(f.SerieCtps));
            cmd.Parameters.AddWithValue("@pis", DbConnectionFactory.DbNullIfEmpty(f.NumPis));
            cmd.Parameters.AddWithValue("@obs", DbConnectionFactory.DbNullIfEmpty(f.ObsFunc));
            cmd.Parameters.AddWithValue("@setor", DbConnectionFactory.DbNullIfEmpty(f.Setor));
            cmd.Parameters.AddWithValue("@funcao", DbConnectionFactory.DbNullIfEmpty(f.Funcao));
            cmd.Parameters.AddWithValue("@ativ", DbConnectionFactory.DbNullIfEmpty(f.Atividade));
            cmd.Parameters.AddWithValue("@horas", DbConnectionFactory.DbNullIfEmpty(f.HorasTrabalhadas));
            cmd.Parameters.AddWithValue("@salh", f.SalHora);
            cmd.Parameters.AddWithValue("@chapa", DbConnectionFactory.DbNullIfEmpty(f.Chapa));
            cmd.Parameters.AddWithValue("@ativo", DbConnectionFactory.DbNullIfEmpty(f.Ativo));
            cmd.Parameters.AddWithValue("@pos", DbConnectionFactory.DbNullIfEmpty(f.Posicao));
            cmd.Parameters.AddWithValue("@salfam", f.SalFamilia);
            cmd.Parameters.AddWithValue("@c1", DbConnectionFactory.DbNullIfEmpty(f.Conta01));
            cmd.Parameters.AddWithValue("@c2", DbConnectionFactory.DbNullIfEmpty(f.Conta02));
            cmd.Parameters.AddWithValue("@vt", DbConnectionFactory.DbNullIfEmpty(f.ValeTransporte));
            cmd.Parameters.AddWithValue("@sind", DbConnectionFactory.DbNullIfEmpty(f.FiliadoSindicato));
            cmd.Parameters.AddWithValue("@vsind", f.ValorSindicato);
            cmd.Parameters.AddWithValue("@status", DbConnectionFactory.DbNullIfEmpty(f.Status));
            cmd.Parameters.AddWithValue("@filho", DbConnectionFactory.DbNullIfEmpty(f.FilhoDe));
            cmd.Parameters.AddWithValue("@nac", DbConnectionFactory.DbNullIfEmpty(f.Nacionalidade));
            cmd.Parameters.AddWithValue("@esc", DbConnectionFactory.DbNullIfEmpty(f.GrauEscolaridade));
        }
    }
}
