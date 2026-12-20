using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using Tecnocril.Domain.Entities;
using Tecnocril.Services.Formatting;
using Tecnocril.WinForms.Forms.Relatorios;

namespace Tecnocril.WinForms.Reports
{
    internal static class RelatorioComercialHelper
    {
        private static readonly CultureInfo PtBr = new CultureInfo("pt-BR");
        private static byte[] _logoCache;

        public const string RodapeTecnocril =
            "TECNOCRIL INDÚSTRIA E COMÉRCIO LTDA. - R. Pouso Alegre, 1884 - Horto - BH-MG - Fone: (31) 3463-8588 - Fax: (31) 3461-6139 - CEP: 31015-030 - CNPJ: 41.753.559/0001-70 - Inscr. Est.: 062.783.678.0014 - RT Adriana L. S. Barbeitos - REG CREA nº 55369/D-MG";

        public static byte[] ObterLogoBytes()
        {
            if (_logoCache != null) return _logoCache;
            try
            {
                var asm = Assembly.GetExecutingAssembly();
                using (var stream = asm.GetManifestResourceStream("Tecnocril.WinForms.Resources.logo_tecnocril.jpg"))
                {
                    if (stream != null)
                    {
                        using (var ms = new MemoryStream())
                        {
                            stream.CopyTo(ms);
                            _logoCache = ms.ToArray();
                            return _logoCache;
                        }
                    }
                }
            }
            catch { }
            return Array.Empty<byte>();
        }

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
                    rtb.Rtf = texto;
                    return rtb.Text;
                }
            }
            catch
            {
                return texto;
            }
        }

        public static void AbrirPropostaPagina1(
            IWin32Window owner,
            Proposta p,
            IEnumerable<PropostaItem> itens,
            string tratamento,
            bool mostrarPercentualMatMo,
            string condPgtoAlternativa = null)
        {
            var header = new PropostaHeaderRow
            {
                Logo = ObterLogoBytes(),
                Tratamento = string.IsNullOrWhiteSpace(tratamento) ? "À" : tratamento.Trim(),
                RazaoSocial = p.RazaoSocial ?? string.Empty,
                Endereco = p.Endereco ?? string.Empty,
                Contato = p.Contato ?? string.Empty,
                DataTexto = p.Data.HasValue ? p.Data.Value.ToString("dd/MM/yyyy") : string.Empty,
                PropN = p.PropN ?? string.Empty,
                Vendedor = p.Vendedor ?? string.Empty,
                Obra = p.Obra ?? string.Empty,
                Cgc = p.Cgc ?? string.Empty,
                Insc = p.Insc ?? string.Empty,
                Cep = p.Cep ?? string.Empty,
                Telefone = p.Telefone ?? string.Empty,
                ObsProp1 = LimparRtf(p.ObsProp1),
                ObsProp2 = LimparRtf(p.ObsProp2),
                ObsProp3 = LimparRtf(string.IsNullOrEmpty(condPgtoAlternativa) ? p.ObsProp3 : condPgtoAlternativa),
                ValorBruto = p.ValorBruto
            };

            var listaItens = (itens ?? Enumerable.Empty<PropostaItem>()).Select(i => new PropostaItemRow
            {
                Unid = i.Unid ?? "m²",
                Metros = i.Metros,
                MetrosTexto = $"{i.Metros:N2} {i.Unid}".Trim(),
                Material = i.Material ?? string.Empty,
                Cor = i.Cor ?? string.Empty,
                Cartela = i.Cartela ?? string.Empty,
                Preco = i.Preco,
                TotalProd = i.TotalProd
            }).ToList();

            var dataSources = new[]
            {
                new ReportDataSource("HeaderDS", new[] { header }),
                new ReportDataSource("ItensDS", listaItens)
            };
            var parameters = new[]
            {
                new ReportParameter("MostrarPercentual", mostrarPercentualMatMo ? "true" : "false"),
                new ReportParameter("RodapeEmpresa", RodapeTecnocril)
            };

            using (var frm = new FrmReportViewer(
                $"Proposta Nº {p.PropN} — Página 1",
                "Tecnocril.WinForms.Reports.PropostaPagina1.rdlc",
                dataSources,
                parameters))
            {
                frm.ShowDialog(owner);
            }
        }

        public static void AbrirPropostaPagina2(
            IWin32Window owner,
            Proposta p,
            IEnumerable<PropostaItem> itens,
            bool mostrarProdutos)
        {
            var header = new PropostaHeaderRow
            {
                Logo = ObterLogoBytes(),
                RazaoSocial = p.RazaoSocial ?? string.Empty,
                Endereco = p.Endereco ?? string.Empty,
                Contato = p.Contato ?? string.Empty,
                DataTexto = p.Data.HasValue ? p.Data.Value.ToString("dd/MM/yyyy") : string.Empty,
                PropN = p.PropN ?? string.Empty,
                Obra = p.Obra ?? string.Empty,
                ObsProp5 = LimparRtf(p.ObsProp5),
                ObsProp6 = LimparRtf(p.ObsProp6),
                ObsProp7 = LimparRtf(p.ObsProp7),
                OutrosPed = LimparRtf(p.OutrosPed),
                ValorBruto = p.ValorBruto
            };

            var listaItens = (itens ?? Enumerable.Empty<PropostaItem>()).Select(i => new PropostaItemRow
            {
                Unid = i.Unid ?? "m²",
                Metros = i.Metros,
                MetrosTexto = $"{i.Metros:N2} {i.Unid}".Trim(),
                Material = i.Material ?? string.Empty,
                Cor = i.Cor ?? string.Empty,
                Cartela = i.Cartela ?? string.Empty,
                Preco = i.Preco,
                TotalProd = i.TotalProd
            }).ToList();

            var dataSources = new[]
            {
                new ReportDataSource("HeaderDS", new[] { header }),
                new ReportDataSource("ItensDS", listaItens)
            };
            var parameters = new[]
            {
                new ReportParameter("MostrarProdutos", mostrarProdutos && listaItens.Count > 0 ? "true" : "false"),
                new ReportParameter("MostrarTotal", mostrarProdutos && p.ValorBruto > 0 ? "true" : "false"),
                new ReportParameter("RodapeEmpresa", RodapeTecnocril)
            };

            using (var frm = new FrmReportViewer(
                $"Proposta Nº {p.PropN} — Página 2",
                "Tecnocril.WinForms.Reports.PropostaPagina2.rdlc",
                dataSources,
                parameters))
            {
                frm.ShowDialog(owner);
            }
        }

        public static void AbrirPropostaPagina3(IWin32Window owner, Proposta p)
        {
            var header = new PropostaHeaderRow
            {
                Logo = ObterLogoBytes(),
                PropN = p.PropN ?? string.Empty,
                DataTexto = p.Data.HasValue ? p.Data.Value.ToString("dd/MM/yyyy") : string.Empty,
                RazaoSocial = p.RazaoSocial ?? string.Empty,
                Obra = p.Obra ?? string.Empty
            };

            using (var frm = new FrmReportViewer(
                $"Proposta Nº {p.PropN} — Página 3 (Adendo Interno)",
                "Tecnocril.WinForms.Reports.PropostaPagina3.rdlc",
                "HeaderDS",
                new[] { header }))
            {
                frm.ShowDialog(owner);
            }
        }

        public static void AbrirPropostaFotos(IWin32Window owner, Proposta p, IEnumerable<PropostaFoto> fotos)
        {
            var header = new PropostaHeaderRow
            {
                Logo = ObterLogoBytes(),
                PropN = p.PropN ?? string.Empty,
                DataTexto = p.Data.HasValue ? p.Data.Value.ToString("dd/MM/yyyy") : string.Empty,
                RazaoSocial = p.RazaoSocial ?? string.Empty,
                Obra = p.Obra ?? string.Empty,
                Vendedor = p.Vendedor ?? string.Empty
            };

            var lista = (fotos ?? Enumerable.Empty<PropostaFoto>()).Select(f => new PropostaFotoRow
            {
                Codigo = f.Codigo,
                FotoBytes = (f.ImagemOle != null && f.ImagemOle.Length > 0) ? f.ImagemOle : (f.Imagem ?? Array.Empty<byte>()),
                Obs = f.Obs ?? string.Empty
            }).ToList();

            var dataSources = new[]
            {
                new ReportDataSource("HeaderDS", new[] { header }),
                new ReportDataSource("FotosDS", lista)
            };

            using (var frm = new FrmReportViewer(
                $"Adendo de Fotos — Proposta Nº {p.PropN}",
                "Tecnocril.WinForms.Reports.PropostaFotos.rdlc",
                dataSources))
            {
                frm.ShowDialog(owner);
            }
        }

        public static void AbrirPropostaListagem(IWin32Window owner, IEnumerable<Proposta> propostas, string filtroDescricao)
        {
            var lista = (propostas ?? Enumerable.Empty<Proposta>()).Select(p => new PropostaListaRow
            {
                Fechado = string.IsNullOrWhiteSpace(p.Fechado) ? "NA" : p.Fechado,
                DataTexto = p.Data.HasValue ? p.Data.Value.ToString("dd/MM/yyyy") : string.Empty,
                PropN = p.PropN ?? string.Empty,
                Vendedor = p.Vendedor ?? string.Empty,
                RazaoSocial = p.RazaoSocial ?? string.Empty,
                Obra = p.Obra ?? string.Empty,
                Valor = p.ValorBruto
            }).ToList();

            var parameters = new[] { new ReportParameter("FiltroTexto", filtroDescricao ?? string.Empty) };
            using (var frm = new FrmReportViewer(
                "Relatório de Propostas — Tecnocril",
                "Tecnocril.WinForms.Reports.PropostaListagem.rdlc",
                "ListaDS",
                lista,
                parameters))
            {
                frm.ShowDialog(owner);
            }
        }

        public static void AbrirOrdemServico(IWin32Window owner, Pedido os, IEnumerable<PedidoItem> itens, bool unidadeM2)
        {
            string unid = unidadeM2 ? "m²" : "M";
            var header = new OrdemServicoHeaderRow
            {
                Logo = ObterLogoBytes(),
                RazaoSocial = os.RazaoSocial ?? string.Empty,
                PedidoN = os.PedidoN.HasValue ? os.PedidoN.Value.ToString() : string.Empty,
                CodigoApelido = os.TipoPed ?? string.Empty,
                Obra = os.Obra ?? string.Empty,
                Engenheiro = os.Engenheiro ?? string.Empty,
                TelEnge = os.TelEnge ?? string.Empty,
                Celular = os.Celular ?? string.Empty,
                PropN = os.PropN ?? string.Empty,
                Vendedor = os.Vendedor ?? string.Empty,
                InicioObra = os.InicioObra.HasValue ? os.InicioObra.Value.ToString("dd/MM/yyyy") : string.Empty,
                ObsServico = LimparRtf(os.ObsServico),
                Emissor = os.Emissor ?? string.Empty,
                DataEmissao = os.Data.HasValue ? os.Data.Value.ToString("dd/MM/yyyy") : DateTime.Today.ToString("dd/MM/yyyy")
            };

            var lista = (itens ?? Enumerable.Empty<PedidoItem>()).Select(i => new OrdemServicoItemRow
            {
                MetragemTexto = $"{i.Metros:N2} {unid}",
                Material = i.Material ?? string.Empty,
                Cor = i.Cor ?? string.Empty
            }).ToList();

            var dataSources = new[]
            {
                new ReportDataSource("HeaderDS", new[] { header }),
                new ReportDataSource("ItensDS", lista)
            };

            using (var frm = new FrmReportViewer(
                $"Ordem de Serviços — Prop. {os.PropN}",
                "Tecnocril.WinForms.Reports.OrdemServico.rdlc",
                dataSources))
            {
                frm.ShowDialog(owner);
            }
        }

        public static void AbrirPedidoEmissao(
            IWin32Window owner,
            Pedido p,
            IEnumerable<PedidoItem> itens,
            bool consumoProprio70,
            bool vendaMercantil,
            string icmsPct,
            string valorIcms)
        {
            decimal fator = consumoProprio70 ? 0.7m : 1.0m;
            var listaItens = new List<PedidoItemRow>();
            decimal bruto = 0m;
            foreach (var it in itens ?? Enumerable.Empty<PedidoItem>())
            {
                decimal qtd = consumoProprio70
                    ? Math.Round(it.TotalKilos * fator, 0, MidpointRounding.AwayFromZero)
                    : it.TotalKilos;
                decimal tot = Math.Round(qtd * it.ValorUniKilo, 2, MidpointRounding.AwayFromZero);
                bruto += tot;
                listaItens.Add(new PedidoItemRow
                {
                    Unid = string.IsNullOrWhiteSpace(it.UnidPedido) ? "KG" : it.UnidPedido,
                    Quantidade = qtd,
                    Material = it.Material ?? string.Empty,
                    Cor = it.Cor ?? string.Empty,
                    PrecoUnit = it.ValorUniKilo,
                    Total = tot
                });
            }

            decimal ipi = Math.Round(bruto * 0.05m, 2, MidpointRounding.AwayFromZero);
            decimal liq = bruto + ipi;

            var header = new PedidoHeaderRow
            {
                Logo = ObterLogoBytes(),
                TituloDocumento = consumoProprio70 ? "PEDIDO — CONSUMO PRÓPRIO (70%)" : "PEDIDO DE VENDA — CLIENTE",
                PedidoN = p.PedidoN.HasValue ? p.PedidoN.Value.ToString() : string.Empty,
                PropN = p.PropN ?? string.Empty,
                DataEmissao = p.DataEmiPedido.HasValue ? p.DataEmiPedido.Value.ToString("dd/MM/yyyy") : string.Empty,
                DataSaida = p.DataSaidaPed.HasValue ? p.DataSaidaPed.Value.ToString("dd/MM/yyyy") : string.Empty,
                DescCond = p.DescCond ?? string.Empty,
                Vendedor = p.Vendedor ?? string.Empty,
                RazaoSocial = p.RazaoSocial ?? string.Empty,
                Endereco = p.Endereco ?? string.Empty,
                Cep = p.Cep ?? string.Empty,
                Telefone = p.Telefone ?? string.Empty,
                Cgc = p.Cgc ?? string.Empty,
                Insc = p.Insc ?? string.Empty,
                Obra = p.Obra ?? string.Empty,
                TipoDestino = vendaMercantil ? "[X] VENDA MERCANTIL    [  ] OBRA" : "[  ] VENDA MERCANTIL    [X] OBRA",
                Transpor = p.Transpor ?? string.Empty,
                Placa = p.PlacaTranspN ?? string.Empty,
                Emissor = p.Emissor ?? string.Empty,
                ObsPedido = LimparRtf(p.ObsPedido),
                ValorBruto = bruto,
                ValorIpi = ipi,
                ValorLiquido = liq,
                IcmsPct = string.IsNullOrWhiteSpace(icmsPct) ? "18%" : icmsPct.Trim(),
                ValorIcms = string.IsNullOrWhiteSpace(valorIcms) ? "R$ 0,00" : valorIcms.Trim(),
                ExibirCamposFiscais = true
            };

            var dataSources = new[]
            {
                new ReportDataSource("HeaderDS", new[] { header }),
                new ReportDataSource("ItensDS", listaItens)
            };
            var parameters = new[] { new ReportParameter("RodapeEmpresa", RodapeTecnocril) };

            using (var frm = new FrmReportViewer(
                $"Pedido Nº {p.PedidoN} ({(consumoProprio70 ? "C. Próprio" : "Cliente")})",
                "Tecnocril.WinForms.Reports.PedidoEmissao.rdlc",
                dataSources,
                parameters))
            {
                frm.ShowDialog(owner);
            }
        }

        public static void AbrirPedidoConsumidorFinal(
            IWin32Window owner,
            Pedido p,
            IEnumerable<PedidoItem> itens,
            string icmsPct,
            string valorIcms)
        {
            bool semNf = string.Equals((p.Condicao ?? "C").Trim(), "S", StringComparison.OrdinalIgnoreCase);
            var listaItens = (itens ?? Enumerable.Empty<PedidoItem>()).Select(it => new PedidoItemRow
            {
                Unid = string.IsNullOrWhiteSpace(it.Unid) ? "UN" : it.Unid,
                Quantidade = it.TotalKilos,
                Material = it.Material ?? string.Empty,
                Cor = it.Cor ?? string.Empty,
                PrecoUnit = it.Preco,
                Total = Math.Round(it.TotalKilos * it.Preco, 2, MidpointRounding.AwayFromZero)
            }).ToList();

            decimal bruto = listaItens.Sum(x => x.Total);
            decimal liq = p.ValorLiquido > 0 ? p.ValorLiquido : bruto;

            var header = new PedidoHeaderRow
            {
                Logo = ObterLogoBytes(),
                TituloDocumento = semNf ? "PEDIDO CONSUMIDOR FINAL (S/NF)" : "PEDIDO CONSUMIDOR FINAL",
                PedidoN = p.PedidoN.HasValue ? p.PedidoN.Value.ToString() : string.Empty,
                DataEmissao = p.DataEmiPedido.HasValue ? p.DataEmiPedido.Value.ToString("dd/MM/yyyy") : string.Empty,
                DataSaida = p.DataSaidaPed.HasValue ? p.DataSaidaPed.Value.ToString("dd/MM/yyyy") : string.Empty,
                DescCond = p.DescCond ?? string.Empty,
                Vendedor = p.Vendedor ?? string.Empty,
                RazaoSocial = p.RazaoSocial ?? string.Empty,
                Endereco = p.Endereco ?? string.Empty,
                Cep = p.Cep ?? string.Empty,
                Telefone = p.Telefone ?? string.Empty,
                Cgc = p.Cgc ?? string.Empty,
                Insc = p.Insc ?? string.Empty,
                Obra = p.Obra ?? string.Empty,
                OrdemCompra = p.NOrdemComp ?? string.Empty,
                Transpor = p.Transpor ?? string.Empty,
                Placa = p.PlacaTranspN ?? string.Empty,
                Emissor = p.Emissor ?? string.Empty,
                ObsPedido = LimparRtf(p.ObsPedido),
                ValorBruto = bruto,
                ValorIpi = Math.Max(0, liq - bruto),
                ValorLiquido = semNf ? bruto : liq,
                IcmsPct = string.IsNullOrWhiteSpace(icmsPct) ? "18%" : icmsPct.Trim(),
                ValorIcms = string.IsNullOrWhiteSpace(valorIcms) ? "R$ 0,00" : valorIcms.Trim(),
                ExibirCamposFiscais = !semNf
            };

            var dataSources = new[]
            {
                new ReportDataSource("HeaderDS", new[] { header }),
                new ReportDataSource("ItensDS", listaItens)
            };
            var parameters = new[] { new ReportParameter("RodapeEmpresa", RodapeTecnocril) };

            using (var frm = new FrmReportViewer(
                $"Pedido Consumidor Final Nº {p.PedidoN}",
                "Tecnocril.WinForms.Reports.PedidoConsumidorFinal.rdlc",
                dataSources,
                parameters))
            {
                frm.ShowDialog(owner);
            }
        }

        public static void AbrirDuplicatasConsumidorFinal(
            IWin32Window owner,
            Pedido p,
            IEnumerable<DuplicataReceber> duplicatas,
            bool usarVencimentoLivre,
            string textoVencimentoLivre,
            string pracaPagamento,
            bool imprimirLocal,
            bool imprimirObs)
        {
            byte[] logo = ObterLogoBytes();
            string obsLimpa = imprimirObs ? LimparRtf(p.ObsPedido) : string.Empty;

            var lista = (duplicatas ?? Enumerable.Empty<DuplicataReceber>()).Select(d => new DuplicataRow
            {
                Logo = logo,
                DataEmissao = d.DataEmissaoPed.HasValue ? d.DataEmissaoPed.Value.ToString("dd/MM/yyyy") : DateTime.Today.ToString("dd/MM/yyyy"),
                FaturaNumero = d.CodigoPedido.HasValue ? d.CodigoPedido.Value.ToString() : (p.PedidoN?.ToString() ?? string.Empty),
                Valor = d.Valor,
                DupNumero = d.DupNumero ?? string.Empty,
                VencimentoTexto = usarVencimentoLivre
                    ? (textoVencimentoLivre ?? "C/ APRESENTAÇÃO")
                    : (d.Vencimento.HasValue ? d.Vencimento.Value.ToString("dd/MM/yyyy") : string.Empty),
                RazaoSocial = p.RazaoSocial ?? d.RazaoSocial ?? string.Empty,
                Endereco = p.Endereco ?? string.Empty,
                Cep = p.Cep ?? string.Empty,
                PracaPagamento = string.IsNullOrWhiteSpace(pracaPagamento) ? "O MESMO" : pracaPagamento.Trim(),
                Cgc = p.Cgc ?? string.Empty,
                Insc = p.Insc ?? string.Empty,
                ValorExtenso = ValorExtensoHelper.ParaExtenso(d.Valor).ToUpperInvariant(),
                LocalBanco = imprimirLocal ? (d.Local ?? string.Empty) : string.Empty,
                Obs = obsLimpa
            }).ToList();

            var parameters = new[] { new ReportParameter("RodapeEmpresa", RodapeTecnocril) };
            using (var frm = new FrmReportViewer(
                $"Duplicatas — Pedido Nº {p.PedidoN}",
                "Tecnocril.WinForms.Reports.DuplicataConsumidorFinal.rdlc",
                "DuplicatasDS",
                lista,
                parameters))
            {
                frm.ShowDialog(owner);
            }
        }

        public static void AbrirReciboConsumidorFinal(IWin32Window owner, Pedido p, IEnumerable<PedidoItem> itens)
        {
            var listaItens = (itens ?? Enumerable.Empty<PedidoItem>()).Select(it => new ReciboItemRow
            {
                QdeTexto = $"{it.TotalKilos:N2} {it.Unid}".Trim(),
                Descricao = it.Material ?? string.Empty,
                PrecoUnit = it.Preco,
                Total = Math.Round(it.TotalKilos * it.Preco, 2, MidpointRounding.AwayFromZero)
            }).ToList();

            decimal total = p.ValorBruto > 0 ? p.ValorBruto : listaItens.Sum(x => x.Total);
            DateTime hoje = DateTime.Today;
            string mesExtenso = PtBr.DateTimeFormat.GetMonthName(hoje.Month);

            var header = new ReciboHeaderRow
            {
                Logo = ObterLogoBytes(),
                ValorTotal = total,
                ValorExtenso = ValorExtensoHelper.ParaExtenso(total),
                RazaoSocial = p.RazaoSocial ?? string.Empty,
                Endereco = p.Endereco ?? string.Empty,
                Cep = p.Cep ?? string.Empty,
                Obra = p.Obra ?? string.Empty,
                DataExtenso = $"Belo Horizonte, {hoje.Day:00} de {mesExtenso} de {hoje.Year}"
            };

            var dataSources = new[]
            {
                new ReportDataSource("HeaderDS", new[] { header }),
                new ReportDataSource("ItensDS", listaItens)
            };

            using (var frm = new FrmReportViewer(
                $"Recibo — Pedido Nº {p.PedidoN}",
                "Tecnocril.WinForms.Reports.ReciboConsumidorFinal.rdlc",
                dataSources))
            {
                frm.ShowDialog(owner);
            }
        }
    }
}
