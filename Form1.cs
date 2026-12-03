using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ProjetoFinal
{
    public partial class Form1 : Form
    {
        // Id do jogador selecionado na tabela (0 = nenhum)
        private int idSelecionado = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                Banco.CriarTabela();
                CarregarJogadores("");
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (!CamposValidos()) return;

            try
            {
                Banco.Cadastrar(LerCampos());
                AtualizarTela();
                Avisar("Jogador cadastrado com sucesso!");
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            if (!JogadorSelecionado() || !CamposValidos()) return;

            try
            {
                Banco.Alterar(LerCampos());
                AtualizarTela();
                Avisar("Jogador alterado com sucesso!");
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (!JogadorSelecionado()) return;

            DialogResult resposta = MessageBox.Show(
                "Deseja realmente excluir o jogador selecionado?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resposta != DialogResult.Yes) return;

            try
            {
                Banco.Excluir(idSelecionado);
                AtualizarTela();
                Avisar("Jogador excluído com sucesso!");
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                CarregarJogadores(txtBusca.Text.Trim());

                if (dgvJogadores.Rows.Count == 0)
                    Avisar("Nenhum jogador encontrado.");
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            try
            {
                AtualizarTela();
            }
            catch (Exception ex)
            {
                MostrarErro(ex);
            }
        }

        // Apertar Enter na caixa de busca faz a pesquisa
        private void txtBusca_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnBuscar.PerformClick();
            }
        }

        // Ao clicar em uma linha, os dados vão para os campos
        private void dgvJogadores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Jogador jogador = (Jogador)dgvJogadores.Rows[e.RowIndex].DataBoundItem;

            idSelecionado = jogador.Id;
            txtNome.Text = jogador.Nome;
            numIdade.Value = jogador.Idade;
            txtTime.Text = jogador.Time;
            numCamisa.Value = jogador.Camisa;
        }

        private void CarregarJogadores(string texto)
        {
            LimparCampos();
            dgvJogadores.DataSource = Banco.Buscar(texto);

            dgvJogadores.Columns["Id"].Visible = false;
            dgvJogadores.Columns["Nome"].FillWeight = 160;
            dgvJogadores.Columns["Idade"].FillWeight = 60;
            dgvJogadores.Columns["Time"].FillWeight = 130;
            dgvJogadores.Columns["Camisa"].FillWeight = 70;
            dgvJogadores.ClearSelection();
        }

        private void AtualizarTela()
        {
            txtBusca.Clear();
            CarregarJogadores("");
        }

        private Jogador LerCampos()
        {
            return new Jogador
            {
                Id = idSelecionado,
                Nome = txtNome.Text.Trim(),
                Idade = (int)numIdade.Value,
                Time = txtTime.Text.Trim(),
                Camisa = (int)numCamisa.Value
            };
        }

        private bool CamposValidos()
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                Avisar("Digite o nome do jogador.");
                txtNome.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTime.Text))
            {
                Avisar("Digite o time do jogador.");
                txtTime.Focus();
                return false;
            }

            return true;
        }

        private bool JogadorSelecionado()
        {
            if (idSelecionado > 0) return true;

            Avisar("Clique em um jogador na tabela primeiro.");
            return false;
        }

        private void LimparCampos()
        {
            idSelecionado = 0;
            txtNome.Clear();
            txtTime.Clear();
            numIdade.Value = 18;
            numCamisa.Value = 0;
            dgvJogadores.ClearSelection();
            txtNome.Focus();
        }

        private void Avisar(string mensagem)
        {
            MessageBox.Show(mensagem, "Basquete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void MostrarErro(Exception ex)
        {
            MessageBox.Show("Erro no banco de dados: " + ex.Message, "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Desenha a bola de basquete no cabeçalho
        private void pnlTopo_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Usa a altura do painel para funcionar em qualquer escala de tela
            int tamanho = pnlTopo.Height * 2 / 3;
            int margem = (pnlTopo.Height - tamanho) / 2;
            var bola = new Rectangle(margem, margem, tamanho, tamanho);

            using var laranja = new SolidBrush(Color.FromArgb(232, 112, 36));
            using var linha = new Pen(Color.FromArgb(40, 24, 16), 2);
            using var recorte = new GraphicsPath();

            g.FillEllipse(laranja, bola);
            recorte.AddEllipse(bola);
            g.SetClip(recorte);

            int meio = margem + tamanho / 2;
            g.DrawLine(linha, meio, bola.Top, meio, bola.Bottom);
            g.DrawLine(linha, bola.Left, meio, bola.Right, meio);
            g.DrawEllipse(linha, bola.Left - tamanho * 2 / 3, bola.Top, tamanho, tamanho);
            g.DrawEllipse(linha, bola.Right - tamanho / 3, bola.Top, tamanho, tamanho);

            g.ResetClip();
            g.DrawEllipse(linha, bola);
        }
    }
}
