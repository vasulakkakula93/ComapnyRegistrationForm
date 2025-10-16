using Comapny.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Comapny.Controllers
{
    public class CompanyNRController : Controller
    {
        // GET: CompanyNR
        public ActionResult Registration()
        {
            CNR cnr = new CNR();
            return View(cnr);
        }
        public ActionResult Save()
        {
            return View();
        }
        public ActionResult RemoveAddress()
        {
            return View();
        }
        public ActionResult AddAnotherAddress()
        {
            return View();
        }
        public ActionResult RemoveEmail()
        {
            return View();
        }
        public ActionResult AddAnotherEmail()
        {
            return View();
        }
    }
}