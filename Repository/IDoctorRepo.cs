using DoctorAppointApp.Models;

namespace DoctorAppointApp.Repository
{
    public interface IDoctorRepo
    {
        IEnumerable<Doctor> GetAllDoctors();
        Doctor GetDoctorById(int id);

        Doctor? GetDoctorByCode(string code);
        int AddDoctor(Doctor doctor);
        int UpdateDoctor(Doctor doctor);

        int DeleteDoctor(int id);
    }
}
