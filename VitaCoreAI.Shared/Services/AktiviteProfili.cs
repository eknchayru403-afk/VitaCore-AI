using System;
namespace VitaCoreAI.Shared.Services
{
    public static class AktiviteProfili
    {
        public static readonly string[] Gunluk = { "Çoğunlukla oturuyorum", "Oturma ve ayakta durma karışık", "Çoğunlukla ayaktayım / yürüyorum", "Fiziksel olarak yoğun iş" };
        public static readonly string[] Spor = { "Düzenli egzersiz yok", "Haftada 1–2 gün", "Haftada 3–5 gün", "Haftada 6–7 gün" };
        public static bool Gecerli(int? hareket, int? spor) => hareket is >= 0 and <= 3 && spor is >= 0 and <= 3;
        // Educational approximation, not a clinical PAL questionnaire.
        public static double Katsayi(int? hareket, int? spor)
        {
            if (hareket is not int h || spor is not int s || !Gecerli(h, s)) throw new ArgumentException("Günlük hareket ve egzersiz sıklığı seçilmelidir.");
            return Math.Min(2.2, 1.4 + h * 0.2 + s * 0.1);
        }
        public static double Enerji(int yas, double boy, double kilo, string cinsiyet, int? hareket, int? spor)
        {
            if (yas < 18 || yas > 100 || !double.IsFinite(boy) || !double.IsFinite(kilo) || boy < 100 || boy > 250 || kilo < 30 || kilo > 350 || (cinsiyet != "Kadın" && cinsiyet != "Erkek"))
                throw new ArgumentException("Geçerli yetişkin profil bilgileri girilmelidir.");
            double bmr = 10 * kilo + 6.25 * boy - 5 * yas + (cinsiyet == "Erkek" ? 5 : -161);
            return Math.Round(bmr * Katsayi(hareket, spor));
        }
    }
}
