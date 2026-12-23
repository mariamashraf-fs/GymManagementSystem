using GymManagementSystem.Services.Contracts;
using GymManagementSystem.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;


namespace GymManagementSystem.Controllers
{
    [Authorize]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var members = await _memberService.GetAllMembersAsync(ct);
            return View(members);
        }

        public async Task<IActionResult> Details([FromRoute]int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberDetailsWithPlan(id, ct);
            if (member == null)
            {
                TempData["ErrorMessage"] = $"Member not found.";
                return RedirectToAction(nameof(Index));

            }
            return View(member);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model , CancellationToken ct = default)
        {

            if(!ModelState.IsValid)
                return View(model);

            var result = await _memberService.CreateMemberAsync(model, ct);

           if (!result)
            {

                ModelState.AddModelError("", "Failed to create member.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member created successfully.";
            return RedirectToAction(nameof(Index));

        }

        [HttpGet]

        public async Task<IActionResult> Edit([FromRoute]int id , CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberToUpdate(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = $"Member not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(member);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id , UpdateMemberViewModel model, CancellationToken ct = default)
        {

            if(!ModelState.IsValid)
                return View(model);
            var result = await _memberService.UpdateMemberAsync(id, model, ct);
            if (!result)
            {
                ModelState.AddModelError("","Member cannot be edited.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute]int id, CancellationToken ct = default)
        {
            var member = await _memberService.GetMemberDetailsWithPlan(id,ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed([FromRoute]int id, CancellationToken ct = default)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);
            if(!result)
            
                TempData["ErrorMessage"] = "Failed to delete member.";
            
            else
                TempData["SuccessMessage"] = "Member deleted successfully.";

            return RedirectToAction(nameof(Index));

        }


    }
}
