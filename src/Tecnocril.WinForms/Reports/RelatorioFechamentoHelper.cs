using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using Tecnocril.Domain.Entities;
using Tecnocril.WinForms.Forms.Relatorios;

namespace Tecnocril.WinForms.Reports
{
    internal static class RelatorioFechamentoHelper
    {
        private static FechamentoHeaderRow MontarHeader(FechamentoObra o, IEnumerable<FechamentoObraProposta> props)
        {
            string propsTxt = props == null
                ? string.Empty
                : string.Join(", ", props.Select(p => string.IsNullOrWhiteSpace(p.NProposta) ? $"Ped. {p.PedidoN}" : $"{p.NProposta} (Ped. {p.PedidoN})"));

            return new FechamentoHeaderRow
            {
                Logo = RelatorioComercialHelper.ObterLogoBytes(),
                Obra = o.Obra ?? string.Empty,
                Endereco = o.Endereco ?? string.Empty,
                DataInicio = o.DataInicio.HasValue ? o.DataInicio.Value.ToString("dd/MM/yyyy") : string.Empty,
                DataTermino = o.DataTermino.HasValue ? o.DataTermino.Value.ToString("dd/MM/yyyy") : string.Empty,
                Tipo = o.Tipo ?? string.Empty,
                Posicao = o.Posicao ?? string.Empty,
                PropostasTexto = propsTxt,
                SituacaoResultado = o.SituacaoResultado,
                Previsao = o.Previsao,
                MetragemFinal = o.MetragemFinal,
                PrevisaoKg = o.PrevisaoKg,
                ConsumoMat = o.ConsumoMat,
                Kgrm2 = o.Kgrm2,
                Kgrm2Previsto = o.Kgrm2Previsto,
                TotalHorasHomem = o.TotalHorasHomem,
                Prodm2Hora = o.Prodm2Hora,
                Prodm2Dia = o.Prodm2Dia,
                PorcMedido = o.PorcMedido,
                PorcFaturado = o.PorcFaturado,
                PorcPago = o.PorcPago,
                ValorTotalPrevisto = o.ValorTotalPrevisto,
                TotalFaturado = o.TotalFaturado,
                TotalPago = o.TotalPago,
                SaldoAReceber = o.SaldoAReceber,
                TotalGastoMatPrima = o.TotalGastoMatPrima,
                SalarioBase = o.SalarioBase,
                SalarioEncargos = o.SalarioEncargos,
                TotalHorasRS = o.TotalHorasRS,
                TotalEmpreiteiros = o.TotalEmpreiteiros,
                GastosTotais = o.GastosTotais,
                LucroCaixa = o.LucroObra,
                MargemCaixaPct = o.MargemCaixaPct,
                LucroCompetencia = o.LucroCompetencia,
                MargemCompetenciaPct = o.MargemCompetenciaPct
            };
        }

        public static void AbrirFechamentoDetalhado(IWin32Window owner, FechamentoObraDetalhes det)
        {
            var hdr = MontarHeader(det.Resumo, det.Propostas);
            var fats = (det.Faturamentos ?? new List<Faturamento>()).Select(f => new FechamentoFaturaRow
            {
                FatNum = f.FatNum.ToString(),
                CodFatN = f.CodFatN ?? string.Empty,
                DataTexto = f.DataFaturamento.HasValue ? f.DataFaturamento.Value.ToString("dd/MM/yyyy") : string.Empty,
                RazaoFat = f.RazaoFat ?? string.Empty,
                TotalBruto = f.TotalBruto,
                TotalAcres = f.TotalAcres,
                TotalDesc = f.TotalDesc,
                TotalLiquido = f.TotalLiquido
            }).ToList();

            var dups = (det.Duplicatas ?? new List<DuplicataReceber>()).Select(d => new FechamentoDuplicataRow
            {
                DupNumero = d.DupNumero ?? string.Empty,
                Emissao = d.DataEmissaoPed.HasValue ? d.DataEmissaoPed.Value.ToString("dd/MM/yyyy") : string.Empty,
                Vencimento = d.Vencimento.HasValue ? d.Vencimento.Value.ToString("dd/MM/yyyy") : string.Empty,
                Valor = d.Valor,
                TotalPago = d.TotalPago,
                FaltaPagar = d.FaltaPagar,
                DataPgto = d.DataPgto.HasValue ? d.DataPgto.Value.ToString("dd/MM/yyyy") : string.Empty,
                Posicao = d.Posicao ?? "A"
            }).ToList();

            var ds = new[]
            {
                new ReportDataSource("HeaderDS", new[] { hdr }),
                new ReportDataSource("FaturasDS", fats),
                new ReportDataSource("DuplicatasDS", dups)
            };
            using (var frm = new FrmReportViewer($"Fechamento Final de Obra — {hdr.Obra}", "Tecnocril.WinForms.Reports.FechamentoObraDetalhado.rdlc", ds))
                frm.ShowDialog(owner);
        }

