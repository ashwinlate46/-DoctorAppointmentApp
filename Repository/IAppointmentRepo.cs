using DoctorAppointApp.Models;

namespace DoctorAppointApp.Repository
{
    public interface IAppointmentRepo
    {
        IEnumerable<Appointment> GetAllAppointments();
        Appointment GetAppointmentById(int id);
        int AddAppointment(Appointment appointment);
        int UpdateAppointment(Appointment appointment);
        int DeleteAppointment(int id);
    }
}
