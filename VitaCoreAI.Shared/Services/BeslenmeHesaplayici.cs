using System;
using VitaCoreAI.Shared.Models;

namespace VitaCoreAI.Shared.Services
{
    public class BeslenmeHesaplayici
    {
        public void TumHedefleriHesaplaVeAta(Kullanici k)
        {
            // Mifflin-St Jeor Bazal Metabolizma Hızı (BMR)
            double bmr = k.Cinsiyet == "Erkek"
                ? (10 * k.KiloKg) + (6.25 * k.BoyCm) - (5 * k.Yas) + 5
                : (10 * k.KiloKg) + (6.25 * k.BoyCm) - (5 * k.Yas) - 161;

            double tdee = bmr * 1.375; // Hafif aktif yaşam katsayısı

            double hedefKalori = k.Hedef switch
            {
                "Kilo Verme" => tdee - 450,
                "Kilo Alma" => tdee + 400,
                _ => tdee
            };

            k.GunlukKaloriHedefi = Math.Max(1200, Math.Round(hedefKalori, 0));

            double proteinOran = k.Hedef == "Kilo Verme" ? 0.30 : (k.Hedef == "Kilo Alma" ? 0.25 : 0.22);
            double yagOran = 0.28;
            double karbOran = 1.0 - (proteinOran + yagOran);

            k.GunlukProteinHedefi = Math.Round((k.GunlukKaloriHedefi * proteinOran) / 4.0, 1);
            k.GunlukKarbonhidratHedefi = Math.Round((k.GunlukKaloriHedefi * karbOran) / 4.0, 1);
            k.GunlukYagHedefi = Math.Round((k.GunlukKaloriHedefi * yagOran) / 9.0, 1);
            k.GunlukLifHedefi = Math.Round((k.GunlukKaloriHedefi / 1000.0) * 14.0, 1);
            k.GunlukSuHedefiMl = Math.Round(k.KiloKg * 35.0, 0);
        }
    }
}