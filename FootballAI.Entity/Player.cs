using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballAI.Entity
{
    public class Player
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }

        public string? AiDescription { get; set; } 

        
        public int TeamId { get; set; }
        public Team Team { get; set; }
    }
}
