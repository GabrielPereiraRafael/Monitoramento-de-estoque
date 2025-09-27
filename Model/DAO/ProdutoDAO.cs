using System.Data;
using Npgsql;
using Trabalho_Poo_II.Models;


namespace Trabalho_Poo_II.DAO
{
    public class ProdutoDAO
    {
        private string connString = "Host=localhost;Port=5432;Username=postgres;Password=123456;Database=estoque_db;";

        public DataTable Listar()
        {
            DataTable tabela = new DataTable();
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string sql = "SELECT id_produto, nome, preco, quantidade FROM produto ORDER BY id_produto";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var da = new NpgsqlDataAdapter(cmd))
                {
                    da.Fill(tabela);
                }
            }
            return tabela;
        }

        public void Inserir(Produto p)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string sql = "INSERT INTO produto (nome, preco, quantidade) VALUES (@nome, @preco, @quantidade)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("nome", p.Nome);
                    cmd.Parameters.AddWithValue("preco", p.Preco);
                    cmd.Parameters.AddWithValue("quantidade", p.Quantidade);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Atualizar(Produto p)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string sql = "UPDATE produto SET nome=@nome, preco=@preco, quantidade=@quantidade WHERE id_produto=@id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", p.IdProduto);
                    cmd.Parameters.AddWithValue("nome", p.Nome);
                    cmd.Parameters.AddWithValue("preco", p.Preco);
                    cmd.Parameters.AddWithValue("quantidade", p.Quantidade);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Deletar(int id)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string sql = "DELETE FROM produto WHERE id_produto=@id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
