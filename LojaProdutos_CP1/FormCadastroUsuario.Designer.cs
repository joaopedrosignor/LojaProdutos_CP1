namespace LojaProdutos_CP1
{
    partial class FormCadastroUsuario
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
            txtNomeUsuario = new TextBox();
            txtEmailUsuario = new TextBox();
            txtSenhaUsuario = new TextBox();
            txtConfirmarSenha = new TextBox();
            btnCadastrar = new Button();
            lblStatus = new Label();
            lblSenha = new Label();
            lblConfirmarSenha = new Label();
            SuspendLayout();
            // 
            // txtNomeUsuario
            // 
            txtNomeUsuario.Location = new Point(75, 41);
            txtNomeUsuario.Name = "txtNomeUsuario";
            txtNomeUsuario.Size = new Size(100, 23);
            txtNomeUsuario.TabIndex = 0;
            txtNomeUsuario.Text = "Nome";
            // 
            // txtEmailUsuario
            // 
            txtEmailUsuario.Location = new Point(75, 70);
            txtEmailUsuario.Name = "txtEmailUsuario";
            txtEmailUsuario.Size = new Size(100, 23);
            txtEmailUsuario.TabIndex = 1;
            txtEmailUsuario.Text = "Email";
            // 
            // txtSenhaUsuario
            // 
            txtSenhaUsuario.Location = new Point(75, 117);
            txtSenhaUsuario.Name = "txtSenhaUsuario";
            txtSenhaUsuario.PasswordChar = '*';
            txtSenhaUsuario.Size = new Size(100, 23);
            txtSenhaUsuario.TabIndex = 2;
            txtSenhaUsuario.UseSystemPasswordChar = true;
            // 
            // txtConfirmarSenha
            // 
            txtConfirmarSenha.Location = new Point(75, 170);
            txtConfirmarSenha.Name = "txtConfirmarSenha";
            txtConfirmarSenha.PasswordChar = '*';
            txtConfirmarSenha.Size = new Size(100, 23);
            txtConfirmarSenha.TabIndex = 3;
            txtConfirmarSenha.UseSystemPasswordChar = true;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(75, 199);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(75, 23);
            btnCadastrar.TabIndex = 4;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(75, 225);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 15);
            lblStatus.TabIndex = 5;
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Location = new Point(75, 99);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(39, 15);
            lblSenha.TabIndex = 6;
            lblSenha.Text = "Senha";
            // 
            // lblConfirmarSenha
            // 
            lblConfirmarSenha.AutoSize = true;
            lblConfirmarSenha.Location = new Point(76, 152);
            lblConfirmarSenha.Name = "lblConfirmarSenha";
            lblConfirmarSenha.Size = new Size(96, 15);
            lblConfirmarSenha.TabIndex = 7;
            lblConfirmarSenha.Text = "Confirmar Senha";
            // 
            // FormCadastroUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblConfirmarSenha);
            Controls.Add(lblSenha);
            Controls.Add(lblStatus);
            Controls.Add(btnCadastrar);
            Controls.Add(txtConfirmarSenha);
            Controls.Add(txtSenhaUsuario);
            Controls.Add(txtEmailUsuario);
            Controls.Add(txtNomeUsuario);
            Name = "FormCadastroUsuario";
            Text = "FormCadastroUsuario";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNomeUsuario;
        private TextBox txtEmailUsuario;
        private TextBox txtSenhaUsuario;
        private TextBox txtConfirmarSenha;
        private Button btnCadastrar;
        private Label lblStatus;
        private Label lblSenha;
        private Label lblConfirmarSenha;
    }
}