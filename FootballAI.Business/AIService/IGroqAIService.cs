using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballAI.Business.AIService
{
    public interface IGroqAIService
    {
        /// Oyuncu hakkında yapay zeka destekli analiz getirir.
        /// Gol, asist istatistikleri ve takım bazlı performansı içerir.
        
        Task<string> GetPlayerAnalysisAsync(string playerName, string position, string teamName);

        Task<string> GetTeamAnalysisAsync(string teamName);
    }


}
