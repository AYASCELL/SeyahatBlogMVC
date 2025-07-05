using SeyahatMVC24A.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SeyahatMVC24A.Controllers
{
    public class BlogController : Controller
    {
       DbSeyehat24AEntities db=new DbSeyehat24AEntities();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult BlogDetay(int id)
        {
            var blog=db.TBLBLOG.Find(id);

            blog.GORUNTULENME++;

            db.SaveChanges();

            return View("BlogDetay",blog);
        }

        public PartialViewResult PartialResimler(int id)
        {
            var resimler=db.TBLBLOGRESIM.Where(x=>x.BLOGID==id).ToList();
            
            return PartialView(resimler);
        }

         public PartialViewResult PartialYorumlar(int id)
        {
            var yorumlar=db.TBLYORUM .Where(x=>x.BLOGID==id & x.DURUM==true).ToList();
            
            return PartialView(yorumlar);
        }

         public PartialViewResult PartialYorumyap(int id)
        {
            ViewBag.blogid = id;
            return PartialView();
        }

        [HttpPost]
        public PartialViewResult PartialYorumyap(TBLYORUM y)
        {       
            TBLYORUM yeni=new TBLYORUM();
            yeni.ADSOYAD = y.ADSOYAD;
            yeni.EMAIL = y.EMAIL;
            yeni.BLOGID = y.BLOGID;
            yeni.YORUM=y.YORUM;
            yeni.YILDIZ= y.YILDIZ;
            yeni.TARIH= Convert.ToDateTime(DateTime.Now.ToShortDateString());
            yeni.DURUM = false;
            db.TBLYORUM.Add(yeni);
            db.SaveChanges();
            Session["yorum"] = "1234";
            Response.Redirect("/Blog/BlogDetay/" + y.BLOGID);
            return PartialView();
        }

        public ActionResult BlogBegen(int id)
        {
            var begenilecekblog=db.TBLBLOG.Find(id);
            begenilecekblog.BEGENI++;
            db.SaveChanges();
            Response.Redirect("/Blog/BlogDetay/" +id);
            return View();
        }

        public ActionResult TumBloglar()
        {
            var bloglistesi=db.TBLBLOG.OrderByDescending(x=>x.BLOGID).ToList();
            var mi = Request.QueryString["aa"];
            ViewBag.m = mi;
            return View(bloglistesi);
        }

        public PartialViewResult saghakkimda()
        {
            var yazi = db.TBLANASAYFA.FirstOrDefault();
            return PartialView(yazi);
        }

        public PartialViewResult sagpopulerPartial()
        {
            var enbegenilenler = db.TBLBLOG.OrderByDescending(x => x.BEGENI).Take(3).ToList();

            return PartialView(enbegenilenler);
        }

    }
}