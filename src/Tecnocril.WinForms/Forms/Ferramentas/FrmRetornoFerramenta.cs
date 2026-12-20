using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Ferramentas
{
    public partial class FrmRetornoFerramenta : Form
    {
        private readonly FerramentaRepository _repo;
        private readonly UsuarioRepository _userRepo;
        private List<FerramentaEntrega> _lista = new List<FerramentaEntrega>();
        private FerramentaEntrega _atual;
        private List<FerramentaEntregaItem> _itens = new List<FerramentaEntregaItem>();

        public FrmRetornoFerramenta()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;
            var factory = new DbConnectionFactory();
            _repo = new FerramentaRepository(factory);
            _userRepo = new UsuarioRepository(factory);
        }

        private async void FrmRetornoFerramenta_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            await PesquisarAsync();
        }

        private async Task PesquisarAsync()
        {
            _lista = await _repo.ListarEntregasAsync(txtPesqFunc.Text, txtPesqObra.Text);
            UiHelpers.BindSortableGrid(dgvPesquisa, _lista);
            if (dgvPesquisa.Columns.Count > 0)
            {
                foreach (DataGridViewColumn c in dgvPesquisa.Columns) c.Visible = false;
                ShowCol(dgvPesquisa, nameof(FerramentaEntrega.CodFerraFunc), "Cód.", 60);
                ShowCol(dgvPesquisa, nameof(FerramentaEntrega.Data), "Data Disp.", 88, "dd/MM/yyyy");
                ShowCol(dgvPesquisa, nameof(FerramentaEntrega.DataEntrega), "Data Entrega", 88, "dd/MM/yyyy");
                ShowCol(dgvPesquisa, nameof(FerramentaEntrega.PropN), "Nº Prop.", 90);
                ShowCol(dgvPesquisa, nameof(FerramentaEntrega.EndObra), "Obra", 240);
                ShowCol(dgvPesquisa, nameof(FerramentaEntrega.NomeFunc), "Funcionário", 220);
            }
        }

        private async Task AbrirSelecionadoAsync()
        {
            var sel = dgvPesquisa.CurrentRow?.DataBoundItem as FerramentaEntrega;
            if (sel == null) return;
            _atual = sel;
            await RecarregarItensAsync();
            tabMain.SelectedTab = tabDados;
        }

        private async Task RecarregarItensAsync()
        {
            if (_atual == null) return;
            txtCodigo.Text = _atual.CodFerraFunc.ToString();
            txtFunc.Text = _atual.NomeFunc ?? string.Empty;
            txtCargo.Text = _atual.CargoFunc ?? string.Empty;
            txtPropN.Text = _atual.PropN ?? string.Empty;
            txtEndObra.Text = _atual.EndObra ?? string.Empty;
            txtDataDisp.Text = _atual.Data.HasValue ? _atual.Data.Value.ToString("dd/MM/yyyy") : string.Empty;
            txtDataPrev.Text = _atual.DataEntrega.HasValue ? _atual.DataEntrega.Value.ToString("dd/MM/yyyy") : string.Empty;
            txtObs.Text = _atual.Obs ?? string.Empty;

            _itens = await _repo.ListarItensEntregaAsync(_atual.CodFerraFunc);
            UiHelpers.BindSortableGrid(dgvItens, _itens);
            if (dgvItens.Columns.Count > 0)
            {
                foreach (DataGridViewColumn c in dgvItens.Columns) c.Visible = false;
                ShowCol(dgvItens, nameof(FerramentaEntregaItem.Entrege), "Entr.", 52);
                ShowCol(dgvItens, nameof(FerramentaEntregaItem.Atualizado), "Atu.", 48);
                ShowCol(dgvItens, nameof(FerramentaEntregaItem.Qde), "Saldo Qde", 85, "N2", DataGridViewContentAlignment.MiddleRight);
                ShowCol(dgvItens, nameof(FerramentaEntregaItem.Descricao), "Ferramenta", 280);
                ShowCol(dgvItens, nameof(FerramentaEntregaItem.Modelo), "Modelo", 160);
                ShowCol(dgvItens, nameof(FerramentaEntregaItem.DataLimite), "Data Limite / Ret.", 100, "dd/MM/yyyy");
            }
        }

        private async void BtnRetornoTotal_Click(object sender, EventArgs e)
        {
            if (_atual == null) return;
            if (MessageBox.Show($"Confirmar o retorno TOTAL de todas as ferramentas pendentes desta cautela #{_atual.CodFerraFunc} na data {dtpDataRetorno.Value:dd/MM/yyyy}?",
                "Retorno Total", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                int n = await _repo.RetornoTotalAsync(_atual.CodFerraFunc, dtpDataRetorno.Value.Date);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "UPDATE", "fer_entregas", _atual.CodFerraFunc.ToString(),
                    $"Retorno total de {n} item(ns) na cautela #{_atual.CodFerraFunc}");
                _atual.DataEntrega = dtpDataRetorno.Value.Date;
                await RecarregarItensAsync();
                await PesquisarAsync();
                MessageBox.Show(n > 0 ? $"{n} item(ns) devolvido(s) e acrescentado(s) ao estoque com sucesso!" : "Não havia itens pendentes para devolver nesta cautela.",
                    "Retorno de Ferramentas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Retorno de Ferramentas", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private async void BtnRetornoParcial_Click(object sender, EventArgs e)
        {
            var it = dgvItens.CurrentRow?.DataBoundItem as FerramentaEntregaItem;
            if (it == null) { MessageBox.Show("Selecione uma ferramenta na grade para devolução parcial.", "Entrega Parcial", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            decimal qde = ParseDec(txtQdeParcial.Text);
            if (qde <= 0) { MessageBox.Show("Informe a quantidade devolvida (> 0).", "Entrega Parcial", MessageBoxButtons.OK, MessageBoxIcon.Warning); txtQdeParcial.Focus(); return; }

            try
            {
                await _repo.RetornoParcialAsync(it.Codigo, dtpDataRetorno.Value.Date, qde);
                await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "UPDATE", "fer_entrega_itens", it.Codigo.ToString(),
                    $"Retorno parcial de {qde:N2} un de '{it.Descricao}' na cautela #{_atual.CodFerraFunc}");
                txtQdeParcial.Clear();
                await RecarregarItensAsync();
                MessageBox.Show("Devolução parcial registrada e estoque atualizado com sucesso!", "Entrega Parcial", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Entrega Parcial", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnVoltar_Click(object sender, EventArgs e) => tabMain.SelectedTab = tabPesquisa;
        private async void Filtro_Changed(object sender, EventArgs e) => await PesquisarAsync();
        private async void DgvPesquisa_CellDoubleClick(object sender, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) await AbrirSelecionadoAsync(); }
        private async void DgvPesquisa_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.Handled = true; await AbrirSelecionadoAsync(); } }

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
