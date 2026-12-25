using DoctorSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorSystem.Controllers;

[Authorize]
public class DoctorsController : Controller
{
    private readonly DoctorSystemDbContext _db;

    public DoctorsController(DoctorSystemDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var doctors = await _db.Doctors
            .AsNoTracking()
            .OrderBy(d => d.FullName)
            .ToListAsync();
        return View(doctors);
    }
}
