using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using Tecnocril.Domain.Entities;
using Tecnocril.WinForms.Forms.Relatorios;

namespace Tecnocril.WinForms.Reports
{
    internal static class RelatorioIndustriaHelper
    {
        public static void AbrirPosicaoEstoqueMp(IWin32Window owner, string titulo, IEnumerable<MateriaPrima> itens)
        {
            var rows = (itens ?? Enumerable.Empty<MateriaPrima>()).Select(m => new PosicaoMpRow
            {
                CodMateriaPrima = m.CodMateriaPrima,
                Estoque = m.Estoque,
                Unidade = m.Unidade ?? string.Empty,
                EstoqueMinimo = m.EstoqueMinimo,
                Descricao = m.Descricao ?? string.Empty,
                NomeFornecedor = m.NomeFornecedor ?? string.Empty,
                Comprar = m.Comprar
            }).ToList();

            var prms = new[]
            {
                new ReportParameter("TituloRelatorio", string.IsNullOrWhiteSpace(titulo) ? "RELATÓRIO DE POSIÇÃO DE ESTOQUE" : titulo),
                new ReportParameter("RodapeEmpresa", RelatorioComercialHelper.RodapeTecnocril)
            };
            using (var frm = new FrmReportViewer(titulo ?? "Posição de Estoque — Matéria-Prima", "Tecnocril.WinForms.Reports.PosicaoEstoqueMP.rdlc", "ItensDS", rows, prms))
                frm.ShowDialog(owner);
        }

        public static void AbrirPosicaoEstoqueProdAcabado(IWin32Window owner, IEnumerable<ProdutoProntoEstoque> itens)
        {
            var rows = (itens ?? Enumerable.Empty<ProdutoProntoEstoque>()).Select(p => new PosicaoProdAcabadoRow
            {
                Estoque = p.Estoque,
                Unidade = p.Unidade ?? "Kgr",
                Descricao = p.Descricao ?? string.Empty,
                Cor = p.Cor ?? string.Empty
            }).ToList();

            var prms = new[] { new ReportParameter("RodapeEmpresa", RelatorioComercialHelper.RodapeTecnocril) };
            using (var frm = new FrmReportViewer("Posição de Estoque — Produtos Acabados", "Tecnocril.WinForms.Reports.PosicaoEstoqueProdAcabado.rdlc", "ItensDS", rows, prms))
                frm.ShowDialog(owner);
        }

        public static void AbrirOrdemFabricacao(
            IWin32Window owner,
            OrdemFabricacao of,
            IEnumerable<OfProduto> produtos,
            IEnumerable<OfMateriaPrima> materias,
            bool detalhado)
        {
            var hdr = new OfHeaderRow
            {
                Logo = RelatorioComercialHelper.ObterLogoBytes(),
                CodigoOf = of.CodigoOf.ToString(),
                DataTexto = of.Data.HasValue ? of.Data.Value.ToString("dd/MM/yyyy") : string.Empty,
                Responsavel = of.Lancado ?? string.Empty,
                PedidoN = of.PedidoN ?? string.Empty,
                PropN = of.PropN ?? string.Empty,
                Cliente = of.RazaoCliente ?? string.Empty,
                Obra = of.Obra ?? string.Empty,
                Obs = of.Obs ?? string.Empty
            };

            var prodList = (produtos ?? Enumerable.Empty<OfProduto>()).Select(p => new OfProdutoRow
            {
                CodProdOf = p.CodProdOf,
                Descricao = p.Descricao ?? string.Empty,
                Cor = p.Cor ?? string.Empty,
                Qude = p.Qude,
                Unidade = p.Unidade ?? "Kgr",
                Atualizado = p.Atualizado ?? "N"
            }).ToList();

            var prodMap = prodList.ToDictionary(x => x.CodProdOf, x => string.IsNullOrWhiteSpace(x.Cor) ? x.Descricao : $"{x.Descricao} ({x.Cor})");

            var matList = (materias ?? Enumerable.Empty<OfMateriaPrima>()).Select(m => new OfMateriaRow
            {
                CodProdOfFab = m.CodProdOfFab ?? 0,
                ProdutoPai = (m.CodProdOfFab.HasValue && prodMap.TryGetValue(m.CodProdOfFab.Value, out string pn)) ? pn : "Geral",
                QuantidadeTotalFab = m.QuantidadeTotalFab,
                Unidade = m.Unidade ?? string.Empty,
                NomeMateriaP = m.NomeMateriaP ?? string.Empty,
                Atualizado = m.Atualizado ?? "N"
            }).ToList();

            var ds = new[]
            {
                new ReportDataSource("HeaderDS", new[] { hdr }),
                new ReportDataSource("ProdutosDS", prodList),
                new ReportDataSource("MateriasDS", matList)
            };
            var prms = new[] { new ReportParameter("MostrarDetalhado", detalhado ? "true" : "false") };
            using (var frm = new FrmReportViewer($"Ordem de Fabricação Nº {hdr.CodigoOf}", "Tecnocril.WinForms.Reports.OrdemFabricacao.rdlc", ds, prms))
                frm.ShowDialog(owner);
        }

