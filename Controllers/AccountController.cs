using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GYMSystem.Controllers
{
    public class AccountController : Controller
    {

        #region Login

        [HttpGet, AllowAnonymous]
        public IActionResult Login()
        {
           return View();
        }

        #endregion
    }
}
