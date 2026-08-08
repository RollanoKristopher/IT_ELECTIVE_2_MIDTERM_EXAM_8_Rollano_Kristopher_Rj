using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Check_in_Monitoring_System.Models;
using Check_in_Monitoring_System.Repositories;



namespace Check_in_Monitoring_System.Controllers
{
    [Authorize]
    public class AttendeeController : Controller
    {
        private AttendeeVisitRepository repo = new AttendeeVisitRepository();

        public IActionResult Index(string search)
        {
            var data = repo.Search(search);
            return View(data);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(AttendeeVisit attendee)
        {
            if (ModelState.IsValid)
            {
                repo.Add(attendee);
                return RedirectToAction("Index");
            }
            return View(attendee);
        }

        public IActionResult Edit(int id)
        {
            var attendee = repo.GetById(id);
            if (attendee == null) return NotFound();

            return View(attendee);
        }

        [HttpPost]
        public IActionResult Edit(AttendeeVisit attendee)
        {
            if (ModelState.IsValid)
            {
                repo.Update(attendee);
                return RedirectToAction("Index");
            }
            return View(attendee);
        }

        public IActionResult Details(int id)
        {
            var attendee = repo.GetById(id);
            if (attendee == null) return NotFound();

            return View(attendee);
        }

        public IActionResult CheckOut(int id)
        {
            repo.CheckOut(id);
            return RedirectToAction("Index");
        }

     
   




    }
}
