using FootballAI.Business.Abstract;
using FootballAI.Business.Dtos;
using FootballAI.Business.Tools;
using FootballAI.Entity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FootballAI.WebUI.Controllers
{
    [AllowAnonymous]  //Register yani kayıt olabilmesi için kullandık!
    public class LoginController : Controller
    {
        private readonly IUserService _userService;

        public LoginController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(UserDto userDto)
        {
            // 1. Önce kullanıcıyı emailine göre Business katmanından çağıralım
            var user = _userService.TGetByEmail(userDto.Email);

            if (user != null)
            {
                bool isPasswordValid = PasswordHasher.VerifyPassword(userDto.Password, user.PasswordHash);
                if (isPasswordValid)
                {
                    // 3. EĞER ŞİFRE DOĞRUYSA: Giriş biletini (Claims) hazırlıyoruz
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.FullName),
                        new Claim(ClaimTypes.Email, user.Email),
                        new Claim(ClaimTypes.Role, user.Role) // Yetki kontrolü için kritik!
                    };

                    var userIdentity = new ClaimsIdentity(claims, "Login");
                    ClaimsPrincipal principal = new ClaimsPrincipal(userIdentity);

                    // 4. Biletini tarayıcıya mühürle (Cookie oluştur)!
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                    return RedirectToAction("Index", "Home"); // Giriş başarılı, Home Yönlendir!
                }
            }

            // Hatalı Giriş Sonucu
            ViewBag.ErrorMessage = "Hatalı email veya şifre!";
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]  
        //Çıkış yaptıktan sonra geri yapılınca sayfa açılmasını önlemek için bellek temizleniyor!
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Login");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(UserDto userDto)
        {
            // 1. Manuel Mapping: DTO'dan Entity'ye aktarırken şifreyi hashleyelim
            var user = new User
            {
                Email = userDto.Email,
                FullName = userDto.FullName,
                Role = "Scout", // Yeni kayıt olanlara varsayılan olarak 'Scout' rolü verelim
                PasswordHash = PasswordHasher.HashPassword(userDto.Password) 
            };

            // 2. Business katmanı üzerinden veritabanına mühürle
            _userService.TAdd(user);

            // 3. Kayıt başarılı, kullanıcıyı login sayfasına yönlendirelim!
            return RedirectToAction("Index","Login");
        }
    }
}