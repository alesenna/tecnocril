using System;
using System.Collections.Generic;
using MySqlConnector;
using TecnocrilERP.Data;
using TecnocrilERP.Models;

namespace TecnocrilERP.Repositories
{
    public class CondicaoPagamentoRepository
    {
        public List<CondicaoPagamento> Listar(string filtro = "")
        {
            var list = new List<CondicaoPagamento>();
            string sql = "SELECT * FROM cad_condicoes_pagamento";
            if (!string.IsNullOrWhiteSpace(filtro))
                sql += " WHERE descricao LIKE @f";
            sql += " ORDER BY descricao;";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                if (!string.IsNullOrWhiteSpace(filtro))
                    cmd.Parameters.AddWithValue("@f", "%" + filtro.Trim() + "%");
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new CondicaoPagamento
                        {
                            CodCondPag = DbConnectionFactory.GetInt(r, "codcondpag"),
                            Descricao = DbConnectionFactory.GetStr(r, "descricao"),
                            NParcelas = DbConnectionFactory.GetInt(r, "nparcelas"),
                            Dias1 = DbConnectionFactory.GetInt(r, "dias1"),
                            Dias2 = DbConnectionFactory.GetInt(r, "dias2"),
                            Dias3 = DbConnectionFactory.GetInt(r, "dias3"),
                            Dias4 = DbConnectionFactory.GetInt(r, "dias4"),
                            Dias5 = DbConnectionFactory.GetInt(r, "dias5"),
                            Dias6 = DbConnectionFactory.GetInt(r, "dias6")
                        });
                    }
                }
            }
            return list;
        }

        public int Salvar(CondicaoPagamento c)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            {
                if (c.CodCondPag <= 0)
                {
                    const string sql = @"INSERT INTO cad_condicoes_pagamento
                        (descricao, nparcelas, dias1, dias2, dias3, dias4, dias5, dias6)
                        VALUES (@desc, @np, @d1, @d2, @d3, @d4, @d5, @d6);
                        SELECT LAST_INSERT_ID();";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        Bind(cmd, c);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                else
                {
                    const string sql = @"UPDATE cad_condicoes_pagamento SET
                        descricao=@desc, nparcelas=@np, dias1=@d1, dias2=@d2, dias3=@d3, dias4=@d4, dias5=@d5, dias6=@d6
                        WHERE codcondpag=@id;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        Bind(cmd, c);
                        cmd.Parameters.AddWithValue("@id", c.CodCondPag);
                        cmd.ExecuteNonQuery();
                        return c.CodCondPag;
                    }
                }
            }
        }

        public void Excluir(int cod)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand("DELETE FROM cad_condicoes_pagamento WHERE codcondpag=@id;", conn))
            {
                cmd.Parameters.AddWithValue("@id", cod);
                cmd.ExecuteNonQuery();
            }
        }

        private static void Bind(MySqlCommand cmd, CondicaoPagamento c)
        {
            cmd.Parameters.AddWithValue("@desc", DbConnectionFactory.DbNullIfEmpty(c.Descricao));
            cmd.Parameters.AddWithValue("@np", c.NParcelas);
            cmd.Parameters.AddWithValue("@d1", c.Dias1);
            cmd.Parameters.AddWithValue("@d2", c.Dias2);
            cmd.Parameters.AddWithValue("@d3", c.Dias3);
            cmd.Parameters.AddWithValue("@d4", c.Dias4);
            cmd.Parameters.AddWithValue("@d5", c.Dias5);
            cmd.Parameters.AddWithValue("@d6", c.Dias6);
        }
    }
}
