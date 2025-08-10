using DoctorAppointApp.Data;
using DoctorAppointApp.Models;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointApp.Repository
{
    
    public class DoctorRepo : IDoctorRepo
    {
        private readonly ApplicationDbContext db;
        public DoctorRepo(ApplicationDbContext db)
        {
            this.db = db;
        }
        public int AddDoctor(Doctor doctor)
        {
            db.Doctors.Add(doctor);
            return db.SaveChanges();
        }
        public int DeleteDoctor(int id)
        {
            var doctor = db.Doctors.FirstOrDefault(d => d.DoctorId == id);
            if (doctor != null)
            {
                db.Doctors.Remove(doctor);
                return db.SaveChanges();
            }
            return 0;
        }
        public IEnumerable<Doctor> GetAllDoctors()
        {
            return db.Doctors.ToList();
        }

        public Doctor? GetDoctorByCode(string code)
        {
            return db.Doctors.FirstOrDefault(d => d.Code == code);
        }

        public Doctor GetDoctorById(int id)
        {
            return db.Doctors.FirstOrDefault(d => d.DoctorId == id);
        }
        public int UpdateDoctor(Doctor doctor)
        {
            var existingDoctor = db.Doctors.FirstOrDefault(d => d.DoctorId == doctor.DoctorId);
            if (existingDoctor != null)
            {
                existingDoctor.Name = doctor.Name;
                existingDoctor.FeesPerHour = doctor.FeesPerHour;
                existingDoctor.MobileNumber = doctor.MobileNumber;
                existingDoctor.Experience = doctor.Experience;
                existingDoctor.Speciality = doctor.Speciality;
                existingDoctor.Code = doctor.Code;
                return db.SaveChanges();
            }
            return 0; // No changes made if doctor not found
        }
    }
}
