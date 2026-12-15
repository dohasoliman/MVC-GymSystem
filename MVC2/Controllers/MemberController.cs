using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC2.Services.Interfaces;
using MVC2.ViewModels.MemberViews;

namespace MVC2.Controllers
{
    [Authorize]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;
        private readonly IAttachmentService _attachmentService;

        public MemberController(IMemberService memberService, IAttachmentService attachmentService)
        {
            _memberService = memberService;
            _attachmentService = attachmentService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await _memberService.GetAllMemebersAsync(ct);
            return View(result);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var member =  await _memberService.GetMemberAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "member not found";
                return RedirectToAction("Index");
            }
            return View(member);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(createMember);
            var result = await _memberService.CreateMemberAsync(createMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "invalid email/phone");
                return View(createMember);
            }
            TempData["SuccessMessage"] = "Member added successfully";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberToUpdateAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "member not found";
                return RedirectToAction("Index");
            }
            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> Edit ([FromRoute]int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(updateMember);
            var result = await _memberService.UpdateMemberAsync(id, updateMember, ct);
            if(!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update");
                return View(updateMember);
            }
            TempData["SuccessMessage"] = "Member Updated successfully";
            return RedirectToAction("Details",new {id = id});
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var memberViewModel = await _memberService.GetMemberAsync(id, ct);
            if(memberViewModel is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction("Index");
            }
            return View(memberViewModel);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View();
            var result = await _memberService.DeleteMemberAsync(id,ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member deleted successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Member deletion failed";
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Picture(int id, CancellationToken ct = default)
        {
            var photo = await _memberService.GetMemberPhotoAsync(id, ct);
            if (string.IsNullOrEmpty(photo)) return NotFound();
            var file = _attachmentService.GetFile(photo, "MembersPictures");
            if (file is null) return NotFound();
            return File(file.Value.Stream, file.Value.ContentType);
        }
    }
}
