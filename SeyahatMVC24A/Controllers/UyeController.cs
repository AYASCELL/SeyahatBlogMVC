using SeyahatMVC24A.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace SeyahatMVC24A.Controllers
{
    public class UyeController : Controller
    {
        DbSeyehat24AEntities db = new DbSeyehat24AEntities();
        public ActionResult UyeOl()
        {
            return View();
        }
        [HttpPost]
        public ActionResult UyeOl(TBLUYELER yu, string s1, string s2)
        {
            if (s1 == s2)
            {
                TBLUYELER yeni = new TBLUYELER();
                yeni.ADSOYAD = yu.ADSOYAD;
                yeni.SEHIR = yu.SEHIR;
                yeni.KULLANICIADI = yu.KULLANICIADI;
                yeni.SIFRE = s1;
                yeni.MAIL = yu.MAIL;
                yeni.CINSIYET = yu.CINSIYET;
                db.TBLUYELER.Add(yeni);
                db.SaveChanges();
                TempData["yu"] = 1;
                return RedirectToAction("Index", "AnaSayfa");
            }
            else
            {
                TempData["hata"] = 1;
                return View();
            }
        }

        public ActionResult UyeGiris()
        {
            return View();
        }

        [HttpPost]
        public ActionResult UyeGiris(TBLUYELER a)
        {
            var varmi = db.TBLUYELER.Where(x => x.KULLANICIADI == a.KULLANICIADI & x.SIFRE == a.SIFRE).FirstOrDefault();
            //kayıt varsa

            if (varmi != null)
            {
                FormsAuthentication.SetAuthCookie(varmi.MAIL, false);

                Session["username"] = varmi.KULLANICIADI;
                Session["isim"] = varmi.ADSOYAD;
                Session["mail"] = varmi.MAIL;
                return RedirectToAction("Index", "AnaSayfa");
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