using FootballAI.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballAI.DataAccess.Abstract
{
    public interface IUserRepository : IGenericRepository<User>
    {
      
        User GetByEmail(string email);
    }
}
