using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using Tecnocril.Domain.Entities;
using Tecnocril.WinForms.Forms.Relatorios;

namespace Tecnocril.WinForms.Reports
{
    internal static class RelatorioEtapa7BHelper
    {
        public static void AbrirPedidoCompra(IWin32Window owner, CompraFornecedor c, IEnumerable<CompraFornecedorItem> itens)
        {
            var hdr = new CompraHeaderRow
            {
                Logo = RelatorioComercialHelper.ObterLogoBytes(),
                Codigo = c.Codigo.ToString(),
                PedidoN = c.PedidoN ?? string.Empty,
                NfFornecedor = c.NfFornecedor ?? string.Empty,
                StatusCompra = c.StatusCompra ?? string.Empty,
                DataPedido = c.DataPedido.HasValue ? c.DataPedido.Value.ToString("dd/MM/yyyy") : string.Empty,
                DataEntrega = c.DataSaida.HasValue ? c.DataSaida.Value.ToString("dd/MM/yyyy") : string.Empty,
                Fornecedor = c.NomeFornecedor ?? string.Empty,
                CondPagto = c.NomeCondPagto ?? string.Empty,
                Transportadora = c.NomeTrans ?? string.Empty,
                Obs = c.ObsFornecedor ?? string.Empty,
                ValorBruto = c.ValorBruto,
                Frete = c.Frete,
                Ipi = c.Ipi,
                TotalDesconto = c.TotalDesconto,
                ValorLiquido = c.ValorLiquido
            };

            var rows = (itens ?? Enumerable.Empty<CompraFornecedorItem>()).Select(it => new CompraItemReportRow
            {
                DescProd = it.DescProd ?? string.Empty,
                Quant = it.Quant,
                ValorFor = it.ValorFor,
                TotalFor = it.TotalFor,
                Obs = it.ObsProduto ?? string.Empty
            }).ToList();

            var ds = new[]
            {
                new ReportDataSource("HeaderDS", new[] { hdr }),
                new ReportDataSource("ItensDS", rows)
            };
            using (var frm = new FrmReportViewer($"Pedido de Compra #{hdr.Codigo}", "Tecnocril.WinForms.Reports.PedidoCompraFornecedor.rdlc", ds))
                frm.ShowDialog(owner);
        }

        public static void AbrirComissaoVendedor(IWin32Window owner, ComissaoMes m, IEnumerable<ComissaoItem> itens, IEnumerable<VendedorDespesa> despesas)
        {
            var itList = (itens ?? Enumerable.Empty<ComissaoItem>()).Select(x => new ComissaoItemReportRow
            {
                CodPedido = x.CodPedido ?? string.Empty,
                DataEmissao = x.DataSaidaProd.HasValue ? x.DataSaidaProd.Value.ToString("dd/MM/yyyy") : string.Empty,
                DataPgto = x.DataLiquidado.HasValue ? x.DataLiquidado.Value.ToString("dd/MM/yyyy") : string.Empty,
                TotalPedido = x.TotalPedido,
                Frete = x.Frete,
                Liquido = x.Liquido,
                ComissaoPct = x.Comissao,
                TotalComissao = x.TotalComissao
            }).ToList();

            var despList = (despesas ?? Enumerable.Empty<VendedorDespesa>()).Select(d => new ComissaoDespesaReportRow
            {
                DataTexto = d.Data.HasValue ? d.Data.Value.ToString("dd/MM/yyyy") : string.Empty,
                Descricao = d.Descricao ?? string.Empty,
                Valor = d.Valor
            }).ToList();

            decimal totCom = itList.Sum(x => x.TotalComissao);
            decimal totDesp = despList.Sum(x => x.Valor);
            var hdr = new ComissaoHeaderRow
            {
                Logo = RelatorioComercialHelper.ObterLogoBytes(),
                CodMes = m.CodMes ?? string.Empty,
                Vendedor = m.NomeVendedor ?? string.Empty,
                Obs = m.Obs ?? string.Empty,
                TotalComissao = totCom,
                TotalDespesas = totDesp,
                ValorLiquido = totCom - totDesp
            };

            var ds = new[]
            {
                new ReportDataSource("HeaderDS", new[] { hdr }),
                new ReportDataSource("ItensDS", itList),
                new ReportDataSource("DespesasDS", despList)
            };
            using (var frm = new FrmReportViewer($"Comissões — {hdr.Vendedor} ({hdr.CodMes})", "Tecnocril.WinForms.Reports.ComissaoVendedor.rdlc", ds))
                frm.ShowDialog(owner);
        }

        public static void AbrirRelatorioPonto(IWin32Window owner, string periodoTexto, IEnumerable<PontoApontamento> apontamentos)
        {
            var rows = (apontamentos ?? Enumerable.Empty<PontoApontamento>()).Select(a => new PontoReportRow
            {
                DataTexto = a.Dia.HasValue ? a.Dia.Value.ToString("dd/MM/yyyy") : string.Empty,
                Chapa = a.Chapa ?? string.Empty,
                Funcionario = a.NomeFunc ?? string.Empty,
                Setor = a.Setor ?? string.Empty,
                Tipo = a.TipoTexto,
                CodObra = a.CodForne ?? string.Empty,
                HorasTexto = a.HorasTexto,
                HorasDecimais = a.HorasDecimais,
                Confirmado = a.Confirmado ?? string.Empty
            }).ToList();

            var prms = new[] { new ReportParameter("PeriodoTexto", string.IsNullOrWhiteSpace(periodoTexto) ? "Período Atual" : periodoTexto) };
            using (var frm = new FrmReportViewer("Relatório de Controle de Horas / Ponto", "Tecnocril.WinForms.Reports.RelatorioPontoHoras.rdlc", "PontoDS", rows, prms))
                frm.ShowDialog(owner);
        }

