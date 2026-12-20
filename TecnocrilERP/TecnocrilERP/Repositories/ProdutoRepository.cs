using System;
using System.Collections.Generic;
using MySqlConnector;
using TecnocrilERP.Data;
using TecnocrilERP.Models;

namespace TecnocrilERP.Repositories
{
    public class ProdutoRepository
    {
        public List<Produto> Listar(string filtro = "")
        {
            var list = new List<Produto>();
            string sql = "SELECT * FROM cad_produtos";
            if (!string.IsNullOrWhiteSpace(filtro))
                sql += " WHERE material LIKE @f OR cor LIKE @f OR codcor LIKE @f OR CAST(codigomat AS CHAR) = @exact";
            sql += " ORDER BY material;";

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

        public int Salvar(Produto p)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            {
                if (p.CodigoMat <= 0)
                {
                    const string sql = @"INSERT INTO cad_produtos
                        (codcor, material, metros, cor, cartela, preco, kgrm2, diahomem, boltecnico, faixa, codformulacao, ativo)
                        VALUES (@cc, @mat, @m, @cor, @cart, @pr, @kg, @dh, @bol, @fx, @cf, @at);
                        SELECT LAST_INSERT_ID();";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        Bind(cmd, p);
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                else
                {
                    const string sql = @"UPDATE cad_produtos SET
                        codcor=@cc, material=@mat, metros=@m, cor=@cor, cartela=@cart, preco=@pr,
                        kgrm2=@kg, diahomem=@dh, boltecnico=@bol, faixa=@fx, codformulacao=@cf, ativo=@at
                        WHERE codigomat=@id;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        Bind(cmd, p);
                        cmd.Parameters.AddWithValue("@id", p.CodigoMat);
                        cmd.ExecuteNonQuery();
                        return p.CodigoMat;
                    }
                }
            }
        }

        public void Excluir(int codigoMat)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand("DELETE FROM cad_produtos WHERE codigomat=@id;", conn))
            {
                cmd.Parameters.AddWithValue("@id", codigoMat);
                cmd.ExecuteNonQuery();
            }
        }

        public List<ProdutoAssociado> ListarAssociados(int codProdPrincipal)
        {
            var list = new List<ProdutoAssociado>();
            const string sql = @"SELECT a.codigo, a.kgr_m2, a.codmaterial, a.codprod, COALESCE(p.material, '') AS nome_mat
                FROM cad_produto_associados a
                LEFT JOIN cad_produtos p ON p.codigomat = a.codmaterial
                WHERE a.codprod = @cp
                ORDER BY a.codigo;";
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@cp", codProdPrincipal);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new ProdutoAssociado
                        {
                            Codigo = DbConnectionFactory.GetInt(r, "codigo"),
                            KgrM2 = DbConnectionFactory.GetDec(r, "kgr_m2"),
                            CodMaterial = DbConnectionFactory.GetNullableInt(r, "codmaterial"),
                            CodProd = DbConnectionFactory.GetNullableInt(r, "codprod"),
                            NomeMaterialAssociado = DbConnectionFactory.GetStr(r, "nome_mat")
                        });
                    }
                }
            }
            return list;
        }

        public int AdicionarAssociado(int codProdPrincipal, int codMaterialAssociado, decimal kgrM2)
        {
            const string sql = @"INSERT INTO cad_produto_associados (codprod, codmaterial, kgr_m2)
                VALUES (@cp, @cm, @kg); SELECT LAST_INSERT_ID();";
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@cp", codProdPrincipal);
                cmd.Parameters.AddWithValue("@cm", codMaterialAssociado);
                cmd.Parameters.AddWithValue("@kg", kgrM2);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void RemoverAssociado(int codigo)
        {
            using (var conn = DbConnectionFactory.CreateOpenConnection())
            using (var cmd = new MySqlCommand("DELETE FROM cad_produto_associados WHERE codigo=@id;", conn))
            {
                cmd.Parameters.AddWithValue("@id", codigo);
                cmd.ExecuteNonQuery();
            }
        }

        private static Produto Map(MySqlDataReader r) => new Produto
        {
            CodigoMat = DbConnectionFactory.GetInt(r, "codigomat"),
            CodCor = DbConnectionFactory.GetStr(r, "codcor"),
            Material = DbConnectionFactory.GetStr(r, "material"),
            Metros = DbConnectionFactory.GetDec(r, "metros"),
            Cor = DbConnectionFactory.GetStr(r, "cor"),
            Cartela = DbConnectionFactory.GetStr(r, "cartela"),
            Preco = DbConnectionFactory.GetDec(r, "preco"),
            KgrM2 = DbConnectionFactory.GetDec(r, "kgrm2"),
            DiaHomem = DbConnectionFactory.GetDec(r, "diahomem"),
            BolTecnico = DbConnectionFactory.GetStr(r, "boltecnico"),
            Faixa = DbConnectionFactory.GetStr(r, "faixa"),
            CodFormulacao = DbConnectionFactory.GetNullableInt(r, "codformulacao"),
            Ativo = DbConnectionFactory.GetStr(r, "ativo")
        };

        private static void Bind(MySqlCommand cmd, Produto p)
        {
            cmd.Parameters.AddWithValue("@cc", DbConnectionFactory.DbNullIfEmpty(p.CodCor));
            cmd.Parameters.AddWithValue("@mat", DbConnectionFactory.DbNullIfEmpty(p.Material));
            cmd.Parameters.AddWithValue("@m", p.Metros);
            cmd.Parameters.AddWithValue("@cor", DbConnectionFactory.DbNullIfEmpty(p.Cor));
            cmd.Parameters.AddWithValue("@cart", DbConnectionFactory.DbNullIfEmpty(p.Cartela));
            cmd.Parameters.AddWithValue("@pr", p.Preco);
            cmd.Parameters.AddWithValue("@kg", p.KgrM2);
            cmd.Parameters.AddWithValue("@dh", p.DiaHomem);
            cmd.Parameters.AddWithValue("@bol", DbConnectionFactory.DbNullIfEmpty(p.BolTecnico));
            cmd.Parameters.AddWithValue("@fx", DbConnectionFactory.DbNullIfEmpty(p.Faixa));
            cmd.Parameters.AddWithValue("@cf", (object)p.CodFormulacao ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@at", DbConnectionFactory.DbNullIfEmpty(p.Ativo));
        }
    }
}
