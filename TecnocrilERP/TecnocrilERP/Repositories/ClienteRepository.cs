using System;
using System.Collections.Generic;
using MySqlConnector;
using TecnocrilERP.Data;
using TecnocrilERP.Models;

namespace TecnocrilERP.Repositories
{
    public class ClienteRepository
    {
        public List<Cliente> Listar(string filtro = "", int limit = 500)
        {
            var list = new List<Cliente>();
            string sql = "SELECT * FROM cad_clientes";
            if (!string.IsNullOrWhiteSpace(filtro))
                sql += " WHERE razaosocial LIKE @f OR nomefantasia LIKE @f OR cgc LIKE @f OR cidade LIKE @f OR CAST(codigo AS CHAR) = @exact";
            sql += $" ORDER BY razaosocial LIMIT {limit};";

            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    cmd.Parameters.AddWithValue("@f", "%" + filtro.Trim() + "%");
                    cmd.Parameters.AddWithValue("@exact", filtro.Trim());
                }
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public int Salvar(Cliente c)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            {
                if (c.Codigo <= 0)
                {
                    const string sql = @"INSERT INTO cad_clientes
                        (razaosocial, nomefantasia, endereco, numero, complemento, bairro, cidade, estado,
                         telefone, fax, contato, cgc, insc, cep, email, datacadastro, obs, vendedor, codvendedor)
                        VALUES
                        (@rs, @nf, @end, @num, @comp, @bai, @cid, @uf,
                         @tel, @fax, @cont, @cgc, @insc, @cep, @email, @dt, @obs, @vend, @codv);
                        SELECT LAST_INSERT_ID();";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        Bind(cmd, c);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                else
                {
                    const string sql = @"UPDATE cad_clientes SET
                        razaosocial=@rs, nomefantasia=@nf, endereco=@end, numero=@num, complemento=@comp,
                        bairro=@bai, cidade=@cid, estado=@uf, telefone=@tel, fax=@fax, contato=@cont,
                        cgc=@cgc, insc=@insc, cep=@cep, email=@email, datacadastro=@dt, obs=@obs,
                        vendedor=@vend, codvendedor=@codv
                        WHERE codigo=@id;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        Bind(cmd, c);
                        cmd.Parameters.AddWithValue("@id", c.Codigo);
                        cmd.ExecuteNonQuery();
                        return c.Codigo;
                    }
                }
            }
        }

        public void Excluir(int codigo)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand("DELETE FROM cad_clientes WHERE codigo=@id;", conn))
            {
                cmd.Parameters.AddWithValue("@id", codigo);
                cmd.ExecuteNonQuery();
            }
        }

        private static Cliente Map(MySqlDataReader r) => new Cliente
        {
            Codigo = DbConnectionFactory.GetInt(r, "codigo"),
            RazaoSocial = DbConnectionFactory.GetStr(r, "razaosocial"),
            NomeFantasia = DbConnectionFactory.GetStr(r, "nomefantasia"),
            Endereco = DbConnectionFactory.GetStr(r, "endereco"),
            Numero = DbConnectionFactory.GetStr(r, "numero"),
            Complemento = DbConnectionFactory.GetStr(r, "complemento"),
            Bairro = DbConnectionFactory.GetStr(r, "bairro"),
            Cidade = DbConnectionFactory.GetStr(r, "cidade"),
            Estado = DbConnectionFactory.GetStr(r, "estado"),
            Telefone = DbConnectionFactory.GetStr(r, "telefone"),
            Fax = DbConnectionFactory.GetStr(r, "fax"),
            Contato = DbConnectionFactory.GetStr(r, "contato"),
            Cgc = DbConnectionFactory.GetStr(r, "cgc"),
            Insc = DbConnectionFactory.GetStr(r, "insc"),
            Cep = DbConnectionFactory.GetStr(r, "cep"),
            Email = DbConnectionFactory.GetStr(r, "email"),
            DataCadastro = DbConnectionFactory.GetNullableDate(r, "datacadastro"),
            Obs = DbConnectionFactory.GetStr(r, "obs"),
            Vendedor = DbConnectionFactory.GetStr(r, "vendedor"),
            CodVendedor = DbConnectionFactory.GetNullableInt(r, "codvendedor")
        };

        private static void Bind(MySqlCommand cmd, Cliente c)
        {
            cmd.Parameters.AddWithValue("@rs", DbConnectionFactory.DbNullIfEmpty(c.RazaoSocial));
            cmd.Parameters.AddWithValue("@nf", DbConnectionFactory.DbNullIfEmpty(c.NomeFantasia));
            cmd.Parameters.AddWithValue("@end", DbConnectionFactory.DbNullIfEmpty(c.Endereco));
            cmd.Parameters.AddWithValue("@num", DbConnectionFactory.DbNullIfEmpty(c.Numero));
            cmd.Parameters.AddWithValue("@comp", DbConnectionFactory.DbNullIfEmpty(c.Complemento));
            cmd.Parameters.AddWithValue("@bai", DbConnectionFactory.DbNullIfEmpty(c.Bairro));
            cmd.Parameters.AddWithValue("@cid", DbConnectionFactory.DbNullIfEmpty(c.Cidade));
            cmd.Parameters.AddWithValue("@uf", DbConnectionFactory.DbNullIfEmpty(c.Estado));
            cmd.Parameters.AddWithValue("@tel", DbConnectionFactory.DbNullIfEmpty(c.Telefone));
            cmd.Parameters.AddWithValue("@fax", DbConnectionFactory.DbNullIfEmpty(c.Fax));
            cmd.Parameters.AddWithValue("@cont", DbConnectionFactory.DbNullIfEmpty(c.Contato));
            cmd.Parameters.AddWithValue("@cgc", DbConnectionFactory.DbNullIfEmpty(c.Cgc));
            cmd.Parameters.AddWithValue("@insc", DbConnectionFactory.DbNullIfEmpty(c.Insc));
            cmd.Parameters.AddWithValue("@cep", DbConnectionFactory.DbNullIfEmpty(c.Cep));
            cmd.Parameters.AddWithValue("@email", DbConnectionFactory.DbNullIfEmpty(c.Email));
            cmd.Parameters.AddWithValue("@dt", (object)c.DataCadastro ?? DateTime.Today);
            cmd.Parameters.AddWithValue("@obs", DbConnectionFactory.DbNullIfEmpty(c.Obs));
            cmd.Parameters.AddWithValue("@vend", DbConnectionFactory.DbNullIfEmpty(c.Vendedor));
            cmd.Parameters.AddWithValue("@codv", (object)c.CodVendedor ?? DBNull.Value);
        }
    }
}
