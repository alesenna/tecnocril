using System;
using System.Collections.Generic;
using MySqlConnector;
using TecnocrilERP.Data;
using TecnocrilERP.Models;

namespace TecnocrilERP.Repositories
{
    public class VendedorRepository
    {
        public List<Vendedor> Listar(string filtro = "")
        {
            var list = new List<Vendedor>();
            string sql = "SELECT * FROM cad_vendedores";
            if (!string.IsNullOrWhiteSpace(filtro))
                sql += " WHERE nomevendedor LIKE @f OR sobrenome LIKE @f OR cpf LIKE @f OR silga LIKE @f";
            sql += " ORDER BY nomevendedor, sobrenome;";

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

        public int Salvar(Vendedor v)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            {
                if (v.CodVendedor <= 0)
                {
                    const string sql = @"INSERT INTO cad_vendedores
                        (nomevendedor, sobrenome, endereco, numero, bairro, cidade, estado, cep,
                         cpf, cartident, orgaoemissor, dataemissao, ufemissor, comissao,
                         dataadmissao, datademissao, email, tel, celular, ativo, silga, obs)
                        VALUES
                        (@nome, @sob, @end, @num, @bai, @cid, @uf, @cep,
                         @cpf, @rg, @org, @dtem, @ufe, @com,
                         @dtadm, @dtdem, @email, @tel, @cel, @ativo, @sigla, @obs);
                        SELECT LAST_INSERT_ID();";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        Bind(cmd, v);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                else
                {
                    const string sql = @"UPDATE cad_vendedores SET
                        nomevendedor=@nome, sobrenome=@sob, endereco=@end, numero=@num, bairro=@bai,
                        cidade=@cid, estado=@uf, cep=@cep, cpf=@cpf, cartident=@rg, orgaoemissor=@org,
                        dataemissao=@dtem, ufemissor=@ufe, comissao=@com, dataadmissao=@dtadm,
                        datademissao=@dtdem, email=@email, tel=@tel, celular=@cel, ativo=@ativo,
                        silga=@sigla, obs=@obs
                        WHERE codvendedor=@id;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        Bind(cmd, v);
                        cmd.Parameters.AddWithValue("@id", v.CodVendedor);
                        cmd.ExecuteNonQuery();
                        return v.CodVendedor;
                    }
                }
            }
        }

        public void Excluir(int codVendedor)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand("DELETE FROM cad_vendedores WHERE codvendedor=@id;", conn))
            {
                cmd.Parameters.AddWithValue("@id", codVendedor);
                cmd.ExecuteNonQuery();
            }
        }

        private static Vendedor Map(MySqlDataReader r) => new Vendedor
        {
            CodVendedor = DbConnectionFactory.GetInt(r, "codvendedor"),
            NomeVendedor = DbConnectionFactory.GetStr(r, "nomevendedor"),
            Sobrenome = DbConnectionFactory.GetStr(r, "sobrenome"),
            Endereco = DbConnectionFactory.GetStr(r, "endereco"),
            Numero = DbConnectionFactory.GetStr(r, "numero"),
            Bairro = DbConnectionFactory.GetStr(r, "bairro"),
            Cidade = DbConnectionFactory.GetStr(r, "cidade"),
            Estado = DbConnectionFactory.GetStr(r, "estado"),
            Cep = DbConnectionFactory.GetStr(r, "cep"),
            Cpf = DbConnectionFactory.GetStr(r, "cpf"),
            CartIdent = DbConnectionFactory.GetStr(r, "cartident"),
            OrgaoEmissor = DbConnectionFactory.GetStr(r, "orgaoemissor"),
            DataEmissao = DbConnectionFactory.GetNullableDate(r, "dataemissao"),
            UfEmissor = DbConnectionFactory.GetStr(r, "ufemissor"),
            Comissao = DbConnectionFactory.GetDec(r, "comissao"),
            DataAdmissao = DbConnectionFactory.GetNullableDate(r, "dataadmissao"),
            DataDemissao = DbConnectionFactory.GetNullableDate(r, "datademissao"),
            Email = DbConnectionFactory.GetStr(r, "email"),
            Tel = DbConnectionFactory.GetStr(r, "tel"),
            Celular = DbConnectionFactory.GetStr(r, "celular"),
            Ativo = DbConnectionFactory.GetStr(r, "ativo"),
            Sigla = DbConnectionFactory.GetStr(r, "silga"),
            Obs = DbConnectionFactory.GetStr(r, "obs")
        };

        private static void Bind(MySqlCommand cmd, Vendedor v)
        {
            cmd.Parameters.AddWithValue("@nome", DbConnectionFactory.DbNullIfEmpty(v.NomeVendedor));
            cmd.Parameters.AddWithValue("@sob", DbConnectionFactory.DbNullIfEmpty(v.Sobrenome));
            cmd.Parameters.AddWithValue("@end", DbConnectionFactory.DbNullIfEmpty(v.Endereco));
            cmd.Parameters.AddWithValue("@num", DbConnectionFactory.DbNullIfEmpty(v.Numero));
            cmd.Parameters.AddWithValue("@bai", DbConnectionFactory.DbNullIfEmpty(v.Bairro));
            cmd.Parameters.AddWithValue("@cid", DbConnectionFactory.DbNullIfEmpty(v.Cidade));
            cmd.Parameters.AddWithValue("@uf", DbConnectionFactory.DbNullIfEmpty(v.Estado));
            cmd.Parameters.AddWithValue("@cep", DbConnectionFactory.DbNullIfEmpty(v.Cep));
            cmd.Parameters.AddWithValue("@cpf", DbConnectionFactory.DbNullIfEmpty(v.Cpf));
            cmd.Parameters.AddWithValue("@rg", DbConnectionFactory.DbNullIfEmpty(v.CartIdent));
            cmd.Parameters.AddWithValue("@org", DbConnectionFactory.DbNullIfEmpty(v.OrgaoEmissor));
            cmd.Parameters.AddWithValue("@dtem", (object)v.DataEmissao ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ufe", DbConnectionFactory.DbNullIfEmpty(v.UfEmissor));
            cmd.Parameters.AddWithValue("@com", v.Comissao);
            cmd.Parameters.AddWithValue("@dtadm", (object)v.DataAdmissao ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@dtdem", (object)v.DataDemissao ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@email", DbConnectionFactory.DbNullIfEmpty(v.Email));
            cmd.Parameters.AddWithValue("@tel", DbConnectionFactory.DbNullIfEmpty(v.Tel));
            cmd.Parameters.AddWithValue("@cel", DbConnectionFactory.DbNullIfEmpty(v.Celular));
            cmd.Parameters.AddWithValue("@ativo", DbConnectionFactory.DbNullIfEmpty(v.Ativo));
            cmd.Parameters.AddWithValue("@sigla", DbConnectionFactory.DbNullIfEmpty(v.Sigla));
            cmd.Parameters.AddWithValue("@obs", DbConnectionFactory.DbNullIfEmpty(v.Obs));
        }
    }
}
