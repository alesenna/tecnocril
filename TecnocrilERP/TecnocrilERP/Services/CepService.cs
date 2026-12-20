using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using TecnocrilERP.Models;
using TecnocrilERP.Repositories;

namespace TecnocrilERP.Services
{
    public class CepConsultaResult
    {
        public string Cep { get; set; } = "";
        public string Logradouro { get; set; } = "";
        public string Complemento { get; set; } = "";
        public string Bairro { get; set; } = "";
        public string Cidade { get; set; } = "";
        public string Uf { get; set; } = "";
        public string Fonte { get; set; } = "";
    }

    /// <summary>
    /// Servico de busca de CEP via API publica dos Correios (ViaCEP -> fallback BrasilAPI -> fallback base local cad_ceps).
    /// </summary>
    public class CepService
    {
        private static readonly HttpClient Http;
        private readonly CepRepository _localRepo = new CepRepository();

        static CepService()
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            Http = new HttpClient { Timeout = TimeSpan.FromSeconds(8) };
            Http.DefaultRequestHeaders.Add("User-Agent", "TecnocrilERP/1.0");
        }

        public async Task<CepConsultaResult> ConsultarAsync(string cepInput)
        {
            string cep = DocumentoValidator.ApenasDigitos(cepInput);
            if (cep.Length != 8)
                throw new ArgumentException("Informe um CEP válido com 8 dígitos.");

            // 1) ViaCEP (base DNE Correios)
            var res = await ConsultarViaCepAsync(cep);
            if (res != null) return res;

            // 2) BrasilAPI v2 (fallback Correios/ViaCEP/WideNet)
            res = await ConsultarBrasilApiAsync(cep);
            if (res != null) return res;

            // 3) Fallback offline na base local cad_ceps
            try
            {
                CepItem local = _localRepo.BuscarPorCep(cep);
                if (local != null)
                {
                    return new CepConsultaResult
                    {
                        Cep = DocumentoValidator.FormatarCep(local.Cep),
                        Logradouro = local.EnderecoCompleto,
                        Bairro = local.Bairro,
                        Cidade = local.Cidade,
                        Uf = local.Uf,
                        Fonte = "Base Local (Offline)"
                    };
                }
            }
            catch { /* ignora erro local se banco indisponivel */ }

            return null;
        }

        private static async Task<CepConsultaResult> ConsultarViaCepAsync(string cep)
        {
            try
            {
                string json = await Http.GetStringAsync($"https://viacep.com.br/ws/{cep}/json/");
                var js = new JavaScriptSerializer();
                var dict = js.Deserialize<Dictionary<string, object>>(json);
                if (dict == null) return null;
                if (dict.TryGetValue("erro", out object erroObj) && erroObj != null &&
                    (erroObj.Equals(true) || string.Equals(erroObj.ToString(), "true", StringComparison.OrdinalIgnoreCase)))
                    return null;

                return new CepConsultaResult
                {
                    Cep = DocumentoValidator.FormatarCep(GetDictStr(dict, "cep", cep)),
                    Logradouro = GetDictStr(dict, "logradouro"),
                    Complemento = GetDictStr(dict, "complemento"),
                    Bairro = GetDictStr(dict, "bairro"),
                    Cidade = GetDictStr(dict, "localidade"),
                    Uf = GetDictStr(dict, "uf").ToUpperInvariant(),
                    Fonte = "ViaCEP (Correios)"
                };
            }
            catch
            {
                return null;
            }
        }

        private static async Task<CepConsultaResult> ConsultarBrasilApiAsync(string cep)
        {
            try
            {
                string json = await Http.GetStringAsync($"https://brasilapi.com.br/api/cep/v2/{cep}");
                var js = new JavaScriptSerializer();
                var dict = js.Deserialize<Dictionary<string, object>>(json);
                if (dict == null || !dict.ContainsKey("city")) return null;

                return new CepConsultaResult
                {
                    Cep = DocumentoValidator.FormatarCep(GetDictStr(dict, "cep", cep)),
                    Logradouro = GetDictStr(dict, "street"),
                    Bairro = GetDictStr(dict, "neighborhood"),
                    Cidade = GetDictStr(dict, "city"),
                    Uf = GetDictStr(dict, "state").ToUpperInvariant(),
                    Fonte = "BrasilAPI (Correios)"
                };
            }
            catch
            {
                return null;
            }
        }

        private static string GetDictStr(Dictionary<string, object> d, string key, string fallback = "")
        {
            return d.TryGetValue(key, out object v) && v != null ? v.ToString().Trim() : fallback;
        }
    }
}
