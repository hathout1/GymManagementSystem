using GymManagementSystem.Services.Classes;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Membership;
using GymManagementSystem.ViewModels.Session;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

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
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var result = await _sessionService.GetSessionDetailsAsync(id, ct);

            if (result is null)
            {
                TempData["ErrorMessage"] = "Session Not Found!";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }
        public async Task<IActionResult> Create(int? trainerid, CancellationToken ct)
        {
            await PopulateDropDownAsync(ct);
            return View(new CreateSessionViewModel()
            {
                TrainerId = trainerid ?? 0,
                StartDate = DateTime.Now
            });
        }

        private async Task PopulateDropDownAsync(CancellationToken ct)
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForDropDownAsync(ct), "Id", "Name");
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _sessionService.CreateSessionAsync(model, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Session created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Failed to create session!");
            }
            await PopulateDropDownAsync(ct);
            return View(model);
        }
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var result = await _sessionService.GetSessionForUpdateAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Session Can't be Edited!";
                return RedirectToAction(nameof(Index));
            }
            await PopulateDropDownAsync(ct);
            return View(result);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(UpdateSessionViewModel model, CancellationToken ct)
        {
            if(ModelState.IsValid)
            {
                var result = await _sessionService.UpdateSessionAsync(model, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Session updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Failed to update session!");
            }
            await PopulateDropDownAsync(ct);
            return View(model);
        }
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var result = await _sessionService.GetSessionForDeleteAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Session can't be deleted!";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm(int id, CancellationToken ct)
        {
            var result = await _sessionService.DeleteSessionAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Session deleted successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = "This Session can't be deleted!";
            return RedirectToAction(nameof(Index));
        }
    }
}
