using FootballAI.Business.ApiService.ApiAbstract;
using FootballAI.Business.ApiService.ApiModel;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace FootballAI.Business.ApiService.ApiConcrete
{
    public class FootballApiManager : IFootballApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _apiHost;

        public FootballApiManager(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["ApiFootball:ApiKey"];
            _apiHost = configuration["ApiFootball:ApiHost"];

            // API Güvenlik Anahtarları
            _httpClient.DefaultRequestHeaders.Add("x-rapidapi-key", _apiKey);
            _httpClient.DefaultRequestHeaders.Add("x-rapidapi-host", _apiHost);

            
        }

        public async Task<List<ApiTeamResult>> SearchTeamsDetailsFromApiAsync(string teamName)
        {
            var requestUrl = $"teams?search={teamName}";
            try
            {
                var response = await _httpClient.GetFromJsonAsync<ApiRootResponse<ApiTeamResult>>(requestUrl);
                return response?.Response ?? new List<ApiTeamResult>();
            }
            catch (Exception)
            {
                return new List<ApiTeamResult>();
            }
        }

        public async Task<List<string>> SearchTeamsFromApiAsync(string teamName)
        {
            var details = await SearchTeamsDetailsFromApiAsync(teamName);
            return details.Select(x => x.Team.Name).ToList();
        }

       

        public async Task<List<string>> GetPlayersByTeamFromApiAsync(string playerName)
        {
         
            var requestUrl = $"players?name={playerName.Trim()}";

            try
            {
                var response = await _httpClient.GetFromJsonAsync<ApiRootResponse<ApiPlayerResult>>(requestUrl);

                if (response != null && response.Response != null && response.Response.Any())
                {
                    return response.Response
                        .Where(x => x.Player != null && !string.IsNullOrEmpty(x.Player.Name))
                        .Select(x => x.Player.Name)
                        .ToList();
                }

            
                var backupUrl = $"players?search={playerName.Trim()}";
                var backupResponse = await _httpClient.GetFromJsonAsync<ApiRootResponse<ApiPlayerResult>>(backupUrl);

                return backupResponse?.Response?
                    .Where(x => x.Player != null)
                        .Select(x => x.Player.Name)
                        .ToList() ?? new List<string>();
            }
            catch (Exception)
            {
                return new List<string>();
            }
        }
    }
}