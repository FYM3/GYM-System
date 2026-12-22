using GYMSystem.Context;
using GYMSystem.Entites;
using GYMSystem.Repositories.Classes;
using GYMSystem.Repositories.Interfaces;
using GYMSystem.Services.Interfaces;
using GYMSystem.ViewModels.Plan;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace GYMSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService planService;

        public PlanController(IPlanService planService)
        {
            this.planService = planService;
        }

        #region Get All Plans
        
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var PlanVM = await planService.GetAllPlansAsync(ct);

            return View(PlanVM);
        }

        #endregion

        #region Edit Plan
        
        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var planViewModel = await planService.GetPlanToUpdateAsync(id, ct);

            if (planViewModel == null)
            {
                // Error Message
                TempData["ErrorMessage"] = "This Plan Cannot be edited.";
                return RedirectToAction("Index");
            }

            return View(planViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int Id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(plan);

            var result = await planService.UpdatePlanAsync(Id, plan, ct);

            if (result == true)
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction("Index");
            }
            else if (result == false)
            {
                TempData["ErrorMessage"] = "This Plan Cannot be edited.";
                ModelState.AddModelError(string.Empty, "An error occurred while updating the plan. Please try again.");
                return RedirectToAction("Index");
            }

            return View(plan);
        }

        #endregion

        #region Toggle Plan Status

        public async Task<IActionResult> ToggleStatus(int Id, CancellationToken ct = default)
        {
            var result = await planService.TogglePlanStatusAsync(Id, ct);

            if (result == true)
                TempData["SuccessMessage"] = "Plan status toggled successfully.";
            else
                TempData["ErrorMessage"] = "This Plan Cannot be toggled.";


            return RedirectToAction("Index");
        }

        #endregion
    }
}
