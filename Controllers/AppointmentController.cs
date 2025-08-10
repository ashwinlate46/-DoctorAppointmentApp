using DoctorAppointApp.Models;
using DoctorAppointApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace DoctorAppointApp.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly IAppointmentServices services;

        public AppointmentController(IAppointmentServices services)
        {
            this.services = services;
        }

        // GET: /Appointment or /Appointment/Index
        public ActionResult Index()
        {
            var allAppointments = services.GetAllAppointments();
            return View(allAppointments);
        }

        // New action added to handle /Appointment/Appointment URL
        public ActionResult Appointment()
        {
            // You can customize what this returns - for example, you might
            // want to return the same as Index, or some other info.
            var allAppointments = services.GetAllAppointments();
            return View("Index", allAppointments); // Reuse Index view
        }

        // GET: /Appointment/Details/5
        public ActionResult Details(int id)
        {
            var model = services.GetAppointmentById(id);
            if (model == null)
                return NotFound();

            return View(model);
        }

        // GET: /Appointment/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: /Appointment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Appointment appointment)
        {
            try
            {
                int result = services.AddAppointment(appointment);
                if (result >= 1)
                    return RedirectToAction(nameof(Index));

                // If add failed, return form with validation errors
                return View(appointment);
            }
            catch
            {
                return View(appointment);
            }
        }

        // GET: /Appointment/Edit/5
        public ActionResult Edit(int id)
        {
            var model = services.GetAppointmentById(id);
            if (model == null)
                return NotFound();

            return View(model);
        }

        // POST: /Appointment/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Appointment appointment)
        {
            try
            {
                int result = services.UpdateAppointment(appointment);
                if (result >= 1)
                    return RedirectToAction(nameof(Index));

                return View(appointment);
            }
            catch
            {
                return View(appointment);
            }
        }

        // GET: /Appointment/Delete/5
        public ActionResult Delete(int id)
        {
            var model = services.GetAppointmentById(id);
            if (model == null)
                return NotFound();

            return View(model);
        }

        // POST: /Appointment/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public ActionResult DeleteConfirm(int id)
        {
            try
            {
                int result = services.DeleteAppointment(id);
                if (result >= 1)
                    return RedirectToAction(nameof(Index));

                // If deletion failed, reload the view with model
                var model = services.GetAppointmentById(id);
                return View(model);
            }
            catch
            {
                var model = services.GetAppointmentById(id);
                return View(model);
            }
        }
    }
}
