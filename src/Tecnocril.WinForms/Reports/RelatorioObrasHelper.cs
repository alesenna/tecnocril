using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Formatting;
using Tecnocril.WinForms.Forms.Relatorios;

namespace Tecnocril.WinForms.Reports
{
    internal static class RelatorioObrasHelper
    {
        private static readonly CultureInfo PtBr = new CultureInfo("pt-BR");

        public static void AbrirMedicao(
            IWin32Window owner,
            Medicao m,
            IEnumerable<MedicaoResumo> resumos,
            IEnumerable<MedicaoDetalhe> detalhes)
        {
            var resList = (resumos ?? Enumerable.Empty<MedicaoResumo>()).Select(r => new MedicaoResumoRow
            {
                QuantM2 = r.QuantM2,
                Uni = r.Uni ?? "m²",
                Descricao = r.Descricao ?? string.Empty,
                Acumulado = r.Acumulado,
                Previsao = r.Previsao,
                Saldo = r.Saldo
            }).ToList();

            var detList = (detalhes ?? Enumerable.Empty<MedicaoDetalhe>()).Select(d => new MedicaoDetalheRow
            {
                Local = d.Local ?? string.Empty,
                NomeProduto = d.NomeProduto ?? string.Empty,
                Faixa = d.Faixa ?? "N",
                Comp = d.Comp,
                Altura = d.Altura,
                X = d.X,
                TotalM2 = d.TotalM2,
                Obs = d.Obs ?? string.Empty
            }).ToList();

            var hdr = new MedicaoHeaderRow
            {
                Logo = RelatorioComercialHelper.ObterLogoBytes(),
                MedNumero = m.MedNumero?.ToString() ?? m.Codigo.ToString(),
                DataTexto = m.Data.HasValue ? m.Data.Value.ToString("dd/MM/yyyy") : string.Empty,
                TipoFat = m.FatParFinal ?? "P",
                Faturada = m.Faturada ?? "NÃO FATURADA",
                PropN = m.NProp ?? string.Empty,
                Cliente = m.Cliente ?? string.Empty,
                Obra = m.Obra ?? string.Empty,
                Vendedor = m.Vendedor ?? string.Empty,
                TotalMedido = detList.Sum(x => x.TotalM2),
                TotalAcumulado = resList.Sum(x => x.Acumulado),
                TotalPrevisto = resList.Sum(x => x.Previsao),
                TotalSaldo = resList.Sum(x => x.Saldo)
            };

            var ds = new[]
            {
                new ReportDataSource("HeaderDS", new[] { hdr }),
                new ReportDataSource("ResumoDS", resList),
                new ReportDataSource("DetalhesDS", detList)
            };
            var prms = new[] { new ReportParameter("RodapeEmpresa", RelatorioComercialHelper.RodapeTecnocril) };
            using (var frm = new FrmReportViewer($"Boletim de Medição Nº {hdr.MedNumero} — Prop. {hdr.PropN}", "Tecnocril.WinForms.Reports.MedicaoObra.rdlc", ds, prms))
                frm.ShowDialog(owner);
        }

        public static void AbrirAcertoMaoObraTerceirizada(
            IWin32Window owner,
            EmpreiteiroLevantamento h,
            IEnumerable<EmpreiteiroItem> itens)
        {
            var list = (itens ?? Enumerable.Empty<EmpreiteiroItem>()).Select(it => new EmpreiteiroItemRow
            {
                Qude = it.Qude,
                Unid = it.Unid ?? "m²",
                Descricao = it.Descricao ?? string.Empty,
                PrecoUnit = it.PrecoUnit,
                ValorTot = it.ValorTot
            }).ToList();

            DateTime dt = h.Data ?? DateTime.Today;
            string mes = PtBr.DateTimeFormat.GetMonthName(dt.Month);
            var hdr = new EmpreiteiroHeaderRow
            {
                Logo = RelatorioComercialHelper.ObterLogoBytes(),
                DataTexto = dt.ToString("dd/MM/yyyy"),
                Empresa = h.Empresa ?? string.Empty,
                Obra = h.Obra ?? string.Empty,
                PropostaN = h.PropostaN ?? string.Empty,
                PedidoN = h.PedidoN ?? string.Empty,
                Cliente = h.RazaoSocial ?? string.Empty,
                ValorTotalGeral = h.ValorTotalGeral > 0 ? h.ValorTotalGeral : list.Sum(x => x.ValorTot),
                DataExtenso = $"Belo Horizonte, {dt.Day:00} de {mes} de {dt.Year}"
            };

            var ds = new[]
            {
                new ReportDataSource("HeaderDS", new[] { hdr }),
                new ReportDataSource("ItensDS", list)
            };
            using (var frm = new FrmReportViewer($"Acerto Mão de Obra Terceirizada — {hdr.Empresa}", "Tecnocril.WinForms.Reports.AcertoMaoObraTerceirizada.rdlc", ds))
                frm.ShowDialog(owner);
        }

