using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC2.Entities;
using MVC2.Services.Classes;
using MVC2.Services.Interfaces;
using MVC2.ViewModels.SessionViews;
using System.Numerics;
using static System.Collections.Specialized.BitVector32;

namespace MVC2.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
           var session = await _sessionService.GetAllSessions(ct);
            return View(session);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id,CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionDetails(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "session not found";
                return RedirectToAction("Index");
            }
            return View(session);
        }


        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainerForDropDownAsync(ct), "Id", "Name");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel createSession, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(createSession);
            var result = await _sessionService.CreateSessionAsync(createSession, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "cannot create this session";
                ViewBag.Trainers = new SelectList(await _sessionService.GetTrainerForDropDownAsync(ct), "Id", "Name");
                return View(createSession);
            }
            TempData["SuccessMessage"] = "session added successfully";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "session cannot be edited";
                return RedirectToAction("Index");
            }
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainerForDropDownAsync(ct),"Id","Name",session.TrainerId);
            return View(session);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id,EditSessionViewModel editSession, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Trainers = new SelectList(await _sessionService.GetTrainerForDropDownAsync(ct), "Id", "Name", editSession.TrainerId);
                return View(editSession);
            }
                
            var result = await _sessionService.UpdateSessionAsync(id, editSession, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "session updated successfully";
                return RedirectToAction("Index");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "failed to edit");
                ViewBag.Trainers = new SelectList(await _sessionService.GetTrainerForDropDownAsync(ct), "Id", "Name", editSession.TrainerId);
                return View(editSession);
            }

        }

        [HttpGet] 
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var sessionViewModel = await _sessionService.GetSessionDetails(id,ct);
            if (sessionViewModel is null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction("Index");
            }
            return View(sessionViewModel);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View();
            var result = await _sessionService.DeleteSessionAsync(id,ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Session deleted successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Session deletion failed";
            }
            return RedirectToAction("Index");
        }
    }
}
