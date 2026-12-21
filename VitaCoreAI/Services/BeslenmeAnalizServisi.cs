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
            return (ogunler.Sum(o => (o.Besin?.Lif100g ?? 0) * o.Gramaj / 100.0),
                ogunler.Count(o => o.Besin?.Lif100g == null));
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