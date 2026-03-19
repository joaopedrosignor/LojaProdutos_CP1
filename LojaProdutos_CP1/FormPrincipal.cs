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
    public partial class FormPrincipal : Form
    {

        private string nomeUsuario;

        public FormPrincipal(string nomeUsuario)
        {
            InitializeComponent();
            this.nomeUsuario = nomeUsuario;
            this.Text = $"LojaProdutos — Bem-vindo, {nomeUsuario}!";
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            lblStatus.ForeColor = Color.Red;
            lblStatus.Text = "";

            string nome = txtNome.Text.Trim();
            string categoria = txtCategoria.Text.Trim();
            string precoTexto = txtPreco.Text.Trim();
            string quantidadeTexto = txtQuantidade.Text.Trim();

            if (nome == "")
            {
                lblStatus.Text = "O nome do produto não pode estar vazio.";
                return;
            }

            if (categoria == "")
            {
                lblStatus.Text = "A categoria não pode estar vazia.";
                return;
            }

            if (!decimal.TryParse(precoTexto, out decimal preco) || preco <= 0)
            {
                lblStatus.Text = "Preço inválido. Digite um valor maior que zero.";
                return;
            }

            if (!int.TryParse(quantidadeTexto, out int quantidade) || quantidade <= 0)
            {
                lblStatus.Text = "Quantidade inválida. Digite um inteiro maior que zero.";
                return;
            }

            Produto produto = new Produto
            {
                Nome = nome,
                Categoria = categoria,
                Preco = preco,
                Quantidade = quantidade
            };

            string json = JsonSerializer.Serialize(produto, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText("produtos.json", json);

            lblStatus.ForeColor = Color.Green;
            lblStatus.Text = "Produto salvo com sucesso!";

            txtNome.Clear();
            txtCategoria.Clear();
            txtPreco.Clear();
            txtQuantidade.Clear();
        }

        private void btnCarregar_Click(object sender, EventArgs e)
        {
            lblStatus.ForeColor = Color.Red;
            lblStatus.Text = "";

            if (!File.Exists("produtos.json"))
            {
                lblStatus.Text = "Nenhum produto salvo.";
                return;
            }

            string json = File.ReadAllText("produtos.json");
            Produto produto = JsonSerializer.Deserialize<Produto>(json);

            if (produto == null)
            {
                lblStatus.Text = "Erro ao carregar o produto.";
                return;
            }

            lblProdutoSalvo.Text = $"Último produto: {produto.Nome} | {produto.Categoria} | R$ {produto.Preco} | Qtd: {produto.Quantidade}";
        }
    }
}
