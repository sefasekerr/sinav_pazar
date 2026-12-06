using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;
using sinav_pazar.Data;
using sinav_pazar.Models;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;

namespace sinav_pazar.Controllers
{
    // SADECE TASARIMI GÖRMEK İÇİN GET AKSİYONLARI.
    // [HttpPost] Kayit, Giris, KodKontrol, BilgiKaydet, IkiFaktorAyarla, Cikis → sen yazacaksın.
    public class HesapController : Controller
    {


        sinavContext db;
        private readonly IConfiguration _ayarlar;
        public HesapController(sinavContext context, IConfiguration ayarlar)
        {
            db = context;
            _ayarlar = ayarlar;
        }
        private string SHA256Olustur(string sifre)
        {
            byte[] veri = Encoding.UTF8.GetBytes(sifre);
            byte[] hash = SHA256.HashData(veri);
            return Convert.ToHexString(hash);
        }

        private void mailgonder(string mail, string kod)

        {
            var mailSection = _ayarlar.GetSection("mail");
            string gmail = mailSection["kullanici"] ?? "";
            string sifre = mailSection["Sifre"] ?? "";

            MailMessage mesaj = new MailMessage();
            mesaj.From = new MailAddress(gmail);
            mesaj.To.Add(mail);
            mesaj.Subject = "Doğrulama kodu";
            mesaj.Body = "Giriş kodunuz : " + kod;
            SmtpClient smtp = new SmtpClient();
            smtp.Host = "smtp.gmail.com";
            smtp.Port = 587;
            smtp.EnableSsl = true;
            smtp.Credentials = new NetworkCredential(gmail, sifre);
            smtp.Send(mesaj);

        }
        [HttpGet] public IActionResult Kayit() => View();
        [HttpPost]
        public IActionResult Kayit(string mail, string sifre)
        {

            Regex regex = new Regex("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[$@!%*?+#&'()[=\"€])[A-Za-z\\d$@!%*?+#&'()[=\"€']{8,}");
            

            if (string.IsNullOrWhiteSpace(mail) || string.IsNullOrEmpty(sifre) || sifre.Length < 8 || !regex.IsMatch(sifre))
            {
                ViewBag.Mesaj = "Lütfen tüm alanları doldurunuz  veya şifre uzunluğu 8 karakterden fazla olmalıdır ve özel karaktereler büyük harf falan içermeli işte.";
                
                return View();
            }
            else
            {
                mail = mail.Trim().ToLowerInvariant();
                var varmi = db.Kullanici.Any(x => x.Email == mail);
                if (varmi)
                {
                    
                    TempData["Hata"] = "Bu mail adresi ile daha önce kayıt olunmuş.";
                    return View();
                }
                else
                {
                    Kullanici kullanici = new Kullanici();
                    kullanici.Email = mail;
                    kullanici.SifreHash = SHA256Olustur(sifre);
                    kullanici.Durum = false;
                    db.Kullanici.Add(kullanici);
                    kullanici.Kod = RandomNumberGenerator.GetInt32(100000, 999999);
                    db.SaveChanges();
                    mailgonder(mail, kullanici.Kod.ToString());

                    HttpContext.Session.SetInt32("GeciciId", kullanici.Id);
                    TempData["Basari"] = "Mailinize 6 haneli kod gönderildi.";
                    return RedirectToAction("Dogrula");

                }
            }

            
        }

