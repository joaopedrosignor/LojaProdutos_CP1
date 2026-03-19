namespace LojaProdutos_CP1
{
    partial class FormPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtNome = new TextBox();
            txtCategoria = new TextBox();
            txtPreco = new TextBox();
            txtQuantidade = new TextBox();
            btnCadastrar = new Button();
            btnCarregar = new Button();
            lblStatus = new Label();
            lblProdutoSalvo = new Label();
            SuspendLayout();
            // 
            // txtNome
            // 
            txtNome.Location = new Point(92, 63);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(151, 23);
            txtNome.TabIndex = 0;
            txtNome.Text = "Nome";
            // 
            // txtCategoria
            // 
            txtCategoria.Location = new Point(92, 92);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.Size = new Size(151, 23);
            txtCategoria.TabIndex = 1;
            txtCategoria.Text = "Categoria";
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(92, 121);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(151, 23);
            txtPreco.TabIndex = 2;
            txtPreco.Text = "Preco";
            // 
            // txtQuantidade
            // 
            txtQuantidade.Location = new Point(92, 150);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(151, 23);
            txtQuantidade.TabIndex = 3;
            txtQuantidade.Text = "Quantidade";
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(92, 179);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(151, 23);
            btnCadastrar.TabIndex = 4;
            btnCadastrar.Text = "Cadastrar Produto";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // btnCarregar
            // 
            btnCarregar.Location = new Point(92, 208);
            btnCarregar.Name = "btnCarregar";
            btnCarregar.Size = new Size(151, 23);
            btnCarregar.TabIndex = 5;
            btnCarregar.Text = "Carregar Último Produto";
            btnCarregar.UseVisualStyleBackColor = true;
            btnCarregar.Click += btnCarregar_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(92, 234);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 15);
            lblStatus.TabIndex = 6;
            // 
            // lblProdutoSalvo
            // 
            lblProdutoSalvo.AutoSize = true;
            lblProdutoSalvo.Location = new Point(92, 249);
            lblProdutoSalvo.Name = "lblProdutoSalvo";
            lblProdutoSalvo.Size = new Size(0, 15);
            lblProdutoSalvo.TabIndex = 7;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblProdutoSalvo);
            Controls.Add(lblStatus);
            Controls.Add(btnCarregar);
            Controls.Add(btnCadastrar);
            Controls.Add(txtQuantidade);
            Controls.Add(txtPreco);
            Controls.Add(txtCategoria);
            Controls.Add(txtNome);
            Name = "FormPrincipal";
            Text = "FormPrincipal";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNome;
        private TextBox txtCategoria;
        private TextBox txtPreco;
        private TextBox txtQuantidade;
        private Button btnCadastrar;
        private Button btnCarregar;
        private Label lblStatus;
        private Label lblProdutoSalvo;
    }
}