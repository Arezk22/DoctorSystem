using DoctorSystem.Models;

namespace DoctorSystem.ViewModels;

public class DashboardViewModel
{
    public int DoctorsCount { get; set; }
    public int PatientsCount { get; set; }
    public int TodayAppointmentsCount { get; set; }
    public List<Appointment> UpcomingAppointments { get; set; } = new();
}
