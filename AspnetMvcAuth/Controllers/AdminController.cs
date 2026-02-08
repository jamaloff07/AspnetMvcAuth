using AspnetMvcAuth.Models.Entities;
using AspnetMvcAuth.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AspnetMvcAuth.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        [HttpGet]
        public IActionResult CreateUser()
        {
            return View(new CreateUserVm());
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserVm vm)
        {
            if (!ModelState.IsValid) return View(vm);

            if (!await _roleManager.RoleExistsAsync(vm.Role))
            {
                ModelState.AddModelError("", "Bu rol mövcud deyil.");
                return View(vm);
            }

            var existsUserName = await _userManager.FindByNameAsync(vm.UserName);
            if (existsUserName != null)
            {
                ModelState.AddModelError("UserName", "Bu UserName artıq var.");
                return View(vm);
            }

            var existsEmail = await _userManager.FindByEmailAsync(vm.Email);
            if (existsEmail != null)
            {
                ModelState.AddModelError("Email", "Bu Email artıq var.");
                return View(vm);
            }

            var user = new ApplicationUser
            {
                UserName = vm.UserName,
                Email = vm.Email,
                Name = vm.Name,
                Surname = vm.Surname,
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(user, vm.Password);
            if (!createResult.Succeeded)
            {
                foreach (var e in createResult.Errors)
                    ModelState.AddModelError("", e.Description);

                return View(vm);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, vm.Role);
            if (!roleResult.Succeeded)
            {
                foreach (var e in roleResult.Errors)
                    ModelState.AddModelError("", e.Description);

                return View(vm);
            }

            TempData["msg"] = "İstifadəçi yaradıldı və rol verildi.";
            return RedirectToAction(nameof(CreateUser));
        }
    }
}
