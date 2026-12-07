using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SportsClubMini.Data.Entities;
using SportsClubMini.Services.Contracts;
using SportsClubMini.Web.Models.Sports;

namespace SportsClubMini.Web.Controllers
{
    public class SportsController : Controller
    {
        private readonly ISportService _sportService;

        public SportsController(ISportService sportService)
        {
            _sportService = sportService;
        }

        public async Task<IActionResult> Index()
        {
            var model = new SportsIndexViewModel
            {
                Sports = await _sportService.GetAll()
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Sport());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Required(ErrorMessage = "Въведете име на спорта."), MaxLength(100)] string name,
            string? description)
        {
            var sport = new Sport { Name = name, Description = description ?? string.Empty };

            if (!ModelState.IsValid)
            {
                return View(sport);
            }

            try
            {
                await _sportService.Create(name, sport.Description);
            }
            catch (InvalidOperationException exception) when (exception.Message == "Спорт с това име вече съществува.")
            {
                ModelState.AddModelError(nameof(Sport.Name), "Спорт с това име вече съществува.");
                return View(sport);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
