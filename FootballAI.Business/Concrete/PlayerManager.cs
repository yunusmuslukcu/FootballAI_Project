using FootballAI.Business.Abstract;
using FootballAI.Business.Dtos;
using FootballAI.DataAccess.Abstract;
using FootballAI.DataAccess.Concrete;
using FootballAI.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballAI.Business.Concrete
{
    public class PlayerManager : GenericManager<Player>, IPlayerService
    {
        private readonly IPlayerRepository _playerRepository;
        public PlayerManager(IPlayerRepository playerRepository) : base(playerRepository)
        {
            _playerRepository = playerRepository;
        }
    }
}
