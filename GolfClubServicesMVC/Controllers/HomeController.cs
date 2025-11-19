using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Data.Entity;
using GolfClubServicesMVC.Models;

namespace GolfClubServicesMVC.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            return View();
        }

        public ActionResult MemberShip()
        {
            return View();
        }

        public ActionResult Event()
        {
            return View();
        }
        
        public ActionResult Contact()
        {
            return View();
        }

        public ActionResult Registration()
        {
            return View();
        }

        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]

        public ActionResult Registration(TblUser tblUser)
        {
            using(GolfDTOEntities db=new GolfDTOEntities())
            {
                if(ModelState.IsValid)
                {
                    db.TblUsers.Add(tblUser);
                    db.SaveChanges();
                    ViewBag.Message = "Registration Sucessfully";
                    ModelState.Clear();
                }
            }
            return View();
        }

        [HttpPost]

        public ActionResult Login(TblUser tblUser)
        {
            using (GolfDTOEntities db = new GolfDTOEntities())
            {
                if (ModelState.IsValid)
                {
                    db.TblUsers.Where(a => a.userName.Equals(tblUser.userName) && a.password.Equals(tblUser.password)).FirstOrDefault();
                    if (tblUser != null)
                    {
                        return RedirectToAction("Contact");
                    }

                    db.SaveChanges();
                   // ViewBag.Message = "Registrat Sucessfully";
                    ModelState.Clear();
                }
            }
            return View();
        }
    }
}