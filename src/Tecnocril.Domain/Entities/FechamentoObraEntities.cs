using System;

namespace Tecnocril.Domain.Entities
{
    public sealed class FechamentoObra
    {
        public int Codigo { get; set; }
        public string Obra { get; set; }
        public string Endereco { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataTermino { get; set; }
        public string Tipo { get; set; } = "CN";       // CN, SN, CSN
        public string Posicao { get; set; } = "ANDAMENTO"; // ANDAMENTO, PARADA, FECHADA
        public bool OrigemArquivo { get; set; }

        // Técnico / Produtividade
        public decimal Previsao { get; set; }          // m² previstos
        public decimal PrevisaoKg { get; set; }        // kg previstos
        public decimal ConsumoMat { get; set; }        // kg líquidos (Entregue - Devolvido)
        public decimal MetragemFinal { get; set; }     // m² medidos
        public decimal Kgrm2 { get; set; }             // ConsumoMat / MetragemFinal
        public decimal TotalHorasHomem { get; set; }   // horas decimais exatas (sem perda de minutos!)
        public decimal Prodm2Hora { get; set; }        // MetragemFinal / TotalHorasHomem
        public decimal Prodm2Dia { get; set; }         // Prodm2Hora * JornadaDia (padrão 9h)

        // Financeiro
        public decimal ValorTotalPrevisto { get; set; }
        public decimal TotalFaturado { get; set; }
        public decimal TotalPago { get; set; }
        public decimal TotalGastoMatPrima { get; set; }
        public decimal SalarioBase { get; set; }
        public decimal SalarioEncargos { get; set; }
        public decimal TotalHorasRS { get; set; }
        public decimal GastosTotais { get; set; }
        public decimal RecebTotais { get; set; }
        public decimal LucroObra { get; set; }

        // Percentuais
        public decimal PorcMedido { get; set; }
        public decimal PorcFaturado { get; set; }
        public decimal PorcPago { get; set; }

        // Campos gerenciais extras calculados em memória (não exigem alterar schema MySQL)
        public decimal TotalEmpreiteiros { get; set; }
        public decimal TotalEntregueKg { get; set; }
        public decimal TotalDevolvidoKg { get; set; }
        public decimal HorasExtras { get; set; }
        public decimal CustoOfMateriasPrimas { get; set; }
        public decimal Kgrm2Previsto => Previsao > 0 ? Math.Round(PrevisaoKg / Previsao, 2) : 0m;
        public decimal DesvioKgrm2 => Kgrm2Previsto > 0 && Kgrm2 > 0 ? Math.Round(Kgrm2 - Kgrm2Previsto, 2) : 0m;
        public decimal SaldoAReceber => Math.Max(0m, TotalFaturado - TotalPago);
        public decimal LucroCompetencia => TotalFaturado - GastosTotais;
        public decimal MargemCaixaPct => RecebTotais > 0 ? Math.Round((LucroObra * 100m) / RecebTotais, 2) : 0m;
        public decimal MargemCompetenciaPct => TotalFaturado > 0 ? Math.Round((LucroCompetencia * 100m) / TotalFaturado, 2) : 0m;
        public string SituacaoResultado
        {
            get
            {
                if (LucroObra > 0) return "LUCRO";
                if (LucroCompetencia > 0 && SaldoAReceber > 0) return "A RECEBER";
                if (GastosTotais == 0 && RecebTotais == 0) return "SEM MOV.";
                return "PREJUÍZO";
            }
        }
    }

    public sealed class FechamentoObraProposta
    {
        public int Codigo { get; set; }
        public int CodFechaObra { get; set; }
        public int CodProp { get; set; }      // FK com_pedidos.codigo
        public string NProposta { get; set; }
        public int? PedidoN { get; set; }
        public string RazaoSocial { get; set; }
        public string ObraPedido { get; set; }
        public string TipoPed { get; set; }   // Código de fornecimento p/ horas
        public DateTime? DataEmiPedido { get; set; }
        public DateTime? DataSaidaPed { get; set; }
        public string Engenheiro { get; set; }
        public string TelEnge { get; set; }
        public decimal ValorBruto { get; set; }
    }

    public sealed class FechamentoHoraFuncRow
    {
        public int CodFunc { get; set; }
        public string NomeFunc { get; set; }
        public string Funcao { get; set; }
        public string CodForne { get; set; }
        public decimal HorasNormais { get; set; }
        public decimal HorasExtras { get; set; }
        public decimal TotalHoras => Math.Round(HorasNormais + HorasExtras, 2);
        public decimal SalHora { get; set; }
        public decimal CustoBase { get; set; }
        public decimal CustoEncargos { get; set; }
        public decimal CustoTotal => Math.Round(CustoBase + CustoEncargos, 2);
    }

    public sealed class FechamentoMaterialCustoRow
    {
        public int? CodMaterial { get; set; }
        public string Material { get; set; }
        public decimal EntregueKg { get; set; }
        public decimal DevolvidoKg { get; set; }
        public decimal ConsumoLiquidoKg => EntregueKg - DevolvidoKg;
        public decimal CustoUnitarioKg { get; set; }
        public decimal CustoTotal => Math.Round(ConsumoLiquidoKg * CustoUnitarioKg, 2);
    }

