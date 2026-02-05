using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballAI.Business.ApiService.ApiModel
{
    public class ApiTeamResult
    {
        public TeamInfo Team { get; set; }

        public LeagueInfo League { get; set; }
    }
    public class TeamInfo
    {
        public int Id { get; set; } 
        public string Name { get; set; }
        public string Logo { get; set; }
    }

  
    public class LeagueInfo
    {
        public int Id { get; set; }
        public string Name { get; set; } 
    }
}
