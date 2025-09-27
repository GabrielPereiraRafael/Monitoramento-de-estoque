using TrabalhoPOOII.Controllers;

namespace Trabalho_Poo_II
{
    public partial class Form1 : Form
    {
        private ProdutoController controller = new ProdutoController();
        private int? produtoSelecionadoId = null;

        public Form1()
        {
            InitializeComponent();

            btnAdicionar.Click += btnAdicionar_Click;
            btnAtualizar.Click += btnAtualizar_Click;
            btnLimpar.Click += btnLimpar_Click;
            btnEditar.Click += btnEditar_Click;
            btnDeletar.Click += btnDeletar_Click;
            dgvProdutos.CellClick += dgvProdutos_CellClick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            AtualizarGrid();
        }

        private void AtualizarGrid()
        {
            dgvProdutos.DataSource = null;
            dgvProdutos.DataSource = controller.ListarProdutos();
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNome.Text) || string.IsNullOrEmpty(txtPreco.Text) || string.IsNullOrEmpty(txtQuantidade.Text))
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            controller.Inserir(txtNome.Text, decimal.Parse(txtPreco.Text), int.Parse(txtQuantidade.Text));
            MessageBox.Show("Produto inserido com sucesso!");
            AtualizarGrid();
            LimparCampos();
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            AtualizarGrid();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (produtoSelecionadoId == null)
            {
                MessageBox.Show("Selecione um produto na tabela para editar!");
                return;
            }

            controller.Atualizar(
                produtoSelecionadoId.Value,
                txtNome.Text,
                decimal.Parse(txtPreco.Text),
                int.Parse(txtQuantidade.Text)
            );

            MessageBox.Show("Produto atualizado com sucesso!");
            AtualizarGrid();
            LimparCampos();
        }

        private void btnDeletar_Click(object sender, EventArgs e)
        {
            if (produtoSelecionadoId == null)
            {
                MessageBox.Show("Selecione um produto na tabela para deletar!");
                return;
            }

            controller.Deletar(produtoSelecionadoId.Value);
            MessageBox.Show("Produto deletado com sucesso!");
            AtualizarGrid();
            LimparCampos();
        }

        private void dgvProdutos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvProdutos.Rows[e.RowIndex];
                produtoSelecionadoId = Convert.ToInt32(row.Cells["id_produto"].Value);
                txtNome.Text = row.Cells["nome"].Value.ToString();
                txtPreco.Text = row.Cells["preco"].Value.ToString();
                txtQuantidade.Text = row.Cells["quantidade"].Value.ToString();
            }
        }

        private void LimparCampos()
        {
            txtNome.Clear();
            txtPreco.Clear();
            txtQuantidade.Clear();
            produtoSelecionadoId = null;
        }
    }
}
