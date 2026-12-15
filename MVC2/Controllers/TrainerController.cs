using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC2.Services.Interfaces;
using MVC2.ViewModels.MemberViews;
using MVC2.ViewModels.TrainerViews;

namespace MVC2.Controllers
{
    [Authorize(Roles ="SuperAdmin")]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default) {
             var trainers = await _trainerService.GetAllTrainersAsync(ct);
            return View(trainers);
        }

        public async Task<IActionResult> Details(int id , CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "trainer not found";
                return RedirectToAction("Index");
            }
            return View(trainer);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel createTrainer, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(createTrainer);
            var result = await _trainerService.CreateTrainerAsync(createTrainer, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "invalid email/phone");
                return View(createTrainer);
            }
            TempData["SuccessMessage"] = "trainer added successfully";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainersToUpdateAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "member not found";
                return RedirectToAction("Index");
            }
            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id, UpdateTrainerViewModel updateTrainer, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(updateTrainer);
            var result = await _trainerService.UpdateTrainerAsync(id, updateTrainer, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "failed to update trainer ");
                return View(updateTrainer);
            }
            TempData["SuccessMessage"] = "trainer updated successfully";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id,CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerAsync(id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "trainer not found";
                return RedirectToAction("Index");
            }
            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            if(!ModelState.IsValid) return View();
            var result = await _trainerService.DeleteTrainerAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Trainer deleted successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Trainer deletion failed";
            }
            return RedirectToAction("Index");

        }
    }
}
