using PersonlIzinTakipSistemi.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PersonlIzinTakipSistemi.Controllers
{

    public class PersonelController : Controller
    {
        PersonelIzinTakipSistemiiDBEntities8 entity = new PersonelIzinTakipSistemiiDBEntities8();
        // GET: Personel
        public ActionResult Index()
        {
            int personelId = Convert.ToInt32(Session["PersonelId"]);
            var personel = (from p in entity.Personeller where p.personelId == personelId select p).FirstOrDefault();

            ViewBag.kisiAd = personel.personelAdSoyad;
            ViewBag.kisiEmail = personel.personelEmail;
            ViewBag.kisiTelefon = personel.personelTelefon;
            ViewBag.kisiDepartman = personel.Departmanlar.departmanAd;
            return View();
        }

        [HttpGet]
        public ActionResult Yeni()
        {
            int departmanId = Convert.ToInt32(Session["PersonelDepartman"]);

            if (departmanId == 2)
            {

                var izin = (from i in entity.IzinTurleri where i.izinTurId == 1 || i.izinTurId == 2 select i).ToList();

                ViewBag.izinTur = izin;

                return View();
            }
            else
            {
                return RedirectToAction("Index", "Personel");
            }


        }

        [HttpPost]
        public ActionResult Yeni(FormCollection formCollection)
        {
            int personelId = Convert.ToInt32(formCollection["personelId"]);
            string personelAd = formCollection["personelAd"];
            int izinTurId = Convert.ToInt32(formCollection["selectPer"]);
            DateTime basvuruTarih = Convert.ToDateTime(formCollection["basvuruTarih"]);
            DateTime bitisTarih = Convert.ToDateTime(formCollection["bitisTarih"]);

            IzinBasvurulari b1 = new IzinBasvurulari();

            b1.personelId = personelId;
            b1.personelAd = personelAd;
            b1.izinTurId = izinTurId;
            b1.basvuruTarih = DateTime.Now;
            b1.bitisTarih = bitisTarih.ToString("dd/MM/yyyy");
            b1.durumId = 1;


            entity.IzinBasvurulari.Add(b1);
            entity.SaveChanges();

            return RedirectToAction("Takip", "Personel");
        }

        [HttpGet]
        public ActionResult Takip()
        {
            int departmanId = Convert.ToInt32(Session["PersonelDepartman"]);

            if (departmanId == 2)
            {
                int personelId = Convert.ToInt32(Session["PersonelId"]);


                var personel = entity.Personeller
                                      .Where(p => p.personelId == personelId)
                                      .FirstOrDefault();

                var izinBasvurulari = entity.IzinBasvurulari
                                         .Where(i => i.personelId == personelId)
                                         .ToList();

                var izinTurleri = entity.IzinTurleri.ToList();
                var durumlar = entity.OnayDurum.ToList();


                if (durumlar == null) durumlar = new List<OnayDurum>();

                // ViewData ile verileri geç
                ViewData["IzinBasvurulari"] = izinBasvurulari;
                ViewData["IzinTurleri"] = izinTurleri;
                ViewData["OnayDurum"] = durumlar;




                return View();
            }
            else
            {
                return RedirectToAction("Index", "Personel");
            }
        }

        [HttpGet]
        public ActionResult Listele()
        {
            int departmanId = Convert.ToInt32(Session["PersonelDepartman"]);
            if (departmanId == 1)
            {

                int personelId = Convert.ToInt32(Session["PersonelID"]);
                var personel = entity.Personeller.Where(p => p.personelId == personelId).FirstOrDefault();
                ViewBag.personel = personel;

                var izinler = (from i in entity.IzinBasvurulari where i.durumId == 1 select i).ToList();
                ViewBag.izinler = izinler;


                return View();
            }

            return RedirectToAction("Index", "Login");
        }



        [HttpGet]
        public ActionResult Kayit()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Kayit(FormCollection formCollection)
        {
            try
            {
                // FormCollection'dan verileri alın
                string personelAdSoyad = formCollection["personelAdSoyad"];
                string personelEmail = formCollection["personelEmail"];
                string personelTelefon = formCollection["personelTelefon"];
                string personelKullaniciAd = formCollection["personelKullaniciAd"];
                string sifre = formCollection["sifre"];
                int personelDepartmanId = Convert.ToInt32(formCollection["personelDepartmanId"]);

                // Yeni bir Personeller nesnesi oluşturun
                Personeller personel = new Personeller
                {
                    personelAdSoyad = personelAdSoyad,
                    personelEmail = personelEmail,
                    personelTelefon = personelTelefon,
                    personelKulaniciAd = personelKullaniciAd,
                    personelSifre = sifre,
                    personelDepartmanId = personelDepartmanId
                };

                // Veritabanına ekleyin
                entity.Personeller.Add(personel);
                entity.SaveChanges();

                // Başarıyla işlemi tamamladıktan sonra login sayfasına yönlendirin
                return RedirectToAction("Index", "Login");
            }
            catch (Exception ex)
            {
                // Hata durumunda bir hata mesajı gösterebilir veya loglayabilirsiniz
                ViewBag.ErrorMessage = "Kayıt işlemi sırasında bir hata oluştu: " + ex.Message;
                return View();
            }
        }



    }
}
