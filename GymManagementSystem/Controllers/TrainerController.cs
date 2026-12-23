using GymManagementSystem.Services;
using GymManagementSystem.Services.Contracts;
using GymManagementSystem.ViewModels.TrainerViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Authorize]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }


        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct=default)
        {
           var trainersVM = await _trainerService.GetAllTrainers(ct);
            return View(trainersVM);
        }


        [HttpGet]
        public async Task<IActionResult> Details([FromRoute]int id,CancellationToken ct = default)
        {
          var trainerVM = await _trainerService.GetMemberAsync<TrainerDetailsViewModel>(trainer => trainer.Id == id);

            if(trainerVM is null)
            {
                TempData["ErrorMessage"] = "Trainer not exists";
                return RedirectToAction(nameof(Index));
            }

            return View(trainerVM);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel trainerVM,CancellationToken ct = default)
        {
            // Model Validation
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "Faild Create Trainer");
                return View(trainerVM);
            }

           var isCreated = await _trainerService.CreateTrainerAsync(trainerVM, ct);

            if (!isCreated)
            {
                ModelState.AddModelError("", "Faild Create Trainer");
                return View(trainerVM);
            }

            TempData["SuccessMessage"] = "Trainer Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct = default)
        {
            var trainerToUpdate = await _trainerService.GetMemberAsync<TrainerEditViewModel>(trainer=>trainer.Id==id, ct);

            if(trainerToUpdate is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }

            return View(trainerToUpdate);
        }


        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id,TrainerEditViewModel updatedTrainer,CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "Faild to update Trainer");
                return View(updatedTrainer);
            }

          var isUpdated =  await _trainerService.UpdateTrainerAsync(id, updatedTrainer, ct);

            if (!isUpdated)
            {
                ModelState.AddModelError("", "Faild to update Trainer");
                return View(updatedTrainer);
            }

            TempData["SuccessMessage"] = "Trainer is updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int id,CancellationToken ct)
        {
            var trainerToDelete = await _trainerService.GetMemberAsync<TrainerViewModel>(trainer => trainer.Id == id, ct);
            
            if(trainerToDelete is null)
            {
                TempData["ErrorMessage"] = "Trainer not found";
                return RedirectToAction(nameof(Index));
            }

            return View(trainerToDelete);
        }


        [Authorize(Roles = "SuperAdmin")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm([FromRoute] int id,CancellationToken ct=default)
        {
            var isDeleted = await _trainerService.DeleteTrainerAsycn(id, ct);

            if (!isDeleted)
                TempData["ErrorMessage"] = "Faild to delete trainer";
            else
                TempData["SuccessMessage"] = "Trainer is deleted successfully";

            return RedirectToAction(nameof(Index));
        }
    }
}
