using SeyahatMVC24A.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace SeyahatMVC24A.Controllers
{
    public class LoginController : Controller
    {
        DbSeyehat24AEntities db = new DbSeyehat24AEntities();
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(TBLADMIN a)
        {
            var varmi = db.TBLADMIN.Where(x => x.KULLANICIADI == a.KULLANICIADI & x.SIFRE == a.SIFRE).FirstOrDefault();
            //kayıt varsa

            if (varmi != null)
            {
                FormsAuthentication.SetAuthCookie(varmi.EMAIL, false);

                Session["username"] = varmi.KULLANICIADI;
                Session["isim"] = varmi.ADSOYAD;
                Session["mail"] = varmi.EMAIL;
                return RedirectToAction("Index", "AdminAnaSayfa");
            }
            else //kullanıcı yanlış bilgi girdiyse
            {
                TempData["hata"] = 1;
                return View();
            }
        }


        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            return RedirectToAction("Index", "AnaSayfa");
        }
    }
}