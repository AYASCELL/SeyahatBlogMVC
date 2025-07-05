using SeyahatMVC24A.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SeyahatMVC24A.Controllers
{
    [Authorize] // bu controller içindeki işlemler sadece giriş yapıldığında çalışacak
    public class AdminAnaSayfaController : Controller
    {
        DbSeyehat24AEntities db = new DbSeyehat24AEntities();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult AdminEkle()
        {
            //bu sayfada diğer adminlerin listesi de gelsin
            var adminler = db.TBLADMIN.ToList();
            ViewBag.adm = adminler;
            return View();
        }

        [HttpPost]
        public ActionResult AdminEkle(TBLADMIN ya)
        {
            var adminler = db.TBLADMIN.ToList();
            ViewBag.adm = adminler;
            if (!ModelState.IsValid)
            {
                return View("AdminEkle");
            }
            TBLADMIN yeni = new TBLADMIN();
            yeni.ADSOYAD = ya.ADSOYAD;
            yeni.KULLANICIADI = ya.KULLANICIADI;
            yeni.EMAIL = ya.EMAIL;
            yeni.SIFRE = ya.SIFRE;
            db.TBLADMIN.Add(yeni);
            db.SaveChanges();
            TempData["adminekle"] = 1;
            return RedirectToAction("Index");
        }

        public ActionResult AdminSil(int id)
        {
            var silinecekadmin = db.TBLADMIN.Find(id);

            db.TBLADMIN.Remove(silinecekadmin);

            db.SaveChanges();

            TempData["adminsil"] = 1;

            return RedirectToAction("AdminEkle");
        }

        public ActionResult SifreGuncelle()
        {
            string email = Session["mail"].ToString();

            var adminbul = db.TBLADMIN.Where(x => x.EMAIL.Equals(email)).FirstOrDefault();

            string sifre = adminbul.SIFRE;

            ViewBag.sf = sifre;

            return View();
        }

        [HttpPost]
        public ActionResult SifreGuncelle(string es, string ys1, string ys2)
        {
            string email = Session["mail"].ToString();

            var adminbul = db.TBLADMIN.Where(x => x.EMAIL.Equals(email)).FirstOrDefault();

            string sifre = adminbul.SIFRE;

            if (es == sifre && ys1 == ys2 && es != ys1)
            {
                adminbul.SIFRE = ys1;

                db.SaveChanges();

                TempData["sifreguncelle"] = 1;

                return RedirectToAction("Index");
            }

            TempData["hata"] = 1;

            return View();

        }

        public ActionResult Hakkimda()
        {
            var bul = db.TBLANASAYFA.FirstOrDefault();
            return View("Hakkimda", bul);
        }

        [ValidateInput(false)] //summernote için....
        public ActionResult HakkimdaKaydet(TBLANASAYFA h)
        {
            var bul = db.TBLANASAYFA.FirstOrDefault();
            bul.HAKKIMDAYAZI=h.HAKKIMDAYAZI;
            db.SaveChanges();
            TempData["hg"] = 1;
            return RedirectToAction("Index");
        }


    }
}