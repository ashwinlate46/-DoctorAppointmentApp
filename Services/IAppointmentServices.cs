using DoctorAppointApp.Models;

namespace DoctorAppointApp.Services
{
    public interface IAppointmentServices
    {
        IEnumerable<Appointment> GetAllAppointments();
        Appointment GetAppointmentById(int id);
        int AddAppointment(Appointment appointment);
        int UpdateAppointment(Appointment appointment);
        int DeleteAppointment(int id);
    }
}
