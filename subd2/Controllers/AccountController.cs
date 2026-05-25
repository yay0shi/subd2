using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using subd2.Data;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace subd2.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string login, string password)
        {
            // 1. Хешируем введенный пароль в MD5
            string hash = GetMd5Hash(password);

            // 2. Ищем пользователя в БД с учетом его роли
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Login == login && u.Pass == hash);

            if (user != null)
            {
                // 3. Создаем "удостоверение" пользователя (Claims)
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Login),
                    new Claim("FullName", user.Fio),
                    new Claim(ClaimTypes.Role, user.Role.Code) // admin, manager или employee
                };

                var identity = new ClaimsIdentity(claims, "CookieAuth");
                var principal = new ClaimsPrincipal(identity);

                // 4. Записываем куку сессии
                await HttpContext.SignInAsync("CookieAuth", principal);

                return RedirectToAction("Index", "Home");
            }

            // Если не нашли — выводим ошибку
            ViewBag.Error = "Неверный логин или пароль";
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("CookieAuth");
            return RedirectToAction("Login");
        }

        // Вспомогательный метод для MD5
        private string GetMd5Hash(string input)
        {
            using (var md5 = MD5.Create())
            {
                byte[] data = md5.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(data).Replace("-", "").ToLower();
            }
        }
    }
}