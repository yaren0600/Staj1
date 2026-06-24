using PersonlIzinTakipSistemi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PersonlIzinTakipSistemi.Controllers
{
    public class YoneticiController : Controller
    {
        PersonelIzinTakipSistemiiDBEntities8 entity = new PersonelIzinTakipSistemiiDBEntities8();

        // GET: Yonetici
        public ActionResult Index()
        {
            int departmanId = Convert.ToInt32(Session["PersonelDepartman"]);

            if (departmanId == 1)
            {
                int personelId = Convert.ToInt32(Session["PersonelId"]);
                var personel = (from p in entity.Personeller where p.personelId == personelId select p).FirstOrDefault();

                ViewBag.kisiAd = personel.personelAdSoyad;
                ViewBag.kisiEmail = personel.personelEmail;
                ViewBag.kisiTelefon = personel.personelTelefon;
                ViewBag.kisiDepartman = personel.Departmanlar.departmanAd;

                return View();
            }
            else
            {
                return RedirectToAction("Index", "Personel");
            }

        }

        public ActionResult Yeni()
        {
            int departmanId = Convert.ToInt32(Session["PersonelDepartman"]);

            if (departmanId == 1)
            {

                int personelId = Convert.ToInt32(Session["PersonelId"]);

                var izinler = (from i in entity.IzinBasvurulari where i.durumId == 1 select i).ToList().OrderByDescending(i => i.basvuruTarih);

                ViewBag.izinler = izinler;



                return View();
            }
            else
            {
                return RedirectToAction("Index", "Personel");
            }

        }

        [HttpPost]
        public ActionResult Yeni(int izinId, string action, FormCollection formCollection)
        {
            var izin = (from i in entity.IzinBasvurulari where i.izinBasvuruId == izinId select i).FirstOrDefault();

            if (izin != null)
            {
                // İşlem türünü belirle
                if (action == "approve")
                {
                    izin.durumId = 2; // Onaylanmış olarak işaretle
                }
                else if (action == "reject")
                {
                    izin.durumId = 3; // Reddedilmiş olarak işaretle
                    string redSebep = formCollection["redSebep"];
                    izin.redSebep = redSebep;

                }

                // Veritabanındaki değişiklikleri kaydet
                entity.SaveChanges();

                // Eğer onaylandıysa, IzinOnaylari tablosuna ekle
                if (izin.durumId == 2)
                {
                    int izinBasvuruId = Convert.ToInt32(formCollection["izinId"]);
                    int onaylayanPersonelId = Convert.ToInt32(formCollection["onaylayanPersonelId"]);
                    int onayDurumId = 2; // Onay durumu
                    DateTime onayTarihi = DateTime.Now;

                    IzinOnaylari i1 = new IzinOnaylari
                    {
                        izinBasvuruId = izinBasvuruId,
                        onaylayanPersonelId = onaylayanPersonelId,
                        onayDurumId = onayDurumId,
                        onayTarihi = onayTarihi
                    };

                    entity.IzinOnaylari.Add(i1);
                    entity.SaveChanges();
                }
            }

            else if (izin.durumId == 3) // Reddetme durumu
            {
                int personelId = Convert.ToInt32(formCollection["personelId"]);
                string personelAd = formCollection["personelAd"];
                int izinTurId = Convert.ToInt32(formCollection["izinTurId"]);
                DateTime basvuruTarih = Convert.ToDateTime(formCollection["basvuruTarih"]);
                int durumId = 3; //Reddedilme durumu
                DateTime bitisTarih = Convert.ToDateTime(formCollection["bitisTarih"]);
                string redSebep = formCollection["redSebep"];

                IzinBasvurulari i2 = new IzinBasvurulari();

                entity.IzinBasvurulari.Find(i2);
                
                i2.durumId = durumId;
                
                i2.redSebep = redSebep; // Reddetme sebebini ekleyin

                entity.SaveChanges();
            }

            return RedirectToAction("Takip", "Yonetici");
        }



        [HttpGet]
        public ActionResult Takip()
        {
            int departmanId = Convert.ToInt32(Session["PersonelDepartman"]);

            if (departmanId == 1)
            {
                var izinler = (from i in entity.IzinBasvurulari select i).ToList().OrderByDescending(i => i.basvuruTarih);

                ViewBag.izinler = izinler;

                return View();
            }
            else
            {
                return RedirectToAction("Index", "Login");
            }

        }


        public ActionResult Listele()
        {
            
            var personel = entity.Personeller.ToList();
            ViewBag.personel = personel;

            int personelDepartmanId = Convert.ToInt32(Session["personelDepartmanId"]);
            ViewBag.personelDepartmanId = personelDepartmanId;

            return View();
        }

        public ActionResult SIL(int id)
        {
            var personel = entity.Personeller.Find(id);
            entity.Personeller.Remove(personel);
            entity.SaveChanges();
            return RedirectToAction("Listele", "Yonetici");
        }





    }
}
