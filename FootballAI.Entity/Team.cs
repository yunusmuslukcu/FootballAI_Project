using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace FootballAI.Entity
{
    public class Team
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string League { get; set; }

       

        public string? AiDescription { get; set; }
        public ICollection<Player> Players { get; set; }
    }
}
