using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Contexts;
using GymManagementSystem.Repositories;
using GymManagementSystem.RepositoriesContracts;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }



        public async Task<IActionResult> Index(CancellationToken ct)
        {
            //IPlanRepository planRepository = planRepository;
            var plans = await _planRepository.GetAllAsync(ct);
            return View(plans);
        }
        public IActionResult IndexTest()
        {
            return View();

            // return View ("Test");

            // return View ("Test", new Member(){Id =1});

            // return View ( new Member() {Id =1} );
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan cannot be updated because either doesnt exist or not active";
                return RedirectToAction(nameof(Index));

            }
            var hasActiveMemberships = await _membershipRepository.AnyAsync(m=>m.PlanId==id && m.EndDate > DateTime.Now, ct);
            if(hasActiveMemberships)
            {
                TempData["ErrorMessage"] = "Plan cannot be updated because it has active memeberships";
                return RedirectToAction(nameof(Index));
            }

            return View(plan);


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
