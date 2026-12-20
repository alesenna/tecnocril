using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.Reports;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Ferramentas
{
    public partial class FrmFerramentaFunc : Form
    {
        private const string TextoPadraoEpi =
            "* Reconheço ter sido cientificado sobre os riscos à saúde devido à exposição a eventuais agentes agressivos durante a minha jornada de trabalho.\r\n" +
            "* Reconheço também ter sido orientado adequadamente sobre os cuidados que devo tomar e que estou recebendo todos os EPIs necessários à neutralização dos riscos, tendo sido treinado e orientado quanto à sua correta e obrigatória utilização, conforme estabelece a NR-6 da Portaria 3214/78 do MTE.\r\n" +
            "* Estou ciente de que a não utilização dos EPIs é Falta Grave, responsabilizando-me pelo uso, conservação e guarda, estando sujeito às sanções legais no caso de inobservância do acima citado.";

        private const string TextoPadraoEncarregado =
            "* Declaro, através deste documento, que retirei os equipamentos acima relacionados, estando sob total responsabilidade sobre os mesmos.\r\n" +
            "* Declaro também que os equipamentos acima relacionados serão entregues no estoque havendo ou não danos nos mesmos.\r\n" +
            "* Em caso de perdas ou furtos dos equipamentos acima relacionados, estarei sob total responsabilidade em apontar o operário responsável ou o fato ocorrido; caso contrário, o(s) equipamento(s) será(ão) descontado(s) em meu salário.";

        private readonly FerramentaRepository _repo;
        private readonly FuncionarioRepository _funcRepo;
        private readonly PedidoRepository _pedRepo;
        private readonly ClienteRepository _cliRepo;
        private readonly UsuarioRepository _userRepo;

        private List<FerramentaEntrega> _lista = new List<FerramentaEntrega>();
        private List<Funcionario> _funcionarios = new List<Funcionario>();
        private List<Pedido> _obras = new List<Pedido>();
        private List<Cliente> _clientes = new List<Cliente>();
        private List<Ferramenta> _ferramentas = new List<Ferramenta>();
        private FerramentaEntrega _atual;
        private List<FerramentaEntregaItem> _itens = new List<FerramentaEntregaItem>();
        private bool _emEdicao;

        public FrmFerramentaFunc()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _repo = new FerramentaRepository(factory);
            _funcRepo = new FuncionarioRepository(factory);
            _pedRepo = new PedidoRepository(factory);
            _cliRepo = new ClienteRepository(factory);
            _userRepo = new UsuarioRepository(factory);

            txtTermoEpi.Text = TextoPadraoEpi;
            txtTermoEncarregado.Text = TextoPadraoEncarregado;
            DefinirModoEdicao(false);
        }

        private async void FrmFerramentaFunc_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            await CarregarCombosAsync();
            await PesquisarAsync();
        }

        private async Task CarregarCombosAsync()
        {
            _funcionarios = await _funcRepo.ListarAsync("", somenteAtivos: false, limit: 2000);
            var funcs = new List<Funcionario> { new Funcionario { CodFunc = 0, Nome = "(Selecione)" } };
            funcs.AddRange(_funcionarios);
            cboFuncionario.DisplayMember = nameof(Funcionario.Nome);
            cboFuncionario.ValueMember = nameof(Funcionario.CodFunc);
            cboFuncionario.DataSource = funcs;

            _obras = await _pedRepo.ListarPedidosAsync(limit: 1000);
            var obrasCombo = new List<Pedido> { new Pedido { Codigo = 0, PropN = "(Nenhuma)", Obra = "" } };
            obrasCombo.AddRange(_obras);
            cboProposta.DisplayMember = nameof(Pedido.PropN);
            cboProposta.ValueMember = nameof(Pedido.Codigo);
            cboProposta.DataSource = obrasCombo;

            _clientes = await _cliRepo.ListarAsync("", 2000);
            var clis = new List<Cliente> { new Cliente { Codigo = 0, RazaoSocial = "(Nenhum)" } };
            clis.AddRange(_clientes);
            cboCliente.DisplayMember = nameof(Cliente.RazaoSocial);
            cboCliente.ValueMember = nameof(Cliente.Codigo);
            cboCliente.DataSource = clis;

            _ferramentas = await _repo.ListarFerramentasAsync();
            cboFerramenta.DisplayMember = nameof(Ferramenta.Descricao);
            cboFerramenta.ValueMember = nameof(Ferramenta.CodFerramenta);
            cboFerramenta.DataSource = _ferramentas;
        }

        private async Task PesquisarAsync()
        {
            DateTime? dt = chkFiltrarData.Checked ? (DateTime?)dtpPesqData.Value.Date : null;
            _lista = await _repo.ListarEntregasAsync(txtPesqFunc.Text, txtPesqObra.Text, dt);
            UiHelpers.BindSortableGrid(dgvPesquisa, _lista);
            if (dgvPesquisa.Columns.Count > 0)
            {
                foreach (DataGridViewColumn c in dgvPesquisa.Columns) c.Visible = false;
                ShowCol(dgvPesquisa, nameof(FerramentaEntrega.CodFerraFunc), "Cód.", 60);
                ShowCol(dgvPesquisa, nameof(FerramentaEntrega.Data), "Data Disp.", 88, "dd/MM/yyyy");
                ShowCol(dgvPesquisa, nameof(FerramentaEntrega.DataEntrega), "Data Entrega", 88, "dd/MM/yyyy");
                ShowCol(dgvPesquisa, nameof(FerramentaEntrega.NomeFunc), "Funcionário", 220);
                ShowCol(dgvPesquisa, nameof(FerramentaEntrega.EndObra), "Endereço Obra", 240);
                ShowCol(dgvPesquisa, nameof(FerramentaEntrega.PropN), "Prop. Nº", 90);
            }
        }

        private async Task AbrirSelecionadoAsync()
        {
            var sel = dgvPesquisa.CurrentRow?.DataBoundItem as FerramentaEntrega;
            if (sel == null) return;
            _atual = sel;
            _itens = await _repo.ListarItensEntregaAsync(sel.CodFerraFunc);
            ExibirAtual();
            tabMain.SelectedTab = tabDados;
        }

        private void ExibirAtual()
        {
            if (_atual == null)
            {
                txtCodigo.Clear(); cboFuncionario.SelectedValue = 0; cboProposta.SelectedValue = 0;
                cboCliente.SelectedValue = 0; txtEndObra.Clear(); dtpData.Value = DateTime.Today;
                chkDataEntrega.Checked = false; txtObs.Clear();
                _itens = new List<FerramentaEntregaItem>();
            }
            else
            {
                txtCodigo.Text = _atual.CodFerraFunc > 0 ? _atual.CodFerraFunc.ToString() : "(Novo)";
                cboFuncionario.SelectedValue = _atual.CodFunc ?? 0;
                cboProposta.SelectedValue = _atual.CodProp ?? 0;
                cboCliente.SelectedValue = _atual.CodCliente ?? 0;
                txtEndObra.Text = _atual.EndObra ?? string.Empty;
                dtpData.Value = _atual.Data ?? DateTime.Today;
                chkDataEntrega.Checked = _atual.DataEntrega.HasValue;
                dtpDataEntrega.Value = _atual.DataEntrega ?? DateTime.Today;
                txtObs.Text = _atual.Obs ?? string.Empty;
            }
            AtualizarGridItens();
        }

        private void AtualizarGridItens()
        {
            UiHelpers.BindSortableGrid(dgvItens, _itens);
            if (dgvItens.Columns.Count == 0) return;
            foreach (DataGridViewColumn c in dgvItens.Columns) c.Visible = false;
            ShowCol(dgvItens, nameof(FerramentaEntregaItem.Atualizado), "Atu.", 45);
            ShowCol(dgvItens, nameof(FerramentaEntregaItem.Entrege), "Entr.", 48);
            ShowCol(dgvItens, nameof(FerramentaEntregaItem.Qde), "QDE", 75, "N2", DataGridViewContentAlignment.MiddleRight);
            ShowCol(dgvItens, nameof(FerramentaEntregaItem.Descricao), "Ferramenta", 280);
            ShowCol(dgvItens, nameof(FerramentaEntregaItem.Modelo), "Modelo", 160);
            ShowCol(dgvItens, nameof(FerramentaEntregaItem.DataLimite), "Data Limite", 92, "dd/MM/yyyy");
        }

        private void DefinirModoEdicao(bool edicao)
        {
            _emEdicao = edicao;
            cboFuncionario.Enabled = edicao;
            cboProposta.Enabled = edicao;
            cboCliente.Enabled = edicao;
            txtEndObra.ReadOnly = !edicao;
            dtpData.Enabled = edicao;
            chkDataEntrega.Enabled = edicao;
            dtpDataEntrega.Enabled = edicao && chkDataEntrega.Checked;
            txtObs.ReadOnly = !edicao;

            cboFerramenta.Enabled = edicao;
            txtQde.ReadOnly = !edicao;
            dtpDataLimite.Enabled = edicao;
            btnAddItem.Enabled = edicao;
            btnRemItem.Enabled = edicao;
            chkBaixarEstoque.Enabled = edicao;

            btnNovo.Enabled = !edicao;
            btnAlterar.Enabled = !edicao;
            btnExcluir.Enabled = !edicao;
            btnSalvar.Enabled = edicao;
            btnCancelar.Enabled = edicao;
            lblStatus.Text = edicao ? "Editando disponibilização (estoque baixa ao Salvar)..." : "Modo Consulta";
        }

        private void CboProposta_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_emEdicao) return;
            var p = cboProposta.SelectedItem as Pedido;
            if (p != null && p.Codigo > 0)
            {
                if (!string.IsNullOrWhiteSpace(p.Obra)) txtEndObra.Text = p.Obra;
                if (p.CodCliente.HasValue) cboCliente.SelectedValue = p.CodCliente.Value;
            }
        }

        private void BtnAddItem_Click(object sender, EventArgs e)
        {
            var f = cboFerramenta.SelectedItem as Ferramenta;
            if (f == null) return;
            decimal qde = ParseDec(txtQde.Text);
            if (qde <= 0) { MessageBox.Show("Informe a quantidade maior que zero.", "Ferramentas", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtQde.Focus(); return; }
            if (qde > f.Estoque && chkBaixarEstoque.Checked)
            {
                if (MessageBox.Show($"Estoque atual de '{f.Descricao}' é {f.Estoque:N2}, menor que {qde:N2}. Deseja incluir mesmo assim?", "Estoque Insuficiente", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;
            }

            _itens.Add(new FerramentaEntregaItem
            {
                CodFerramenta = f.CodFerramenta,
                Descricao = f.Descricao,
                Modelo = f.Modelo,
                Qde = qde,
                DataLimite = dtpDataLimite.Value.Date,
                Atualizado = "N",
                Entrege = "N"
            });
            AtualizarGridItens();
            txtQde.Clear();
            cboFerramenta.Focus();
        }

        private void BtnRemItem_Click(object sender, EventArgs e)
        {
            var it = dgvItens.CurrentRow?.DataBoundItem as FerramentaEntregaItem;
            if (it == null) return;
            _itens.Remove(it);
            AtualizarGridItens();
        }

        private async void BtnCadFerra_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmFerramentas()) frm.ShowDialog(this);
            await CarregarCombosAsync();
        }

        private void BtnNovo_Click(object sender, EventArgs e)
        {
            _atual = new FerramentaEntrega { Data = DateTime.Today };
            _itens = new List<FerramentaEntregaItem>();
            ExibirAtual();
            tabMain.SelectedTab = tabDados;
            DefinirModoEdicao(true);
            cboFuncionario.Focus();
        }

        private async void BtnAlterar_Click(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabPesquisa) await AbrirSelecionadoAsync();
            if (_atual == null || _atual.CodFerraFunc <= 0) { MessageBox.Show("Selecione uma disponibilização para alterar.", "Ferramentas", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            tabMain.SelectedTab = tabDados;
            DefinirModoEdicao(true);
        }

        private async void BtnSalvar_Click(object sender, EventArgs e)
        {
            if (_itens.Count == 0) { MessageBox.Show("Inclua pelo menos uma ferramenta.", "Ferramentas", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            try
            {
                var fn = cboFuncionario.SelectedItem as Funcionario;
                var pr = cboProposta.SelectedItem as Pedido;
                var cl = cboCliente.SelectedItem as Cliente;
                bool novo = _atual == null || _atual.CodFerraFunc <= 0;

                var cab = _atual ?? new FerramentaEntrega();
                cab.CodFunc = (fn != null && fn.CodFunc > 0) ? (int?)fn.CodFunc : null;
                cab.NomeFunc = (fn != null && fn.CodFunc > 0) ? fn.Nome : string.Empty;
                cab.CargoFunc = fn?.Funcao;
                cab.AdmissaoFunc = fn?.DataAdmissao;
                cab.CodProp = (pr != null && pr.Codigo > 0) ? (int?)pr.Codigo : null;
                cab.PropN = (pr != null && pr.Codigo > 0) ? pr.PropN : string.Empty;
                cab.CodCliente = (cl != null && cl.Codigo > 0) ? (int?)cl.Codigo : null;
                cab.NomeCliente = (cl != null && cl.Codigo > 0) ? cl.RazaoSocial : string.Empty;
                cab.EndObra = txtEndObra.Text.Trim();
                cab.Data = dtpData.Value.Date;
                cab.DataEntrega = chkDataEntrega.Checked ? (DateTime?)dtpDataEntrega.Value.Date : null;
                cab.Obs = txtObs.Text;

                int id = await _repo.SalvarEntregaAsync(cab, _itens, chkBaixarEstoque.Checked);
                cab.CodFerraFunc = id;
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, novo ? "INSERT" : "UPDATE", "fer_entregas", id.ToString(),
                    $"Disponibilização #{id} para {cab.NomeFunc} ({_itens.Count} itens)");

                _atual = cab;
                _itens = await _repo.ListarItensEntregaAsync(id);
                DefinirModoEdicao(false);
                ExibirAtual();
                await PesquisarAsync();
                MessageBox.Show("Disponibilização salva e estoque atualizado!", "Ferramentas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ferramentas", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private async void BtnCancelar_Click(object sender, EventArgs e)
        {
            DefinirModoEdicao(false);
            if (_atual != null && _atual.CodFerraFunc > 0) _itens = await _repo.ListarItensEntregaAsync(_atual.CodFerraFunc);
            ExibirAtual();
            lblStatus.Text = "Alteração cancelada (estoque preservado).";
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabPesquisa) await AbrirSelecionadoAsync();
            if (_atual == null || _atual.CodFerraFunc <= 0) return;
            if (MessageBox.Show($"Excluir a disponibilização #{_atual.CodFerraFunc} e devolver o saldo ao estoque?", "Excluir Disponibilização", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                int id = _atual.CodFerraFunc;
                await _repo.ExcluirEntregaAsync(id);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "DELETE", "fer_entregas", id.ToString(), $"Excluiu disponibilização #{id}");
                _atual = null;
                ExibirAtual();
                await PesquisarAsync();
                tabMain.SelectedTab = tabPesquisa;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Exclusão Bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private async void BtnTermoResp_Click(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabPesquisa) await AbrirSelecionadoAsync();
            if (_atual == null || _atual.CodFerraFunc <= 0) { MessageBox.Show("Selecione uma disponibilização.", "Termo de Responsabilidade", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            var resp = MessageBox.Show("Deseja emitir Ficha de EPI (NR-6)?\n\n• SIM = Ficha de EPI (P.P.R.A. / NR-6)\n• NÃO = Termo de Responsabilidade de Equipamentos",
                "Tipo de Termo", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (resp == DialogResult.Cancel) return;
            bool epi = (resp == DialogResult.Yes);
            string texto = epi ? txtTermoEpi.Text : txtTermoEncarregado.Text;
            RelatorioIndustriaHelper.AbrirTermoCompromisso(this, _atual, _itens, epi, texto);
        }

        private async void BtnRelResp_Click(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabPesquisa) await AbrirSelecionadoAsync();
            if (_atual == null || _atual.CodFerraFunc <= 0) { MessageBox.Show("Selecione uma disponibilização.", "Relatório p/ Responsável", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            var resp = MessageBox.Show("Deseja imprimir o Relatório DETALHADO (1 linha por unidade p/ assinatura dos operários em obra)?\n\n• SIM = Detalhado p/ Operários (Paisagem)\n• NÃO = Termo Individual de Ferramentas Retiradas",
                "Relatório para Responsável", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (resp == DialogResult.Cancel) return;
            if (resp == DialogResult.Yes) RelatorioIndustriaHelper.AbrirRelatorioOperarioFerramentas(this, _atual, _itens);
            else RelatorioIndustriaHelper.AbrirTermoIndividualFerramenta(this, _atual, _itens);
        }

        private void BtnSair_Click(object sender, EventArgs e) => Close();
        private async void Filtro_Changed(object sender, EventArgs e) => await PesquisarAsync();
        private async void DgvPesquisa_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) await AbrirSelecionadoAsync(); }
        private async void DgvPesquisa_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.Handled = true; await AbrirSelecionadoAsync(); } }

        private void FrmFerramentaFunc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2 && btnNovo.Enabled) { e.Handled = true; BtnNovo_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F3 && btnCancelar.Enabled) { e.Handled = true; BtnCancelar_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F4 && btnExcluir.Enabled) { e.Handled = true; BtnExcluir_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.F5 && btnSalvar.Enabled) { e.Handled = true; BtnSalvar_Click(this, EventArgs.Empty); }
            else if (e.KeyCode == Keys.Escape) { if (_emEdicao) BtnCancelar_Click(this, EventArgs.Empty); else Close(); }
        }

        private static void ShowCol(DataGridView dgv, string name, string header, int weight, string fmt = null, DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleLeft)
        {
            if (!dgv.Columns.Contains(name)) return;
            var c = dgv.Columns[name];
            c.Visible = true;
            c.HeaderText = header;
            c.FillWeight = weight;
            c.DefaultCellStyle.Alignment = align;
            if (!string.IsNullOrEmpty(fmt)) c.DefaultCellStyle.Format = fmt;
        }

        private static decimal ParseDec(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0m;
            if (decimal.TryParse(s.Trim(), NumberStyles.Any, new CultureInfo("pt-BR"), out decimal v)) return v;
            if (decimal.TryParse(s.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out v)) return v;
            return 0m;
        }
    }
}
