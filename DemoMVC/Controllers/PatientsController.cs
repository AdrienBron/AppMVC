using DemoMVC.Models.ViewModels;
using DemoMVC.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Controllers
{
    public class PatientsController : Controller
    {
        private readonly IPatientService _patientService;

        public PatientsController(IPatientService patientService)
        {
            _patientService = patientService;
        }

        public async Task<IActionResult> Edit(int id)
        {
            var model = await _patientService.GetEditPatientAsync(id);

            if (model == null)
                return NotFound();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditPatientViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var updated = await _patientService.UpdatePatientAsync(model);

                if (!updated)
                    return NotFound();

                TempData["Success"] = "Patient modifié avec succès.";
                return RedirectToAction("Edit", new { id = model.Id });
            }
            catch (DbUpdateConcurrencyException)
            {
                ModelState.AddModelError(string.Empty,
                    "Conflit de modification : ce patient a été modifié par un autre utilisateur. Recharge la page puis recommence.");
                return View(model);
            }
        }
    }
}