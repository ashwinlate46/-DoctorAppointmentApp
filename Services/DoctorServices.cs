using DoctorAppointApp.Models;
using DoctorAppointApp.Repository;

namespace DoctorAppointApp.Services
{
    public class DoctorServices : IDoctorServices
    {
        private readonly IDoctorRepo repo;

        public DoctorServices(IDoctorRepo repo)
        {
            this.repo = repo;
        }
        public int AddDoctor(Doctor doctor)
        {
            // Uniqueness check
            if (repo.GetDoctorByCode(doctor.Code) != null)
                return -1; // Duplicate code

            return repo.AddDoctor(doctor);
        }

        public int DeleteDoctor(int id)
        {
            return repo.DeleteDoctor(id);
        }

        public IEnumerable<Doctor> GetAllDoctors()
        {
            return repo.GetAllDoctors();
        }

        public Doctor GetDoctorById(int id)
        {
            return repo.GetDoctorById(id);
        }

        public int UpdateDoctor(Doctor doctor)
        {
            // Uniqueness check (ignore current record)
            var existing = repo.GetDoctorByCode(doctor.Code);
            if (existing != null && existing.DoctorId != doctor.DoctorId)
                return -1; // Duplicate code

            return repo.UpdateDoctor(doctor);
        }
    }
}
