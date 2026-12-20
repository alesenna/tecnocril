using System;
using System.Collections.Generic;
using MySqlConnector;
using TecnocrilERP.Data;
using TecnocrilERP.Models;
using TecnocrilERP.Services;

namespace TecnocrilERP.Repositories
{
    public class CepRepository
    {
        public CepItem BuscarPorCep(string cep)
        {
            string limpo = DocumentoValidator.ApenasDigitos(cep);
            if (limpo.Length != 8) return null;

            const string sql = "SELECT * FROM cad_ceps WHERE cep = @c LIMIT 1;";
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@c", limpo);
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? Map(r) : null;
            }
        }

        public List<CepItem> Listar(string filtro = "", int limit = 300)
        {
            var list = new List<CepItem>();
            string sql = "SELECT * FROM cad_ceps";
            if (!string.IsNullOrWhiteSpace(filtro))
            {
                string dig = DocumentoValidator.ApenasDigitos(filtro);
                if (dig.Length >= 5 && dig.Length == filtro.Trim().Replace("-", "").Length)
                    sql += " WHERE cep LIKE @fcep";
                else
                    sql += " WHERE logradouro LIKE @f OR bairro LIKE @f OR cidade LIKE @f OR cep LIKE @f";
            }
            sql += $" ORDER BY cidade, logradouro LIMIT {limit};";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    string dig = DocumentoValidator.ApenasDigitos(filtro);
                    if (sql.Contains("@fcep"))
                        cmd.Parameters.AddWithValue("@fcep", dig + "%");
                    else
                        cmd.Parameters.AddWithValue("@f", "%" + filtro.Trim() + "%");
                }
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public int Salvar(CepItem c)
        {
            string cepDig = DocumentoValidator.ApenasDigitos(c.Cep);
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            {
                if (c.Id <= 0)
                {
                    const string sql = @"INSERT INTO cad_ceps (tipolog, logradouro, bairro, cidade, uf, cep)
                        VALUES (@tl, @log, @bai, @cid, @uf, @cep); SELECT LAST_INSERT_ID();";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@tl", DbConnectionFactory.DbNullIfEmpty(c.TipoLog));
                        cmd.Parameters.AddWithValue("@log", DbConnectionFactory.DbNullIfEmpty(c.Logradouro));
                        cmd.Parameters.AddWithValue("@bai", DbConnectionFactory.DbNullIfEmpty(c.Bairro));
                        cmd.Parameters.AddWithValue("@cid", DbConnectionFactory.DbNullIfEmpty(c.Cidade));
                        cmd.Parameters.AddWithValue("@uf", DbConnectionFactory.DbNullIfEmpty(c.Uf));
                        cmd.Parameters.AddWithValue("@cep", DbConnectionFactory.DbNullIfEmpty(cepDig));
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                else
                {
                    const string sql = @"UPDATE cad_ceps SET tipolog=@tl, logradouro=@log, bairro=@bai, cidade=@cid, uf=@uf, cep=@cep WHERE id=@id;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@tl", DbConnectionFactory.DbNullIfEmpty(c.TipoLog));
                        cmd.Parameters.AddWithValue("@log", DbConnectionFactory.DbNullIfEmpty(c.Logradouro));
                        cmd.Parameters.AddWithValue("@bai", DbConnectionFactory.DbNullIfEmpty(c.Bairro));
                        cmd.Parameters.AddWithValue("@cid", DbConnectionFactory.DbNullIfEmpty(c.Cidade));
                        cmd.Parameters.AddWithValue("@uf", DbConnectionFactory.DbNullIfEmpty(c.Uf));
                        cmd.Parameters.AddWithValue("@cep", DbConnectionFactory.DbNullIfEmpty(cepDig));
                        cmd.Parameters.AddWithValue("@id", c.Id);
                        cmd.ExecuteNonQuery();
                        return c.Id;
                    }
                }
            }
        }

        public void Excluir(int id)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand("DELETE FROM cad_ceps WHERE id=@id;", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private static CepItem Map(MySqlDataReader r) => new CepItem
        {
            Id = DbConnectionFactory.GetInt(r, "id"),
            RegConta = DbConnectionFactory.GetNullableInt(r, "regconta"),
            TipoLog = DbConnectionFactory.GetStr(r, "tipolog"),
            Logradouro = DbConnectionFactory.GetStr(r, "logradouro"),
            Bairro = DbConnectionFactory.GetStr(r, "bairro"),
            Cidade = DbConnectionFactory.GetStr(r, "cidade"),
            Uf = DbConnectionFactory.GetStr(r, "uf"),
            Cep = DbConnectionFactory.GetStr(r, "cep")
        };
    }
}
