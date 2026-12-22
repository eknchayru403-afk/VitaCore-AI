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
        public void TumHedefleriHesaplaVeAta(Kullanici k)
        {
            k.GunlukKaloriHedefi = VitaCoreAI.Shared.Services.AktiviteProfili.Enerji(k.Yas, k.BoyCm, k.KiloKg, k.Cinsiyet, k.GunlukHareket, k.EgzersizSikligi);
            // Maintenance estimate only; weight-change intent is recorded, not a prescription.
            k.GunlukProteinHedefi = Math.Round(k.GunlukKaloriHedefi * 0.20 / 4, 1);
            k.GunlukKarbonhidratHedefi = Math.Round(k.GunlukKaloriHedefi * 0.50 / 4, 1);
            k.GunlukYagHedefi = Math.Round(k.GunlukKaloriHedefi * 0.30 / 9, 1);
            k.GunlukLifHedefi = Math.Round(k.GunlukKaloriHedefi / 1000 * 14, 1);
            k.GunlukSuHedefiMl = Math.Round(k.KiloKg * 35 / 50) * 50;
        }

        public double HedefKaloriHesapla(Kullanici k)
        {
            TumHedefleriHesaplaVeAta(k);
            return k.GunlukKaloriHedefi;
        }

        public List<OgunKaydi> TariheGoreOgunleriGetir(AppDbContext db, int kullaniciId, DateTime tarih)
        {
            return db.OgunKayitlari
                .Include(o => o.Besin)
                .Where(o => o.KullaniciId == kullaniciId && o.Tarih.Date == tarih.Date)
                .OrderByDescending(o => o.Id)
                .ToList();
        }

        public (double BilinenLif, int EksikKayit) GunlukLifHesapla(List<OgunKaydi> ogunler)
        {
            return (ogunler.Sum(o => o.LifHesapla() ?? 0),
                ogunler.Count(o => o.LifHesapla() == null));
        }

        public (double Kalori, double Protein, double Karb, double Yag) GunlukMakrolariHesapla(List<OgunKaydi> ogunler)
        {
            double kalori = 0, protein = 0, karb = 0, yag = 0;

            foreach (var o in ogunler)
            {
                kalori += o.ToplamKalori;
                protein += o.ProteinHesapla() ?? 0;
                karb += o.KarbonhidratHesapla() ?? 0;
                yag += o.YagHesapla() ?? 0;
            }

            return (Math.Round(kalori, 1), Math.Round(protein, 1), Math.Round(karb, 1), Math.Round(yag, 1));
        }
    }
}