        public static void AbrirFichaObra(
            IWin32Window owner,
            Pedido obra,
            IEnumerable<Medicao> medicoes,
            IEnumerable<Faturamento> faturas)
        {
            var hdr = new FichaObraHeaderRow
            {
                Logo = RelatorioComercialHelper.ObterLogoBytes(),
                PropN = obra.PropN ?? string.Empty,
                PedidoN = obra.PedidoN?.ToString() ?? string.Empty,
                Cliente = obra.RazaoSocial ?? string.Empty,
                Obra = obra.Obra ?? string.Empty,
                Vendedor = obra.Vendedor ?? string.Empty,
                DataEmissao = obra.Data.HasValue ? obra.Data.Value.ToString("dd/MM/yyyy") : string.Empty
            };

            var meds = (medicoes ?? Enumerable.Empty<Medicao>()).Select(m => new FichaObraMedRow
            {
                MedNumero = m.MedNumero?.ToString() ?? m.Codigo.ToString(),
                DataTexto = m.Data.HasValue ? m.Data.Value.ToString("dd/MM/yyyy") : string.Empty,
                Tipo = m.FatParFinal ?? "P",
                Posicao = m.Faturada ?? string.Empty,
                QuantM2 = m.QuantM2Total
            }).ToList();

            var fats = (faturas ?? Enumerable.Empty<Faturamento>()).Select(f => new FichaObraFatRow
            {
                MedicaoN = f.MedicaoN.HasValue ? f.MedicaoN.Value.ToString("N0") : string.Empty,
                CodFatN = f.CodFatN ?? string.Empty,
                DataTexto = f.DataFaturamento.HasValue ? f.DataFaturamento.Value.ToString("dd/MM/yyyy") : string.Empty,
                TotalBruto = f.TotalBruto,
                TotalAcres = f.TotalAcres,
                TotalDesc = f.TotalDesc,
                TotalLiquido = f.TotalLiquido
            }).ToList();

            var ds = new[]
            {
                new ReportDataSource("HeaderDS", new[] { hdr }),
                new ReportDataSource("MedicoesDS", meds),
                new ReportDataSource("FaturasDS", fats)
            };
            var prms = new[] { new ReportParameter("RodapeEmpresa", RelatorioComercialHelper.RodapeTecnocril) };
            using (var frm = new FrmReportViewer($"Ficha de Obra — Prop. {hdr.PropN}", "Tecnocril.WinForms.Reports.FichaObra.rdlc", ds, prms))
                frm.ShowDialog(owner);
        }

        public static void AbrirFaturaMedicao(
            IWin32Window owner,
            Faturamento f,
            IEnumerable<FaturamentoItem> itens,
            string linhasDescontos,
            bool ocultarQdeUnit)
        {
            var list = (itens ?? Enumerable.Empty<FaturamentoItem>()).Select(it => new FaturaItemRow
            {
                Qtde = it.Qtde,
                Unid = it.Unid ?? "m²",
                DescProd = it.DescProd ?? string.Empty,
                Unitario = it.Unitario,
                Total = it.Total
            }).ToList();

            var hdr = new FaturaHeaderRow
            {
                Logo = RelatorioComercialHelper.ObterLogoBytes(),
                CodFatN = f.CodFatN ?? string.Empty,
                FatNum = f.FatNum.ToString(),
                DataFaturamento = f.DataFaturamento.HasValue ? f.DataFaturamento.Value.ToString("dd/MM/yyyy") : string.Empty,
                PropN = f.PropN ?? string.Empty,
                MedicaoN = f.MedicaoN.HasValue ? f.MedicaoN.Value.ToString("N0") : string.Empty,
                Vendedor = f.Vendedor ?? string.Empty,
                CondPgto = f.DescCondPgto ?? string.Empty,
                RazaoFat = f.RazaoFat ?? string.Empty,
                EndFat = f.EndFat ?? string.Empty,
                CidEstCep = $"{f.CidFat} / {f.EstFat} - CEP: {f.CepFat}".Trim(' ', '/', '-'),
                CnpjFat = f.CnpjFat ?? string.Empty,
                InscFat = f.InscFat ?? string.Empty,
                Obra = f.Obra ?? string.Empty,
                PracaPgto = string.IsNullOrWhiteSpace(f.Local) ? "O MESMO" : f.Local,
                DescServ = RelatorioComercialHelper.LimparRtf(f.DescServ),
                ObsFat = RelatorioComercialHelper.LimparRtf(f.ObsFat),
                LinhasDescontos = linhasDescontos ?? string.Empty,
                TotalBruto = f.TotalBruto,
                TotalAcres = f.TotalAcres,
                TotalDesc = f.TotalDesc,
                TotalLiquido = f.TotalLiquido,
                ValorExtenso = ValorExtensoHelper.ParaExtenso(f.TotalLiquido).ToUpperInvariant(),
                OcultarQdeUnit = ocultarQdeUnit
            };

            var ds = new[]
            {
                new ReportDataSource("HeaderDS", new[] { hdr }),
                new ReportDataSource("ItensDS", list)
            };
            var prms = new[] { new ReportParameter("RodapeEmpresa", RelatorioComercialHelper.RodapeTecnocril) };
            using (var frm = new FrmReportViewer($"Fatura Nº {hdr.CodFatN}", "Tecnocril.WinForms.Reports.FaturaMedicao.rdlc", ds, prms))
                frm.ShowDialog(owner);
        }

