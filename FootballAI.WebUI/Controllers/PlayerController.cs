using FootballAI.Business.Abstract;
using FootballAI.Business.AIService;
using FootballAI.Business.ApiService.ApiAbstract; 
using FootballAI.Business.Dtos;
using FootballAI.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FootballAI.WebUI.Controllers
{

    [Authorize(Roles = "Admin,Scout")] // Login Panelden giriş sağlamadan bu method sayesinde giriş yapılamaz!
    public class PlayerController : Controller
    {
        private readonly IPlayerService _playerService;
        private readonly ITeamService _teamService;
        private readonly IGroqAIService _groqAIService;
        private readonly IFootballApiService _footballApiService;

        public PlayerController(IPlayerService playerService, ITeamService teamService, IGroqAIService groqAIService, IFootballApiService footballApiService)
        {
            _playerService = playerService;
            _teamService = teamService;
            _groqAIService = groqAIService;
            _footballApiService = footballApiService; 
        }

        private List<SelectListItem> GetPositionList()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Text = "Kaleci", Value = "Kaleci" },
                new SelectListItem { Text = "Defans", Value = "Defans" },
                new SelectListItem { Text = "Sağ Bek", Value = "Sağ Bek" },
                new SelectListItem { Text = "Sol Bek", Value = "Sol Bek" },
                new SelectListItem { Text = "Orta Saha", Value = "Orta Saha" },
                new SelectListItem { Text = "On Numara", Value = "On Numara" },
                new SelectListItem { Text = "Sağ Kanat", Value = "Sağ Kanat" },
                new SelectListItem { Text = "Sol Kanat", Value = "Sol Kanat" },
                new SelectListItem { Text = "Forvet", Value = "Forvet" },
            };
        }

        public IActionResult Index(string search, string position)
        {
            var players = _playerService.TGetList(x => x.Team);

            if (!string.IsNullOrEmpty(search))
            {
                players = players.Where(x => x.FullName.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrEmpty(position))
            {
                players = players.Where(x => x.Position == position).ToList();
            }

            var playerDtos = players.Select(x => new PlayerDto
            {
                Id = x.Id,
                FullName = x.FullName,
                Position = x.Position,
                TeamId = x.TeamId,
                TeamName = x.Team?.Name ?? "Takımsız",
                AiDescription = x.AiDescription
            }).ToList();

            return View(playerDtos);
        }

       
        [HttpGet]
        public async Task<IActionResult> SearchPlayersFromApi(string term)
        {
            if (string.IsNullOrEmpty(term) || term.Length < 3)
            {
                return Json(new List<object>());
            }

          
            var results = await _footballApiService.GetPlayersByTeamFromApiAsync(term);

            
            return Json(results.Select(name => new { label = name, value = name }));
        }

        [HttpGet]
        public IActionResult AddPlayer()
        {
            var teams = _teamService.TGetList();
            ViewBag.TeamList = teams.Select(x => new SelectListItem { Text = x.Name, Value = x.Id.ToString() }).ToList();
            ViewBag.PositionList = GetPositionList();
            return View();
        }

        [HttpPost]
        public IActionResult AddPlayer(PlayerDto playerDto)
        {
            var player = new FootballAI.Entity.Player
            {
                FullName = playerDto.FullName,
                Position = playerDto.Position,
                TeamId = playerDto.TeamId,
                AiDescription = null
            };

            _playerService.TAdd(player);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult UpdatePlayer(int id)
        {
            var playerEntity = _playerService.TGetById(id);
            var teams = _teamService.TGetList();
            ViewBag.TeamList = teams.Select(x => new SelectListItem { Text = x.Name, Value = x.Id.ToString() }).ToList();
            ViewBag.PositionList = GetPositionList();

            var playerDto = new PlayerDto
            {
                Id = playerEntity.Id,
                FullName = playerEntity.FullName,
                Position = playerEntity.Position,
                TeamId = playerEntity.TeamId,
                AiDescription = playerEntity.AiDescription
            };

            return View(playerDto);
        }

        [HttpPost]
        public IActionResult UpdatePlayer(PlayerDto playerDto)
        {
            var player = new FootballAI.Entity.Player
            {
                Id = playerDto.Id,
                FullName = playerDto.FullName,
                Position = playerDto.Position,
                TeamId = playerDto.TeamId,
                AiDescription = playerDto.AiDescription
            };

            _playerService.TUpdate(player);
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public IActionResult DeletePlayer(int id)
        {
            var playerValue = _playerService.TGetById(id);
            _playerService.TDelete(playerValue);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> GetAIAnalysisAjax(int id)
        {
            try
            {
                var player = _playerService.TGetList(x => x.Team).FirstOrDefault(x => x.Id == id);

                if (player == null)
                {
                    return Json(new { success = false, message = "Oyuncu bulunamadi!" });
                }

                var teamName = player.Team?.Name ?? "Bilinmiyor";
                var aiAnalysis = await _groqAIService.GetPlayerAnalysisAsync(player.FullName, player.Position, teamName);

                return Json(new
                {
                    success = true,
                    analysis = aiAnalysis,
                    playerName = player.FullName,
                    position = player.Position,
                    teamName = teamName
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"AI analizi sirasinda hata: {ex.Message}" });
            }
        }

        [HttpPost]
        public IActionResult SaveAIAnalysis(int id, string analysis)
        {
            try
            {
                var player = _playerService.TGetById(id);
                if (player == null)
                {
                    return Json(new { success = false, message = "Oyuncu bulunamadi!" });
                }

                player.AiDescription = analysis;
                _playerService.TUpdate(player);

                return Json(new { success = true, message = "Analiz basariyla kaydedildi!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Kaydetme sirasinda hata: {ex.Message}" });
            }
        }
    }
}