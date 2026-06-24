using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PersonlIzinTakipSistemi.Controllers
{
    public class LogoutController : Controller
    {
        // GET: Logout
        public ActionResult Index()
        {
            Session.Abandon();//tüm sessionların içini boşaltır
            return RedirectToAction("Index", "Login");
        }
    }
}