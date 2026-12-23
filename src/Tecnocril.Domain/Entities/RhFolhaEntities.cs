using System;

namespace Tecnocril.Domain.Entities
{
    public sealed class PontoApontamento
    {
        public int Cod { get; set; }
        public int? CodFun { get; set; }
        public string Chapa { get; set; } = string.Empty;
        public string NomeFunc { get; set; } = string.Empty;
        public string Setor { get; set; } = string.Empty;
        public string Funcao { get; set; } = string.Empty;
        public DateTime? Dia { get; set; }
        public TimeSpan? HoraInicial { get; set; }
        public TimeSpan? HoraFinal { get; set; }
        public TimeSpan HorasTotal { get; set; }
        public decimal HorasDecimais => Math.Round((decimal)HorasTotal.TotalHours, 2);
        public string HorasTexto => $"{(int)HorasTotal.TotalHours:00}:{HorasTotal.Minutes:00}";
        public string CodAtividade { get; set; } = string.Empty;
        public string CodForne { get; set; } = string.Empty; // Código obra/fornecimento ou "FALTA"
        public string Produtiva { get; set; } = "True";      // Coluna setor no legado ('True'/'False')
        public string Confirmado { get; set; } = "Não Conf."; // 'Confirmado', 'Não Conf.', 'Erro'
        public string He { get; set; } = string.Empty;       // ''=Normal, 'S'=HE, 'F'=Férias
        public bool OrigemArquivo { get; set; }

        public string TipoTexto
        {
            get
            {
                if (string.Equals((CodForne ?? "").Trim(), "FALTA", StringComparison.OrdinalIgnoreCase)) return "FALTA";
                string h = (He ?? "").Trim().ToUpperInvariant();
                if (h == "S") return "HORA EXTRA";
                if (h == "F") return "FÉRIAS";
                return "NORMAL";
            }
        }
    }

    public sealed class PontoResumoFuncRow
    {
        public int CodFun { get; set; }
        public string Chapa { get; set; } = string.Empty;
        public string NomeFunc { get; set; } = string.Empty;
        public string Setor { get; set; } = string.Empty;
        public string Funcao { get; set; } = string.Empty;
        public int QtdeDias { get; set; }
        public decimal HorasNormais { get; set; }
        public decimal HorasExtras { get; set; }
        public decimal HorasFaltas { get; set; }
        public decimal TotalHoras => Math.Round(HorasNormais + HorasExtras, 2);
    }

    public sealed class PontoResumoObraRow
    {
        public string CodForne { get; set; } = string.Empty;
        public string DescricaoObra { get; set; } = string.Empty;
        public int QtdeApontamentos { get; set; }
        public decimal HorasNormais { get; set; }
        public decimal HorasExtras { get; set; }
        public decimal TotalHoras => Math.Round(HorasNormais + HorasExtras, 2);
    }

    public sealed class FornecimentoObraLookup
    {
        public string CodFornecimento { get; set; } = string.Empty;
        public string NProposta { get; set; } = string.Empty;
        public string Obra { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public string Exibicao => string.IsNullOrWhiteSpace(Obra) ? CodFornecimento : $"{CodFornecimento} — {Obra}";
    }

    public sealed class ParametroFolha
    {
        public int Codigo { get; set; }
        public decimal CestaBasica { get; set; } = 150m;
        public decimal SalarioServente { get; set; } = 1412m;
        public decimal SalarioMinimo { get; set; } = 1412m;
        public decimal ContribConfederativa { get; set; } = 0.01m; // fator decimal (ex: 0.01 = 1%)
        public decimal ValeTransporte { get; set; } = 0.06m;       // 6%
        public decimal CafeDaManha { get; set; } = 0.01m;
        public decimal Insalubridade { get; set; } = 0.20m;        // 20%
        public decimal SalarioFamiliaV1 { get; set; } = 1819.26m;
        public decimal SalarioFamiliaV2 { get; set; } = 1819.26m;
        public decimal SalarioFamiliaVpg1 { get; set; } = 62.04m;
        public decimal SalarioFamiliaVpg2 { get; set; } = 62.04m;
        public decimal RegraInssMenor { get; set; } = 1412.00m;
        public decimal RegraInssAcima { get; set; } = 4000.03m;
        public decimal RegraInssV1 { get; set; } = 0.075m;
        public decimal RegraInssV2 { get; set; } = 0.09m;
        public decimal RegraInssV3 { get; set; } = 0.12m;
    }

    public sealed class FolhaPagamentoItem
    {
        public int CodFolha { get; set; }
        public int CodFunc { get; set; }
        public string NomeFunc { get; set; } = string.Empty;
        public string Chapa { get; set; } = string.Empty;
        public string Funcao { get; set; } = string.Empty;
        public string Setor { get; set; } = string.Empty;
        public int Mes { get; set; }
        public int Ano { get; set; }
        public string TipoEnt { get; set; } = "CX"; // CX, ENV, MET

        public decimal HN { get; set; }             // Horas normais trabalhadas/base
        public decimal HR { get; set; }             // Horas reais apontadas no ponto
        public decimal SalarioHora { get; set; }
        public decimal SubtotalSalarioHora { get; set; }
        public decimal Dsr { get; set; }            // Qtde domingos/feriados
        public decimal HorasMes { get; set; }       // Horas previstas do mês
        public decimal FaltaDsr { get; set; }       // Qtde DSRs perdidos por falta
        public decimal Rsr { get; set; }            // Valor R$ DSR
        public decimal Insalubridade { get; set; }
        public decimal ReembolsoFaltas { get; set; }
        public decimal FaltasHora { get; set; }
        public decimal Faltas { get; set; }
        public decimal TotalHe { get; set; }        // Horas extras apontadas
        public decimal ValorHe { get; set; }        // Valor R$ HE
        public decimal TotalBruto { get; set; }

