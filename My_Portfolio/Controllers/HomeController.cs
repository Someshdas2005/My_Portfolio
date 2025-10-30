using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace My_Portfolio.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Percentage = 59;
            return View();
        }

        public ActionResult Skills()
        {
            return View();
        }

        public ActionResult Projects()
        {
            return View();
        }

        public ActionResult Contact()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Contact(string name, string email, string message)
        {
            // Here you can save the data to a database or send it via email.
            ViewBag.Success = "Thank you, " + name + "! Your message has been sent.";
            return View();
        }
    }
}