using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SportsClubMini.Services.Contracts;
using SportsClubMini.Services.DTOs.Trainings;
using SportsClubMini.Web.Models.Trainings;
using SportsClubMini.Services.DTOs.Trainers;

namespace SportsClubMini.Web.Controllers
{
    public class TrainingsController : Controller
    {
        private readonly ITrainingService _service;
        private readonly IMapper _mapper;
        private readonly ITrainerService _trainerService;

        public TrainingsController(ITrainingService service, IMapper mapper, ITrainerService trainerService)
        {
            _service = service;
            _mapper = mapper;
            _trainerService = trainerService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new TrainingsIndexViewModel { Trainings = await _service.GetAll() };
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadTrainers();
            return View(new TrainingCreateViewModel { StartTime = DateTime.Now, DurationMinutes = 60, MaxParticipants = 10 });
        }

        [HttpPost]
        public async Task<IActionResult> Create(TrainingCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var dto = _mapper.Map<TrainingCreateDto>(model);
                try
                {
                    await _service.CreateAsync(dto);
                    return RedirectToAction(nameof(Index));
                }
                catch (ArgumentException exception) when (exception.ParamName == nameof(model.TrainerId))
                {
                    ModelState.AddModelError(nameof(model.TrainerId), "Изберете съществуващ треньор.");
                }
            }

            await LoadTrainers(model.TrainerId);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto is null)
            {
                return NotFound();
            }

            var model = _mapper.Map<TrainingEditViewModel>(dto);
            model.TrainingId = id;
            await LoadTrainers(model.TrainerId);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Guid id, TrainingEditViewModel model)
        {
            if (id != model.TrainingId)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                var dto = _mapper.Map<TrainingEditDto>(model);
                if (await _service.UpdateAsync(id, dto))
                {
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, "Тренировката или избраният треньор вече не съществува.");
            }

            await LoadTrainers(model.TrainerId);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto is null)
            {
                return NotFound();
            }

            var model = _mapper.Map<TrainingEditViewModel>(dto);
            model.TrainingId = id;
            return View(model);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto is null)
            {
                return NotFound();
            }

            if (await _service.DeleteAsync(id))
            {
                return RedirectToAction(nameof(Index));
            }

            var model = _mapper.Map<TrainingEditViewModel>(dto);
            model.TrainingId = id;
            ModelState.AddModelError(string.Empty, "Тренировката вече не съществува и не може да бъде изтрита.");
            return View("Delete", model);
        }

        private async Task LoadTrainers(Guid? trainerId = null)
        {
            ViewData["Trainers"] = new SelectList(await _trainerService.GetAll(), nameof(TrainersIndexDto.TrainerId), nameof(TrainersIndexDto.Name), trainerId);
        }
    }
}
