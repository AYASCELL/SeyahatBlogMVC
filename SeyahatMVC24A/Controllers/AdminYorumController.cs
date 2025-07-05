using SeyahatMVC24A.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using PagedList.Mvc;

namespace SeyahatMVC24A.Controllers
{
    [Authorize]
    public class AdminYorumController : Controller
    {
        DbSeyehat24AEntities db=new DbSeyehat24AEntities();
        //yorumlar listesinde sayfalama yaptığım için Index kısmını değiştirdik
        public ActionResult Index(int sayfa=1)
        {
            var yorumlar=db.TBLYORUM.OrderByDescending(x=>x.YORUMID).ToList().ToPagedList(sayfa,3);
            return View(yorumlar);
        }

        public ActionResult YorumGosterGizle(int id)
        {
            var yorumbul = db.TBLYORUM.Find(id);
            if (yorumbul.DURUM==false)
            {
                yorumbul.DURUM = true;
            }
            else
            {
                yorumbul.DURUM = false;
            }
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult YorumSil(int id)
        {
            var bul = db.TBLYORUM.Find(id);
            db.TBLYORUM.Remove(bul);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}