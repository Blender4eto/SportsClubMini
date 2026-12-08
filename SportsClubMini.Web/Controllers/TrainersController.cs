using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SportsClubMini.Services.Contracts;
using SportsClubMini.Services.DTOs.Trainers;
using SportsClubMini.Web.Models.Trainers;
using SportsClubMini.Services.DTOs.SportClubs;
using SportsClubMini.Services.DTOs.Sports;

namespace SportsClubMini.Web.Controllers
{
    public class TrainersController : Controller
    {
        private readonly ITrainerService _service;
        private readonly IMapper _mapper;
        private readonly ISportService _sportService;
        private readonly ISportClubService _clubService;

        public TrainersController(ITrainerService service, IMapper mapper, ISportService sportService, ISportClubService clubService)
        {
            _service = service;
            _mapper = mapper;
            _sportService = sportService;
            _clubService = clubService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new TrainersIndexViewModel { Trainers = await _service.GetAll() };
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadOptions();
            return View(new TrainerCreateViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(TrainerCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var dto = _mapper.Map<TrainerCreateDto>(model);
                try
                {
                    await _service.CreateAsync(dto);
                    return RedirectToAction(nameof(Index));
                }
                catch (ArgumentException exception) when (exception.ParamName == nameof(model.ClubId) || exception.ParamName == nameof(model.SportId))
                {
                    ModelState.AddModelError(exception.ParamName!, exception.ParamName == nameof(model.ClubId)
                        ? "Изберете съществуващ клуб." : "Избраният спорт не се предлага от клуба.");
                }
            }

            await LoadOptions(model.ClubId, model.SportId);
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

            var model = _mapper.Map<TrainerEditViewModel>(dto);
            model.TrainerId = id;
            await LoadOptions(model.ClubId, model.SportId);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Guid id, TrainerEditViewModel model)
        {
            if (id != model.TrainerId)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                var dto = _mapper.Map<TrainerEditDto>(model);
                if (await _service.UpdateAsync(id, dto))
                {
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, "Проверете дали клубът съществува и предлага избрания спорт.");
            }

            await LoadOptions(model.ClubId, model.SportId);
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

            var model = _mapper.Map<TrainerEditViewModel>(dto);
            model.TrainerId = id;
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

            var model = _mapper.Map<TrainerEditViewModel>(dto);
            model.TrainerId = id;
            ModelState.AddModelError(string.Empty, "Треньорът има тренировки и не може да бъде изтрит.");
            return View("Delete", model);
        }

        private async Task LoadOptions(Guid? clubId = null, Guid? sportId = null)
        {
            ViewData["Clubs"] = new SelectList(await _clubService.GetAll(), nameof(SportClubsIndexDto.ClubId), nameof(SportClubsIndexDto.Name), clubId);
            ViewData["Sports"] = new SelectList(await _sportService.GetAll(), nameof(SportsIndexDto.SportId), nameof(SportsIndexDto.Name), sportId);
        }
    }
}
