using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SportsClubMini.Data.Entities;
using SportsClubMini.Services.Contracts;
using SportsClubMini.Services.DTOs.SportClubs;
using SportsClubMini.Services.DTOs.Sports;
using SportsClubMini.Web.Models.Trainers;

namespace SportsClubMini.Web.Controllers
{
    public class TrainersController : Controller
    {
        private readonly ITrainerService _trainerService;
        private readonly ISportClubService _sportClubService;
        private readonly ISportService _sportService;

        public TrainersController(ITrainerService trainerService, ISportClubService sportClubService, ISportService sportService)
        {
            _trainerService = trainerService;
            _sportClubService = sportClubService;
            _sportService = sportService;
        }

        public async Task<IActionResult> Index()
        {
            var model = new TrainersIndexViewModel
            {
                Trainers = await _trainerService.GetAll()
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadOptions();
            return View(new Trainer());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Required(ErrorMessage = "Въведете име на треньора."), MaxLength(100)] string name,
            [Phone(ErrorMessage = "Въведете валиден телефон.")] string? phone,
            [EmailAddress(ErrorMessage = "Въведете валиден имейл.")] string? email,
            Guid clubId,
            Guid sportId)
        {
            var trainer = new Trainer
            {
                Name = name,
                Phone = phone ?? string.Empty,
                Email = email ?? string.Empty,
                ClubId = clubId,
                SportId = sportId
            };

            if (clubId == Guid.Empty)
            {
                ModelState.AddModelError(nameof(Trainer.ClubId), "Изберете клуб.");
            }

            if (sportId == Guid.Empty)
            {
                ModelState.AddModelError(nameof(Trainer.SportId), "Изберете спорт.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _trainerService.Create(name, trainer.Phone, trainer.Email, clubId, sportId);
                    return RedirectToAction(nameof(Index));
                }
                catch (ArgumentException exception)
                {
                    if (exception.ParamName == "clubId")
                    {
                        ModelState.AddModelError(nameof(Trainer.ClubId), "Клубът не съществува. Изберете друг клуб.");
                    }
                    else if (exception.ParamName == "sportId")
                    {
                        ModelState.AddModelError(nameof(Trainer.SportId), "Избраният спорт не се предлага от клуба.");
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            await LoadOptions(clubId, sportId);
            return View(trainer);
        }

        private async Task LoadOptions(Guid? clubId = null, Guid? sportId = null)
        {
            ViewData["Clubs"] = new SelectList(await _sportClubService.GetAll(), nameof(SportClubsIndexDto.ClubId), nameof(SportClubsIndexDto.Name), clubId);
            ViewData["Sports"] = new SelectList(await _sportService.GetAll(), nameof(SportsIndexDto.SportId), nameof(SportsIndexDto.Name), sportId);
        }
    }
}
