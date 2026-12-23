using System;

namespace Tecnocril.Domain.Entities
{
    /// <summary>
    /// Título / Duplicata de Contas a Pagar (fin_contas_pagar).
    /// </summary>
    public sealed class ContaPagar
    {
        public int CodigoDup { get; set; }
        public int? CodigoPedido { get; set; }
        public string CodPedido2 { get; set; } = string.Empty;
        public int? CodCliente { get; set; }        // No legado armazena o código do Fornecedor
        public string RazaoSocial { get; set; } = string.Empty; // Nome do Fornecedor / Favorecido
        public int? CodVendedor { get; set; }
        public DateTime? DataEmissaoPed { get; set; }
        public decimal? CondPagto { get; set; }
        public int? Parcelamento { get; set; }
        public DateTime? Vencimento { get; set; }
        public decimal Valor { get; set; }
        public string Obs { get; set; } = string.Empty;
        public string DupNumero { get; set; } = string.Empty;
        public DateTime? DataPgto { get; set; }
        public string Local { get; set; } = "Caixa";
        public string Posicao { get; set; } = "A";  // A=Aberto, P=Pago, C=Cancelado
        public string Ultima { get; set; } = string.Empty;
        public decimal Juros { get; set; }
        public decimal Desconto { get; set; }
        public decimal TotalPago { get; set; }
        public decimal FaltaPagar { get; set; }
        public string FormaPgto { get; set; } = "Boleto";

        public string SituacaoTexto
        {
            get
            {
                string p = (Posicao ?? "A").Trim().ToUpperInvariant();
                if (p == "P") return "PAGO";
                if (p == "C" || p == "X") return "CANCELADO";
                if (Vencimento.HasValue && Vencimento.Value.Date < DateTime.Today) return "VENCIDO";
                if (Vencimento.HasValue && Vencimento.Value.Date <= DateTime.Today.AddDays(5)) return "A VENCER (5D)";
                return "ABERTO";
            }
        }

        public int DiasAtraso
        {
            get
            {
                string p = (Posicao ?? "A").Trim().ToUpperInvariant();
                if (p != "A" || !Vencimento.HasValue) return 0;
                int d = (DateTime.Today - Vencimento.Value.Date).Days;
                return d > 0 ? d : 0;
            }
        }
    }

    /// <summary>
    /// Visão enriquecida de Contas a Receber (fin_contas_receber) com diagnóstico de atraso.
    /// </summary>
    public sealed class ContaReceberItem
    {
        public int CodigoDup { get; set; }
        public int? CodigoPedido { get; set; }
        public string CodPedido2 { get; set; } = string.Empty;
        public int? CodCliente { get; set; }
        public string RazaoSocial { get; set; } = string.Empty;
        public string CodVendedor { get; set; } = string.Empty;
        public DateTime? DataEmissaoPed { get; set; }
        public decimal? CondPagto { get; set; }
        public int? Parcelamento { get; set; }
        public DateTime? Vencimento { get; set; }
        public decimal Valor { get; set; }
        public string Obs { get; set; } = string.Empty;
        public string DupNumero { get; set; } = string.Empty;
        public DateTime? DataPgto { get; set; }
        public string Local { get; set; } = "Bradesco";
        public string Posicao { get; set; } = "A"; // A=Aberto, P=Pago, C=Cancelado
        public string Ultima { get; set; } = string.Empty;
        public decimal Juros { get; set; }
        public decimal Desconto { get; set; }
        public decimal TotalPago { get; set; }
        public decimal FaltaPagar { get; set; }
        public bool OrigemArquivo { get; set; }

        public string SituacaoTexto
        {
            get
            {
                string p = (Posicao ?? "A").Trim().ToUpperInvariant();
                if (p == "P") return "PAGO";
                if (p == "C" || p == "X") return "CANCELADO";
                if (Vencimento.HasValue && Vencimento.Value.Date < DateTime.Today) return "VENCIDO";
                if (Vencimento.HasValue && Vencimento.Value.Date <= DateTime.Today.AddDays(5)) return "A VENCER (5D)";
                return "ABERTO";
            }
        }

