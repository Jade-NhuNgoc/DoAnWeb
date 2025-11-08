using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DoAnWeb.Models;

namespace DoAnWeb.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            DSTruyen db = new DSTruyen();
            ViewBag.TruyenNoiBat = db.Truyens.ToList();
            return View();
        }
    }
}