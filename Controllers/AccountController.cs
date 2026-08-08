using Microsoft.AspNetCore.Mvc;
using Check_in_Monitoring_System.Models;
using Check_in_Monitoring_System.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;


namespace Check_in_Monitoring_System.Controllers
{
    public class AccountController : Controller
    {
        private UserRepository repo = new UserRepository();

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            var user = repo.ValidateLogin(username, password);

            if (user != null)
            {
                var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username)
            };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                return RedirectToAction("Index", "Attendee");
            }

            ViewBag.Error = "Invalid login";
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(User user)
        {
            if (ModelState.IsValid)
            {
                if (repo.GetByUsername(user.Username) != null)

                {
                    ViewBag.Error = "Username already exists";
                    return View(user);
                }
                repo.AddUser(user);

                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username)
        };

              
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

             
                var principal = new ClaimsPrincipal(identity);

       
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            
                return RedirectToAction("Index", "Attendee");
            }

            return View(user);
      
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}
