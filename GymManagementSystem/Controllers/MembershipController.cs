using GymManagementSystem.Services.Contracts;
using GymManagementSystem.ViewModels.MembershipViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Controllers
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
        public async Task<IActionResult> Index()
        {
            var members = await  _membershipService.GetAllMembershipsAsync();
            return View(members);

        }

        [HttpGet]
        public async Task<IActionResult> Create(int?memberId,CancellationToken ct)
        {
            await PopulateDropDownAsync(ct);
            return View(new CreateMembershipViewModel { MemberId = memberId ?? 0, StartDate = DateTime.Now });
        }

        private async Task PopulateDropDownAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _membershipService.GetAllPlanForDropDownAsync(ct), "Id", "Name");
            ViewBag.Members = new SelectList(await _membershipService.GetAllMemberForDropDownAsync(ct), "Id", "Name");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDownAsync(ct);
                return View(model);

            }
            var result = await _membershipService.CreateMembershipAsync(model, ct);

            if (!result)
            {
                ModelState.AddModelError(key: "", errorMessage: "Membership Cannot be created");
                await PopulateDropDownAsync(ct);
                return View(model);

            }

            TempData["SuccessMessage"] = "Membership created successfully";

            return RedirectToAction(nameof(Index));
        }

		[Authorize(Roles = "SuperAdmin")]
		[HttpPost]
        public async Task<IActionResult> Cancel(int id , CancellationToken ct)
        {
            var result = await _membershipService.CancelMembershipAsync(id, ct);
            if (!result)
                TempData["ErrorMessage"] = "Membership cannot be canceled.";
            else
                TempData["SuccessMessage"] = "Membership canceled successfully.";

            return RedirectToAction(nameof(Index));


        }

		[Authorize(Roles = "SuperAdmin")]
		[HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var membership = await _membershipService.GetMembershipByIdAsync(id);
            if (membership is null) return NotFound();
            return View(membership);
        }

		[Authorize(Roles = "SuperAdmin")]
		[HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _membershipService.CancelMembershipAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
