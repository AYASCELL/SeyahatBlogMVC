using SeyahatMVC24A.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SeyahatMVC24A.Controllers
{
    public class AnaSayfaController : Controller
    {
       DbSeyehat24AEntities db=new DbSeyehat24AEntities();

        Sinifim cs=new Sinifim();

        public ActionResult Index()
        {
            cs.blogtablom=db.TBLBLOG.ToList();
            cs.anasayfatablom = db.TBLANASAYFA.ToList();
            cs.yorumtablom=db.TBLYORUM.ToList();

            return View(cs);
        }

        public ActionResult Hakkimda()
        {
            cs.anasayfatablom = db.TBLANASAYFA.ToList();
            return View(cs);
        }
    }
}