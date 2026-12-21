using System;
using System.Collections.Generic;
using System.Linq;

namespace VitaCoreAI.Shared.Services;

// Eğitim amaçlı, 2024 Adult Compendium of Physical Activities (19–59 yaş).
// https://pacompendium.com/adult-compendium/
// Değerler belirli aktivite tarifleri içindir, kişiye özel ölçüm değildir.
public record AktiviteTanimi(string Kod, string Tur, string Yogunluk, double? Met);

public static class AktiviteHesaplayici
{
    public static IReadOnlyList<AktiviteTanimi> Turler { get; } = Array.AsReadOnly(new AktiviteTanimi[]
    {
        new("17152", "Yürüyüş", "Yavaş, düz zemin", 2.8),
        new("17190", "Yürüyüş", "Orta tempo, düz zemin", 3.8),
        new("17200", "Yürüyüş", "Tempolu, düz zemin", 4.8),
        new("12028", "Koşu", "Hafif koşu, yaklaşık 6,4–6,8 km/sa", 6.5),
        new("12020", "Koşu", "Kendi temposunda jogging", 7.5),
        new("12045", "Koşu", "Yaklaşık 8,9–9,3 km/sa", 9.0),
        new("01015", "Bisiklet", "Rahat tempo", 4.3),
        new("01016", "Bisiklet", "Orta tempo", 7.0),
        new("01017", "Bisiklet", "Yoğun tempo", 9.0),
        new("02054", "Kuvvet antrenmanı", "Çeşitli hareketler, 8–15 tekrar", 3.5),
        new("02050", "Kuvvet antrenmanı", "Yoğun ağırlık çalışması", 6.0),
        new("18240", "Yüzme", "Serbest stil, rahat tempo", 5.8),
        new("18230", "Yüzme", "Serbest stil, hızlı tempo", 9.8),
        new("03040", "Dans", "Yavaş salon dansı", 3.0),
        new("03070", "Dans", "Çağdaş dans, genel", 3.8),
        new("02064", "Ev egzersizi", "Genel", 3.8),
        new("diger", "Diğer", "Referans bulunmuyor", null)
    });

    public static AktiviteTanimi? Bul(string? kod) => Turler.FirstOrDefault(t => t.Kod == kod);

    public static double? EnerjiTahmini(AktiviteTanimi tanim, int yas, double kiloKg, int dakika)
    {
        if (yas < 19 || yas > 59 || !double.IsFinite(kiloKg) || kiloKg < 30 || kiloKg > 350 || dakika < 1 || dakika > 300 || !tanim.Met.HasValue)
            return null;
        // Yaklaşık brüt enerji maliyeti, dinlenme harcamasını da içerir.
        // Kişisel kalori hedefinden düşülmez ve gıda hakkı olarak kullanılmaz.
        return Math.Round(tanim.Met.Value * kiloKg * dakika / 60.0, 1);
    }
}