        public int DiasAtraso
        {
            get
            {
                string p = (Posicao ?? "A").Trim().ToUpperInvariant();
                if (p != "A" || !Vencimento.HasValue) return 0;
                int d = (DateTime.Today - Vencimento.Value.Date).Days;
                return d > 0 ? d : 0;
            }
        }
    }

    public sealed class DespesaFixa
    {
        public int CodDespFixa { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public string Mes { get; set; } = string.Empty; // ex.: "12/2026"
        public decimal Valor { get; set; }
        public string Obs { get; set; } = string.Empty;
        public string Posicao { get; set; } = "A"; // A=Aberto, P=Pago
        public decimal ValorPago { get; set; }
        public decimal Juros { get; set; }
        public decimal Desconto { get; set; }
        public DateTime? Vencimento { get; set; }
        public DateTime? DataPagamento { get; set; }

        public string SituacaoTexto
        {
            get
            {
                if (string.Equals(Posicao, "P", StringComparison.OrdinalIgnoreCase)) return "PAGO";
                if (Vencimento.HasValue && Vencimento.Value.Date < DateTime.Today) return "VENCIDA";
                return "ABERTA";
            }
        }
    }

    public sealed class FluxoCaixaMovimento
    {
        public int CodFluxo { get; set; }
        public DateTime? Data { get; set; }
        public string Periodo { get; set; } = string.Empty; // MM/yyyy
        public string Descricao { get; set; } = string.Empty;
        public string CodFunc { get; set; } = string.Empty; // Usuário / Responsável
        public decimal Entrada { get; set; }
        public decimal Saida { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal SaldoPosterior { get; set; }
        public string Obs { get; set; } = string.Empty;
        public int? CodMesFluxo { get; set; }
        public int? CodControle { get; set; }
        public string TipoControle { get; set; } = "MANUAL"; // MANUAL, DUPREC, DUPPAG, DESPFIX

        public string Natureza => Entrada > 0 && Saida == 0 ? "ENTRADA" : (Saida > 0 && Entrada == 0 ? "SAÍDA" : "AJUSTE");
    }

    public sealed class FluxoCaixaFechamento
    {
        public int CodFechaCaixa { get; set; }
        public DateTime? Data { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal Entradas { get; set; }
        public decimal Saidas { get; set; }
        public decimal SaldoPosterior { get; set; }
        public string Obs { get; set; } = string.Empty;
        public string CodUsuario { get; set; } = string.Empty;
    }

    public sealed class ResumoParceiroFinanceiroRow
    {
        public string NomeParceiro { get; set; } = string.Empty;
        public int QuantidadeTitulos { get; set; }
        public decimal TotalNominal { get; set; }
        public decimal TotalPago { get; set; }
        public decimal TotalVencido { get; set; }
        public decimal TotalAVencer { get; set; }
        public decimal TotalEmAberto => TotalVencido + TotalAVencer;
        public int MaiorAtrasoDias { get; set; }
    }

    public sealed class ProjecaoFluxoRow
    {
        public DateTime Data { get; set; }
        public decimal EntradasPrevistas { get; set; }
        public decimal SaidasPrevistas { get; set; }
        public decimal SaldoDia => EntradasPrevistas - SaidasPrevistas;
        public decimal SaldoAcumulado { get; set; }
        public string Detalhes { get; set; } = string.Empty;
    }

    public sealed class BaixaTituloRequest
    {
        public int CodigoDup { get; set; }
        public DateTime DataPagamento { get; set; } = DateTime.Today;
        public decimal ValorPagoAgora { get; set; }
        public decimal Juros { get; set; }
        public decimal Desconto { get; set; }
        public string Local { get; set; } = string.Empty;
        public string FormaPgto { get; set; } = "Boleto";
        public string Obs { get; set; } = string.Empty;
        public bool QuitarTotalmente { get; set; } = true;
        public bool LancarNoFluxoCaixa { get; set; } = true;
        public string Usuario { get; set; } = string.Empty;
    }
}
