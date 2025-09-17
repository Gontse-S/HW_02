using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HW_02.Controllers
{
    public class AdoptpetController : Controller
    {
        // GET: Adoptpet
        public ActionResult HomePage()
        {
            return View();
        }

        public ActionResult Pets()
        {
            return View();
        }

        public ActionResult PostPet()
        {
            return View();
        }

        public ActionResult Donations()
        {
            return View();
        }
    }
}