    public sealed class FechamentoOfMpRow
    {
        public int CodOf { get; set; }
        public DateTime? DataOf { get; set; }
        public string NomeMateriaP { get; set; }
        public string Unidade { get; set; }
        public decimal QuantidadeTotalFab { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal CustoTotal => Math.Round(QuantidadeTotalFab * PrecoUnitario, 2);
    }

    public sealed class FechamentoDreRow
    {
        public string Categoria { get; set; }
        public string Descricao { get; set; }
        public decimal Valor { get; set; }
        public string PercentualTexto { get; set; }
    }

    public sealed class FechamentoFuncionarioAlocacao
    {
        public int Codigo { get; set; }
        public int CodFunc { get; set; }
        public string NomeFunc { get; set; }
        public string Funcao { get; set; }
        public string Atividade { get; set; }
        public int CodFechaObra { get; set; }
        public string NomeObra { get; set; }
        public string PosicaoObra { get; set; }
        public DateTime? DataInicioObra { get; set; }
        public DateTime? DataTerminoObra { get; set; }
        public int? CodProposta { get; set; }
        public DateTime? DataEntrada { get; set; }
        public DateTime? DataSaida { get; set; }
        public string Reserva { get; set; } = "N";
        public string Obs { get; set; }
        public string StatusReserva => string.Equals(Reserva, "S", StringComparison.OrdinalIgnoreCase) ? "RESERVADO" : "DISPONÍVEL";
    }

    public sealed class PlanoFaturamentoItem
    {
        public int CodigoDup { get; set; }
        public int? CodigoPedido { get; set; }
        public string CodPedido2 { get; set; } // No legado liga com FechaObra.Codigo
        public int? CodCliente { get; set; }
        public string RazaoSocial { get; set; }
        public string CodVendedor { get; set; }
        public DateTime? DataEmissaoPed { get; set; }
        public int? Parcelamento { get; set; }
        public DateTime? Vencimento { get; set; }
        public decimal Valor { get; set; }
        public string Obs { get; set; }
        public string DupNumero { get; set; }
        public DateTime? DataPgto { get; set; }
        public string Local { get; set; }
        public string Posicao { get; set; } = "A"; // A=Aberto/Pendente, P=Pago
    }

    public sealed class FechamentoCalculoOpcoes
    {
        public decimal PercentualEncargos { get; set; } = 135m; // Padrão do legado (2.35x = base + 135%), parametrizável!
        public decimal AdicionalHoraExtraPct { get; set; } = 50m;
        public decimal JornadaHorasDia { get; set; } = 9m;      // Padrão legado (9h/dia)
        public bool IncluirEmpreiteiros { get; set; } = true;   // Correção crítica: incluir terceirizados nos gastos!
        public bool IncluirArquivo { get; set; } = true;        // Base unificada BANCOS + Arquivo
        public bool DescontarDevolucoesNoCustoMp { get; set; } = true; // Correção crítica do legado!
    }

    public sealed class FechamentoObraDetalhes
    {
        public FechamentoObra Resumo { get; set; }
        public System.Collections.Generic.List<FechamentoObraProposta> Propostas { get; set; } = new System.Collections.Generic.List<FechamentoObraProposta>();
        public System.Collections.Generic.List<PedidoItem> ItensPrevistos { get; set; } = new System.Collections.Generic.List<PedidoItem>();
        public System.Collections.Generic.List<TransferenciaObra> Transferencias { get; set; } = new System.Collections.Generic.List<TransferenciaObra>();
        public System.Collections.Generic.List<FechamentoMaterialCustoRow> MateriaisCusto { get; set; } = new System.Collections.Generic.List<FechamentoMaterialCustoRow>();
        public System.Collections.Generic.List<FechamentoOfMpRow> OfMateriasPrimas { get; set; } = new System.Collections.Generic.List<FechamentoOfMpRow>();
        public System.Collections.Generic.List<FechamentoHoraFuncRow> HorasPorFuncionario { get; set; } = new System.Collections.Generic.List<FechamentoHoraFuncRow>();
        public System.Collections.Generic.List<Medicao> Medicoes { get; set; } = new System.Collections.Generic.List<Medicao>();
        public System.Collections.Generic.List<MedicaoResumo> MedicoesResumo { get; set; } = new System.Collections.Generic.List<MedicaoResumo>();
        public System.Collections.Generic.List<Faturamento> Faturamentos { get; set; } = new System.Collections.Generic.List<Faturamento>();
        public System.Collections.Generic.List<DuplicataReceber> Duplicatas { get; set; } = new System.Collections.Generic.List<DuplicataReceber>();
        public System.Collections.Generic.List<EmpreiteiroLevantamento> Empreiteiros { get; set; } = new System.Collections.Generic.List<EmpreiteiroLevantamento>();
        public System.Collections.Generic.List<FechamentoFuncionarioAlocacao> FuncionariosAlocados { get; set; } = new System.Collections.Generic.List<FechamentoFuncionarioAlocacao>();
        public System.Collections.Generic.List<PlanoFaturamentoItem> PlanoFaturamento { get; set; } = new System.Collections.Generic.List<PlanoFaturamentoItem>();
        public System.Collections.Generic.List<FechamentoDreRow> Dre { get; set; } = new System.Collections.Generic.List<FechamentoDreRow>();
    }
}
