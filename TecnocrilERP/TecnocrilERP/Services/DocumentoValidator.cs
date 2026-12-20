using System.Linq;

namespace TecnocrilERP.Services
{
    public static class DocumentoValidator
    {
        public static string ApenasDigitos(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return "";
            return new string(valor.Where(char.IsDigit).ToArray());
        }

        public static string FormatarCpf(string valor)
        {
            string d = ApenasDigitos(valor);
            if (d.Length > 11) d = d.Substring(0, 11);
            if (d.Length <= 3) return d;
            if (d.Length <= 6) return $"{d.Substring(0, 3)}.{d.Substring(3)}";
            if (d.Length <= 9) return $"{d.Substring(0, 3)}.{d.Substring(3, 3)}.{d.Substring(6)}";
            return $"{d.Substring(0, 3)}.{d.Substring(3, 3)}.{d.Substring(6, 3)}-{d.Substring(9)}";
        }

        public static string FormatarCnpj(string valor)
        {
            string d = ApenasDigitos(valor);
            if (d.Length > 14) d = d.Substring(0, 14);
            if (d.Length <= 2) return d;
            if (d.Length <= 5) return $"{d.Substring(0, 2)}.{d.Substring(2)}";
            if (d.Length <= 8) return $"{d.Substring(0, 2)}.{d.Substring(2, 3)}.{d.Substring(5)}";
            if (d.Length <= 12) return $"{d.Substring(0, 2)}.{d.Substring(2, 3)}.{d.Substring(5, 3)}/{d.Substring(8)}";
            return $"{d.Substring(0, 2)}.{d.Substring(2, 3)}.{d.Substring(5, 3)}/{d.Substring(8, 4)}-{d.Substring(12)}";
        }

        public static string FormatarCpfOuCnpj(string valor)
        {
            string d = ApenasDigitos(valor);
            if (d.Length <= 11) return FormatarCpf(d);
            return FormatarCnpj(d);
        }

        public static string FormatarCep(string valor)
        {
            string d = ApenasDigitos(valor);
            if (d.Length > 8) d = d.Substring(0, 8);
            if (d.Length <= 5) return d;
            return $"{d.Substring(0, 5)}-{d.Substring(5)}";
        }

        public static bool ValidarCpf(string cpf)
        {
            string d = ApenasDigitos(cpf);
            if (d.Length != 11) return false;
            if (d.Distinct().Count() == 1) return false;

            int soma = 0;
            for (int i = 0; i < 9; i++) soma += (d[i] - '0') * (10 - i);
            int r = 11 - (soma % 11);
            int d1 = r >= 10 ? 0 : r;
            if (d1 != (d[9] - '0')) return false;

            soma = 0;
            for (int i = 0; i < 10; i++) soma += (d[i] - '0') * (11 - i);
            r = 11 - (soma % 11);
            int d2 = r >= 10 ? 0 : r;
            return d2 == (d[10] - '0');
        }

        public static bool ValidarCnpj(string cnpj)
        {
            string d = ApenasDigitos(cnpj);
            if (d.Length != 14) return false;
            if (d.Distinct().Count() == 1) return false;

            int[] p1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] p2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            int soma = 0;
            for (int i = 0; i < 12; i++) soma += (d[i] - '0') * p1[i];
            int r = soma % 11;
            int d1 = r < 2 ? 0 : 11 - r;
            if (d1 != (d[12] - '0')) return false;

            soma = 0;
            for (int i = 0; i < 13; i++) soma += (d[i] - '0') * p2[i];
            r = soma % 11;
            int d2 = r < 11 - 9 ? 0 : 11 - r; // r < 2 ? 0 : 11 - r
            return d2 == (d[13] - '0');
        }

        public static bool ValidarCpfOuCnpj(string doc)
        {
            string d = ApenasDigitos(doc);
            if (d.Length == 0) return true; // opcional
            if (d.Length == 11) return ValidarCpf(d);
            if (d.Length == 14) return ValidarCnpj(d);
            return false;
        }
    }
}
