using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CarService.Models;

namespace CarService.Controllers
{
    public class FeedbackController : Controller
    {
        // GET: Feedback
        public ActionResult Index()
        {
            return View();
        }


        public ActionResult Feedback()
        {
            return View();
        }


        [HttpPost]
        public ActionResult Submit(string Name, string Message)
        {
            using (var db = new ApplicationDbContext())
            {
                var comment = new Comment
                {
                    Name = Name,
                    Message = Message,
                    DatePosted = DateTime.Now
                };

                db.Comments.Add(comment);
                db.SaveChanges();
            }

            return RedirectToAction("Latest");
        }


        public ActionResult Latest()
        {
            using (var db = new ApplicationDbContext())
            {
                var comments = db.Comments
                    .OrderByDescending(c => c.DatePosted)
                    .Take(20)
                    .ToList();

                return View(comments);
            }
        }


        // Показва формата за търсене по име
        public ActionResult ByName()
        {
            return View();
        }

        // Обработва резултата
        [HttpPost]
        public ActionResult ByName(string name)
        {
            using (var db = new ApplicationDbContext())
            {
                var results = db.Comments
                    .Where(c => c.Name.ToLower() == name.ToLower())
                    .OrderByDescending(c => c.DatePosted)
                    .ToList();

                ViewBag.Name = name;
                return View("ByNameResults", results);
            }
        }









    }
}