using FootballAI.Business.Abstract;
using FootballAI.WebUI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FootballAI.WebUI.Controllers
{

    [Authorize] // Login Panelden giriş sağlamadan bu method sayesinde giriş yapılamaz!
    public class HomeController : Controller
    {
        // Servislerimizi enjekte ediyoruz (Dependency Injection)
     
        private readonly IPlayerService _playerService;
        private readonly ITeamService _teamService;

        public HomeController( IPlayerService playerService, ITeamService teamService)
        {
           
            _playerService = playerService;
            _teamService = teamService;
        }
        public IActionResult Index()
        {
            // Servislerden sayıları çekip ViewModel'e dolduruyoruz
            var model = new DashboardViewModel
            {
                
                TotalPlayerCount = _playerService.TGetList().Count,
                TotalTeamCount = _teamService.TGetList().Count
            };

            return View(model); // Modeli View'a gönderiyoruz
        }
    }
}