        public static void AbrirDuplicatasFatura(
            IWin32Window owner,
            Faturamento f,
            IEnumerable<DuplicataReceber> duplicatas,
            bool usarVencLivre,
            string textoVencLivre,
            string pracaPgto)
        {
            var pedidoProxy = new Pedido
            {
                PedidoN = f.FatNum,
                RazaoSocial = f.RazaoFat,
                Endereco = $"{f.EndFat} - {f.CidFat}/{f.EstFat}".Trim(' ', '-', '/'),
                Cep = f.CepFat,
                Cgc = f.CnpjFat,
                Insc = f.InscFat,
                ObsPedido = f.ObsFat
            };
            RelatorioComercialHelper.AbrirDuplicatasConsumidorFinal(
                owner, pedidoProxy, duplicatas, usarVencLivre, textoVencLivre, pracaPgto, true, false);
        }

        public static void AbrirReciboFatura(
            IWin32Window owner,
            Faturamento f,
            IEnumerable<FaturamentoItem> itens)
        {
            var pedidoProxy = new Pedido
            {
                RazaoSocial = f.RazaoFat,
                Endereco = $"{f.EndFat} - {f.CidFat}/{f.EstFat}".Trim(' ', '-', '/'),
                Cep = f.CepFat,
                Obra = f.Obra,
                ValorBruto = f.TotalLiquido
            };
            var itensProxy = (itens ?? Enumerable.Empty<FaturamentoItem>()).Select(it => new PedidoItem
            {
                TotalKilos = it.Qtde,
                Unid = it.Unid,
                Material = it.DescProd,
                Preco = it.Unitario
            }).ToList();
            RelatorioComercialHelper.AbrirReciboConsumidorFinal(owner, pedidoProxy, itensProxy);
        }

        public static void AbrirDocumentoTransferencia(
            IWin32Window owner,
            Pedido pedido,
            IEnumerable<TransferenciaObra> lancamentos,
            DateTime? dataRef)
        {
            var list = (lancamentos ?? Enumerable.Empty<TransferenciaObra>()).ToList();
            var primeiro = list.FirstOrDefault();
            var hdr = new TransferenciaDocHeaderRow
            {
                Logo = RelatorioComercialHelper.ObterLogoBytes(),
                PedidoN = pedido?.PedidoN?.ToString() ?? primeiro?.PedidoNu?.ToString() ?? string.Empty,
                PropN = pedido?.PropN ?? primeiro?.PropN ?? string.Empty,
                Tipo = primeiro?.Tipo ?? "S",
                Cliente = pedido?.RazaoSocial ?? string.Empty,
                Endereco = pedido?.Endereco ?? string.Empty,
                Telefone = pedido?.Telefone ?? string.Empty,
                Obra = pedido?.Obra ?? primeiro?.Obra ?? string.Empty,
                Apilido = pedido?.Apilido ?? primeiro?.Apilido ?? string.Empty,
                DataTexto = (dataRef ?? primeiro?.Data ?? DateTime.Today).ToString("dd/MM/yyyy"),
                Responsavel = primeiro?.Responsavel ?? string.Empty,
                Veiculo = primeiro?.Veiculo ?? string.Empty
            };

            var itens = list.Select(t => new TransferenciaDocItemRow
            {
                DataTexto = t.Data.HasValue ? t.Data.Value.ToString("dd/MM/yyyy") : string.Empty,
                Entregue = t.QudeMatEntregue,
                Devolvido = t.QudeMatDevol,
                Material = t.NomeMaterial ?? string.Empty,
                Cor = t.NomeCor ?? string.Empty,
                Veiculo = t.Veiculo ?? string.Empty,
                Responsavel = t.Responsavel ?? string.Empty
            }).ToList();

            var ds = new[]
            {
                new ReportDataSource("HeaderDS", new[] { hdr }),
                new ReportDataSource("ItensDS", itens)
            };
            using (var frm = new FrmReportViewer($"Documento de Transferência — Ped. {hdr.PedidoN}", "Tecnocril.WinForms.Reports.DocumentoTransferencia.rdlc", ds))
                frm.ShowDialog(owner);
        }

