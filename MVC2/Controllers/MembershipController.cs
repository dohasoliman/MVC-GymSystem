using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC2.Services.Interfaces;
using MVC2.ViewModels.MembershipViews;

namespace MVC2.Controllers
{
    [Authorize]
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }
        [HttpGet]
        public async Task<IActionResult> Index (CancellationToken ct = default)
        {
            var memberships = await  _membershipService.GetAllMembershipsAsync(ct);
            return View(memberships);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            ViewBag.Members = new SelectList(await _membershipService.GetMemberForDropDownAsync(ct),"Id", "Name");
            ViewBag.Plans = new SelectList(await _membershipService.GetPlanForDropDownAsync(ct), "Id", "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMembershipViewModel createMembership, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(createMembership);
            var result = await _membershipService.CreateMembershipAsync(createMembership, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership created successfully";
                return RedirectToAction("Index");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "cant create this membership");
                ViewBag.Members = new SelectList(await _membershipService.GetMemberForDropDownAsync(ct), "Id", "Name");
                ViewBag.Plans = new SelectList(await _membershipService.GetPlanForDropDownAsync(ct), "Id", "Name");
                return View(createMembership);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id,CancellationToken ct = default)
        {
            var result = await _membershipService.CancelMembershipAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership cancelled";
            }
            else
            {
                TempData["ErrorMessage"] = "cant cancel this membership";
            }
            return RedirectToAction("Index");
            
        }
    }
}
