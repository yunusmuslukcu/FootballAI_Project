using FootballAI.Business.ApiService.ApiModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballAI.Business.ApiService.ApiAbstract
{
    public interface IFootballApiService
    {
        // 1. Takımları tüm detaylarıyla getiren metot!
        Task<List<ApiTeamResult>> SearchTeamsDetailsFromApiAsync(string teamName);

        // 2. Takım ismine göre arama yapan metot!
        Task<List<string>> SearchTeamsFromApiAsync(string teamName);

        // Oyuncu ismine göre dış API'den arama yapar!
        
        Task<List<string>> GetPlayersByTeamFromApiAsync(string playerName);
    }
}