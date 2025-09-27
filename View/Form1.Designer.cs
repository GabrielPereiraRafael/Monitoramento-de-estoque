namespace Trabalho_Poo_II
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblNome = new Label();
            lblPreco = new Label();
            lblQuantidade = new Label();
            txtNome = new TextBox();
            txtPreco = new TextBox();
            txtQuantidade = new TextBox();
            dgvProdutos = new DataGridView();
            apresentacao = new Label();
            btnAdicionar = new Button();
            btnAtualizar = new Button();
            btnLimpar = new Button();
            btnEditar = new Button();
            btnDeletar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).BeginInit();
            SuspendLayout();
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblNome.Location = new Point(39, 77);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(38, 15);
            lblNome.TabIndex = 1;
            lblNome.Text = "Nome";
            // 
            // lblPreco
            // 
            lblPreco.AutoSize = true;
            lblPreco.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblPreco.Location = new Point(39, 107);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(35, 15);
            lblPreco.TabIndex = 2;
            lblPreco.Text = "Preço";
            // 
            // lblQuantidade
            // 
            lblQuantidade.AutoSize = true;
            lblQuantidade.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblQuantidade.Location = new Point(10, 138);
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(71, 15);
            lblQuantidade.TabIndex = 3;
            lblQuantidade.Text = "Quantidade";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(85, 74);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(139, 23);
            txtNome.TabIndex = 4;
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(85, 107);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(139, 23);
            txtPreco.TabIndex = 5;
            // 
            // txtQuantidade
            // 
            txtQuantidade.Location = new Point(85, 138);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(139, 23);
            txtQuantidade.TabIndex = 6;
            // 
            // dgvProdutos
            // 
            dgvProdutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProdutos.Location = new Point(39, 209);
            dgvProdutos.Name = "dgvProdutos";
            dgvProdutos.Size = new Size(480, 161);
            dgvProdutos.TabIndex = 7;
            // 
            // apresentacao
            // 
            apresentacao.AutoSize = true;
            apresentacao.Font = new Font("Rockwell", 14.25F, FontStyle.Italic);
            apresentacao.Location = new Point(183, 22);
            apresentacao.Name = "apresentacao";
            apresentacao.Size = new Size(247, 21);
            apresentacao.TabIndex = 8;
            apresentacao.Text = "Gerenciamento de Produtos";
            // 
            // btnAdicionar
            // 
            btnAdicionar.Location = new Point(352, 65);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.Size = new Size(98, 27);
            btnAdicionar.TabIndex = 9;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.UseVisualStyleBackColor = true;
            // 
            // btnAtualizar
            // 
            btnAtualizar.Location = new Point(753, 427);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(35, 11);
            btnAtualizar.TabIndex = 10;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = true;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(352, 100);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(98, 27);
            btnLimpar.TabIndex = 11;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(352, 133);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(98, 27);
            btnEditar.TabIndex = 12;
            btnEditar.Text = "Atualizar";
            btnEditar.UseVisualStyleBackColor = true;
            // 
            // btnDeletar
            // 
            btnDeletar.Location = new Point(352, 166);
            btnDeletar.Name = "btnDeletar";
            btnDeletar.Size = new Size(98, 27);
            btnDeletar.TabIndex = 13;
            btnDeletar.Text = "Deletar";
            btnDeletar.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(588, 394);
            Controls.Add(btnDeletar);
            Controls.Add(btnEditar);
            Controls.Add(btnLimpar);
            Controls.Add(btnAtualizar);
            Controls.Add(btnAdicionar);
            Controls.Add(apresentacao);
            Controls.Add(dgvProdutos);
            Controls.Add(txtQuantidade);
            Controls.Add(txtPreco);
            Controls.Add(txtNome);
            Controls.Add(lblQuantidade);
            Controls.Add(lblPreco);
            Controls.Add(lblNome);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNome;
        private Label lblPreco;
        private Label lblQuantidade;
        private TextBox txtNome;
        private TextBox txtPreco;
        private TextBox txtQuantidade;
        private DataGridView dgvProdutos;
        private Label apresentacao;
        private Button btnAdicionar;
        private Button btnAtualizar;
        private Button btnLimpar;
        private Button btnEditar;
        private Button btnDeletar;
    }

}
