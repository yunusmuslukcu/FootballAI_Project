using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballAI.Business.ApiService.ApiModel
{
    public class ApiPlayerResult
    {
        public PlayerInfo Player { get; set; }
    }

    public class PlayerInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Photo { get; set; } 

        public string Position { get; set; }
    }
}
