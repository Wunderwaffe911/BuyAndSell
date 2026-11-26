using BuyAndSell.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BuyAndSell.Controllers
{
    public class ItemsController : Controller
    {
        private readonly ItemRepository _itemRepo;

        public ItemsController(ItemRepository itemRepo)
        {
            _itemRepo = itemRepo;
        }

        public IActionResult Index(string? category)
        {
            ViewBag.CurrentCategory = category;
            var items = _itemRepo.GetAll(category);
            return View(items);
        }

        public IActionResult Details(int id)
        {
            var item = _itemRepo.GetById(id);
            if (item == null)
            {
                return NotFound();
            }
            return View(item);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteByAdmin(int id)
        {
            _itemRepo.DeleteByAdmin(id);
            TempData["Success"] = "Товар удалён администратором.";
            return RedirectToAction(nameof(Index));
        }
    }
}