using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC2.Contexts;
using MVC2.Entities;
using MVC2.Repositories.Interfaces;
using MVC2.Services.Interfaces;
using MVC2.ViewModels.PlanViews;
using System.Numerics;

namespace MVC2.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanService _planService;

        private readonly IMembershipRepository _membershipRepository;

        public PlansController(IPlanService planService)
        {
            _planService = planService;
        }
        [Authorize]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var planViewModels = await _planService.GetAllPlansAsync(ct);
            return View(planViewModels);
        }

        [Authorize(Roles ="SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var planViewModel = await _planService.GetPlanByToUpdateAsync(id, ct);
            if(planViewModel is null)
            {
                TempData["ErrorMessage"] = " this plan cannot be updated";
                return RedirectToAction("Index");
            }
            return View(planViewModel);
        }


        [ValidateAntiForgeryToken]
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Edit(int id,EditPlanViewModel plan,CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(plan);
            }
            var result = await _planService.UpdatPlanAsync(id, plan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully";
                return RedirectToAction("Index");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "failed to edit");
                return View(plan);
            }
            
        }

        
        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Status Changed";
            }
            else
            {
                TempData["ErrorMessage"] = "Plan Status cannot be Changed";

            }
            return RedirectToAction("Index");
        }
    }
}
