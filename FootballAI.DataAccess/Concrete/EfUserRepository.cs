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
    public class EfUserRepository : GenericRepository<User>, IUserRepository
    {
        private readonly AppDbContext _context;

        public EfUserRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }
        public User GetByEmail(string email)
        {
            return _context.Users.FirstOrDefault(x => x.Email == email);
        }
    }
}
