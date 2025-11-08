using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DoAnWeb.Models;

namespace DoAnWeb.Controllers
{
    public class TruyenController : Controller
    {
        // GET: Truyen
        public ActionResult Index()
        {
            DSTruyen db = new DSTruyen();
            ViewBag.TheLoai = db.TheLoais.ToList();
            List<Truyen> truyen = db.Truyens.ToList();
            return View(truyen);
        }
    }
}