        public static void AbrirPosicaoEstoqueFerramentas(IWin32Window owner, string titulo, IEnumerable<Ferramenta> itens)
        {
            var rows = (itens ?? Enumerable.Empty<Ferramenta>()).Select(f => new PosicaoFerramentaRow
            {
                CodFerramenta = f.CodFerramenta,
                Estoque = f.Estoque,
                Descricao = f.Descricao ?? string.Empty,
                Marca = f.Marca ?? string.Empty,
                Modelo = f.Modelo ?? string.Empty,
                Obra = f.Obra ?? string.Empty
            }).ToList();

            var prms = new[]
            {
                new ReportParameter("TituloRelatorio", string.IsNullOrWhiteSpace(titulo) ? "RELATÓRIO DE POSIÇÃO DE ESTOQUE DE FERRAMENTAS" : titulo),
                new ReportParameter("RodapeEmpresa", RelatorioComercialHelper.RodapeTecnocril)
            };
            using (var frm = new FrmReportViewer("Posição de Estoque — Ferramentas", "Tecnocril.WinForms.Reports.PosicaoEstoqueFerramentas.rdlc", "ItensDS", rows, prms))
                frm.ShowDialog(owner);
        }

        public static void AbrirTermoCompromisso(
            IWin32Window owner,
            FerramentaEntrega entrega,
            IEnumerable<FerramentaEntregaItem> itens,
            bool modoEpi,
            string textoTermo)
        {
            var hdr = new TermoFerramentaHeaderRow
            {
                Logo = RelatorioComercialHelper.ObterLogoBytes(),
                Titulo = modoEpi ? "LEV. AMBIENTAL P.P.R.A." : "TERMO DE RESPONSABILIDADE",
                Subtitulo = modoEpi ? "FICHA DE EQUIPAMENTO DE PROTEÇÃO INDIVIDUAL (EPI)" : "RELAÇÃO DE EQUIPAMENTOS RETIRADOS NO ESTOQUE",
                Funcionario = entrega.NomeFunc ?? string.Empty,
                Cargo = entrega.CargoFunc ?? string.Empty,
                DataAdmissao = entrega.AdmissaoFunc.HasValue ? entrega.AdmissaoFunc.Value.ToString("dd/MM/yyyy") : string.Empty,
                DataTexto = (entrega.Data ?? DateTime.Today).ToString("dd/MM/yyyy"),
                Cliente = entrega.NomeCliente ?? string.Empty,
                EndObra = entrega.EndObra ?? string.Empty,
                TextoTermo = textoTermo ?? string.Empty
            };

            var rows = (itens ?? Enumerable.Empty<FerramentaEntregaItem>()).Select(i => new TermoFerramentaItemRow
            {
                Qde = i.Qde,
                Descricao = i.Descricao ?? string.Empty,
                Modelo = i.Modelo ?? string.Empty,
                DataLimite = i.DataLimite.HasValue ? i.DataLimite.Value.ToString("dd/MM/yyyy") : string.Empty
            }).ToList();

            var ds = new[]
            {
                new ReportDataSource("HeaderDS", new[] { hdr }),
                new ReportDataSource("ItensDS", rows)
            };
            using (var frm = new FrmReportViewer(modoEpi ? "Ficha de EPI (NR-6)" : "Termo de Responsabilidade — Equipamentos", "Tecnocril.WinForms.Reports.TermoCompromissoFerramenta.rdlc", ds))
                frm.ShowDialog(owner);
        }

