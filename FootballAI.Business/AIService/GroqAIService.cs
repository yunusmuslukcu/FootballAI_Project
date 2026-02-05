using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace FootballAI.Business.AIService
{
    public class GroqAIService : IGroqAIService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _model;
        private const string GROQ_API_URL = "https://api.groq.com/openai/v1/chat/completions";

        public GroqAIService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["GroqAI:ApiKey"] ?? throw new ArgumentNullException("GroqAI:ApiKey is not configured");
            _model = configuration["GroqAI:Model"] ?? "llama-3.3-70b-versatile";
            
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
        }

        public async Task<string> GetPlayerAnalysisAsync(string playerName, string position, string teamName)
        {
            try
            {
                var prompt = $@"Sen bir futbol uzmanısın. Aşağıdaki oyuncu hakkında kısa ve öz bir analiz yap.

                Oyuncu: {playerName}
                Mevki: {position}
                Mevcut Takım: {teamName}

                Lütfen şu bilgileri içeren KISA bir analiz yaz (en fazla 3-4 cümle):
                1. Oyuncunun kariyeri boyunca attığı toplam gol ve asist sayısı (tahmini)
                2. Oynadığı önemli takımlarda yaptığı gol/asist istatistikleri (takım bazlı bölünmüş şekilde)
                3. Oyun stili ve güçlü yönleri
                4. Oyuncunun şuan oynadığı takımdaki durumdanda bahset!

                Eğer bu oyuncu gerçek bir futbolcu değilse veya tanımıyorsan, genel bir forvet/orta saha/defans oyuncusu profili çiz.

                SADECE Türkçe cevap ver. Kısa ve öz ol.";

                var requestBody = new
                {
                    model = _model,
                    messages = new[]
                    {
                        new { role = "user", content = prompt }
                    },
                    max_tokens = 500,
                    temperature = 0.7
                };

                var jsonContent = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(GROQ_API_URL, content);
                var responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return $"AI analizi alınamadı: {response.StatusCode}";
                }

                var jsonResponse = JObject.Parse(responseString);
                var aiMessage = jsonResponse["choices"]?[0]?["message"]?["content"]?.ToString();

                return aiMessage ?? "Analiz sonucu boş döndü.";
            }
            catch (Exception ex)
            {
                return $"AI analizi sırasında hata: {ex.Message}";
            }
        }

        public async Task<string> GetTeamAnalysisAsync(string teamName)
        {
            try
            {
                // Takım için özel teknik direktör promptu
                var prompt = $@"Sen dünya çapında tanınan, futbol taktikleri konusunda uzman bir teknik direktörsün. 
                Lütfen şu takım hakkında profesyonel, kısa ve öz bir analiz yap:

                Takım: {teamName}

                Analiz şunları içermelidir (en fazla 4-5 cümle):
                1. Takımın oyun felsefesi ve karakteristik taktiksel yapısı.
                2. Kulübün tarihindeki en ikonik başarıları.
                3. Mevcut lig durumu ve taraftar atmosferi.

                SADECE Türkçe cevap ver. Profesyonel bir teknik direktör üslubu kullan. Kısa ve vurucu ol.";

                var requestBody = new
                {
                    model = _model,
                    messages = new[]
                    {
                new { role = "user", content = prompt }
            },
                    max_tokens = 500,
                    temperature = 0.7
                };

                var jsonContent = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(GROQ_API_URL, content);
                var responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return $"AI takım analizi alınamadı: {response.StatusCode}";
                }

                var jsonResponse = JObject.Parse(responseString);
                var aiMessage = jsonResponse["choices"]?[0]?["message"]?["content"]?.ToString();

                return aiMessage ?? "Takım analiz sonucu boş döndü.";
            }
            catch (Exception ex)
            {
                return $"AI takım analizi sırasında hata: {ex.Message}";
            }
        }
    }
}
