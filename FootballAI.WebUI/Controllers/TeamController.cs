using FootballAI.Business.Abstract;
using FootballAI.Business.AIService; 
using FootballAI.Business.ApiService.ApiAbstract;
using FootballAI.Business.Dtos;
using FootballAI.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FootballAI.WebUI.Controllers
{
    [Authorize(Roles = "Admin,Scout")] // Login Panelden giriş sağlamadan bu method sayesinde giriş yapılamaz!
    public class TeamController : Controller
    {
        private readonly ITeamService _teamService;
        private readonly IFootballApiService _footballApiService;
        private readonly IGroqAIService _groqAIService; 

        public TeamController(ITeamService teamService, IFootballApiService footballApiService, IGroqAIService groqAIService)
        {
            _teamService = teamService;
            _footballApiService = footballApiService;
            _groqAIService = groqAIService; 
        }

      

        public IActionResult Index(string teamName, string leagueName)
        {
            var teams = _teamService.TGetList();

            //Filtreleme
            if (!string.IsNullOrEmpty(teamName))
            {
                teams = teams.Where(x => x.Name.Contains(teamName, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (!string.IsNullOrEmpty(leagueName))
            {
                teams = teams.Where(x => x.League.Contains(leagueName, StringComparison.OrdinalIgnoreCase)).ToList();
            }

           
            var teamDtos = teams.Select(x => new TeamDto
            {
                Id = x.Id,
                Name = x.Name,
                League = x.League,
                AiDescription = x.AiDescription 
            }).ToList();

            return View(teamDtos);
        }

        [HttpGet] public IActionResult AddTeam() => View();

        [HttpPost]
        public IActionResult AddTeam(TeamDto teamDto)
        {
            var team = new FootballAI.Entity.Team { Name = teamDto.Name, League = teamDto.League };
            _teamService.TAdd(team);
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public IActionResult DeleteTeam(int id)
        {
            var teamValue = _teamService.TGetById(id);
            _teamService.TDelete(teamValue);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult UpdateTeam(int id)
        {
            var teamEntity = _teamService.TGetById(id);
            var teamDto = new TeamDto { Id = teamEntity.Id, Name = teamEntity.Name, League = teamEntity.League };
            return View(teamDto);
        }

        [HttpPost]
        public IActionResult UpdateTeam(TeamDto teamDto)
        {
            var team = new FootballAI.Entity.Team { Id = teamDto.Id, Name = teamDto.Name, League = teamDto.League };
            _teamService.TUpdate(team);
            return RedirectToAction("Index");
        }

        

        [HttpGet]
        public async Task<IActionResult> SearchTeamsFromApi(string term)
        {
            if (string.IsNullOrEmpty(term) || term.Length < 3)
            {
                return Json(new List<object>());
            }

            var results = await _footballApiService.SearchTeamsDetailsFromApiAsync(term);

            var jsonData = results.Select(x => new
            {
                label = x.Team.Name,
                value = x.Team.Name,
                league = x.League?.Name ?? ""
            });

            return Json(jsonData);
        }

        

        [HttpPost]
        public async Task<IActionResult> GetTeamAIAnalysisAjax(int id)
        {
            try
            {
                var team = _teamService.TGetById(id);
                if (team == null)
                {
                    return Json(new { success = false, message = "Takım bulunamadı!" });
                }

                
                var aiAnalysis = await _groqAIService.GetTeamAnalysisAsync(team.Name);

                return Json(new
                {
                    success = true,
                    analysis = aiAnalysis,
                    teamName = team.Name,
                    league = team.League
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"AI analizi sırasında hata: {ex.Message}" });
            }
        }

        [HttpPost]
        public IActionResult SaveTeamAIAnalysis(int id, string analysis)
        {
            try
            {
                var team = _teamService.TGetById(id);
                if (team == null) return Json(new { success = false, message = "Takım bulunamadı!" });

                
                team.AiDescription = analysis;
                _teamService.TUpdate(team);

                return Json(new { success = true, message = "Analiz başarıyla veritabanına kaydedildi!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Kaydetme hatası: {ex.Message}" });
            }
        }
    }
}