        public static void AbrirTransferenciaEmBranco(IWin32Window owner)
        {
            var hdr = new EmpresaLogoRow { Logo = RelatorioComercialHelper.ObterLogoBytes() };
            using (var frm = new FrmReportViewer("Relação Diária de Materiais Transferidos (Em Branco)", "Tecnocril.WinForms.Reports.TransferenciaBranco.rdlc", "LogoDS", new[] { hdr }))
                frm.ShowDialog(owner);
        }

        public static void AbrirResumoTransferenciasObra(
            IWin32Window owner,
            Pedido pedido,
            IEnumerable<PedidoItem> previstos,
            IEnumerable<TransferenciaResumoMaterial> resumo,
            IEnumerable<TransferenciaObra> detalhado,
            bool incluirDetalhado)
        {
            var hdr = new TransferenciaDocHeaderRow
            {
                Logo = RelatorioComercialHelper.ObterLogoBytes(),
                PedidoN = pedido.PedidoN?.ToString() ?? string.Empty,
                PropN = pedido.PropN ?? string.Empty,
                Cliente = pedido.RazaoSocial ?? string.Empty,
                Endereco = pedido.Endereco ?? string.Empty,
                Telefone = pedido.Telefone ?? string.Empty,
                Obra = pedido.Obra ?? string.Empty,
                Apilido = pedido.Apilido ?? string.Empty,
                DataTexto = DateTime.Now.ToString("dd/MM/yyyy HH:mm")
            };

            var prevList = (previstos ?? Enumerable.Empty<PedidoItem>()).Select(p => new PedidoPrevistoRow
            {
                Material = p.Material ?? string.Empty,
                Cor = p.Cor ?? string.Empty,
                Metros = p.Metros,
                TotalKilos = p.TotalKilos
            }).ToList();

            var resList = (resumo ?? Enumerable.Empty<TransferenciaResumoMaterial>()).Select(r => new TransferenciaResumoRow
            {
                Material = r.NomeMaterial ?? string.Empty,
                Entregue = r.TotalEntregue,
                Devolvido = r.TotalDevolvido,
                Saldo = r.SaldoLiquido
            }).ToList();

            var detList = (detalhado ?? Enumerable.Empty<TransferenciaObra>()).Select(t => new TransferenciaDocItemRow
            {
                DataTexto = t.Data.HasValue ? t.Data.Value.ToString("dd/MM/yyyy") : string.Empty,
                Entregue = t.QudeMatEntregue,
                Devolvido = t.QudeMatDevol,
                Material = t.NomeMaterial ?? string.Empty,
                Cor = t.NomeCor ?? string.Empty,
                Veiculo = t.Veiculo ?? string.Empty,
                Responsavel = t.Responsavel ?? string.Empty
            }).ToList();

            var ds = new[]
            {
                new ReportDataSource("HeaderDS", new[] { hdr }),
                new ReportDataSource("PrevistosDS", prevList),
                new ReportDataSource("ResumoDS", resList),
                new ReportDataSource("DetalhadoDS", detList)
            };
            var prms = new[] { new ReportParameter("MostrarDetalhado", incluirDetalhado ? "true" : "false") };
            using (var frm = new FrmReportViewer($"Resumo de Materiais Transferidos — Ped. {hdr.PedidoN}", "Tecnocril.WinForms.Reports.ResumoTransferenciasObra.rdlc", ds, prms))
                frm.ShowDialog(owner);
        }

        public static void AbrirRelacaoPedidosPrevistos(
            IWin32Window owner,
            string tituloPosicao,
            IEnumerable<PedidoPrevistoRow> linhas)
        {
            var prms = new[] { new ReportParameter("TituloPosicao", tituloPosicao ?? "RELAÇÃO DE PEDIDOS") };
            using (var frm = new FrmReportViewer(tituloPosicao ?? "Relação de Pedidos Previstos", "Tecnocril.WinForms.Reports.RelacaoPedidosPrevistos.rdlc", "PedidosDS", (linhas ?? Enumerable.Empty<PedidoPrevistoRow>()).ToList(), prms))
                frm.ShowDialog(owner);
        }
    }
}