        public static void AbrirResumoProdutividade(IWin32Window owner, string filtroTitulo, IEnumerable<FechamentoObra> obras)
        {
            var rows = (obras ?? Enumerable.Empty<FechamentoObra>()).Select(MapMulti).ToList();
            var prms = new[] { new ReportParameter("FiltroTitulo", string.IsNullOrWhiteSpace(filtroTitulo) ? "TODAS AS OBRAS" : filtroTitulo) };
            using (var frm = new FrmReportViewer("Resumo de Produtividade de Obras", "Tecnocril.WinForms.Reports.FechamentoObraProdutividade.rdlc", "ObrasDS", rows, prms))
                frm.ShowDialog(owner);
        }

        public static void AbrirResumoFinanceiro(IWin32Window owner, string filtroTitulo, IEnumerable<FechamentoObra> obras)
        {
            var rows = (obras ?? Enumerable.Empty<FechamentoObra>()).Select(MapMulti).ToList();
            var prms = new[] { new ReportParameter("FiltroTitulo", string.IsNullOrWhiteSpace(filtroTitulo) ? "TODAS AS OBRAS" : filtroTitulo) };
            using (var frm = new FrmReportViewer("Fechamento Financeiro de Obras (Lucro / Prejuízo)", "Tecnocril.WinForms.Reports.FechamentoObraFinanceiro.rdlc", "ObrasDS", rows, prms))
                frm.ShowDialog(owner);
        }

        public static void AbrirConsumoObra(IWin32Window owner, FechamentoObraDetalhes det)
        {
            var hdr = MontarHeader(det.Resumo, det.Propostas);
            var rows = (det.Transferencias ?? new List<TransferenciaObra>()).Select(t => new FechamentoConsumoRow
            {
                DataTexto = t.Data.HasValue ? t.Data.Value.ToString("dd/MM/yyyy") : string.Empty,
                PedidoN = t.PedidoNu?.ToString() ?? string.Empty,
                PropN = t.PropN ?? string.Empty,
                Material = t.NomeMaterial ?? string.Empty,
                Cor = t.NomeCor ?? string.Empty,
                Entregue = t.QudeMatEntregue,
                Devolvido = t.QudeMatDevol,
                Liquido = t.QudeMatEntregue - t.QudeMatDevol,
                Responsavel = t.Responsavel ?? string.Empty
            }).ToList();

            var ds = new[]
            {
                new ReportDataSource("HeaderDS", new[] { hdr }),
                new ReportDataSource("ConsumoDS", rows)
            };
            using (var frm = new FrmReportViewer($"Relatório de Consumo da Obra — {hdr.Obra}", "Tecnocril.WinForms.Reports.FechamentoObraConsumo.rdlc", ds))
                frm.ShowDialog(owner);
        }

        public static void AbrirPlanoFaturamento(IWin32Window owner, string titulo, IEnumerable<PlanoFaturamentoItem> itens)
        {
            var rows = (itens ?? Enumerable.Empty<PlanoFaturamentoItem>()).Select(p => new PlanoFaturamentoReportRow
            {
                DupNumero = p.DupNumero ?? string.Empty,
                RazaoSocial = p.RazaoSocial ?? string.Empty,
                Parcelamento = p.Parcelamento?.ToString() ?? string.Empty,
                Vencimento = p.Vencimento.HasValue ? p.Vencimento.Value.ToString("dd/MM/yyyy") : string.Empty,
                Valor = p.Valor,
                DataPgto = p.DataPgto.HasValue ? p.DataPgto.Value.ToString("dd/MM/yyyy") : string.Empty,
                Posicao = p.Posicao ?? "A",
                Obs = p.Obs ?? string.Empty
            }).ToList();

            var prms = new[] { new ReportParameter("TituloRelatorio", string.IsNullOrWhiteSpace(titulo) ? "PLANO DE FATURAMENTO" : titulo) };
            using (var frm = new FrmReportViewer(titulo ?? "Plano de Faturamento", "Tecnocril.WinForms.Reports.PlanoFaturamentoObra.rdlc", "PlanoDS", rows, prms))
                frm.ShowDialog(owner);
        }

