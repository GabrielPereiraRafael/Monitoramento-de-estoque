using System.Data;
using Trabalho_Poo_II.Models;
using Trabalho_Poo_II.DAO;


namespace TrabalhoPOOII.Controllers
{
    public class ProdutoController
    {
        private ProdutoDAO dao = new ProdutoDAO();

        public DataTable ListarProdutos()
        {
            return dao.Listar();
        }

        public void Inserir(string nome, decimal preco, int quantidade)
        {
            Produto p = new Produto { Nome = nome, Preco = preco, Quantidade = quantidade };
            dao.Inserir(p);
        }

        public void Atualizar(int id, string nome, decimal preco, int quantidade)
        {
            Produto p = new Produto { IdProduto = id, Nome = nome, Preco = preco, Quantidade = quantidade };
            dao.Atualizar(p);
        }

        public void Deletar(int id)
        {
            dao.Deletar(id);
        }
    }
}
