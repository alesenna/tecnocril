using System;
using System.Text;

namespace Tecnocril.Services.Formatting
{
    public static class ValorExtensoHelper
    {
        private static readonly string[] Unidades =
        {
            "", "um", "dois", "três", "quatro", "cinco", "seis", "sete", "oito", "nove",
            "dez", "onze", "doze", "treze", "quatorze", "quinze", "dezesseis", "dezessete", "dezoito", "dezenove"
        };

        private static readonly string[] Dezenas =
        {
            "", "", "vinte", "trinta", "quarenta", "cinquenta", "sessenta", "setenta", "oitenta", "noventa"
        };

        private static readonly string[] Centenas =
        {
            "", "cento", "duzentos", "trezentos", "quatrocentos", "quinhentos",
            "seiscentos", "setecentos", "oitocentos", "novecentos"
        };

        public static string ParaExtenso(decimal valor)
        {
            if (valor < 0) valor = Math.Abs(valor);
            valor = Math.Round(valor, 2, MidpointRounding.AwayFromZero);

            long inteiro = (long)Math.Truncate(valor);
            int centavos = (int)Math.Round((valor - inteiro) * 100m);

            if (inteiro == 0 && centavos == 0)
                return "zero reais";

            var sb = new StringBuilder();
            if (inteiro > 0)
            {
                sb.Append(EscreverInteiro(inteiro));
                sb.Append(inteiro == 1 ? " real" : " reais");
            }

            if (centavos > 0)
            {
                if (sb.Length > 0) sb.Append(" e ");
                sb.Append(EscreverCentena(centavos));
                sb.Append(centavos == 1 ? " centavo" : " centavos");
            }

            return sb.ToString();
        }

        private static string EscreverInteiro(long numero)
        {
            if (numero == 0) return string.Empty;

            var sb = new StringBuilder();
            long milhoes = numero / 1_000_000;
            long restoMilhoes = numero % 1_000_000;
            long milhares = restoMilhoes / 1_000;
            int unidades = (int)(restoMilhoes % 1_000);

            if (milhoes > 0)
            {
                sb.Append(EscreverCentena((int)milhoes));
                sb.Append(milhoes == 1 ? " milhão" : " milhões");
            }

            if (milhares > 0)
            {
                if (sb.Length > 0) sb.Append(unidades == 0 ? " e " : ", ");
                sb.Append(milhares == 1 ? "mil" : EscreverCentena((int)milhares) + " mil");
            }

            if (unidades > 0)
            {
                if (sb.Length > 0)
                    sb.Append(unidades < 100 || unidades % 100 == 0 ? " e " : ", ");
                sb.Append(EscreverCentena(unidades));
            }

            return sb.ToString();
        }

        private static string EscreverCentena(int n)
        {
            if (n <= 0) return string.Empty;
            if (n == 100) return "cem";

            var sb = new StringBuilder();
            int c = n / 100;
            int resto = n % 100;

            if (c > 0) sb.Append(Centenas[c]);
            if (resto > 0)
            {
                if (sb.Length > 0) sb.Append(" e ");
                if (resto < 20)
                {
                    sb.Append(Unidades[resto]);
                }
                else
                {
                    int d = resto / 10;
                    int u = resto % 10;
                    sb.Append(Dezenas[d]);
                    if (u > 0) sb.Append(" e ").Append(Unidades[u]);
                }
            }
            return sb.ToString();
        }
    }
}