        public static void AbrirContracheque(IWin32Window owner, FolhaPagamentoItem f, string periodoPonto)
        {
            var eventos = new List<ContrachequeEventoRow>();
            void AddVenc(string cod, string desc, string refTxt, decimal val)
            {
                if (val > 0) eventos.Add(new ContrachequeEventoRow { Codigo = cod, Descricao = desc, Referencia = refTxt, Vencimento = val });
            }
            void AddDesc(string cod, string desc, string refTxt, decimal val)
            {
                if (val > 0) eventos.Add(new ContrachequeEventoRow { Codigo = cod, Descricao = desc, Referencia = refTxt, Desconto = val });
            }

            AddVenc("001", "Horas Normais Trabalhadas", $"{f.HN:N2}h", f.SubtotalSalarioHora);
            AddVenc("002", "Repouso Semanal Remunerado (RSR/DSR)", $"{(f.Dsr - f.FaltaDsr):N0}d", f.Rsr);
            AddVenc("003", "Adicional de Insalubridade", "", f.Insalubridade);
            AddVenc("004", "Reembolso de Faltas", "", f.ReembolsoFaltas);
            AddVenc("005", "Salário Família", $"{f.QtdeFilhoSalFam} dep.", f.SalFamilia);
            AddVenc("006", "Crédito Mês Anterior", "", f.CreditoMesAnt);
            AddVenc("007", "Horas Extras", $"{f.TotalHe:N2}h", f.ValorHe);
            AddVenc("008", "Outros Proventos / Vale", "", f.Vale + f.Outros + f.Pis);

            AddDesc("101", "Faltas / Atrasos", $"{f.FaltasHora:N2}h", f.Faltas);
            AddDesc("102", "INSS", "", f.Inss);
            AddDesc("103", "Adiantamento Salarial", "", f.AdiantSal);
            AddDesc("104", "Vale Transporte", "", f.ValeTrans);
            AddDesc("105", "Cesta Básica (10%)", "", f.CestaBasica);
            AddDesc("106", "Café da Manhã", "", f.CafeManha);
            AddDesc("107", "Contribuição Sindical", "", f.ContSindical);
            AddDesc("108", "Plano Sindicato", "", f.PlanoSindic);
            AddDesc("109", "Contribuição Confederativa", "", f.ContConfede);
            AddDesc("110", "Crédito Próximo Mês", "", f.CreditoProxMes);

            var hdr = new ContrachequeHeaderRow
            {
                Logo = RelatorioComercialHelper.ObterLogoBytes(),
                Competencia = $"{f.Mes:00}/{f.Ano}",
                PeriodoPonto = periodoPonto ?? string.Empty,
                Chapa = f.Chapa ?? f.CodFunc.ToString(),
                Funcionario = f.NomeFunc ?? string.Empty,
                Funcao = f.Funcao ?? string.Empty,
                Setor = f.Setor ?? string.Empty,
                DataAdmissao = f.DataAdm.HasValue ? f.DataAdm.Value.ToString("dd/MM/yyyy") : string.Empty,
                SalarioHora = f.SalarioHora,
                TotalVencimentos = eventos.Sum(x => x.Vencimento),
                TotalDescontos = eventos.Sum(x => x.Desconto),
                SalarioLiquido = f.SalarioLiquido,
                TotalFinalReceber = f.TotalReceberF,
                BaseInss = f.BaseFgts,
                BaseFgts = f.BaseFgts,
                DepositoFgts = f.DepositoFgts
            };

            var ds = new[]
            {
                new ReportDataSource("HeaderDS", new[] { hdr }),
                new ReportDataSource("EventosDS", eventos)
            };
            using (var frm = new FrmReportViewer($"Contracheque — {hdr.Funcionario} ({hdr.Competencia})", "Tecnocril.WinForms.Reports.ContrachequeFolha.rdlc", ds))
                frm.ShowDialog(owner);
        }

        public static void AbrirFolhaGeral(IWin32Window owner, string competencia, IEnumerable<FolhaPagamentoItem> itens)
        {
            var rows = (itens ?? Enumerable.Empty<FolhaPagamentoItem>()).Select(f => new FolhaGeralReportRow
            {
                Chapa = f.Chapa ?? f.CodFunc.ToString(),
                Funcionario = f.NomeFunc ?? string.Empty,
                TipoEnt = f.TipoEnt ?? string.Empty,
                HN = f.HN,
                SalarioHora = f.SalarioHora,
                Rsr = f.Rsr,
                Insalubridade = f.Insalubridade,
                TotalBruto = f.TotalBruto,
                Inss = f.Inss,
                AdiantSal = f.AdiantSal,
                TotDesconto = f.TotDesconto,
                SalFamilia = f.SalFamilia,
                SalarioLiquido = f.SalarioLiquido,
                ValorHe = f.ValorHe,
                TotalReceberF = f.TotalReceberF
            }).ToList();

            var prms = new[] { new ReportParameter("CompetenciaTexto", string.IsNullOrWhiteSpace(competencia) ? "Competência Atual" : competencia) };
            using (var frm = new FrmReportViewer($"Folha de Pagamento Geral — {competencia}", "Tecnocril.WinForms.Reports.FolhaPagamentoGeral.rdlc", "FolhaDS", rows, prms))
                frm.ShowDialog(owner);
        }
    }
}
