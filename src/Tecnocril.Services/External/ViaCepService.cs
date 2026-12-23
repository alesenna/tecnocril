using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using Tecnocril.Services.Validation;

namespace Tecnocril.Services.External
{
    public sealed class EnderecoCepResult
    {
        public bool Encontrado { get; set; }
        public string Cep { get; set; }
        public string Logradouro { get; set; }
        public string Complemento { get; set; }
        public string Bairro { get; set; }
        public string Localidade { get; set; }
        public string Uf { get; set; }
        public string Fonte { get; set; }
        public string MensagemErro { get; set; }
    }

    /// <summary>
    /// Consulta de enderecos por CEP via API publica ViaCEP (base Correios) com fallback BrasilAPI v2.
    /// Padrao identico ao BoaVista.Services.External.ViaCepService.
    /// </summary>
    public sealed class ViaCepService
    {
        private static readonly HttpClient Http = CriarHttpClient();

        private static HttpClient CriarHttpClient()
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(6) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Tecnocril-Desktop/1.0");
            return client;
        }

        public async Task<EnderecoCepResult> BuscarEnderecoAsync(string cep)
        {
            string digitos = DocumentoValidator.SomenteDigitos(cep);
            if (digitos.Length != 8)
            {
                return new EnderecoCepResult
                {
                    Encontrado = false,
                    MensagemErro = "CEP inválido. Informe os 8 dígitos."
                };
            }

            var via = await ConsultarViaCepAsync(digitos).ConfigureAwait(false);
            if (via != null && via.Encontrado) return via;

            var br = await ConsultarBrasilApiAsync(digitos).ConfigureAwait(false);
            if (br != null && br.Encontrado) return br;

            return via ?? new EnderecoCepResult
            {
                Encontrado = false,
                MensagemErro = "CEP não encontrado na base dos Correios (ViaCEP/BrasilAPI)."
            };
        }

        private static async Task<EnderecoCepResult> ConsultarViaCepAsync(string digitos)
        {
            try
            {
                string url = $"https://viacep.com.br/ws/{digitos}/json/";
                using (var response = await Http.GetAsync(url).ConfigureAwait(false))
                {
                    if (!response.IsSuccessStatusCode)
                        return new EnderecoCepResult { Encontrado = false, MensagemErro = $"ViaCEP retornou HTTP {(int)response.StatusCode}." };

                    string json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    var dto = Deserializar<ViaCepDto>(json);
                    if (dto == null || string.Equals(dto.Erro, "true", StringComparison.OrdinalIgnoreCase))
                        return new EnderecoCepResult { Encontrado = false, MensagemErro = "CEP não encontrado na base dos Correios." };

                    return new EnderecoCepResult
                    {
                        Encontrado = true,
                        Cep = DocumentoValidator.FormatarCep(dto.Cep ?? digitos),
                        Logradouro = dto.Logradouro?.Trim() ?? string.Empty,
                        Complemento = dto.Complemento?.Trim() ?? string.Empty,
                        Bairro = dto.Bairro?.Trim() ?? string.Empty,
                        Localidade = dto.Localidade?.Trim() ?? string.Empty,
                        Uf = dto.Uf?.Trim().ToUpperInvariant() ?? string.Empty,
                        Fonte = "ViaCEP (Correios)"
                    };
                }
            }
            catch (TaskCanceledException)
            {
                return new EnderecoCepResult { Encontrado = false, MensagemErro = "Tempo esgotado ao consultar o CEP." };
            }
            catch (Exception ex)
            {
                return new EnderecoCepResult { Encontrado = false, MensagemErro = $"Falha ao consultar CEP: {ex.Message}" };
            }
        }

        private static async Task<EnderecoCepResult> ConsultarBrasilApiAsync(string digitos)
        {
            try
            {
                string url = $"https://brasilapi.com.br/api/cep/v2/{digitos}";
                using (var response = await Http.GetAsync(url).ConfigureAwait(false))
                {
                    if (!response.IsSuccessStatusCode) return null;
                    string json = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    var dto = Deserializar<BrasilApiDto>(json);
                    if (dto == null || string.IsNullOrWhiteSpace(dto.City)) return null;

                    return new EnderecoCepResult
                    {
                        Encontrado = true,
                        Cep = DocumentoValidator.FormatarCep(dto.Cep ?? digitos),
                        Logradouro = dto.Street?.Trim() ?? string.Empty,
                        Bairro = dto.Neighborhood?.Trim() ?? string.Empty,
                        Localidade = dto.City?.Trim() ?? string.Empty,
                        Uf = dto.State?.Trim().ToUpperInvariant() ?? string.Empty,
                        Fonte = "BrasilAPI (Correios)"
                    };
                }
            }
            catch
            {
                return null;
            }
        }

        private static T Deserializar<T>(string json) where T : class
        {
            if (string.IsNullOrWhiteSpace(json)) return null;
            string normalized = json.Replace("\"erro\": true", "\"erro\": \"true\"")
                                    .Replace("\"erro\":true", "\"erro\": \"true\"")
                                    .Replace("\"erro\": false", "\"erro\": \"false\"")
                                    .Replace("\"erro\":false", "\"erro\": \"false\"");
            using (var ms = new MemoryStream(Encoding.UTF8.GetBytes(normalized)))
            {
                var serializer = new DataContractJsonSerializer(typeof(T));
                return serializer.ReadObject(ms) as T;
            }
        }

        [DataContract]
        private sealed class ViaCepDto
        {
            [DataMember(Name = "cep")] public string Cep { get; set; }
            [DataMember(Name = "logradouro")] public string Logradouro { get; set; }
            [DataMember(Name = "complemento")] public string Complemento { get; set; }
            [DataMember(Name = "bairro")] public string Bairro { get; set; }
            [DataMember(Name = "localidade")] public string Localidade { get; set; }
            [DataMember(Name = "uf")] public string Uf { get; set; }
            [DataMember(Name = "erro")] public string Erro { get; set; }
        }

        [DataContract]
        private sealed class BrasilApiDto
        {
            [DataMember(Name = "cep")] public string Cep { get; set; }
            [DataMember(Name = "street")] public string Street { get; set; }
            [DataMember(Name = "neighborhood")] public string Neighborhood { get; set; }
            [DataMember(Name = "city")] public string City { get; set; }
            [DataMember(Name = "state")] public string State { get; set; }
        }
    }
}
