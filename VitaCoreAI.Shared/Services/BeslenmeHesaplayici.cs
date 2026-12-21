using System;
using VitaCoreAI.Shared.Models;

namespace VitaCoreAI.Shared.Services
{
    public class BeslenmeHesaplayici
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
    }
}