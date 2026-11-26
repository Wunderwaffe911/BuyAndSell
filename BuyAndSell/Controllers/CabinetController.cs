using System.Security.Claims;
using BuyAndSell.Helpers;
using BuyAndSell.Models;
using BuyAndSell.Repositories;
using BuyAndSell.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BuyAndSell.Controllers
{
    [Authorize]
    public class CabinetController : Controller
    {
        private readonly ItemRepository _itemRepo;
        private readonly UserRepository _userRepo;

        public CabinetController(ItemRepository itemRepo, UserRepository userRepo)
        {
            _itemRepo = itemRepo;
            _userRepo = userRepo;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public IActionResult Index()
        {
            var model = new CabinetIndexViewModel
            {
                UserName = User.Identity?.Name ?? "Пользователь",
                Role = User.FindFirstValue(ClaimTypes.Role) ?? "User",
                ItemsCount = _itemRepo.CountByUserId(CurrentUserId)
            };
            return View(model);
        }

        public IActionResult MyItems()
        {
            var items = _itemRepo.GetByUserId(CurrentUserId);
            return View(items);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Item());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Item model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.UserId = CurrentUserId;
            _itemRepo.Create(model);
            TempData["Success"] = "Товар успешно добавлен в каталог!";
            return RedirectToAction(nameof(MyItems));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = _itemRepo.GetByIdAndUserId(id, CurrentUserId);
            if (item == null)
            {
                return NotFound();
            }
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Item model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existing = _itemRepo.GetByIdAndUserId(model.Id, CurrentUserId);
            if (existing == null)
            {
                return NotFound();
            }

            _itemRepo.Update(model, CurrentUserId);
            TempData["Success"] = "Товар обновлён!";
            return RedirectToAction(nameof(MyItems));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _itemRepo.Delete(id, CurrentUserId);
            TempData["Success"] = "Товар удалён.";
            return RedirectToAction(nameof(MyItems));
        }

        [HttpGet]
        public IActionResult Profile()
        {
            var user = _userRepo.GetById(CurrentUserId);
            if (user == null)
            {
                return NotFound();
            }

            var model = new ProfileViewModel
            {
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                CreatedAt = user.CreatedAt
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            var user = _userRepo.GetById(CurrentUserId);
            if (user == null)
            {
                return NotFound();
            }

            model.Role = user.Role;
            model.CreatedAt = user.CreatedAt;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (_userRepo.EmailExists(model.Email, CurrentUserId))
            {
                ModelState.AddModelError("Email", "Этот email уже занят другим пользователем");
                return View(model);
            }

            _userRepo.UpdateProfile(CurrentUserId, model.Name, model.Email);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, model.Name),
                new Claim(ClaimTypes.Email, model.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            TempData["Success"] = "Профиль обновлён!";
            return RedirectToAction(nameof(Profile));
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = _userRepo.GetById(CurrentUserId);
            if (user == null)
            {
                return NotFound();
            }

            if (!PasswordHelper.VerifyPassword(model.OldPassword, user.PasswordHash))
            {
                ModelState.AddModelError("OldPassword", "Неверный текущий пароль");
                return View(model);
            }

            var newHash = PasswordHelper.HashPassword(model.NewPassword);
            _userRepo.UpdatePassword(CurrentUserId, newHash);

            TempData["Success"] = "Пароль успешно изменён!";
            return RedirectToAction(nameof(ChangePassword));
        }
    }
}