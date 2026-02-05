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
    public class EfPlayerRepository : GenericRepository<Player>, IPlayerRepository
    {
        public EfPlayerRepository(AppDbContext context) : base(context)
        {
        }
    }
}
