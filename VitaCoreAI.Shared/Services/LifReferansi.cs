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
            ["Bulgur Pilavı"] = 4.5, ["Haşlanmış Yumurta"] = 0, ["Izgara Tavuk Göğsü"] = 0,
            ["Izgara Somon"] = 0, ["Fırın Somon"] = 0, ["Yoğurt (Yarım Yağlı)"] = 0,
            ["Süzme Yoğurt"] = 0, ["Süt (Yarım Yağlı)"] = 0, ["Sade Çay"] = 0
        };
        public static double? Bul(string ad) => Degerler.TryGetValue(ad.Trim(), out var v) ? v : null;
    }
}