        public static void AbrirPosicaoFinanceiraObra(
            IWin32Window owner,
            Pedido pedido,
            IEnumerable<Faturamento> faturas,
            IEnumerable<DuplicataReceber> duplicatas,
            IEnumerable<MedicaoResumo> medResumos,
            IEnumerable<EmpreiteiroLevantamento> empreiteiros)
        {
            var fatList = (faturas ?? Enumerable.Empty<Faturamento>()).Select(f => new FechamentoFaturaRow
            {
                FatNum = f.FatNum.ToString(),
                CodFatN = f.CodFatN ?? string.Empty,
                DataTexto = f.DataFaturamento.HasValue ? f.DataFaturamento.Value.ToString("dd/MM/yyyy") : string.Empty,
                RazaoFat = f.RazaoFat ?? string.Empty,
                TotalBruto = f.TotalBruto,
                TotalAcres = f.TotalAcres,
                TotalDesc = f.TotalDesc,
                TotalLiquido = f.TotalLiquido
            }).ToList();

            var dupList = (duplicatas ?? Enumerable.Empty<DuplicataReceber>()).Select(d => new FechamentoDuplicataRow
            {
                DupNumero = d.DupNumero ?? string.Empty,
                Emissao = d.DataEmissaoPed.HasValue ? d.DataEmissaoPed.Value.ToString("dd/MM/yyyy") : string.Empty,
                Vencimento = d.Vencimento.HasValue ? d.Vencimento.Value.ToString("dd/MM/yyyy") : string.Empty,
                Valor = d.Valor,
                TotalPago = d.TotalPago,
                FaltaPagar = d.FaltaPagar,
                DataPgto = d.DataPgto.HasValue ? d.DataPgto.Value.ToString("dd/MM/yyyy") : string.Empty,
                Posicao = d.Posicao ?? "A"
            }).ToList();

            var empList = (empreiteiros ?? Enumerable.Empty<EmpreiteiroLevantamento>()).Select(e => new PosicaoFinanceiraEmpreiteiroRow
            {
                Codigo = e.Codigo.ToString(),
                DataTexto = e.Data.HasValue ? e.Data.Value.ToString("dd/MM/yyyy") : string.Empty,
                Empresa = e.Empresa ?? string.Empty,
                ValorTotal = e.ValorTotalGeral
            }).ToList();

            decimal totFat = dupList.Count > 0 ? dupList.Sum(d => d.Valor) : fatList.Sum(f => f.TotalLiquido);
            decimal totRec = dupList.Sum(d => d.TotalPago);
            decimal aRec = Math.Max(0m, totFat - totRec);
            decimal totEmp = empList.Sum(e => e.ValorTotal);
            decimal totM2 = (medResumos ?? Enumerable.Empty<MedicaoResumo>()).Sum(r => r.QuantM2);

            var hdr = new PosicaoFinanceiraHeaderRow
            {
                Logo = RelatorioComercialHelper.ObterLogoBytes(),
                PropN = pedido?.PropN ?? string.Empty,
                PedidoN = pedido?.PedidoN?.ToString() ?? string.Empty,
                DataTexto = pedido?.Data.HasValue == true ? pedido.Data.Value.ToString("dd/MM/yyyy") : string.Empty,
                Cliente = pedido?.RazaoSocial ?? string.Empty,
                Obra = pedido?.Obra ?? string.Empty,
                Vendedor = pedido?.Vendedor ?? string.Empty,
                ValorPrevisto = pedido?.ValorBruto ?? 0m,
                TotalFaturado = totFat,
                TotalRecebido = totRec,
                SaldoAReceber = aRec,
                TotalMedidoM2 = totM2,
                TotalEmpreiteiros = totEmp,
                SaldoLiquido = totRec - totEmp
            };

            var ds = new[]
            {
                new ReportDataSource("HeaderDS", new[] { hdr }),
                new ReportDataSource("FaturasDS", fatList),
                new ReportDataSource("DuplicatasDS", dupList),
                new ReportDataSource("EmpreiteirosDS", empList)
            };

            using (var frm = new FrmReportViewer($"Fechamento / Posição Financeira — Prop. {hdr.PropN}", "Tecnocril.WinForms.Reports.PosicaoFinanceiraObra.rdlc", ds))
                frm.ShowDialog(owner);
        }

        private static FechamentoMultiObraRow MapMulti(FechamentoObra o) => new FechamentoMultiObraRow
        {
            Obra = o.Obra ?? string.Empty,
            Posicao = o.Posicao ?? string.Empty,
            DataInicio = o.DataInicio.HasValue ? o.DataInicio.Value.ToString("dd/MM/yyyy") : string.Empty,
            DataTermino = o.DataTermino.HasValue ? o.DataTermino.Value.ToString("dd/MM/yyyy") : string.Empty,
            Previsao = o.Previsao,
            MetragemFinal = o.MetragemFinal,
            PrevisaoKg = o.PrevisaoKg,
            ConsumoMat = o.ConsumoMat,
            Kgrm2 = o.Kgrm2,
            TotalHorasHomem = o.TotalHorasHomem,
            Prodm2Hora = o.Prodm2Hora,
            Prodm2Dia = o.Prodm2Dia,
            ValorTotalPrevisto = o.ValorTotalPrevisto,
            TotalFaturado = o.TotalFaturado,
            TotalPago = o.TotalPago,
            GastosTotais = o.GastosTotais,
            LucroObra = o.LucroObra,
            MargemPct = o.MargemCaixaPct,
            Situacao = o.SituacaoResultado
        };
    }
}
