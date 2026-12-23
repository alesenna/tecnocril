using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using Tecnocril.Domain.Entities;
using Tecnocril.WinForms.Forms.Relatorios;

namespace Tecnocril.WinForms.Reports
{
    internal static class RelatorioFinanceiroHelper
    {
        private static readonly CultureInfo PtBr = new CultureInfo("pt-BR");

        public static void AbrirContasReceber(IWin32Window owner, string filtroTexto, IEnumerable<ContaReceberItem> titulos)
        {
            var rows = (titulos ?? Enumerable.Empty<ContaReceberItem>()).Select(t => new ContaFinanceiraReportRow
            {
                Situacao = t.SituacaoTexto,
                DupNumero = t.DupNumero ?? string.Empty,
                Referencia = t.CodPedido2 ?? string.Empty,
                Parceiro = t.RazaoSocial ?? string.Empty,
                Emissao = t.DataEmissaoPed.HasValue ? t.DataEmissaoPed.Value.ToString("dd/MM/yyyy") : string.Empty,
                Vencimento = t.Vencimento.HasValue ? t.Vencimento.Value.ToString("dd/MM/yyyy") : string.Empty,
                Valor = t.Valor,
                Juros = t.Juros,
                Desconto = t.Desconto,
                TotalPago = t.TotalPago,
                FaltaPagar = t.FaltaPagar,
                DataPgto = t.DataPgto.HasValue ? t.DataPgto.Value.ToString("dd/MM/yyyy") : string.Empty,
                PortadorForma = t.Local ?? string.Empty
            }).ToList();

            var prms = new[] { new ReportParameter("FiltroTexto", string.IsNullOrWhiteSpace(filtroTexto) ? "Todos os títulos" : filtroTexto) };
            using (var frm = new FrmReportViewer("Relatório de Contas a Receber", "Tecnocril.WinForms.Reports.ContasReceberListagem.rdlc", "TitulosDS", rows, prms))
                frm.ShowDialog(owner);
        }

        public static void AbrirContasPagar(IWin32Window owner, string filtroTexto, IEnumerable<ContaPagar> contas)
        {
            var rows = (contas ?? Enumerable.Empty<ContaPagar>()).Select(t => new ContaFinanceiraReportRow
            {
                Situacao = t.SituacaoTexto,
                DupNumero = t.DupNumero ?? string.Empty,
                Referencia = t.CodPedido2 ?? string.Empty,
                Parceiro = t.RazaoSocial ?? string.Empty,
                Emissao = t.DataEmissaoPed.HasValue ? t.DataEmissaoPed.Value.ToString("dd/MM/yyyy") : string.Empty,
                Vencimento = t.Vencimento.HasValue ? t.Vencimento.Value.ToString("dd/MM/yyyy") : string.Empty,
                Valor = t.Valor,
                Juros = t.Juros,
                Desconto = t.Desconto,
                TotalPago = t.TotalPago,
                FaltaPagar = t.FaltaPagar,
                DataPgto = t.DataPgto.HasValue ? t.DataPgto.Value.ToString("dd/MM/yyyy") : string.Empty,
                PortadorForma = string.IsNullOrWhiteSpace(t.FormaPgto) ? (t.Local ?? string.Empty) : t.FormaPgto
            }).ToList();

            var prms = new[] { new ReportParameter("FiltroTexto", string.IsNullOrWhiteSpace(filtroTexto) ? "Todas as contas" : filtroTexto) };
            using (var frm = new FrmReportViewer("Relatório de Contas a Pagar", "Tecnocril.WinForms.Reports.ContasPagarListagem.rdlc", "TitulosDS", rows, prms))
                frm.ShowDialog(owner);
        }

        public static void AbrirFluxoCaixa(IWin32Window owner, string periodoTexto, decimal saldoAnterior, IEnumerable<FluxoCaixaMovimento> movs)
        {
            var list = (movs ?? Enumerable.Empty<FluxoCaixaMovimento>()).ToList();
            var rows = list.Select(m => new FluxoCaixaReportRow
            {
                DataTexto = m.Data.HasValue ? m.Data.Value.ToString("dd/MM/yyyy") : string.Empty,
                Origem = m.TipoControle ?? "MANUAL",
                Descricao = m.Descricao ?? string.Empty,
                Entrada = m.Entrada,
                Saida = m.Saida,
                SaldoAcumulado = m.SaldoPosterior,
                Usuario = m.CodFunc ?? string.Empty
            }).ToList();

            decimal saldoFinal = saldoAnterior + list.Sum(x => x.Entrada) - list.Sum(x => x.Saida);
            var prms = new[]
            {
                new ReportParameter("PeriodoTexto", string.IsNullOrWhiteSpace(periodoTexto) ? "Período Atual" : periodoTexto),
                new ReportParameter("SaldoAnteriorTexto", saldoAnterior.ToString("C2", PtBr)),
                new ReportParameter("SaldoFinalTexto", saldoFinal.ToString("C2", PtBr))
            };
            using (var frm = new FrmReportViewer("Extrato do Fluxo de Caixa", "Tecnocril.WinForms.Reports.FluxoCaixaExtrato.rdlc", "MovimentosDS", rows, prms))
                frm.ShowDialog(owner);
        }
    }
}
