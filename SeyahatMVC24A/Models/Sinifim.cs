using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SeyahatMVC24A.Models
{
    public class Sinifim
    {
        public List<TBLBLOG> blogtablom {  get; set; }
        public List<TBLANASAYFA> anasayfatablom { get; set; }
        public List<TBLYORUM> yorumtablom { get; set; }

    }
}