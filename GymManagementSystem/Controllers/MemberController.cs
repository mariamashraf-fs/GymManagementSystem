using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.Services.Contracts;


namespace GymManagementSystem.Controllers
{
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


    }
}
