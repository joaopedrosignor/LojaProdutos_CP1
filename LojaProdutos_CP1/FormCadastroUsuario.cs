using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Text.Json;
using LojaProdutos_CP1.Models;

namespace LojaProdutos_CP1
{
    public partial class FormCadastroUsuario : Form
    {
        public FormCadastroUsuario()
        {
            InitializeComponent();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            string nome = txtNomeUsuario.Text.Trim();
            string email = txtEmailUsuario.Text.Trim();
            string senha = txtSenhaUsuario.Text;
            string confirmarSenha = txtConfirmarSenha.Text;

            if (nome == "" || email == "" || senha == "" || confirmarSenha == "")
            {
                lblStatus.Text = "Preencha todos os campos.";
                return;
            }

            if (!email.Contains("@"))
            {
                lblStatus.Text = "O e-mail deve conter @.";
                return;
            }

            if (senha.Length < 6)
            {
                lblStatus.Text = "A senha deve ter no mínimo 6 caracteres.";
                return;
            }

            if (senha != confirmarSenha)
            {
                lblStatus.Text = "As senhas não coincidem.";
                return;
            }

            Usuario usuario = new Usuario
            {
                Nome = nome,
                Email = email,
                Senha = senha
            };

            string json = JsonSerializer.Serialize(usuario);
            File.WriteAllText("usuarios.json", json);

            lblStatus.Text = "Usuário cadastrado com sucesso!";

            this.Close();
        }
    }
}
