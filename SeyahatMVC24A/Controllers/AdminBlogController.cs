using SeyahatMVC24A.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace SeyahatMVC24A.Controllers
{
    [Authorize]
    public class AdminBlogController : Controller
    {
        DbSeyehat24AEntities db = new DbSeyehat24AEntities();
        public ActionResult Index()
        {
            var bloglar = db.TBLBLOG.Where(x => x.DURUM == true).OrderByDescending(x => x.BLOGID).ToList();

            return View(bloglar);
        }

      
        public ActionResult YeniBlog()
        {
            return View();
        }

        [HttpPost]
        [ValidateInput(false)] //summernote için....
        public ActionResult YeniBlog(TBLBLOG yeni, HttpPostedFileBase RESIM)
        {
            TBLBLOG yb = new TBLBLOG();

            if (RESIM != null && RESIM.ContentLength > 0)
            {
                if (RESIM.ContentType == "image/jpeg" || RESIM.ContentType == "image/jpg" || RESIM.ContentType == "image/gif" || RESIM.ContentType == "image/png")
                {
                    var fi = new FileInfo(RESIM.FileName);//Resim adı ve Uzantısını al

                    var filename = Path.GetFileName(RESIM.FileName);//resmin adını al

                    filename = Guid.NewGuid().ToString() + fi.Extension;//Resmin Adını Benzersiz Yap

                    var path = Path.Combine(Server.MapPath("~/Resimler/"), filename);//resmi kalasöre at

                    //BU RESMİN ENİ VEYA YÜKSEKLİĞİ 1000 DEN FAZLA İSE BÜYÜK OLAN EBATINI 1000 OLARAK RESMİ YENİDEN BOYUTLANDIRALIM

                    WebImage rr = new WebImage(RESIM.InputStream);//Resmi Al

                    if (rr.Width > 1000 || rr.Height > 1000)
                    {
                        rr.Resize(1000, 1000);
                    }
                    rr.Save(path);// klasöre eklediğini değiştir
                    yb.RESIM = filename;
                }
                else
                {
                    return View(); //resim dosyası seçilmediyse sayfada kal
                }
            }

            yb.BASLIK = yeni.BASLIK;
            yb.TARIH = yeni.TARIH;
            yb.OZET = yeni.OZET;
            yb.BEGENI = 0;
            yb.KATEGORI = "Türkiye";
            yb.YAZAR = yeni.YAZAR;
            yb.ACIKLAMA = yeni.ACIKLAMA;
            yb.DURUM = true;
            yb.GORUNTULENME = 0;
            db.TBLBLOG.Add(yb);
            db.SaveChanges();
            TempData["ekle"] = 1;
            return RedirectToAction("Index");
        }

        public ActionResult BlogGetir(int id)
        {
            var bul = db.TBLBLOG.Find(id);
            return View("BlogGetir", bul);
        }

        [ValidateInput(false)] //summernote için....
        public ActionResult BlogGuncelle(TBLBLOG gb, HttpPostedFileBase RESIM)
        {
            var guncblg = db.TBLBLOG.Find(gb.BLOGID);

            if (RESIM != null)
            {
                //kullanıcı resmi değiştirmek istediğine göre eski resmi Resimler kalsöründen silip yenisini klasöre tekrar eklemeliyiz!!!

                //Resimler kalasöründen resmi silelim
                var dosyayolu = Request.MapPath("~/Resimler/" + guncblg.RESIM);
                if (System.IO.File.Exists(dosyayolu)) //resim varsa
                {
                    System.IO.File.Delete(dosyayolu);
                }
                //-----------------------RESİM SİLDİK-----------------------
                if (RESIM.ContentType == "image/jpeg" || RESIM.ContentType == "image/jpg" || RESIM.ContentType == "image/gif" || RESIM.ContentType == "image/png")
                {
                    var fi = new FileInfo(RESIM.FileName);//Resim adı ve Uzantısını al

                    var filename = Path.GetFileName(RESIM.FileName);//resmin adını al

                    filename = Guid.NewGuid().ToString() + fi.Extension;//Resmin Adını Benzersiz Yap

                    var path = Path.Combine(Server.MapPath("~/Resimler/"), filename);//resmi kalasöre at

                    //BU RESMİN ENİ VEYA YÜKSEKLİĞİ 1000 DEN FAZLA İSE BÜYÜK OLAN EBATINI 1000 OLARAK RESMİ YENİDEN BOYUTLANDIRALIM

                    WebImage rr = new WebImage(RESIM.InputStream);//Resmi Al

                    if (rr.Width > 1000 || rr.Height > 1000)
                    {
                        rr.Resize(1000, 1000);
                    }
                    rr.Save(path);// klasöre eklediğini değiştir
                    guncblg.RESIM = filename;
                }
                else
                {
                    return View(); //resim dosyası seçilmediyse sayfada kal
                }
            }

            guncblg.BASLIK = gb.BASLIK;
            guncblg.TARIH = gb.TARIH;
            guncblg.OZET = gb.OZET;
            guncblg.YAZAR = gb.YAZAR;
            guncblg.ACIKLAMA = gb.ACIKLAMA;
            db.SaveChanges();
            TempData["guncelle"] = 1;
            return RedirectToAction("Index");
        }

        public ActionResult Sil(int id)
        {
            //silmiyoruz durumunu false yapıyoruz,
            var silinecekblog = db.TBLBLOG.Find(id);
            silinecekblog.DURUM = false;
            db.SaveChanges();
            TempData["sil"] = 1;
            return RedirectToAction("Index");
        }

        public ActionResult Deneme()
        {
            return View();
        }

        public ActionResult GorselEkle(int id)
        {
            ViewBag.blogidd = id;

            var bloggorselleri = db.TBLBLOGRESIM.Where(x => x.BLOGID == id).ToList();

            return View(bloggorselleri);
        }

        public ActionResult GorselKaydet(TBLBLOGRESIM yeni, HttpPostedFileBase RESIM)
        {
            TBLBLOGRESIM yb = new TBLBLOGRESIM();

            if (RESIM != null && RESIM.ContentLength > 0)
            {
                if (RESIM.ContentType == "image/jpeg" || RESIM.ContentType == "image/jpg" || RESIM.ContentType == "image/gif" || RESIM.ContentType == "image/png")
                {
                    var fi = new FileInfo(RESIM.FileName);//Resim adı ve Uzantısını al

                    var filename = Path.GetFileName(RESIM.FileName);//resmin adını al

                    filename = Guid.NewGuid().ToString() + fi.Extension;//Resmin Adını Benzersiz Yap

                    var path = Path.Combine(Server.MapPath("~/Resimler/"), filename);//resmi kalasöre at

                    //BU RESMİN ENİ VEYA YÜKSEKLİĞİ 1000 DEN FAZLA İSE BÜYÜK OLAN EBATINI 1000 OLARAK RESMİ YENİDEN BOYUTLANDIRALIM

                    WebImage rr = new WebImage(RESIM.InputStream);//Resmi Al

                    if (rr.Width > 1000 || rr.Height > 1000)
                    {
                        rr.Resize(1000, 1000);
                    }
                    rr.Save(path);// klasöre eklediğini değiştir
                    yb.RESIM = filename;
                }
                else
                {
                    return View(); //resim dosyası seçilmediyse sayfada kal
                }
            }

            yb.YAZI = yeni.YAZI;
            yb.BLOGID = yeni.BLOGID;
            db.TBLBLOGRESIM.Add(yb);
            db.SaveChanges();
            TempData["gorsel"] = 1;
            return RedirectToAction("GorselEkle/" + yeni.BLOGID, "AdminBlog");
        }

        public ActionResult GorselSil(int id) 
        { 
            var silinecekgorsel=db.TBLBLOGRESIM.Find(id);
            int blogidd =Convert.ToInt32(silinecekgorsel.BLOGID);
            //Resimler kalasöründen resmi silelim
            var dosyayolu = Request.MapPath("~/Resimler/" + silinecekgorsel.RESIM);
            if (System.IO.File.Exists(dosyayolu)) //resim varsa
            {
                System.IO.File.Delete(dosyayolu);
            }
            //-----------------------RESİM SİLDİK-----------------------
            db.TBLBLOGRESIM.Remove(silinecekgorsel);
            db.SaveChanges();
            return RedirectToAction("GorselEkle/" + blogidd, "AdminBlog");
        }

    }
}