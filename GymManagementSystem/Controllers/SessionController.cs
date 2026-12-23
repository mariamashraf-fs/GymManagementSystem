using GymManagementSystem.Services.Contracts;
using GymManagementSystem.ViewModels.SessionViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
	[Authorize]
	public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }

        [HttpGet]
        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            var vm = await _sessionService.GetCreateViewModelAsync(ct);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                var reload = await _sessionService.GetCreateViewModelAsync(ct);
                model.Trainers = reload.Trainers;
                return View(model);
            }

            var (success, error) = await _sessionService.CreateSessionAsync(model, ct);
            if (!success)
            {
                ModelState.AddModelError("", error ?? "Cannot create session.");
                var reload = await _sessionService.GetCreateViewModelAsync(ct);
                model.Trainers = reload.Trainers;
                return View(model);
            }

            TempData["SuccessMessage"] = "Session Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found or cannot be edited after starting.";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                var reload = await _sessionService.GetCreateViewModelAsync(ct);
                model.Trainers = reload.Trainers;
                return View(model);
            }

            var (success, error) = await _sessionService.UpdateSessionAsync(id, model, ct);
            if (!success)
            {
                ModelState.AddModelError("", error ?? "Session cannot be updated.");
                var reload = await _sessionService.GetCreateViewModelAsync(ct);
                model.Trainers = reload.Trainers;
                return View(model);
            }

            TempData["SuccessMessage"] = "Session Updated Successfully";
            return RedirectToAction(nameof(Index));
        }

		[Authorize(Roles = "SuperAdmin")]
		[HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

		[Authorize(Roles = "SuperAdmin")]
		[HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed([FromRoute] int id, CancellationToken ct = default)
        {
            var result = await _sessionService.DeleteSessionAsync(id, ct);
            if (!result)
                TempData["ErrorMessage"] = "Failed to delete session (ongoing sessions cannot be deleted).";
            else
                TempData["SuccessMessage"] = "Session Deleted Successfully";

            return RedirectToAction(nameof(Index));
        }
    }
}