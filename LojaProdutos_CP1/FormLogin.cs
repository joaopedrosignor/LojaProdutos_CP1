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
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            lblStatus.ForeColor = Color.Red;
            lblStatus.Text = "";

            if (!File.Exists("usuarios.json"))
            {
                lblStatus.Text = "Nenhum usuário cadastrado.";
                return;
            }

            string json = File.ReadAllText("usuarios.json");

            Usuario usuario = JsonSerializer.Deserialize<Usuario>(json);

            if (usuario == null)
            {
                lblStatus.Text = "Erro ao carregar usuário.";
                return;
            }

            if (usuario.Email == txtEmail.Text.Trim() && usuario.Senha == txtSenha.Text)
            {
                this.Hide();

                FormPrincipal formPrincipal = new FormPrincipal(usuario.Nome);
                formPrincipal.ShowDialog();

                this.Close();
            }
            else
            {
                lblStatus.Text = "E-mail ou senha incorretos.";
            }
        }

        private void lnkCriarConta_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormCadastroUsuario formCadastroUsuario = new FormCadastroUsuario();
            formCadastroUsuario.ShowDialog();
        }
    }
}