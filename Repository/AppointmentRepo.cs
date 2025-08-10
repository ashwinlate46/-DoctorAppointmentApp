using DoctorAppointApp.Data;
using DoctorAppointApp.Models;

namespace DoctorAppointApp.Repository
{
    public class AppointmentRepo : IAppointmentRepo
    {
        private readonly ApplicationDbContext db;

        public AppointmentRepo(ApplicationDbContext db)
        {
            this.db = db;
        }

        // Add a new appointment
        public int AddAppointment(Appointment appointment)
        {
            int res = 0;
            db.Appointments.Add(appointment);
            return db.SaveChanges();
        }

        // Delete an appointment by its ID
        public int DeleteAppointment(int id)
        {
            var appointment = db.Appointments.FirstOrDefault(a => a.AppointmentId == id);
            if (appointment != null)
            {
                db.Appointments.Remove(appointment);
                return db.SaveChanges();
            }
            return 0;
        }

        // Get all appointments with doctor and patient details
        public IEnumerable<Appointment> GetAllAppointments()
        {
            return db.Appointments.ToList();
        }

        // Get an appointment by its ID
        public Appointment GetAppointmentById(int id)
        {
            return db.Appointments.SingleOrDefault(a => a.AppointmentId == id);
        }

        // Update an existing appointment
        public int UpdateAppointment(Appointment appointment)
        {
            var existingAppointment = db.Appointments.FirstOrDefault(a => a.AppointmentId == appointment.AppointmentId);
            if (existingAppointment != null)
            {
                existingAppointment.PatientName = appointment.PatientName;
                existingAppointment.DoctorId = appointment.DoctorId;
                existingAppointment.Description = appointment.Description;
                existingAppointment.AppointmentDate = appointment.AppointmentDate;
                existingAppointment.StartTime = appointment.StartTime;
                existingAppointment.EndTime = appointment.EndTime;
                existingAppointment.TotalFees = appointment.TotalFees;
                existingAppointment.PaidFees = appointment.PaidFees;

                return db.SaveChanges();
            }
            return 0;  // No changes made if appointment not found
        }
    }
}
