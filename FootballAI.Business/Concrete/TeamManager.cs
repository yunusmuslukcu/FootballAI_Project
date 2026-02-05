using FootballAI.Business.Abstract;
using FootballAI.Business.Dtos;
using FootballAI.DataAccess.Abstract;
using FootballAI.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballAI.Business.Concrete
{
    public class TeamManager : GenericManager<Team>, ITeamService
    {

        private readonly ITeamRepository _teamRepository;
        public TeamManager(ITeamRepository teamRepository) : base(teamRepository)
        {
            _teamRepository = teamRepository;
        }
    }  
}
