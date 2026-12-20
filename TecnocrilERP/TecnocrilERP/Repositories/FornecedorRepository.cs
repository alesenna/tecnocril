using System;
using System.Collections.Generic;
using MySqlConnector;
using TecnocrilERP.Data;
using TecnocrilERP.Models;

namespace TecnocrilERP.Repositories
{
    public class FornecedorRepository
    {
        public List<Fornecedor> Listar(string filtro = "", int limit = 500)
        {
            var list = new List<Fornecedor>();
            string sql = "SELECT * FROM cad_fornecedores";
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

        public int Salvar(Fornecedor f)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            {
                if (f.Codigo <= 0)
                {
                    const string sql = @"INSERT INTO cad_fornecedores
                        (razaosocial, nomefantasia, endereco, numero, complemento, bairro, cidade, estado,
                         cep, telefone, fax, contato, cgc, insc, email, datacadastro, obs)
                        VALUES
                        (@rs, @nf, @end, @num, @comp, @bai, @cid, @uf,
                         @cep, @tel, @fax, @cont, @cgc, @insc, @email, @dt, @obs);
                        SELECT LAST_INSERT_ID();";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        Bind(cmd, f);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                else
                {
                    const string sql = @"UPDATE cad_fornecedores SET
                        razaosocial=@rs, nomefantasia=@nf, endereco=@end, numero=@num, complemento=@comp,
                        bairro=@bai, cidade=@cid, estado=@uf, cep=@cep, telefone=@tel, fax=@fax,
                        contato=@cont, cgc=@cgc, insc=@insc, email=@email, datacadastro=@dt, obs=@obs
                        WHERE codigo=@id;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        Bind(cmd, f);
                        cmd.Parameters.AddWithValue("@id", f.Codigo);
                        cmd.ExecuteNonQuery();
                        return f.Codigo;
                    }
                }
            }
        }

        public void Excluir(int codigo)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand("DELETE FROM cad_fornecedores WHERE codigo=@id;", conn))
            {
                cmd.Parameters.AddWithValue("@id", codigo);
                cmd.ExecuteNonQuery();
            }
        }

        private static Fornecedor Map(MySqlDataReader r) => new Fornecedor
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
            Cep = DbConnectionFactory.GetStr(r, "cep"),
            Telefone = DbConnectionFactory.GetStr(r, "telefone"),
            Fax = DbConnectionFactory.GetStr(r, "fax"),
            Contato = DbConnectionFactory.GetStr(r, "contato"),
            Cgc = DbConnectionFactory.GetStr(r, "cgc"),
            Insc = DbConnectionFactory.GetStr(r, "insc"),
            Email = DbConnectionFactory.GetStr(r, "email"),
            DataCadastro = DbConnectionFactory.GetNullableDate(r, "datacadastro"),
            Obs = DbConnectionFactory.GetStr(r, "obs")
        };

        private static void Bind(MySqlCommand cmd, Fornecedor f)
        {
            cmd.Parameters.AddWithValue("@rs", DbConnectionFactory.DbNullIfEmpty(f.RazaoSocial));
            cmd.Parameters.AddWithValue("@nf", DbConnectionFactory.DbNullIfEmpty(f.NomeFantasia));
            cmd.Parameters.AddWithValue("@end", DbConnectionFactory.DbNullIfEmpty(f.Endereco));
            cmd.Parameters.AddWithValue("@num", DbConnectionFactory.DbNullIfEmpty(f.Numero));
            cmd.Parameters.AddWithValue("@comp", DbConnectionFactory.DbNullIfEmpty(f.Complemento));
            cmd.Parameters.AddWithValue("@bai", DbConnectionFactory.DbNullIfEmpty(f.Bairro));
            cmd.Parameters.AddWithValue("@cid", DbConnectionFactory.DbNullIfEmpty(f.Cidade));
            cmd.Parameters.AddWithValue("@uf", DbConnectionFactory.DbNullIfEmpty(f.Estado));
            cmd.Parameters.AddWithValue("@cep", DbConnectionFactory.DbNullIfEmpty(f.Cep));
            cmd.Parameters.AddWithValue("@tel", DbConnectionFactory.DbNullIfEmpty(f.Telefone));
            cmd.Parameters.AddWithValue("@fax", DbConnectionFactory.DbNullIfEmpty(f.Fax));
            cmd.Parameters.AddWithValue("@cont", DbConnectionFactory.DbNullIfEmpty(f.Contato));
            cmd.Parameters.AddWithValue("@cgc", DbConnectionFactory.DbNullIfEmpty(f.Cgc));
            cmd.Parameters.AddWithValue("@insc", DbConnectionFactory.DbNullIfEmpty(f.Insc));
            cmd.Parameters.AddWithValue("@email", DbConnectionFactory.DbNullIfEmpty(f.Email));
            cmd.Parameters.AddWithValue("@dt", (object)f.DataCadastro ?? DateTime.Today);
            cmd.Parameters.AddWithValue("@obs", DbConnectionFactory.DbNullIfEmpty(f.Obs));
        }
    }
}
