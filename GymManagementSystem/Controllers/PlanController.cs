using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories;
using GymManagementSystem.RepositoriesContracts;
using GymManagementSystem.Services.Contracts;
using GymManagementSystem.ViewModels.PlansViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
	[Authorize]
	public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }



        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var planViewModel = await _planService.GetAllPlansAsync(ct);

            return View(planViewModel);
        }
        public IActionResult IndexTest()
        {
            return View();

            // return View ("Test");

            // return View ("Test", new Member(){Id =1});

            // return View ( new Member() {Id =1} );
        }

		[Authorize(Roles = "SuperAdmin")]
		[HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var planToUpdate = await _planService.GetPlanToUpdateAsync(id, ct);
            if(planToUpdate is null)
            {
                TempData["ErrorMessage"] = "This plan cannot be updated";
                return RedirectToAction(nameof(Index));
            }
            return View(planToUpdate);


        }

		[Authorize(Roles = "SuperAdmin")]
		[ValidateAntiForgeryToken] //Action Filter

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id, UpdatePlanViewModel Updatedplan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return (View(Updatedplan));
            }
            var result = await _planService.UpdatePlanAsync(id, Updatedplan, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("", "Failed to update plan");
                return View(Updatedplan);
            }


        }

		[Authorize(Roles = "SuperAdmin")]
		[HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.TogglePlanStatusAsync(id, ct);

            if (result)
                TempData["SuccessMessage"] = "Plan activity changed";
            else
                TempData["ErrorMessage"] = "Cannot change status for a plan with active or upcoming memberships";

            return RedirectToAction(nameof(Index));
        }


 

        #region Temp Data

        //Transfer Extra Infromation from Controller to View
        // But if theere is a redirection [ TempData will live] with its value
        // Stored in Cookie / Session

        //Send success message / Error Message

        // TempData[key]=value
        //Redirect To another request

        //Once is read by View : Data erased [key-value]

        //.Peek () read key-value with removing it -
        //Keep key-value is kept to the next request [once happen key-value erased]

        #endregion
    }
}
