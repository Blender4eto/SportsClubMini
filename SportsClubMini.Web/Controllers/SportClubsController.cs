using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using SportsClubMini.Data.Entities;
using SportsClubMini.Services.Contracts;
using SportsClubMini.Web.Models.SportClubs;

namespace SportsClubMini.Web.Controllers
{
    public class SportClubsController : Controller
    {
        private readonly ISportClubService _sportClubService;

        public SportClubsController(ISportClubService sportClubService)
        {
            _sportClubService = sportClubService;
        }

        public async Task<IActionResult> Index()
        {
            var model = new SportClubsIndexViewModel
            {
                Clubs = await _sportClubService.GetAll()
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new SportClub());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Required(ErrorMessage = "Въведете име на клуба."), MaxLength(100)] string name,
            [Required(ErrorMessage = "Въведете спорт."), MaxLength(100)] string sport,
            [Required(ErrorMessage = "Въведете населено място."), MaxLength(100)] string city,
            string? address,
            string? description)
        {
            var club = new SportClub
            {
                Name = name,
                City = city,
                Address = address ?? string.Empty,
                Description = description ?? string.Empty
            };

            ViewData["Sport"] = sport;

            if (!ModelState.IsValid)
            {
                return View(club);
            }

            await _sportClubService.Create(name.Trim(), sport.Trim(), city.Trim(), club.Address, club.Description);
            return RedirectToAction(nameof(Index));
        }
    }
}
