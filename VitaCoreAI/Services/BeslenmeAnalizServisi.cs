using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using VitaCoreAI.Data;
using VitaCoreAI.Entities;

namespace VitaCoreAI.Services
{
    public class BeslenmeAnalizServisi
    {
        // Mifflin-St Jeor formülü ile Bazal Metabolizma Hızı (BMR) ve hedef kalorisi hesaplama
        public double HedefKaloriHesapla(Kullanici k)
        {
            double bmr = (10 * k.KiloKg) + (6.25 * k.BoyCm) - (5 * k.Yas);
            bmr += (k.Cinsiyet == "Erkek") ? 5 : -161;

            double gunlukIhtiyac = bmr * 1.375; // Hafif aktif yaşam çarpanı

            return k.Hedef switch
            {
                "Kilo Verme" => Math.Round(gunlukIhtiyac - 400, 0),
                "Kilo Alma" => Math.Round(gunlukIhtiyac + 400, 0),
                _ => Math.Round(gunlukIhtiyac, 0)
            };
        }

        public List<OgunKaydi> TariheGoreOgunleriGetir(AppDbContext db, int kullaniciId, DateTime tarih)
        {
            return db.OgunKayitlari
                .Include(o => o.Besin)
                .Where(o => o.KullaniciId == kullaniciId && o.Tarih.Date == tarih.Date)
                .OrderByDescending(o => o.Id)
                .ToList();
        }

        public (double Kalori, double Protein, double Karb, double Yag) GunlukMakrolariHesapla(List<OgunKaydi> ogunler)
        {
            double kalori = 0, protein = 0, karb = 0, yag = 0;

            foreach (var o in ogunler)
            {
                kalori += o.ToplamKalori;
                if (o.Besin != null)
                {
                    double oran = o.Gramaj / 100.0;
                    protein += o.Besin.Protein100g * oran;
                    karb += o.Besin.Karbonhidrat100g * oran;
                    yag += o.Besin.Yag100g * oran;
                }
            }

            return (Math.Round(kalori, 1), Math.Round(protein, 1), Math.Round(karb, 1), Math.Round(yag, 1));
        }
    }
}