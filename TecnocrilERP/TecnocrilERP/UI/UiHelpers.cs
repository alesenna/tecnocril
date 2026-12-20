using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using TecnocrilERP.Services;

namespace TecnocrilERP.UI
{
    public static class UiHelpers
    {
        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = AppTheme.BorderColor;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = 30;
            dgv.ColumnHeadersHeight = 34;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(241, 245, 249),
                ForeColor = AppTheme.TextPrimary,
                Font = AppTheme.FontBodyBold,
                SelectionBackColor = Color.FromArgb(241, 245, 249),
                SelectionForeColor = AppTheme.TextPrimary,
                Padding = new Padding(6, 0, 6, 0)
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = AppTheme.TextPrimary,
                Font = AppTheme.FontBody,
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Color.FromArgb(30, 58, 138),
                Padding = new Padding(6, 0, 6, 0)
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252)
            };

            // Double buffering para rolagem suave
            typeof(DataGridView).InvokeMember(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null, dgv, new object[] { true });
        }

        /// <summary>
        /// Vincula uma lista ao DataGridView usando SortableBindingList e habilita ordenacao
        /// ao clicar no cabecalho de qualquer coluna.
        /// </summary>
        public static void BindSortableGrid<T>(DataGridView dgv, IEnumerable<T> items)
        {
            dgv.DataSource = null;
            dgv.DataSource = new SortableBindingList<T>(items ?? Array.Empty<T>());
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (!string.IsNullOrEmpty(col.DataPropertyName))
                    col.SortMode = DataGridViewColumnSortMode.Automatic;
            }
        }

        /// <summary>
        /// Aplica mascara automatica de CPF (000.000.000-00) e valida ao sair do campo (Leave).
        /// </summary>
        public static void AplicarMascaraCpf(TextBox txt, ErrorProvider ep = null)
        {
            txt.MaxLength = 14;
            bool updating = false;

            txt.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };

            txt.TextChanged += (s, e) =>
            {
                if (updating) return;
                updating = true;
                string fmt = DocumentoValidator.FormatarCpf(txt.Text);
                if (txt.Text != fmt)
                {
                    txt.Text = fmt;
                    txt.SelectionStart = txt.Text.Length;
                }
                txt.BackColor = Color.White;
                ep?.SetError(txt, "");
                updating = false;
            };

            txt.Leave += (s, e) =>
            {
                string dig = DocumentoValidator.ApenasDigitos(txt.Text);
                if (dig.Length == 0)
                {
                    txt.BackColor = Color.White;
                    ep?.SetError(txt, "");
                    return;
                }
                txt.Text = DocumentoValidator.FormatarCpf(dig);
                if (!DocumentoValidator.ValidarCpf(dig))
                {
                    txt.BackColor = Color.FromArgb(254, 226, 226);
                    ep?.SetError(txt, "CPF inválido.");
                    ShowWarning($"O CPF informado ({txt.Text}) é inválido. Verifique os dígitos.");
                }
                else
                {
                    txt.BackColor = Color.FromArgb(240, 253, 244);
                    ep?.SetError(txt, "");
                }
            };
        }

        /// <summary>
        /// Aplica mascara dinamica de CPF (11 digitos) ou CNPJ (14 digitos) e valida ao sair do campo (Leave).
        /// </summary>
        public static void AplicarMascaraCpfCnpj(TextBox txt, ErrorProvider ep = null)
        {
            txt.MaxLength = 18;
            bool updating = false;

            txt.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };

            txt.TextChanged += (s, e) =>
            {
                if (updating) return;
                updating = true;
                string fmt = DocumentoValidator.FormatarCpfOuCnpj(txt.Text);
                if (txt.Text != fmt)
                {
                    txt.Text = fmt;
                    txt.SelectionStart = txt.Text.Length;
                }
                txt.BackColor = Color.White;
                ep?.SetError(txt, "");
                updating = false;
            };

            txt.Leave += (s, e) =>
            {
                string dig = DocumentoValidator.ApenasDigitos(txt.Text);
                if (dig.Length == 0)
                {
                    txt.BackColor = Color.White;
                    ep?.SetError(txt, "");
                    return;
                }
                txt.Text = DocumentoValidator.FormatarCpfOuCnpj(dig);
                if (!DocumentoValidator.ValidarCpfOuCnpj(dig))
                {
                    string tipo = dig.Length <= 11 ? "CPF" : "CNPJ";
                    txt.BackColor = Color.FromArgb(254, 226, 226);
                    ep?.SetError(txt, $"{tipo} inválido.");
                    ShowWarning($"O {tipo} informado ({txt.Text}) é inválido. Verifique os dígitos.");
                }
                else
                {
                    txt.BackColor = Color.FromArgb(240, 253, 244);
                    ep?.SetError(txt, "");
                }
            };
        }

        /// <summary>
        /// Aplica mascara automatica de CEP (00000-000).
        /// </summary>
        public static void AplicarMascaraCep(TextBox txt)
        {
            txt.MaxLength = 9;
            bool updating = false;

            txt.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };

            txt.TextChanged += (s, e) =>
            {
                if (updating) return;
                updating = true;
                string fmt = DocumentoValidator.FormatarCep(txt.Text);
                if (txt.Text != fmt)
                {
                    txt.Text = fmt;
                    txt.SelectionStart = txt.Text.Length;
                }
                updating = false;
            };
        }

        /// <summary>
        /// Executa consulta assincrona de CEP via API dos Correios (ViaCEP/BrasilAPI + fallback local)
        /// preenchendo automaticamente endereco, bairro, cidade e UF.
        /// </summary>
        public static async Task BuscarCepApiAsync(
            Form owner,
            TextBox txtCep,
            TextBox txtEndereco,
            TextBox txtBairro,
            TextBox txtCidade,
            TextBox txtUf,
            Control focoApos = null,
            bool silenciosoSeVazio = false)
        {
            string dig = DocumentoValidator.ApenasDigitos(txtCep.Text);
            if (dig.Length == 0 && silenciosoSeVazio) return;
            if (dig.Length != 8)
            {
                if (!silenciosoSeVazio)
                    ShowWarning("Informe um CEP com 8 dígitos para consultar.");
                return;
            }

            Cursor prev = owner.Cursor;
            owner.Cursor = Cursors.WaitCursor;
            try
            {
                var svc = new CepService();
                CepConsultaResult res = await svc.ConsultarAsync(dig);
                if (res == null)
                {
                    if (!silenciosoSeVazio)
                        ShowInfo($"CEP {DocumentoValidator.FormatarCep(dig)} não encontrado nos Correios (ViaCEP/BrasilAPI) nem na base local.");
                    return;
                }

                txtCep.Text = res.Cep;
                if (!string.IsNullOrWhiteSpace(res.Logradouro)) txtEndereco.Text = res.Logradouro;
                if (!string.IsNullOrWhiteSpace(res.Bairro)) txtBairro.Text = res.Bairro;
                if (!string.IsNullOrWhiteSpace(res.Cidade)) txtCidade.Text = res.Cidade;
                if (!string.IsNullOrWhiteSpace(res.Uf)) txtUf.Text = res.Uf;
                focoApos?.Focus();
            }
            catch (Exception ex)
            {
                if (!silenciosoSeVazio)
                    ShowError("Erro ao consultar CEP na API dos Correios.", ex);
            }
            finally
            {
                owner.Cursor = prev;
            }
        }

        public static void AddField(TableLayoutPanel tlp, int col, int row, string labelText, Control input, int colSpan = 1)
        {
            var panel = new Panel { Dock = DockStyle.Fill, Margin = new Padding(4, 2, 4, 2) };
            var lbl = new Label
            {
                Text = labelText,
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.TextMuted,
                Dock = DockStyle.Top,
                Height = 18
            };
            input.Dock = DockStyle.Top;
            input.Font = AppTheme.FontBody;
            panel.Controls.Add(input);
            panel.Controls.Add(lbl);
            tlp.Controls.Add(panel, col, row);
            if (colSpan > 1) tlp.SetColumnSpan(panel, colSpan);
        }

        public static DateTimePicker CreateOptionalDatePicker(DateTime? value = null)
        {
            var dtp = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                ShowCheckBox = true,
                Font = AppTheme.FontBody
            };
            if (value.HasValue && value.Value >= dtp.MinDate && value.Value <= dtp.MaxDate)
            {
                dtp.Value = value.Value;
                dtp.Checked = true;
            }
            else
            {
                dtp.Value = DateTime.Today;
                dtp.Checked = false;
            }
            return dtp;
        }

        public static DateTime? GetOptionalDate(DateTimePicker dtp) => dtp.Checked ? dtp.Value.Date : (DateTime?)null;

        public static void SetOptionalDate(DateTimePicker dtp, DateTime? value)
        {
            if (value.HasValue && value.Value >= dtp.MinDate && value.Value <= dtp.MaxDate)
            {
                dtp.Value = value.Value;
                dtp.Checked = true;
            }
            else
            {
                dtp.Value = DateTime.Today;
                dtp.Checked = false;
            }
        }

        public static void ShowError(string msg, Exception ex = null)
        {
            string full = ex == null ? msg : $"{msg}\n\nDetalhes: {ex.Message}";
            MessageBox.Show(full, "Tecnocril ERP — Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ShowInfo(string msg)
        {
            MessageBox.Show(msg, "Tecnocril ERP", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ShowWarning(string msg)
        {
            MessageBox.Show(msg, "Tecnocril ERP — Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool Confirm(string msg)
        {
            return MessageBox.Show(msg, "Tecnocril ERP — Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }
    }
}
