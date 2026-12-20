using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Security;
using Tecnocril.WinForms.Reports;
using Tecnocril.WinForms.UI;

namespace Tecnocril.WinForms.Forms.Rh
{
    public partial class FrmControleHoras : Form
    {
        private readonly RhFolhaRepository _repo;
        private readonly FuncionarioRepository _funcRepo;
        private readonly UsuarioRepository _userRepo;

        private List<Funcionario> _funcionarios = new List<Funcionario>();
        private List<FornecimentoObraLookup> _fornecimentos = new List<FornecimentoObraLookup>();
        private List<PontoApontamento> _apontamentos = new List<PontoApontamento>();

        public FrmControleHoras()
        {
            InitializeComponent();
            if (DesignModeHelper.IsDesignMode) return;

            var factory = new DbConnectionFactory();
            _repo = new RhFolhaRepository(factory);
            _funcRepo = new FuncionarioRepository(factory);
            _userRepo = new UsuarioRepository(factory);

            dtpDe.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpAte.Value = DateTime.Today;
            txtObra.KeyDown += async (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await PesquisarAsync(); } };
        }

        private async void FrmControleHoras_Load(object sender, EventArgs e)
        {
            if (DesignModeHelper.IsDesignMode) return;
            _funcionarios = await _funcRepo.ListarAsync(limit: 1000);
            _fornecimentos = await _repo.ListarFornecimentosObraAsync();

            var listaCombo = new List<Funcionario> { new Funcionario { CodFunc = 0, Nome = "(Todos os Funcionários)" } };
            listaCombo.AddRange(_funcionarios);
            cboFunc.DisplayMember = nameof(Funcionario.Nome);
            cboFunc.ValueMember = nameof(Funcionario.CodFunc);
            cboFunc.DataSource = listaCombo;

            await PesquisarAsync();
        }

        private async Task PesquisarAsync()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                var fSel = cboFunc.SelectedItem as Funcionario;
                int? codF = (fSel != null && fSel.CodFunc > 0) ? fSel.CodFunc : (int?)null;
                string st = cboStatus.SelectedItem?.ToString() ?? "TODOS";
                if (st == "TODOS") st = string.Empty;
                string tp = cboTipo.SelectedItem?.ToString() ?? "TODOS";
                if (tp == "TODOS") tp = string.Empty;

                _apontamentos = await _repo.ListarPontoAsync(dtpDe.Value, dtpAte.Value, codF, txtObra.Text, st, tp, chkArquivo.Checked, limit: 2500);

                UiHelpers.BindSortableGrid(dgvPonto, _apontamentos);
                OcultarTodas(dgvPonto);
                int i = 0;
                ShowCol(dgvPonto, nameof(PontoApontamento.Cod), "Cód.", 62, displayIndex: i++);
                ShowCol(dgvPonto, nameof(PontoApontamento.Dia), "Data", 86, "dd/MM/yyyy", false, i++);
                ShowCol(dgvPonto, nameof(PontoApontamento.Chapa), "Chapa", 64, displayIndex: i++);
                ShowCol(dgvPonto, nameof(PontoApontamento.NomeFunc), "Funcionário", 230, displayIndex: i++);
                ShowCol(dgvPonto, nameof(PontoApontamento.Setor), "Setor", 120, displayIndex: i++);
                ShowCol(dgvPonto, nameof(PontoApontamento.TipoTexto), "Tipo", 92, displayIndex: i++);
                ShowCol(dgvPonto, nameof(PontoApontamento.CodForne), "Cód. Obra / Forn.", 114, displayIndex: i++);
                ShowCol(dgvPonto, nameof(PontoApontamento.HorasTexto), "Horas (HH:MM)", 94, displayIndex: i++);
                ShowCol(dgvPonto, nameof(PontoApontamento.HorasDecimais), "Dec. (h)", 76, "N2", true, i++);
                ShowCol(dgvPonto, nameof(PontoApontamento.Confirmado), "Status", 96, displayIndex: i++);

