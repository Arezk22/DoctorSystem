using DoctorSystem.Data;
using DoctorSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorSystem.Controllers;

[Authorize]
public class PatientsController : Controller
{
    private readonly DoctorSystemDbContext _db;

    public PatientsController(DoctorSystemDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var patients = _db.Patients.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
            patients = patients.Where(p => p.FullName.Contains(search));

        ViewData["Search"] = search;
        return View(await patients.OrderBy(p => p.FullName).ToListAsync());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Patient patient)
    {
        if (!ModelState.IsValid)
            return View(patient);

        _db.Patients.Add(patient);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var patient = await _db.Patients.FindAsync(id);
        if (patient == null) return NotFound();
        return View(patient);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Patient patient)
    {
        if (id != patient.Id) return NotFound();
        if (!ModelState.IsValid) return View(patient);

        _db.Patients.Update(patient);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var patient = await _db.Patients.FindAsync(id);
        if (patient == null) return NotFound();
        return View(patient);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var patient = await _db.Patients.FindAsync(id);
        if (patient != null)
        {
            _db.Patients.Remove(patient);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
