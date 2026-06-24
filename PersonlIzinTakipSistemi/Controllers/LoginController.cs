
using PersonlIzinTakipSistemi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Web;
using System.Web.Mvc;

namespace PersonlIzinTakipSistemi.Controllers
{
    public class LoginController : Controller
    {
        PersonelIzinTakipSistemiiDBEntities8 entity = new PersonelIzinTakipSistemiiDBEntities8(); //veritabanı bağlantısı kuruldu
        // GET: Login
        public ActionResult Index()
        {
            ViewBag.mesaj = null;
            //index kısmında kullanılan viewbag aşağıda tanımlı fakat bu kısım daha önce çalışacak. Hata mesajı devamlı gözükecekti buna engel olmak için null mesajı veren bir viewbag oluşturduk

            return View();
        }
        [HttpPost]
        public ActionResult Index(string kullaniciAd, string sifre)
        {

            var personel = (from p in entity.Personeller where p.personelKulaniciAd == kullaniciAd && p.personelSifre == sifre select p).FirstOrDefault();

            if (personel != null)
            {
                //değişkenleri session olarak tanımladık çünkü session yapısı diğer tüm sayfalarda kullanılabilir bir yapıdır.
                Session["PersonelAdSoyad"] = personel.personelAdSoyad;
                Session["PersonelId"] = personel.personelId;
                Session["PersonelEmail"] = personel.personelEmail;
                Session["PersonelTelefon"] = personel.personelTelefon;
                Session["PersonelDepartman"] = personel.personelDepartmanId;
                
               

                switch (personel.personelDepartmanId)
                {
                    case 1:
                        return RedirectToAction("Index", "Yonetici");
                       
                    case 2:
                        return RedirectToAction("Index", "Personel");

                    default:
                        return View();
                }


            }

            else
            {
                ViewBag.mesaj = "Kullanıcı adı ya da şifre yanlış!!!";
                return View();
            }

        }



    }
}

//controller kısmında çalıştırmak istediğimizde nerede çalışacağını bilemeyeceği için hata verecek. 
//Bu yüzden app_start klasöründeki RouteConfig dosyasında controller değişkenini home yerine login yaparsak direkt olarak login sayfasının açılması sağlanır.