        //bu kod satırını öğrenene kadar tekrar et hala anlamadın
        public IActionResult KodKontrol(string kod1, string kod2, string kod3, string kod4, string kod5, string kod6)
        {
            // 1) 6 kutuyu birleştir
            string kod = kod1 + kod2 + kod3 + kod4 + kod5 + kod6;

            // 2) Kimin kodu bekleniyor?
            int? geciciId = HttpContext.Session.GetInt32("GeciciId");
            if (geciciId == null)
            {
                return RedirectToAction("Kayit");
            }

            // 3) Metni sayıya çevir. Harf vs. varsa çökmesin diye TryParse
            if (!int.TryParse(kod, out int kodSayi))
            {
                TempData["Hata"] = "Kod sadece rakamlardan oluşmalı.";
                return RedirectToAction("Dogrula");
            }

            // 4) TEK ARAMA: hem Id hem kod tutmalı
            var kullanici = db.Kullanici.FirstOrDefault(x => x.Id == geciciId && x.Kod == kodSayi);
            if (kullanici == null)
            {
                TempData["Hata"] = "Kod hatalı.";
                return RedirectToAction("Dogrula");
            }

            // 5) Buraya geldiysek kod doğru
            kullanici.Durum = true;   // hesap onaylandı
            kullanici.Kod = 0;        // aynı kod bir daha kullanılamasın
            db.SaveChanges();

            // 6) "Kod bekleniyor" bitti, "giriş yaptı" başladı
            HttpContext.Session.Remove("GeciciId");
            HttpContext.Session.SetInt32("KullaniciId", kullanici.Id);

            // 7) Ad boşsa formu hiç doldurmamış (yeni kayıt) → forma, doluysa → profile
            if (string.IsNullOrEmpty(kullanici.Ad))
            {
                return RedirectToAction("BilgiForm");
            }
            return RedirectToAction("Profil");
        }
        [HttpGet] public IActionResult Giris() => View();


        [HttpPost]
        public IActionResult Giris(string mail, string sifre)
        {
            if (string.IsNullOrWhiteSpace(mail) || string.IsNullOrEmpty(sifre))
            {
                ViewBag.Mesaj = "Lütfen tüm alanları doldurunuz.";
                TempData["Hata"] = "Giris";
                return View();
            }
            mail.Trim().ToLowerInvariant();
            string hash = SHA256Olustur(sifre);
            var kullanici = db.Kullanici.FirstOrDefault(x => x.Email == mail && x.SifreHash == hash);
            if (kullanici == null)
            {
                TempData["Hata"] = "mail veyahut şifre hatalı karşim";
                return View();
            }
            return RedirectToAction("Profil");
        }
        [HttpGet]
        public IActionResult Dogrula()
        {
            if (HttpContext.Session.GetInt32("GeciciId") == null)
            {
                return RedirectToAction("Kayit");
            }
            else
            {
                return View();
            }
        }
        [HttpGet] public IActionResult BilgiForm()
        {
            int?id = HttpContext.Session.GetInt32("KullaniciId");
            if (id == null) RedirectToAction("Giris");

            var k = db.Kullanici.FirstOrDefault(x => x.Id == id);
            if(k == null) RedirectToAction("Giris");

            ViewBag.Ad = k.Ad; ViewBag.Soyad = k.Soyad; ViewBag.Telefon = k.Telefon;
            ViewBag.Adres = k.Adres; ViewBag.KisaBilgi = k.KisaBilgi;
            return View();
        }
        
        [HttpPost]
        public IActionResult BilgiKaydet(string ad, string soyad, string telefon, string adres, string kisaBilgi)
        {
            int? id = HttpContext.Session.GetInt32("KullaniciId");
            if (id == null) return RedirectToAction("Giris");

            var k = db.Kullanici.Find(id);
            if (k == null) return RedirectToAction("Giris");

            k.Ad = ad.Trim();              
            k.Soyad = soyad.Trim();
            k.Telefon = telefon.Trim();
            k.Adres = adres.Trim();
            k.Soyad = soyad.Trim();
            k.Telefon = telefon.Trim();
            k.Adres = adres.Trim();
            k.KisaBilgi = kisaBilgi.Trim();
            db.SaveChanges();

            TempData["Basari"] = "Bilgileriniz kaydedildi.";
            return RedirectToAction("Profil");
        }
        [HttpGet] public IActionResult Profil() => View();
    }
}
