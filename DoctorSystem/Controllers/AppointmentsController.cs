using DoctorSystem.Data;
using DoctorSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DoctorSystem.Controllers;

[Authorize]
public class AppointmentsController : Controller
{
    private readonly DoctorSystemDbContext _db;

    public AppointmentsController(DoctorSystemDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var appointments = await _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .OrderBy(a => a.AppointmentData)
            .AsNoTracking()
            .ToListAsync();
        return View(appointments);
    }

    public async Task<IActionResult> Create()
    {
        await FillLists();
        return View(new Appointment { AppointmentData = DateTime.Today.AddHours(10), Status = "Scheduled" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Appointment appointment)
    {
        if (!ModelState.IsValid)
        {
            await FillLists();
            return View(appointment);
        }

        _db.Appointments.Add(appointment);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task FillLists()
    {
        ViewBag.Patients = new SelectList(
            await _db.Patients.OrderBy(p => p.FullName).ToListAsync(), "Id", "FullName");
        ViewBag.Doctors = new SelectList(
            await _db.Doctors.Where(d => d.IsActive).OrderBy(d => d.FullName).ToListAsync(), "Id", "FullName");
    }
}
