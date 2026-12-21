using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tecnocril.Data;
using Tecnocril.Data.Repositories;
using Tecnocril.Services.External;
using Tecnocril.Services.Validation;

namespace Tecnocril.WinForms.UI
{
    internal static class UiHelpers
    {
        public static void BindSortableGrid<T>(DataGridView dgv, IEnumerable<T> items)
        {
            // Se o grid ainda não possui colunas definidas no Designer, gera automaticamente na primeira carga
            // e preserva as colunas/formatações nas recargas seguintes.
            bool autoGerar = dgv.Columns.Count == 0;
            dgv.AutoGenerateColumns = autoGerar;
            dgv.DataSource = null;
            dgv.DataSource = new SortableBindingList<T>(items ?? Array.Empty<T>());
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (!string.IsNullOrEmpty(col.DataPropertyName))
                    col.SortMode = DataGridViewColumnSortMode.Automatic;
            }
            typeof(DataGridView).InvokeMember(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null, dgv, new object[] { true });
        }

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
                txt.BackColor = SystemColors.Window;
                ep?.SetError(txt, string.Empty);
                updating = false;
            };
            txt.Leave += (s, e) =>
            {
                string dig = DocumentoValidator.SomenteDigitos(txt.Text);
                if (dig.Length == 0)
                {
                    txt.BackColor = SystemColors.Window;
                    ep?.SetError(txt, string.Empty);
                    return;
                }
                txt.Text = DocumentoValidator.FormatarCpf(dig);
                if (!DocumentoValidator.ValidarCpf(dig))
                {
                    txt.BackColor = Color.FromArgb(254, 226, 226);
                    ep?.SetError(txt, "CPF inválido.");
                    MessageBox.Show($"O CPF informado ({txt.Text}) é inválido. Verifique os dígitos.", "Validação de CPF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    txt.BackColor = Color.FromArgb(240, 253, 244);
                    ep?.SetError(txt, string.Empty);
                }
            };
        }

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
                txt.BackColor = SystemColors.Window;
                ep?.SetError(txt, string.Empty);
                updating = false;
            };
            txt.Leave += (s, e) =>
            {
                string dig = DocumentoValidator.SomenteDigitos(txt.Text);
                if (dig.Length == 0)
                {
                    txt.BackColor = SystemColors.Window;
                    ep?.SetError(txt, string.Empty);
                    return;
                }
                txt.Text = DocumentoValidator.FormatarCpfOuCnpj(dig);
                if (!DocumentoValidator.ValidarCpfOuCnpj(dig))
                {
                    string tipo = dig.Length <= 11 ? "CPF" : "CNPJ";
                    txt.BackColor = Color.FromArgb(254, 226, 226);
                    ep?.SetError(txt, $"{tipo} inválido.");
                    MessageBox.Show($"O {tipo} informado ({txt.Text}) é inválido. Verifique os dígitos.", $"Validação de {tipo}", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    txt.BackColor = Color.FromArgb(240, 253, 244);
                    ep?.SetError(txt, string.Empty);
                }
            };
        }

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

        public static async Task BuscarCepApiAsync(
            Form owner,
            TextBox txtCep,
            TextBox txtEndereco,
            TextBox txtBairro,
            TextBox txtCidade,
            TextBox txtUf,
            Control focoApos = null,
            bool silencioso = false)
        {
            string dig = DocumentoValidator.SomenteDigitos(txtCep.Text);
            if (dig.Length == 0 && silencioso) return;
            if (dig.Length != 8)
            {
                if (!silencioso)
                    MessageBox.Show("Informe um CEP válido com 8 dígitos.", "Consulta de CEP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cursor prev = owner.Cursor;
            owner.Cursor = Cursors.WaitCursor;
            try
            {
                var svc = new ViaCepService();
                var res = await svc.BuscarEnderecoAsync(dig);

                // Fallback na base local cad_ceps se API offline
                if (!res.Encontrado)
                {
                    try
                    {
                        var local = await new CepRepository(new DbConnectionFactory()).BuscarPorCepAsync(dig);
                        if (local != null)
                        {
                            res = new EnderecoCepResult
                            {
                                Encontrado = true,
                                Cep = DocumentoValidator.FormatarCep(local.Cep),
                                Logradouro = local.EnderecoCompleto,
                                Bairro = local.Bairro,
                                Localidade = local.Cidade,
                                Uf = local.Uf,
                                Fonte = "Base Local"
                            };
                        }
                    }
                    catch { }
                }

                if (!res.Encontrado)
                {
                    if (!silencioso)
                        MessageBox.Show(res.MensagemErro ?? "CEP não encontrado.", "Consulta de CEP", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                txtCep.Text = res.Cep;
                if (!string.IsNullOrWhiteSpace(res.Logradouro)) txtEndereco.Text = res.Logradouro;
                if (!string.IsNullOrWhiteSpace(res.Bairro)) txtBairro.Text = res.Bairro;
                if (!string.IsNullOrWhiteSpace(res.Localidade)) txtCidade.Text = res.Localidade;
                if (!string.IsNullOrWhiteSpace(res.Uf)) txtUf.Text = res.Uf;
                focoApos?.Focus();
            }
            catch (Exception ex)
            {
                if (!silencioso)
                    MessageBox.Show($"Erro ao consultar CEP: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                owner.Cursor = prev;
            }
        }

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

        public static DateTime? GetOptionalDate(DateTimePicker dtp) => dtp.Checked ? dtp.Value.Date : (DateTime?)null;

        /// <summary>
        /// Converte conteúdo RTF legado (salvo pelo TDBRichEdit do Delphi 7/Paradox, ex.: {\rtf1\ansi...})
        /// em texto puro legível com quebras de linha CRLF compatíveis com TextBox multiline e RDLC.
        /// Se o texto já estiver em formato plano, retorna intacto.
        /// </summary>
        public static string LimparRtf(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return string.Empty;
            string trimmed = texto.TrimStart();
            if (!trimmed.StartsWith(@"{\rtf", StringComparison.OrdinalIgnoreCase))
                return texto;

            try
            {
                using (var rtb = new RichTextBox())
                {
                    rtb.Rtf = trimmed;
                    string plain = rtb.Text ?? string.Empty;
                    plain = plain.Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", Environment.NewLine);
                    return plain.TrimEnd('\r', '\n', ' ');
                }
            }
            catch
            {
                return texto;
            }
        }
    }
}
