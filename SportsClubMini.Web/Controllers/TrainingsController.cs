using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SportsClubMini.Data.Entities;
using SportsClubMini.Services.Contracts;
using SportsClubMini.Services.DTOs.Trainers;
using SportsClubMini.Web.Models.Trainings;

namespace SportsClubMini.Web.Controllers
{
    public class TrainingsController : Controller
    {
        private readonly ITrainingService _trainingService;
        private readonly ITrainerService _trainerService;

        public TrainingsController(ITrainingService trainingService, ITrainerService trainerService)
        {
            _trainingService = trainingService;
            _trainerService = trainerService;
        }

        public async Task<IActionResult> Index()
        {
            var model = new TrainingsIndexViewModel
            {
                Trainings = await _trainingService.GetAll()
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadTrainers();
            return View(new Training { StartTime = DateTime.Now, DurationMinutes = 60, MaxParticipants = 10 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Required(ErrorMessage = "Въведете заглавие."), MaxLength(150)] string title,
            [Required(ErrorMessage = "Въведете дата и час.")] DateTime? startTime,
            [Range(1, int.MaxValue, ErrorMessage = "Продължителността трябва да е положителна.")] int durationMinutes,
            [Range(1, int.MaxValue, ErrorMessage = "Броят участници трябва да е положителен.")] int maxParticipants,
            Guid trainerId)
        {
            var training = new Training
            {
                Title = title,
                StartTime = startTime ?? default,
                DurationMinutes = durationMinutes,
                MaxParticipants = maxParticipants,
                TrainerId = trainerId
            };

            if (trainerId == Guid.Empty)
            {
                ModelState.AddModelError(nameof(Training.TrainerId), "Изберете треньор.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _trainingService.Create(title, startTime!.Value, durationMinutes, maxParticipants, trainerId);
                    return RedirectToAction(nameof(Index));
                }
                catch (ArgumentException exception) when (exception.ParamName == "trainerId")
                {
                    ModelState.AddModelError(nameof(Training.TrainerId), "Треньорът не съществува. Изберете друг треньор.");
                }
            }

            await LoadTrainers(trainerId);
            return View(training);
        }

        private async Task LoadTrainers(Guid? trainerId = null)
        {
            ViewData["Trainers"] = new SelectList(await _trainerService.GetAll(), nameof(TrainersIndexDto.TrainerId), nameof(TrainersIndexDto.Name), trainerId);
        }
    }
}