        public static void AbrirTermoIndividualFerramenta(
            IWin32Window owner,
            FerramentaEntrega entrega,
            IEnumerable<FerramentaEntregaItem> itens)
        {
            var hdr = new TermoFerramentaHeaderRow
            {
                Logo = RelatorioComercialHelper.ObterLogoBytes(),
                Titulo = "TERMO DE RESPONSABILIDADE SOBRE FERRAMENTAS RETIRADAS DA EMPRESA",
                Funcionario = entrega.NomeFunc ?? string.Empty,
                DataTexto = (entrega.Data ?? DateTime.Today).ToString("dd/MM/yyyy"),
                EndObra = entrega.EndObra ?? string.Empty,
                TextoTermo = "Declaro ter recebido a quantidade de ferramentas acima discriminadas e assumo total responsabilidade sobre a perda, roubo ou possíveis danos por mau uso das ferramentas acima discriminadas."
            };

            var rows = (itens ?? Enumerable.Empty<FerramentaEntregaItem>()).Select(i => new TermoFerramentaItemRow
            {
                Qde = i.Qde,
                Descricao = i.Descricao ?? string.Empty,
                Modelo = i.Modelo ?? string.Empty,
                DataLimite = i.DataLimite.HasValue ? i.DataLimite.Value.ToString("dd/MM/yyyy") : string.Empty
            }).ToList();

            var ds = new[]
            {
                new ReportDataSource("HeaderDS", new[] { hdr }),
                new ReportDataSource("ItensDS", rows)
            };
            using (var frm = new FrmReportViewer("Termo Individual de Ferramentas", "Tecnocril.WinForms.Reports.TermoIndividualFerramenta.rdlc", ds))
                frm.ShowDialog(owner);
        }

        /// <summary>
        /// Expansão unitária em memória (corrigindo colisão de tabela temporária global fer_entrega_detalhes e bug Qde=0).
        /// </summary>
        public static void AbrirRelatorioOperarioFerramentas(
            IWin32Window owner,
            FerramentaEntrega entrega,
            IEnumerable<FerramentaEntregaItem> itens)
        {
            var hdr = new TermoFerramentaHeaderRow
            {
                Logo = RelatorioComercialHelper.ObterLogoBytes(),
                Titulo = "RELATÓRIO DETALHADO DE FERRAMENTAS DISPONIBILIZADAS A FUNCIONÁRIO",
                Funcionario = entrega.NomeFunc ?? string.Empty,
                DataTexto = (entrega.Data ?? DateTime.Today).ToString("dd/MM/yyyy"),
                Cliente = entrega.NomeCliente ?? string.Empty,
                EndObra = entrega.EndObra ?? string.Empty
            };

            var expandidos = new List<OperarioFerramentaRow>();
            foreach (var it in itens ?? Enumerable.Empty<FerramentaEntregaItem>())
            {
                int copias = Math.Max(1, (int)Math.Ceiling(it.Qde));
                if (it.Qde <= 0) continue;
                for (int i = 0; i < copias; i++)
                {
                    expandidos.Add(new OperarioFerramentaRow
                    {
                        Descricao = it.Descricao ?? string.Empty,
                        Modelo = it.Modelo ?? string.Empty,
                        DataLimite = it.DataLimite.HasValue ? it.DataLimite.Value.ToString("dd/MM/yyyy") : string.Empty
                    });
                }
            }

            var ds = new[]
            {
                new ReportDataSource("HeaderDS", new[] { hdr }),
                new ReportDataSource("ItensDS", expandidos)
            };
            using (var frm = new FrmReportViewer("Relatório Detalhado p/ Operários em Obra", "Tecnocril.WinForms.Reports.RelatorioOperarioFerramentas.rdlc", ds))
                frm.ShowDialog(owner);
        }

