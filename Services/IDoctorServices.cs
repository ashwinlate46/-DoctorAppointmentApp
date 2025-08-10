using DoctorAppointApp.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DoctorAppointApp.Services
{
    public interface IDoctorServices
    {
        public IEnumerable<Doctor> GetAllDoctors();
        Doctor? GetDoctorById(int id);

        int AddDoctor(Doctor doctor);
        int UpdateDoctor(Doctor doctor);

        int DeleteDoctor(int id);


    }
}
