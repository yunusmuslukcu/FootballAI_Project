using FootballAI.DataAccess.Abstract;
using FootballAI.DataAccess.Repository;
using FootballAI.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballAI.DataAccess.Concrete
{
    public class EfTeamRepository : GenericRepository<Team>, ITeamRepository
    {
        public EfTeamRepository(AppDbContext context) : base(context)
        {
        }
    }
}
