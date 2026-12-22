using System;
using System.Collections.Generic;
namespace VitaCoreAI.Shared.Services
{
    public static class LifReferansi
    {
        private static readonly Dictionary<string,double> Degerler = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Siyah Zeytin"] = 1.6, ["Yeşil Zeytin"] = 3.3, ["Yeşil Mercimek (Pişmiş)"] = 7.9, ["Tam Buğday Ekmeği"] = 7, ["Elma"] = 2.4, ["Muz"] = 2.6,
            ["Çiğ Badem"] = 12.5, ["Portakal"] = 2.2, ["Avokado"] = 6.7, ["Haşlanmış Brokoli"] = 3.3,
            ["Bulgur Pilavı"] = 4.5, ["Pirinç Pilavı"] = 0.4, ["Kuru Fasulye (Pişmiş)"] = 6.4, ["Omlet (Sade)"] = 0, ["Haşlanmış Yumurta"] = 0, ["Izgara Tavuk Göğsü"] = 0,
            ["Izgara Somon"] = 0, ["Fırın Somon"] = 0, ["Yoğurt (Yarım Yağlı)"] = 0,
            ["Süzme Yoğurt"] = 0, ["Süt (Yarım Yağlı)"] = 0, ["Sade Çay"] = 0,
            // USDA referans tablosu; sade ürünler, karışık tarif değil.
            ["Yulaf Ezmesi"] = 10.1, ["Çilek"] = 2.0, ["Ceviz İçi"] = 6.7,
            ["Nohut (Haşlanmış)"] = 7.6, ["Makarna (Haşlanmış)"] = 1.8,
            ["Beyaz Peynir (Az Yağlı)"] = 0, ["Beyaz Peynir (Tam Yağlı)"] = 0,
            ["Lor Peyniri"] = 0, ["Kaşar Peyniri"] = 0, ["Ayran"] = 0,
            ["Ton Balığı (Süzülmüş)"] = 0
        };
        public static double? Bul(string ad) => Degerler.TryGetValue(ad.Trim(), out var v) ? v : null;
    }
}