        public decimal Inss { get; set; }
        public decimal AdiantSal { get; set; }
        public decimal ValeTrans { get; set; }
        public decimal CestaBasica { get; set; }
        public decimal CafeManha { get; set; }
        public decimal CreditoMesAnt { get; set; }
        public decimal ContSindical { get; set; }
        public decimal PlanoSindic { get; set; }
        public decimal ContConfede { get; set; }
        public decimal CreditoProxMes { get; set; }
        public decimal TotDesconto { get; set; }

        public int QtdeFilhoSalFam { get; set; }
        public decimal SalFamilia { get; set; }
        public decimal SalarioLiquido { get; set; }
        public decimal Vale { get; set; }
        public decimal Outros { get; set; }
        public decimal Pis { get; set; }
        public decimal TotalAReceber { get; set; }
        public decimal TotalReceberF { get; set; }

        public string FuncFabrica { get; set; } = "N";
        public string ValeTransporteFlag { get; set; } = "N";
        public decimal ValorCestaBasica { get; set; }
        public decimal ValorSalarioMinimo { get; set; }
        public decimal ValorSalarioServente { get; set; }
        public DateTime? DataAdm { get; set; }
        public string Obs { get; set; } = string.Empty;

        public decimal BaseFgts => Math.Max(0m, TotalBruto + ValorHe);
        public decimal DepositoFgts => Math.Round(BaseFgts * 0.08m, 2, MidpointRounding.AwayFromZero);

        public void Recalcular(ParametroFolha p, decimal fatorHoraExtra = 1.5m, bool cobrarContSindical = false)
        {
            p = p ?? new ParametroFolha();
            SubtotalSalarioHora = Math.Round(HN * SalarioHora, 2, MidpointRounding.AwayFromZero);
            decimal dsrLiquido = Math.Max(0m, Dsr - FaltaDsr);
            Rsr = Math.Round(SalarioHora * 7.33333m * dsrLiquido, 2, MidpointRounding.AwayFromZero);
            Insalubridade = string.Equals(FuncFabrica, "S", StringComparison.OrdinalIgnoreCase)
                ? Math.Round(ValorSalarioMinimo * p.Insalubridade, 2, MidpointRounding.AwayFromZero)
                : 0m;
            Faltas = Math.Round(SalarioHora * FaltasHora, 2, MidpointRounding.AwayFromZero);
            ValorHe = Math.Round(SalarioHora * TotalHe * fatorHoraExtra, 2, MidpointRounding.AwayFromZero);

            TotalBruto = Math.Max(0m, Math.Round(SubtotalSalarioHora + Rsr + Insalubridade + ReembolsoFaltas - Faltas, 2));

            decimal baseInss = Math.Max(0m, TotalBruto + ValorHe);
            decimal aliqInss = baseInss <= p.RegraInssMenor ? p.RegraInssV1
                : (baseInss <= p.RegraInssAcima ? p.RegraInssV2 : p.RegraInssV3);
            Inss = Math.Round(baseInss * aliqInss, 2, MidpointRounding.AwayFromZero);

            ValeTrans = string.Equals(ValeTransporteFlag, "S", StringComparison.OrdinalIgnoreCase)
                ? Math.Round(SalarioHora * 220m * p.ValeTransporte, 2, MidpointRounding.AwayFromZero)
                : 0m;
            CestaBasica = Math.Round(ValorCestaBasica * 0.10m, 2, MidpointRounding.AwayFromZero);
            CafeManha = HN > 0 ? Math.Round(ValorSalarioMinimo * p.CafeDaManha, 2, MidpointRounding.AwayFromZero) : 0m;
            ContConfede = Math.Round(ValorSalarioServente * p.ContribConfederativa, 2, MidpointRounding.AwayFromZero);
            // Bug corrigido do legado: contribuição sindical é 1 dia de trabalho (7,33333h), nunca multiplicada por DSR!
            ContSindical = cobrarContSindical ? Math.Round(SalarioHora * 7.33333m, 2, MidpointRounding.AwayFromZero) : 0m;

            SalFamilia = 0m;
            if (QtdeFilhoSalFam > 0)
            {
                if (TotalBruto <= p.SalarioFamiliaV1) SalFamilia = Math.Round(QtdeFilhoSalFam * p.SalarioFamiliaVpg1, 2);
                else if (TotalBruto <= p.SalarioFamiliaV2) SalFamilia = Math.Round(QtdeFilhoSalFam * p.SalarioFamiliaVpg2, 2);
            }

            TotDesconto = Math.Round(
                Inss + AdiantSal + ValeTrans + CestaBasica + CafeManha +
                CreditoProxMes + ContSindical + PlanoSindic + ContConfede, 2);

            // Bug corrigido do legado: Salário-Família é somado corretamente no Salário Líquido!
            SalarioLiquido = Math.Round(TotalBruto + SalFamilia + CreditoMesAnt - TotDesconto, 2);
            TotalAReceber = Math.Round(SalarioLiquido + Vale + Pis, 2);
            TotalReceberF = Math.Round(TotalAReceber + ValorHe + Outros, 2);
        }
    }
}
