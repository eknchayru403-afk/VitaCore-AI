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
            // 1. Bazal Metabolizma Hızı (Mifflin-St Jeor) ve Günlük Kalori Hedefi
            double bmr = (10 * k.KiloKg) + (6.25 * k.BoyCm) - (5 * k.Yas);
            bmr += (k.Cinsiyet == "Erkek") ? 5 : -161;
            double gunlukIhtiyac = bmr * 1.375;

            k.GunlukKaloriHedefi = k.Hedef switch
            {
                "Kilo Verme" => Math.Round(gunlukIhtiyac - 400, 0),
                "Kilo Alma" => Math.Round(gunlukIhtiyac + 400, 0),
                _ => Math.Round(gunlukIhtiyac, 0)
            };

            // 2. Kişiye Özel Protein İhtiyacı (g) -> 1g Protein = 4 kcal
            double proteinCarpani = k.Hedef switch
            {
                "Kilo Verme" => 1.8,
                "Kilo Alma" => 2.0,
                _ => 1.5
            };
            k.GunlukProteinHedefi = Math.Round(k.KiloKg * proteinCarpani, 0);
            double proteinKalori = k.GunlukProteinHedefi * 4.0;

            // 3. Kişiye Özel Yağ İhtiyacı (g) -> 1g Yağ = 9 kcal
            double yagOrani = (k.Hedef == "Kilo Verme") ? 0.25 : 0.28;
            double yagKalori = k.GunlukKaloriHedefi * yagOrani;
            k.GunlukYagHedefi = Math.Round(yagKalori / 9.0, 0);

            // 4. Kişiye Özel Karbonhidrat İhtiyacı (g) -> Kalan kaloriden hesaplanır (1g Karb = 4 kcal)
            double kalanKarbKalori = Math.Max(200, k.GunlukKaloriHedefi - (proteinKalori + yagKalori));
            k.GunlukKarbonhidratHedefi = Math.Round(kalanKarbKalori / 4.0, 0);

            // 5. Kişiye Özel Lif İhtiyacı (g) -> Her 1000 kcal başına 14g
            k.GunlukLifHedefi = Math.Round((k.GunlukKaloriHedefi / 1000.0) * 14.0, 0);

            // 6. Kişiye Özel Su İhtiyacı (ml) -> Kilo başına 35 ml
            double temelSu = k.KiloKg * 35.0;
            if (k.Hedef != "Kilo Koruma") temelSu += 250; // Yağ yakımı veya kas sentezi için ek hidrasyon
            k.GunlukSuHedefiMl = Math.Round(temelSu / 50.0) * 50;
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