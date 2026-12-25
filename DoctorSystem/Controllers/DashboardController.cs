using DoctorSystem.Data;
using DoctorSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorSystem.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly DoctorSystemDbContext _db;

    public DashboardController(DoctorSystemDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;

        var model = new DashboardViewModel
        {
            DoctorsCount = await _db.Doctors.CountAsync(d => d.IsActive),
            PatientsCount = await _db.Patients.CountAsync(),
            TodayAppointmentsCount = await _db.Appointments.CountAsync(a =>
                a.AppointmentData.Date == today && a.Status == "Scheduled"),
            UpcomingAppointments = await _db.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .Where(a => a.AppointmentData >= today && a.Status == "Scheduled")
                .OrderBy(a => a.AppointmentData)
                .Take(5)
                .AsNoTracking()
                .ToListAsync()
        };

        return View(model);
    }
}
