using FootballAI.Business.Abstract;
using FootballAI.DataAccess.Abstract;
using FootballAI.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballAI.Business.Concrete
{
    public class UserManager : GenericManager<User>, IUserService
    {
        private readonly IUserRepository _userRepository;

        // Constructor'da IUserRepository'yi enjekte ediyoruz
        public UserManager(IUserRepository userRepository) : base(userRepository)
        {
            _userRepository = userRepository;
        }

        public User TGetByEmail(string email)
        {
            // Data Access katmanında yazdığımız özel metodu çağırıyoruz
            return _userRepository.GetByEmail(email);
        }
    }
}
