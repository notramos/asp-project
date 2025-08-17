using Microsoft.AspNetCore.Mvc;
using BukuTamu.Data;
using BukuTamu.Models;

namespace BukuTamu.Controllers
{
    public class BukuTamuController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BukuTamuController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var data = _context.BukuTamus.ToList();
            return View(data);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(BukuTamuEntry model)
        {
            if (ModelState.IsValid)
            {
                _context.BukuTamus.Add(model);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }
    }
}
