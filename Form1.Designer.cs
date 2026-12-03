using System.Drawing;
using System.Windows.Forms;

namespace ProjetoFinal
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
            lblTitulo = new Label();
            pnlTopo = new Panel();
            lblNome = new Label();
            txtNome = new TextBox();
            lblIdade = new Label();
            numIdade = new NumericUpDown();
            lblCamisa = new Label();
            numCamisa = new NumericUpDown();
            lblTime = new Label();
            txtTime = new TextBox();
            btnCadastrar = new Button();
            btnAlterar = new Button();
            btnExcluir = new Button();
            btnLimpar = new Button();
            lblBusca = new Label();
            txtBusca = new TextBox();
            btnBuscar = new Button();
            btnTodos = new Button();
            dgvJogadores = new DataGridView();
            pnlTopo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numIdade).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCamisa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvJogadores).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(100, 28);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "CADASTRO DE JOGADORES DE BASQUETE";
            lblTitulo.BackColor = Color.Transparent;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(232, 112, 36);
            // 
            // pnlTopo
            // 
            pnlTopo.Location = new Point(0, 0);
            pnlTopo.Name = "pnlTopo";
            pnlTopo.Size = new Size(900, 90);
            pnlTopo.TabIndex = 2;
            pnlTopo.BackColor = Color.FromArgb(30, 30, 36);
            pnlTopo.Dock = DockStyle.Top;
            pnlTopo.Paint += pnlTopo_Paint;
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(20, 110);
            lblNome.Name = "lblNome";
            lblNome.Text = "Nome";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(20, 132);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(260, 25);
            txtNome.TabIndex = 0;
            txtNome.MaxLength = 100;
            // 
            // lblIdade
            // 
            lblIdade.AutoSize = true;
            lblIdade.Location = new Point(20, 172);
            lblIdade.Name = "lblIdade";
            lblIdade.Text = "Idade";
            // 
            // numIdade
            // 
            numIdade.Location = new Point(20, 194);
            numIdade.Name = "numIdade";
            numIdade.Size = new Size(120, 25);
            numIdade.TabIndex = 1;
            numIdade.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            numIdade.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numIdade.Value = new decimal(new int[] { 18, 0, 0, 0 });
            // 
            // lblCamisa
            // 
            lblCamisa.AutoSize = true;
            lblCamisa.Location = new Point(160, 172);
            lblCamisa.Name = "lblCamisa";
            lblCamisa.Text = "Número da camisa";
            // 
            // numCamisa
            // 
            numCamisa.Location = new Point(160, 194);
            numCamisa.Name = "numCamisa";
            numCamisa.Size = new Size(120, 25);
            numCamisa.TabIndex = 3;
            numCamisa.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Location = new Point(20, 234);
            lblTime.Name = "lblTime";
            lblTime.Text = "Time";
            // 
            // txtTime
            // 
            txtTime.Location = new Point(20, 256);
            txtTime.Name = "txtTime";
            txtTime.Size = new Size(260, 25);
            txtTime.TabIndex = 4;
            txtTime.MaxLength = 100;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(20, 310);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(125, 40);
            btnCadastrar.TabIndex = 5;
            btnCadastrar.BackColor = Color.FromArgb(232, 112, 36);
            btnCadastrar.FlatStyle = FlatStyle.Flat;
            btnCadastrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCadastrar.ForeColor = Color.White;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = false;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // btnAlterar
            // 
            btnAlterar.Location = new Point(155, 310);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new Size(125, 40);
            btnAlterar.TabIndex = 6;
            btnAlterar.BackColor = Color.FromArgb(30, 30, 36);
            btnAlterar.FlatStyle = FlatStyle.Flat;
            btnAlterar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAlterar.ForeColor = Color.White;
            btnAlterar.Text = "Alterar";
            btnAlterar.UseVisualStyleBackColor = false;
            btnAlterar.Click += btnAlterar_Click;
            // 
            // btnExcluir
            // 
            btnExcluir.Location = new Point(20, 360);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.Size = new Size(125, 40);
            btnExcluir.TabIndex = 7;
            btnExcluir.BackColor = Color.FromArgb(178, 40, 40);
            btnExcluir.FlatStyle = FlatStyle.Flat;
            btnExcluir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExcluir.ForeColor = Color.White;
            btnExcluir.Text = "Excluir";
            btnExcluir.UseVisualStyleBackColor = false;
            btnExcluir.Click += btnExcluir_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(155, 360);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(125, 40);
            btnLimpar.TabIndex = 8;
            btnLimpar.BackColor = Color.DimGray;
            btnLimpar.FlatStyle = FlatStyle.Flat;
            btnLimpar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLimpar.ForeColor = Color.White;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = false;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // lblBusca
            // 
            lblBusca.AutoSize = true;
            lblBusca.Location = new Point(310, 110);
            lblBusca.Name = "lblBusca";
            lblBusca.Text = "Buscar por nome ou time";
            // 
            // txtBusca
            // 
            txtBusca.Location = new Point(310, 134);
            txtBusca.Name = "txtBusca";
            txtBusca.Size = new Size(330, 25);
            txtBusca.TabIndex = 9;
            txtBusca.KeyDown += txtBusca_KeyDown;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(650, 130);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(100, 32);
            btnBuscar.TabIndex = 10;
            btnBuscar.BackColor = Color.FromArgb(232, 112, 36);
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnTodos
            // 
            btnTodos.Location = new Point(760, 130);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(120, 32);
            btnTodos.TabIndex = 11;
            btnTodos.BackColor = Color.FromArgb(30, 30, 36);
            btnTodos.FlatStyle = FlatStyle.Flat;
            btnTodos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTodos.ForeColor = Color.White;
            btnTodos.Text = "Mostrar todos";
            btnTodos.UseVisualStyleBackColor = false;
            btnTodos.Click += btnTodos_Click;
            // 
            // dgvJogadores
            // 
            dgvJogadores.Location = new Point(310, 176);
            dgvJogadores.Name = "dgvJogadores";
            dgvJogadores.Size = new Size(570, 324);
            dgvJogadores.TabIndex = 12;
            dgvJogadores.AllowUserToAddRows = false;
            dgvJogadores.AllowUserToDeleteRows = false;
            dgvJogadores.AllowUserToResizeRows = false;
            dgvJogadores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvJogadores.BackgroundColor = Color.White;
            dgvJogadores.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 112, 36);
            dgvJogadores.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvJogadores.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 112, 36);
            dgvJogadores.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvJogadores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvJogadores.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 205, 150);
            dgvJogadores.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvJogadores.EnableHeadersVisualStyles = false;
            dgvJogadores.MultiSelect = false;
            dgvJogadores.ReadOnly = true;
            dgvJogadores.RowHeadersVisible = false;
            dgvJogadores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvJogadores.CellClick += dgvJogadores_CellClick;
            pnlTopo.Controls.Add(lblTitulo);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 244, 232);
            ClientSize = new Size(900, 520);
            Controls.Add(pnlTopo);
            Controls.Add(lblNome);
            Controls.Add(txtNome);
            Controls.Add(lblIdade);
            Controls.Add(numIdade);
            Controls.Add(lblCamisa);
            Controls.Add(numCamisa);
            Controls.Add(lblTime);
            Controls.Add(txtTime);
            Controls.Add(btnCadastrar);
            Controls.Add(btnAlterar);
            Controls.Add(btnExcluir);
            Controls.Add(btnLimpar);
            Controls.Add(lblBusca);
            Controls.Add(txtBusca);
            Controls.Add(btnBuscar);
            Controls.Add(btnTodos);
            Controls.Add(dgvJogadores);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Basquete";
            Load += Form1_Load;
            pnlTopo.ResumeLayout(false);
            pnlTopo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numIdade).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCamisa).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvJogadores).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label lblIdade;
        private System.Windows.Forms.NumericUpDown numIdade;
        private System.Windows.Forms.Label lblCamisa;
        private System.Windows.Forms.NumericUpDown numCamisa;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.TextBox txtTime;
        private System.Windows.Forms.Button btnCadastrar;
        private System.Windows.Forms.Button btnAlterar;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.Label lblBusca;
        private System.Windows.Forms.TextBox txtBusca;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnTodos;
        private System.Windows.Forms.DataGridView dgvJogadores;
    }
}
