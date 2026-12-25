using DoctorSystem.Data;
using DoctorSystem.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<DoctorSystemDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Cookie authentication for the login page.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Create the first admin user and some sample data if the tables are empty.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DoctorSystemDbContext>();

    if (!db.Users.Any())
    {
        var hasher = new PasswordHasher<User>();
        var admin = new User
        {
            FullName = "Admin",
            Email = "admin@clinic.com",
            Role = "Admin",
            IsActive = true
        };
        admin.PasswordHash = hasher.HashPassword(admin, "Admin@123");
        db.Users.Add(admin);
    }

    if (!db.Doctors.Any())
    {
        db.Doctors.AddRange(
            new Doctor { FullName = "Dr. Ahmed Samy", Specailization = "Internal Medicine", Phone = "01001234567", Email = "ahmed.samy@clinic.com", IsActive = true },
            new Doctor { FullName = "Dr. Sara Mahmoud", Specailization = "Pediatrics", Phone = "01112345678", Email = "sara.mahmoud@clinic.com", IsActive = true },
            new Doctor { FullName = "Dr. Karim Adel", Specailization = "Dentistry", Phone = "01223456789", Email = "karim.adel@clinic.com", IsActive = true });
    }

    if (!db.Patients.Any())
    {
        db.Patients.AddRange(
            new Patient { FullName = "Mohamed Ali", Phone = "01098765432", Gender = "Male", DateOfBirth = new DateOnly(1990, 5, 14) },
            new Patient { FullName = "Fatma Hassan", Phone = "01187654321", Gender = "Female", DateOfBirth = new DateOnly(1995, 9, 2) },
            new Patient { FullName = "Omar Khaled", Phone = "01276543210", Gender = "Male", DateOfBirth = new DateOnly(1988, 1, 27) },
            new Patient { FullName = "Nour El Din", Phone = "01565432109", Gender = "Male", DateOfBirth = new DateOnly(2001, 11, 19) });
    }

    db.SaveChanges();

    if (!db.Appointments.Any())
    {
        var today = DateTime.Today;
        db.Appointments.AddRange(
            new Appointment { PatientId = 1, DoctorId = 1, AppointmentData = today.AddHours(10), Status = "Scheduled", Notes = "Follow-up" },
            new Appointment { PatientId = 2, DoctorId = 2, AppointmentData = today.AddHours(12), Status = "Scheduled", Notes = "Vaccination" },
            new Appointment { PatientId = 3, DoctorId = 3, AppointmentData = today.AddHours(14), Status = "Scheduled", Notes = "Tooth filling" },
            new Appointment { PatientId = 4, DoctorId = 1, AppointmentData = today.AddDays(1).AddHours(11), Status = "Scheduled", Notes = "First visit" });
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
