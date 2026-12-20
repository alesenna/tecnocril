using System;
using System.Collections.Generic;
using MySqlConnector;
using TecnocrilERP.Data;
using TecnocrilERP.Models;

namespace TecnocrilERP.Repositories
{
    public class CorRepository
    {
        public List<CorProduto> Listar(string filtro = "")
        {
            var list = new List<CorProduto>();
            string sql = "SELECT codcor, nome, constru, endrefere, formula, `desc`, traco, codtec, codformulacao FROM cad_cores";
            if (!string.IsNullOrWhiteSpace(filtro))
                sql += " WHERE nome LIKE @f OR constru LIKE @f OR endrefere LIKE @f OR codtec LIKE @f OR CAST(codcor AS CHAR) = @exact";
            sql += " ORDER BY nome;";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    cmd.Parameters.AddWithValue("@f", "%" + filtro.Trim() + "%");
                    cmd.Parameters.AddWithValue("@exact", filtro.Trim());
                }
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new CorProduto
                        {
                            CodCor = DbConnectionFactory.GetInt(r, "codcor"),
                            Nome = DbConnectionFactory.GetStr(r, "nome"),
                            Constru = DbConnectionFactory.GetStr(r, "constru"),
                            EndRefere = DbConnectionFactory.GetStr(r, "endrefere"),
                            Formula = DbConnectionFactory.GetStr(r, "formula"),
                            Desc = DbConnectionFactory.GetStr(r, "desc"),
                            Traco = DbConnectionFactory.GetDec(r, "traco"),
                            CodTec = DbConnectionFactory.GetStr(r, "codtec"),
                            CodFormulacao = DbConnectionFactory.GetNullableInt(r, "codformulacao")
                        });
                    }
                }
            }
            return list;
        }

        public int Salvar(CorProduto c)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            {
                if (c.CodCor <= 0)
                {
                    const string sql = @"INSERT INTO cad_cores
                        (nome, constru, endrefere, formula, `desc`, traco, codtec, codformulacao)
                        VALUES (@n, @co, @er, @fo, @de, @tr, @ct, @cf);
                        SELECT LAST_INSERT_ID();";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        Bind(cmd, c);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                else
                {
                    const string sql = @"UPDATE cad_cores SET
                        nome=@n, constru=@co, endrefere=@er, formula=@fo, `desc`=@de,
                        traco=@tr, codtec=@ct, codformulacao=@cf
                        WHERE codcor=@id;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        Bind(cmd, c);
                        cmd.Parameters.AddWithValue("@id", c.CodCor);
                        cmd.ExecuteNonQuery();
                        return c.CodCor;
                    }
                }
            }
        }

        public void Excluir(int codCor)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand("DELETE FROM cad_cores WHERE codcor=@id;", conn))
            {
                cmd.Parameters.AddWithValue("@id", codCor);
                cmd.ExecuteNonQuery();
            }
        }

        private static void Bind(MySqlCommand cmd, CorProduto c)
        {
            cmd.Parameters.AddWithValue("@n", DbConnectionFactory.DbNullIfEmpty(c.Nome));
            cmd.Parameters.AddWithValue("@co", DbConnectionFactory.DbNullIfEmpty(c.Constru));
            cmd.Parameters.AddWithValue("@er", DbConnectionFactory.DbNullIfEmpty(c.EndRefere));
            cmd.Parameters.AddWithValue("@fo", DbConnectionFactory.DbNullIfEmpty(c.Formula));
            cmd.Parameters.AddWithValue("@de", DbConnectionFactory.DbNullIfEmpty(c.Desc));
            cmd.Parameters.AddWithValue("@tr", c.Traco);
            cmd.Parameters.AddWithValue("@ct", DbConnectionFactory.DbNullIfEmpty(c.CodTec));
            cmd.Parameters.AddWithValue("@cf", (object)c.CodFormulacao ?? DBNull.Value);
        }
    }
}