        public static void AbrirFerramentasEmObra(
            IWin32Window owner,
            Pedido obra,
            IEnumerable<FerramentaEntrega> entregas,
            Dictionary<int, List<FerramentaEntregaItem>> itensPorEntrega)
        {
            var hdr = new FerramentaObraHeaderRow
            {
                Logo = RelatorioComercialHelper.ObterLogoBytes(),
                Obra = obra.Obra ?? string.Empty,
                Cliente = obra.RazaoSocial ?? string.Empty,
                PedidoN = obra.PedidoN?.ToString() ?? string.Empty,
                PropN = obra.PropN ?? string.Empty,
                DataSaida = obra.DataSaidaPed.HasValue ? obra.DataSaidaPed.Value.ToString("dd/MM/yyyy") : string.Empty
            };

            var rows = new List<FerramentaObraItemRow>();
            foreach (var ent in entregas ?? Enumerable.Empty<FerramentaEntrega>())
            {
                List<FerramentaEntregaItem> itens;
                if (!itensPorEntrega.TryGetValue(ent.CodFerraFunc, out itens) || itens.Count == 0) continue;
                foreach (var it in itens)
                {
                    rows.Add(new FerramentaObraItemRow
                    {
                        DataDisp = ent.Data.HasValue ? ent.Data.Value.ToString("dd/MM/yyyy") : string.Empty,
                        NomeFunc = ent.NomeFunc ?? string.Empty,
                        DataEntrega = ent.DataEntrega.HasValue ? ent.DataEntrega.Value.ToString("dd/MM/yyyy") : string.Empty,
                        Qde = it.Qde,
                        Descricao = it.Descricao ?? string.Empty,
                        Modelo = it.Modelo ?? string.Empty,
                        Entrege = it.Entrege ?? "N"
                    });
                }
            }

            var ds = new[]
            {
                new ReportDataSource("HeaderDS", new[] { hdr }),
                new ReportDataSource("ItensDS", rows)
            };
            using (var frm = new FrmReportViewer($"Ferramentas em Obra — Prop. {hdr.PropN}", "Tecnocril.WinForms.Reports.FerramentasEmObra.rdlc", ds))
                frm.ShowDialog(owner);
        }

        public static void AbrirFerramentasPorFuncionario(
            IWin32Window owner,
            string nomeFunc,
            string periodoTexto,
            string filtroTexto,
            IEnumerable<FerramentaEntregaItem> itens)
        {
            var hdr = new FerramentaFuncHeaderRow
            {
                Logo = RelatorioComercialHelper.ObterLogoBytes(),
                Funcionario = string.IsNullOrWhiteSpace(nomeFunc) ? "TODOS OS FUNCIONÁRIOS" : nomeFunc,
                PeriodoTexto = periodoTexto ?? string.Empty,
                FiltroTexto = filtroTexto ?? string.Empty
            };

            var rows = (itens ?? Enumerable.Empty<FerramentaEntregaItem>()).Select(i => new FerramentaFuncItemRow
            {
                Qde = i.Qde,
                Descricao = i.Descricao ?? string.Empty,
                Modelo = i.Modelo ?? string.Empty,
                DataDisp = (i.DataDisp ?? i.DataLimite).HasValue ? (i.DataDisp ?? i.DataLimite).Value.ToString("dd/MM/yyyy") : string.Empty,
                Entrege = i.Entrege ?? "N",
                NomeFunc = i.NomeFunc ?? string.Empty
            }).ToList();

            var ds = new[]
            {
                new ReportDataSource("HeaderDS", new[] { hdr }),
                new ReportDataSource("ItensDS", rows)
            };
            using (var frm = new FrmReportViewer("Relatório de Ferramentas com Funcionário", "Tecnocril.WinForms.Reports.FerramentasPorFuncionario.rdlc", ds))
                frm.ShowDialog(owner);
        }

        public static void AbrirFerramentasTotalizador(
            IWin32Window owner,
            string nomeFunc,
            string periodoTexto,
            string filtroTexto,
            IEnumerable<FerramentaTotalizadorRow> totais)
        {
            var hdr = new FerramentaFuncHeaderRow
            {
                Logo = RelatorioComercialHelper.ObterLogoBytes(),
                Funcionario = string.IsNullOrWhiteSpace(nomeFunc) ? "TODOS OS FUNCIONÁRIOS" : nomeFunc,
                PeriodoTexto = periodoTexto ?? string.Empty,
                FiltroTexto = filtroTexto ?? string.Empty
            };

            var rows = (totais ?? Enumerable.Empty<FerramentaTotalizadorRow>()).Select(t => new FerramentaTotalizadorReportRow
            {
                TotalQde = t.TotalQde,
                Descricao = t.Descricao ?? string.Empty
            }).ToList();

            var ds = new[]
            {
                new ReportDataSource("HeaderDS", new[] { hdr }),
                new ReportDataSource("ItensDS", rows)
            };
            using (var frm = new FrmReportViewer("Totalizador de Ferramentas por Funcionário", "Tecnocril.WinForms.Reports.FerramentasTotalizadorFunc.rdlc", ds))
                frm.ShowDialog(owner);
        }
    }
}