                AtualizarKpisEResumos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao consultar ponto: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }

        private void AtualizarKpisEResumos()
        {
            decimal hNorm = _apontamentos.Where(a => a.TipoTexto == "NORMAL").Sum(a => a.HorasDecimais);
            decimal hHe = _apontamentos.Where(a => a.TipoTexto == "HORA EXTRA").Sum(a => a.HorasDecimais);
            decimal hFalta = _apontamentos.Where(a => a.TipoTexto == "FALTA").Sum(a => a.HorasDecimais);
            int qPend = _apontamentos.Count(a => !string.Equals(a.Confirmado, "Confirmado", StringComparison.OrdinalIgnoreCase));

            lblKpiNormVal.Text = $"{hNorm:N2} h";
            lblKpiNormSub.Text = $"{_apontamentos.Count(a => a.TipoTexto == "NORMAL")} apontamento(s)";
            lblKpiHeVal.Text = $"{hHe:N2} h";
            lblKpiHeSub.Text = $"{_apontamentos.Count(a => a.TipoTexto == "HORA EXTRA")} lançamento(s) HE";
            lblKpiFaltaVal.Text = $"{hFalta:N2} h";
            lblKpiFaltaSub.Text = $"{_apontamentos.Count(a => a.TipoTexto == "FALTA")} registro(s) de falta";
            lblKpiPendVal.Text = $"{qPend} reg.";
            lblKpiPendSub.Text = $"Total no filtro: {_apontamentos.Count} registro(s)";

            // Resumo por Funcionário
            var resFunc = _apontamentos
                .GroupBy(a => new { Cod = a.CodFun ?? 0, a.Chapa, a.NomeFunc, a.Setor, a.Funcao })
                .Select(g => new PontoResumoFuncRow
                {
                    CodFun = g.Key.Cod,
                    Chapa = g.Key.Chapa,
                    NomeFunc = g.Key.NomeFunc,
                    Setor = g.Key.Setor,
                    Funcao = g.Key.Funcao,
                    QtdeDias = g.Select(x => x.Dia).Distinct().Count(),
                    HorasNormais = g.Where(x => x.TipoTexto == "NORMAL").Sum(x => x.HorasDecimais),
                    HorasExtras = g.Where(x => x.TipoTexto == "HORA EXTRA").Sum(x => x.HorasDecimais),
                    HorasFaltas = g.Where(x => x.TipoTexto == "FALTA").Sum(x => x.HorasDecimais)
                })
                .OrderBy(r => r.NomeFunc)
                .ToList();

            UiHelpers.BindSortableGrid(dgvResumoFunc, resFunc);
            OcultarTodas(dgvResumoFunc);
            int j = 0;
            ShowCol(dgvResumoFunc, nameof(PontoResumoFuncRow.Chapa), "Chapa", 64, displayIndex: j++);
            ShowCol(dgvResumoFunc, nameof(PontoResumoFuncRow.NomeFunc), "Funcionário", 260, displayIndex: j++);
            ShowCol(dgvResumoFunc, nameof(PontoResumoFuncRow.Setor), "Setor", 120, displayIndex: j++);
            ShowCol(dgvResumoFunc, nameof(PontoResumoFuncRow.Funcao), "Função", 140, displayIndex: j++);
            ShowCol(dgvResumoFunc, nameof(PontoResumoFuncRow.QtdeDias), "Dias", 64, "N0", true, j++);
            ShowCol(dgvResumoFunc, nameof(PontoResumoFuncRow.HorasNormais), "H. Normais", 96, "N2", true, j++);
            ShowCol(dgvResumoFunc, nameof(PontoResumoFuncRow.HorasExtras), "H. Extras", 96, "N2", true, j++);
            ShowCol(dgvResumoFunc, nameof(PontoResumoFuncRow.HorasFaltas), "Faltas (h)", 96, "N2", true, j++);
            ShowCol(dgvResumoFunc, nameof(PontoResumoFuncRow.TotalHoras), "Total Trab. (h)", 106, "N2", true, j++);

            // Resumo por Obra
            var dicObras = _fornecimentos.GroupBy(f => f.CodFornecimento, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().Obra, StringComparer.OrdinalIgnoreCase);

            var resObra = _apontamentos
                .GroupBy(a => (a.CodForne ?? "").Trim().ToUpperInvariant())
                .Select(g => new PontoResumoObraRow
                {
                    CodForne = string.IsNullOrEmpty(g.Key) ? "(Sem Obra)" : g.Key,
                    DescricaoObra = dicObras.TryGetValue(g.Key, out var ob) ? ob : (g.Key == "FALTA" ? "FALTAS / AUSÊNCIAS" : string.Empty),
                    QtdeApontamentos = g.Count(),
                    HorasNormais = g.Where(x => x.TipoTexto == "NORMAL").Sum(x => x.HorasDecimais),
                    HorasExtras = g.Where(x => x.TipoTexto == "HORA EXTRA").Sum(x => x.HorasDecimais)
                })
                .OrderByDescending(r => r.TotalHoras)
                .ToList();

            UiHelpers.BindSortableGrid(dgvResumoObra, resObra);
            OcultarTodas(dgvResumoObra);
            int k = 0;
            ShowCol(dgvResumoObra, nameof(PontoResumoObraRow.CodForne), "Cód. Forn.", 108, displayIndex: k++);
            ShowCol(dgvResumoObra, nameof(PontoResumoObraRow.DescricaoObra), "Obra / Descrição", 360, displayIndex: k++);
            ShowCol(dgvResumoObra, nameof(PontoResumoObraRow.QtdeApontamentos), "Apont.", 76, "N0", true, k++);
            ShowCol(dgvResumoObra, nameof(PontoResumoObraRow.HorasNormais), "H. Normais", 98, "N2", true, k++);
            ShowCol(dgvResumoObra, nameof(PontoResumoObraRow.HorasExtras), "H. Extras", 98, "N2", true, k++);
            ShowCol(dgvResumoObra, nameof(PontoResumoObraRow.TotalHoras), "Total (h)", 106, "N2", true, k++);
        }

        private void DgvPonto_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var item = dgvPonto.Rows[e.RowIndex].DataBoundItem as PontoApontamento;
            if (item == null) return;
            string col = dgvPonto.Columns[e.ColumnIndex].DataPropertyName;
            if (col == nameof(PontoApontamento.Confirmado))
            {
                bool conf = string.Equals(item.Confirmado, "Confirmado", StringComparison.OrdinalIgnoreCase);
                bool erro = string.Equals(item.Confirmado, "Erro", StringComparison.OrdinalIgnoreCase);
                e.CellStyle.BackColor = conf ? Color.FromArgb(220, 252, 231) : (erro ? Color.FromArgb(254, 226, 226) : Color.FromArgb(254, 243, 199));
                e.CellStyle.ForeColor = conf ? Color.FromArgb(22, 101, 52) : (erro ? Color.FromArgb(153, 27, 27) : Color.FromArgb(146, 64, 14));
                e.CellStyle.Font = new Font(dgvPonto.Font, FontStyle.Bold);
            }
            else if (col == nameof(PontoApontamento.TipoTexto) && item.TipoTexto == "FALTA")
            {
                e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                e.CellStyle.Font = new Font(dgvPonto.Font, FontStyle.Bold);
            }
        }

        private async void BtnPesquisar_Click(object sender, EventArgs e) => await PesquisarAsync();
        private async void BtnNovo_Click(object sender, EventArgs e) => await AbrirEditorApontamentoAsync(null);
        private async void BtnEditar_Click(object sender, EventArgs e)
        {
            var sel = dgvPonto.CurrentRow?.DataBoundItem as PontoApontamento;
            if (sel != null) await AbrirEditorApontamentoAsync(sel);
        }

        private async Task AbrirEditorApontamentoAsync(PontoApontamento existente)
        {
            bool novo = existente == null;
            using (var dlg = new Form
            {
                Text = novo ? "Novo Apontamento de Horas" : $"Editar Apontamento #{existente.Cod}",
                Size = new Size(500, 320),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            })
            {
                var l1 = new Label { Text = "Funcionário:", Location = new Point(14, 12), AutoSize = true };
                var cboF = new ComboBox { Location = new Point(14, 30), Width = 454, DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = nameof(Funcionario.Nome), ValueMember = nameof(Funcionario.CodFunc), DataSource = _funcionarios.ToList() };
                if (existente?.CodFun != null) cboF.SelectedValue = existente.CodFun.Value;

                var l2 = new Label { Text = "Data:", Location = new Point(14, 66), AutoSize = true };
                var dtp = new DateTimePicker { Location = new Point(14, 84), Width = 114, Format = DateTimePickerFormat.Short, Value = existente?.Dia ?? DateTime.Today };

                var l3 = new Label { Text = "Tipo:", Location = new Point(140, 66), AutoSize = true };
                var cboT = new ComboBox { Location = new Point(140, 84), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
                cboT.Items.AddRange(new object[] { "NORMAL", "HORA EXTRA", "FÉRIAS", "FALTA" });
                cboT.SelectedIndex = existente == null ? 0 : Math.Max(0, cboT.FindStringExact(existente.TipoTexto));

                var l4 = new Label { Text = "Horas (HH:MM):", Location = new Point(292, 66), AutoSize = true };
                var mskH = new MaskedTextBox { Location = new Point(292, 84), Width = 78, Mask = "00:00", Text = existente != null ? existente.HorasTexto : "09:00" };

                var l5 = new Label { Text = "Status:", Location = new Point(380, 66), AutoSize = true };
                var cboS = new ComboBox { Location = new Point(380, 84), Width = 88, DropDownStyle = ComboBoxStyle.DropDownList };
                cboS.Items.AddRange(new object[] { "Confirmado", "Não Conf." });
                cboS.SelectedIndex = existente != null && existente.Confirmado == "Não Conf." ? 1 : 0;

                var l6 = new Label { Text = "Código da Obra / Fornecimento (ou 'FALTA'):", Location = new Point(14, 122), AutoSize = true };
                var cboOb = new ComboBox { Location = new Point(14, 140), Width = 454, DropDownStyle = ComboBoxStyle.DropDown };
                foreach (var f in _fornecimentos.Take(250)) cboOb.Items.Add(f.CodFornecimento);
                cboOb.Text = existente?.CodForne ?? string.Empty;

                cboT.SelectedIndexChanged += (s, ev) =>
                {
                    if (cboT.SelectedItem?.ToString() == "FALTA") cboOb.Text = "FALTA";
                };

                var chkProxDia = new CheckBox { Text = "Continuar lançando próximo dia útil após salvar", Location = new Point(14, 178), AutoSize = true, Checked = novo, Visible = novo };
                var ok = new Button { Text = "Salvar", Location = new Point(276, 224), Size = new Size(92, 32), BackColor = Color.FromArgb(22, 101, 52), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
                var can = new Button { Text = "Fechar", DialogResult = DialogResult.Cancel, Location = new Point(376, 224), Size = new Size(92, 32), FlatStyle = FlatStyle.Flat };

                ok.Click += async (s, ev) =>
                {
                    var func = cboF.SelectedItem as Funcionario;
                    if (func == null) { MessageBox.Show("Selecione o funcionário.", "Validação"); return; }
                    if (!TimeSpan.TryParseExact(mskH.Text, @"hh\:mm", CultureInfo.InvariantCulture, out var ts) || ts <= TimeSpan.Zero)
                    {
                        MessageBox.Show("Informe horas válidas no formato HH:MM (ex.: 09:00).", "Validação");
                        mskH.Focus();
                        return;
                    }
                    string tipo = cboT.SelectedItem?.ToString() ?? "NORMAL";
                    string he = tipo == "HORA EXTRA" ? "S" : (tipo == "FÉRIAS" ? "F" : string.Empty);
                    string codForne = tipo == "FALTA" ? "FALTA" : cboOb.Text.Trim();
                    var pt = existente ?? new PontoApontamento();
                    pt.CodFun = func.CodFunc;
                    pt.Chapa = func.Chapa;
                    pt.Setor = func.Setor;
                    pt.Dia = dtp.Value.Date;
                    pt.HorasTotal = ts;
                    pt.CodForne = codForne;
                    pt.He = he;
                    pt.Confirmado = cboS.SelectedItem?.ToString() ?? "Confirmado";
                    await _repo.SalvarApontamentoAsync(pt);

                    if (novo && chkProxDia.Checked)
                    {
                        DateTime prox = dtp.Value.Date.AddDays(1);
                        if (prox.DayOfWeek == DayOfWeek.Saturday) prox = prox.AddDays(2);
                        else if (prox.DayOfWeek == DayOfWeek.Sunday) prox = prox.AddDays(1);
                        dtp.Value = prox;
                        mskH.Focus();
                    }
                    else
                    {
                        dlg.DialogResult = DialogResult.OK;
                    }
                };

                dlg.Controls.AddRange(new Control[] { l1, cboF, l2, dtp, l3, cboT, l4, mskH, l5, cboS, l6, cboOb, chkProxDia, ok, can });
                dlg.ShowDialog(this);
                await PesquisarAsync();
            }
        }

        private async void BtnExcluir_Click(object sender, EventArgs e)
        {
            var sel = dgvPonto.CurrentRow?.DataBoundItem as PontoApontamento;
            if (sel == null) return;
            if (MessageBox.Show($"Excluir apontamento de {sel.NomeFunc} em {sel.Dia:dd/MM/yyyy} ({sel.HorasTexto})?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            await _repo.ExcluirApontamentoAsync(sel.Cod);
            await PesquisarAsync();
        }

        private async void BtnConfirmarSel_Click(object sender, EventArgs e)
        {
            var sel = dgvPonto.CurrentRow?.DataBoundItem as PontoApontamento;
            if (sel == null) return;
            await _repo.ConfirmarPontoEmLoteAsync(new[] { sel.Cod });
            await PesquisarAsync();
        }

        private async void BtnConfirmarLote_Click(object sender, EventArgs e)
        {
            var pendentes = _apontamentos.Where(a => !string.Equals(a.Confirmado, "Confirmado", StringComparison.OrdinalIgnoreCase)).Select(a => a.Cod).ToList();
            if (pendentes.Count == 0)
            {
                MessageBox.Show("Todos os registros filtrados já estão confirmados.", "Confirmação de Ponto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show($"Confirmar {pendentes.Count} apontamento(s) pendente(s) no filtro atual?", "Confirmar em Lote", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            int n = await _repo.ConfirmarPontoEmLoteAsync(pendentes);
            await _userRepo.RegistrarAuditAsync(SessaoAtual.Login, "CONFIRMAR_PONTO_LOTE", "RH_CONTROLE_HORAS", null, $"Confirmados {n} registros ({dtpDe.Value:dd/MM/yyyy} a {dtpAte.Value:dd/MM/yyyy})");
            await PesquisarAsync();
        }

        private void BtnImprimirPonto_Click(object sender, EventArgs e)
        {
            string periodo = $"{dtpDe.Value:dd/MM/yyyy} a {dtpAte.Value:dd/MM/yyyy} | Status: {cboStatus.SelectedItem}";
            RelatorioEtapa7BHelper.AbrirRelatorioPonto(this, periodo, _apontamentos);
        }

        private void BtnExportarCsv_Click(object sender, EventArgs e)
        {
            var dgv = tabMain.SelectedTab == tabResumoFunc ? dgvResumoFunc : (tabMain.SelectedTab == tabResumoObra ? dgvResumoObra : dgvPonto);
            if (dgv.Rows.Count == 0) return;
            using (var sfd = new SaveFileDialog { Filter = "CSV (Excel)|*.csv", FileName = "controle_horas.csv" })
            {
                if (sfd.ShowDialog(this) != DialogResult.OK) return;
                var cols = dgv.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToList();
                var sb = new StringBuilder();
                sb.AppendLine(string.Join(";", cols.Select(c => $"\"{(c.HeaderText ?? "").Replace("\"", "\"\"")}\"")));
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;
                    sb.AppendLine(string.Join(";", cols.Select(c => $"\"{Convert.ToString(row.Cells[c.Index].FormattedValue ?? "").Replace("\"", "\"\"")}\"")));
                }
                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show($"Exportado com sucesso:\n{sfd.FileName}", "Exportar CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static void OcultarTodas(DataGridView dgv)
        {
            foreach (DataGridViewColumn c in dgv.Columns) c.Visible = false;
        }

        private static void ShowCol(DataGridView dgv, string prop, string header, int width, string fmt = null, bool right = false, int? displayIndex = null)
        {
            var col = dgv.Columns.Cast<DataGridViewColumn>().FirstOrDefault(c => string.Equals(c.DataPropertyName, prop, StringComparison.OrdinalIgnoreCase));
            if (col == null) return;
            col.Visible = true;
            col.HeaderText = header;
            col.Width = width;
            if (!string.IsNullOrEmpty(fmt)) col.DefaultCellStyle.Format = fmt;
            if (right) col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            if (displayIndex.HasValue && displayIndex.Value < dgv.Columns.Count) col.DisplayIndex = displayIndex.Value;
        }
    }
}
