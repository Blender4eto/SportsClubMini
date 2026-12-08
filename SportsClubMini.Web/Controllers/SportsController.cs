using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SportsClubMini.Services.Contracts;
using SportsClubMini.Services.DTOs.Sports;
using SportsClubMini.Web.Models.Sports;

namespace SportsClubMini.Web.Controllers
{
    public class SportsController : Controller
    {
        private readonly ISportService _service;
        private readonly IMapper _mapper;

        public SportsController(ISportService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new SportsIndexViewModel { Sports = await _service.GetAll() };
            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new SportCreateViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(SportCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (await _service.NameExistsAsync(model.Name))
            {
                ModelState.AddModelError(nameof(model.Name), "Спорт с това име вече съществува.");
                return View(model);
            }

            var dto = _mapper.Map<SportCreateDto>(model);
            try
            {
                await _service.CreateAsync(dto);
            }
            catch (InvalidOperationException exception) when (exception.Message == "Спорт с това име вече съществува.")
            {
                ModelState.AddModelError(nameof(model.Name), exception.Message);
                return View(model);
            }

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

            var model = _mapper.Map<SportEditViewModel>(dto);
            model.SportId = id;
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Guid id, SportEditViewModel model)
        {
            if (id != model.SportId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (await _service.NameExistsAsync(model.Name, id))
            {
                ModelState.AddModelError(nameof(model.Name), "Спорт с това име вече съществува.");
                return View(model);
            }

            var dto = _mapper.Map<SportEditDto>(model);
            if (await _service.UpdateAsync(id, dto))
            {
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Спортът не е намерен или името му вече се използва.");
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

            var model = _mapper.Map<SportEditViewModel>(dto);
            model.SportId = id;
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

            var model = _mapper.Map<SportEditViewModel>(dto);
            model.SportId = id;
            ModelState.AddModelError(string.Empty, "Спортът се използва от клуб или треньор и не може да бъде изтрит.");
            return View("Delete", model);
        }
    }
}
