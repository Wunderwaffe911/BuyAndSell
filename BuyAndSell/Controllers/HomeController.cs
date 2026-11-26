using BuyAndSell.Models;
using BuyAndSell.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BuyAndSell.Controllers
{
    public class HomeController : Controller
    {
        private readonly ItemRepository _itemRepo;
        private readonly ContactRepository _contactRepo;

        public HomeController(ItemRepository itemRepo, ContactRepository contactRepo)
        {
            _itemRepo = itemRepo;
            _contactRepo = contactRepo;
        }

        public IActionResult Index()
        {
            var topItems = _itemRepo.GetTop(4);
            return View(topItems);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Guarantees()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Contacts()
        {
            return View(new ContactMessage());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contacts(ContactMessage model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _contactRepo.Create(model);
            TempData["Success"] = "Сообщение успешно отправлено! Мы свяжемся с вами в ближайшее время.";
            return RedirectToAction(nameof(Contacts));
        }

        public IActionResult Error404()
        {
            Response.StatusCode = 404;
            return View();
        }
    }
}