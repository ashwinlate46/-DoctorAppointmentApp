using DoctorAppointApp.Models;
using DoctorAppointApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace DoctorAppointApp.Controllers
{
    public class DoctorController : Controller
    {
        private readonly IDoctorServices services;

        public DoctorController(IDoctorServices services)
        {
            this.services = services;
        }

        // GET: DoctorController
        [HttpGet]
        [Route("Doctor")]
        [Route("Doctor/Doctor")]
        [Route("Doctor/Index")]
        public ActionResult Index()
        {
            return View(services.GetAllDoctors());
        }

        // GET: DoctorController/Details/5
        [HttpGet("Doctor/Details/{id}")]
        public ActionResult Details(int id)
        {
            var model = services.GetDoctorById(id);
            return View(model);
        }

        // GET: DoctorController/Create
        [HttpGet("Doctor/Create")]
        public ActionResult Create()
        {
            return View();
        }

        // POST: DoctorController/Create
        [HttpPost("Doctor/Create")]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Doctor doctor)
        {
            if (!ModelState.IsValid)
                return View(doctor);

            int result = services.AddDoctor(doctor);
            if (result == -1)
            {
                ModelState.AddModelError("Code", "The Code already exists. Please choose a different one.");
                return View(doctor);
            }

            if (result >= 1)
                return RedirectToAction(nameof(Index));

            return View(doctor);
        }

        // GET: DoctorController/Edit/5
        [HttpGet("Doctor/Edit/{id}")]
        public ActionResult Edit(int id)
        {
            var model = services.GetDoctorById(id);
            if (model == null) return NotFound();
            return View(model);
        }

        // POST: DoctorController/Edit
        [HttpPost("Doctor/Edit/{id}")]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Doctor doctor)
        {
            if (id != doctor.DoctorId)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(doctor);

            int result = services.UpdateDoctor(doctor);
            if (result == -1)
            {
                ModelState.AddModelError("Code", "The Code already exists. Please choose a different one.");
                return View(doctor);
            }

            if (result >= 1)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Unable to update doctor.");
            return View(doctor);
        }

        // GET: DoctorController/Delete/5
        [HttpGet("Doctor/Delete/{id}")]
        public ActionResult Delete(int id)
        {
            var model = services.GetDoctorById(id);
            if (model == null) return NotFound();
            return View(model);
        }

        // POST: Doctor/Delete/5
        [HttpPost("Doctor/Delete/{id}")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            int result = services.DeleteDoctor(id);
            if (result >= 1)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Unable to delete doctor.");
            return View(services.GetDoctorById(id));
        }
    }
}
