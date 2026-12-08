using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SportsClubMini.Services.Contracts;
using SportsClubMini.Services.DTOs.SportClubs;
using SportsClubMini.Web.Models.SportClubs;
using SportsClubMini.Services.DTOs.Sports;

namespace SportsClubMini.Web.Controllers
{
    public class SportClubsController : Controller
    {
        private readonly ISportClubService _service;
        private readonly IMapper _mapper;
        private readonly ISportService _sportService;

        public SportClubsController(ISportClubService service, IMapper mapper, ISportService sportService)
        {
            _service = service;
            _mapper = mapper;
            _sportService = sportService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new SportClubsIndexViewModel { Clubs = await _service.GetAll() };
            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new SportClubCreateViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(SportClubCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var dto = _mapper.Map<SportClubCreateDto>(model);
            await _service.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto is null)
            {
                return NotFound();
            }

            var model = _mapper.Map<SportClubEditViewModel>(dto);
            model.ClubId = id;
            await LoadSports(model.SportIds);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Guid id, SportClubEditViewModel model)
        {
            if (id != model.ClubId)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                var dto = _mapper.Map<SportClubEditDto>(model);
                if (await _service.UpdateAsync(id, dto))
                {
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, "Проверете избраните спортове. Не може да премахнете спорт, по който клубът има треньор.");
            }

            await LoadSports(model.SportIds);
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

            var model = _mapper.Map<SportClubEditViewModel>(dto);
            model.ClubId = id;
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

            var model = _mapper.Map<SportClubEditViewModel>(dto);
            model.ClubId = id;
            ModelState.AddModelError(string.Empty, "Клубът има треньори и не може да бъде изтрит.");
            return View("Delete", model);
        }

        private async Task LoadSports(List<Guid> sportIds)
        {
            ViewData["Sports"] = new MultiSelectList(await _sportService.GetAll(), nameof(SportsIndexDto.SportId), nameof(SportsIndexDto.Name), sportIds);
        }
    }
}
