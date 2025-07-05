using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SeyahatMVC24A.Controllers
{
    public class DenemeController : Controller
    {
       
        public ActionResult Index()
        {
            return View();
        }

        public PartialViewResult PartialSagKose()
        {
            return PartialView();
        }
          public PartialViewResult PartialPopular()
        {
            return PartialView();
        }




    }
}