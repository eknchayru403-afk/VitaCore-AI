using Microsoft.EntityFrameworkCore;
using VitaCoreAI.API.Data;
using VitaCoreAI.API.Services;
using VitaCoreAI.Shared.DTOs;
using VitaCoreAI.Shared.Models;
using VitaCoreAI.Shared.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<ApiDbContext>(opt => opt.UseSqlite("Data Source=vitacore_cloud.db"));
builder.Services.AddHttpClient<GeminiApiServisi>().RedactLoggedHeaders(new[] { "x-goog-api-key" });
builder.Services.AddSingleton<AiOnizlemeDeposu>();
builder.Services.AddSingleton<BeslenmeHesaplayici>();



var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApiDbContext>();
    db.Database.EnsureCreated();
    var conn = db.Database.GetDbConnection();
    await conn.OpenAsync();
    try {
        foreach (var (table, column, type) in new[] { ("Kullanicilar", "GunlukHareket", "INTEGER"), ("Kullanicilar", "EgzersizSikligi", "INTEGER"), ("Besinler", "Lif100g", "REAL"), ("AktiviteVeSuKayitlari", "AdimSayisi", "INTEGER"), ("AktiviteVeSuKayitlari", "AktiviteKodu", "TEXT"), ("AktiviteVeSuKayitlari", "Yogunluk", "TEXT"), ("AktiviteVeSuKayitlari", "Met", "REAL"), ("AktiviteVeSuKayitlari", "TahminiEnerjiKcal", "REAL") }) {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"PRAGMA table_info({table})";
            bool exists = false;
            using (var reader = await cmd.ExecuteReaderAsync()) while (await reader.ReadAsync()) if (reader.GetString(1) == column) exists = true;
            if (!exists) { cmd.CommandText = $"ALTER TABLE {table} ADD COLUMN {column} {type} NULL"; await cmd.ExecuteNonQueryAsync(); }
        }
    } finally { await conn.CloseAsync(); }
    var katalog = new List<Besin> {
        new Besin { Ad = "Haşlanmış Yumurta", Kategori = "Kahvaltılık", Kalori100g = 155, Protein100g = 13.0, Karbonhidrat100g = 1.1, Yag100g = 11.0 },
        new Besin { Ad = "Omlet (Sade)", Kategori = "Kahvaltılık", Kalori100g = 154, Protein100g = 10.6, Karbonhidrat100g = 0.7, Yag100g = 11.7 },
        new Besin { Ad = "Beyaz Peynir (Tam Yağlı)", Kategori = "Kahvaltılık", Kalori100g = 289, Protein100g = 17.5, Karbonhidrat100g = 1.5, Yag100g = 23.0 },
        new Besin { Ad = "Lor Peyniri", Kategori = "Kahvaltılık", Kalori100g = 98, Protein100g = 11.1, Karbonhidrat100g = 3.4, Yag100g = 4.3 },
        new Besin { Ad = "Kaşar Peyniri", Kategori = "Kahvaltılık", Kalori100g = 353, Protein100g = 27.0, Karbonhidrat100g = 1.4, Yag100g = 26.6 },
        new Besin { Ad = "Siyah Zeytin", Kategori = "Kahvaltılık", Kalori100g = 115, Protein100g = 0.8, Karbonhidrat100g = 6.3, Yag100g = 10.7 },
        new Besin { Ad = "Yeşil Zeytin", Kategori = "Kahvaltılık", Kalori100g = 145, Protein100g = 1.0, Karbonhidrat100g = 3.8, Yag100g = 15.3 },
        new Besin { Ad = "Tam Buğday Ekmeği", Kategori = "Tahıl", Kalori100g = 247, Protein100g = 13.0, Karbonhidrat100g = 41.0, Yag100g = 3.4 },
        new Besin { Ad = "Yulaf Ezmesi", Kategori = "Tahıl", Kalori100g = 389, Protein100g = 16.9, Karbonhidrat100g = 66.3, Yag100g = 6.9 },
        new Besin { Ad = "Izgara Tavuk Göğsü", Kategori = "Ana Yemek", Kalori100g = 165, Protein100g = 31.0, Karbonhidrat100g = 0.0, Yag100g = 3.6 },
        new Besin { Ad = "Izgara Köfte", Kategori = "Ana Yemek", Kalori100g = 250, Protein100g = 19.5, Karbonhidrat100g = 4.2, Yag100g = 17.0 },
        new Besin { Ad = "Fırın Somon", Kategori = "Ana Yemek", Kalori100g = 208, Protein100g = 20.4, Karbonhidrat100g = 0.0, Yag100g = 13.4 },
        new Besin { Ad = "Ton Balığı (Süzülmüş)", Kategori = "Ana Yemek", Kalori100g = 116, Protein100g = 25.5, Karbonhidrat100g = 0.0, Yag100g = 0.8 },
        new Besin { Ad = "Kuru Fasulye (Pişmiş)", Kategori = "Bakliyat", Kalori100g = 127, Protein100g = 8.7, Karbonhidrat100g = 22.8, Yag100g = 0.5 },
        new Besin { Ad = "Nohut (Haşlanmış)", Kategori = "Bakliyat", Kalori100g = 164, Protein100g = 8.9, Karbonhidrat100g = 27.4, Yag100g = 2.6 },
        new Besin { Ad = "Yeşil Mercimek (Pişmiş)", Kategori = "Bakliyat", Kalori100g = 116, Protein100g = 9.0, Karbonhidrat100g = 20.1, Yag100g = 0.4 },
        new Besin { Ad = "Mercimek Çorbası", Kategori = "Çorba", Kalori100g = 75, Protein100g = 4.2, Karbonhidrat100g = 11.5, Yag100g = 1.4 },
        new Besin { Ad = "Ezogelin Çorbası", Kategori = "Çorba", Kalori100g = 82, Protein100g = 3.8, Karbonhidrat100g = 12.8, Yag100g = 1.8 },
        new Besin { Ad = "Tarhana Çorbası", Kategori = "Çorba", Kalori100g = 90, Protein100g = 3.5, Karbonhidrat100g = 14.0, Yag100g = 2.1 },
        new Besin { Ad = "Bulgur Pilavı", Kategori = "Tahıl", Kalori100g = 83, Protein100g = 3.1, Karbonhidrat100g = 18.6, Yag100g = 0.2 },
        new Besin { Ad = "Pirinç Pilavı (Tereyağlı)", Kategori = "Tahıl", Kalori100g = 145, Protein100g = 2.7, Karbonhidrat100g = 25.4, Yag100g = 3.5 },
        new Besin { Ad = "Makarna (Haşlanmış)", Kategori = "Tahıl", Kalori100g = 131, Protein100g = 5.0, Karbonhidrat100g = 25.0, Yag100g = 1.1 },
        new Besin { Ad = "Yoğurt (Yarım Yağlı)", Kategori = "Süt Ürünleri", Kalori100g = 61, Protein100g = 3.5, Karbonhidrat100g = 4.7, Yag100g = 3.3 },
        new Besin { Ad = "Süzme Yoğurt", Kategori = "Süt Ürünleri", Kalori100g = 97, Protein100g = 9.0, Karbonhidrat100g = 3.6, Yag100g = 5.0 },
        new Besin { Ad = "Ayran", Kategori = "İçecek", Kalori100g = 37, Protein100g = 1.8, Karbonhidrat100g = 2.6, Yag100g = 2.0 },
        new Besin { Ad = "Süt (Yarım Yağlı)", Kategori = "Süt Ürünleri", Kalori100g = 46, Protein100g = 3.3, Karbonhidrat100g = 4.8, Yag100g = 1.5 },
        new Besin { Ad = "Mevsim Salata (Zeytinyağlı)", Kategori = "Sebze", Kalori100g = 45, Protein100g = 1.1, Karbonhidrat100g = 4.5, Yag100g = 2.6 },
        new Besin { Ad = "Zeytinyağlı Taze Fasulye", Kategori = "Sebze", Kalori100g = 68, Protein100g = 1.8, Karbonhidrat100g = 7.2, Yag100g = 3.6 },
        new Besin { Ad = "Haşlanmış Brokoli", Kategori = "Sebze", Kalori100g = 35, Protein100g = 2.4, Karbonhidrat100g = 7.2, Yag100g = 0.4 },
        new Besin { Ad = "Muz", Kategori = "Meyve", Kalori100g = 89, Protein100g = 1.1, Karbonhidrat100g = 22.8, Yag100g = 0.3 },
        new Besin { Ad = "Elma", Kategori = "Meyve", Kalori100g = 52, Protein100g = 0.3, Karbonhidrat100g = 13.8, Yag100g = 0.2 },
        new Besin { Ad = "Portakal", Kategori = "Meyve", Kalori100g = 47, Protein100g = 0.9, Karbonhidrat100g = 11.8, Yag100g = 0.1 },
        new Besin { Ad = "Çilek", Kategori = "Meyve", Kalori100g = 32, Protein100g = 0.7, Karbonhidrat100g = 7.7, Yag100g = 0.3 },
        new Besin { Ad = "Çiğ Badem", Kategori = "Kuruyemiş", Kalori100g = 579, Protein100g = 21.2, Karbonhidrat100g = 21.6, Yag100g = 49.9 },
        new Besin { Ad = "Ceviz İçi", Kategori = "Kuruyemiş", Kalori100g = 654, Protein100g = 15.2, Karbonhidrat100g = 13.7, Yag100g = 65.2 },
        new Besin { Ad = "Avokado", Kategori = "Meyve", Kalori100g = 160, Protein100g = 2.0, Karbonhidrat100g = 8.5, Yag100g = 14.7 },
    };
    var adlar = (await db.Besinler.Select(b => b.Ad).ToListAsync()).ToHashSet(StringComparer.OrdinalIgnoreCase);
    foreach (var b in katalog) if (adlar.Add(b.Ad)) { b.Lif100g = LifReferansi.Bul(b.Ad); db.Besinler.Add(b); }
    foreach (var b in await db.Besinler.Where(b => b.Lif100g == null).ToListAsync()) b.Lif100g = LifReferansi.Bul(b.Ad);
    await db.SaveChangesAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseDefaultFiles();
app.UseStaticFiles();

// 1. KULLANICILAR
app.MapGet("/api/kullanicilar", async (ApiDbContext db) => await db.Kullanicilar.ToListAsync());

app.MapPost("/api/kullanicilar", async (Kullanici k, ApiDbContext db, BeslenmeHesaplayici hesaplayici) =>
{
    if (string.IsNullOrWhiteSpace(k.AdSoyad) || k.Yas < 18 || k.Yas > 100 || k.BoyCm < 100 || k.BoyCm > 250 || k.KiloKg < 30 || k.KiloKg > 350) return Results.BadRequest("Geçersiz profil bilgileri.");
    if (!AktiviteProfili.Gecerli(k.GunlukHareket, k.EgzersizSikligi)) return Results.BadRequest("Aktivite bilgileri gerekli.");
    try { hesaplayici.TumHedefleriHesaplaVeAta(k); } catch (ArgumentException ex) { return Results.BadRequest(ex.Message); }
    db.Kullanicilar.Add(k);
    await db.SaveChangesAsync();
    return Results.Ok(k);
});

app.MapPut("/api/kullanicilar/{id:int}/aktivite-profili", async (int id, AktiviteProfiliDto istek, ApiDbContext db, BeslenmeHesaplayici hesaplayici) =>
{
    var k = await db.Kullanicilar.FindAsync(id);
    if (k == null) return Results.NotFound();
    if (!AktiviteProfili.Gecerli(istek.GunlukHareket, istek.EgzersizSikligi)) return Results.BadRequest("Aktivite bilgileri gerekli.");
    k.GunlukHareket = istek.GunlukHareket; k.EgzersizSikligi = istek.EgzersizSikligi;
    try { hesaplayici.TumHedefleriHesaplaVeAta(k); } catch (ArgumentException ex) { return Results.BadRequest(ex.Message); }
    await db.SaveChangesAsync();
    return Results.Ok(k);
});

// 2. GÜNLÜK ÖZET & DASHBOARD VERİSİ
app.MapGet("/api/ozet/{kullaniciId:int}", async (int kullaniciId, DateTime? tarih, ApiDbContext db) =>
{
    var gun = (tarih ?? DateTime.Today).Date;
    var kullanici = await db.Kullanicilar.FindAsync(kullaniciId);
    if (kullanici == null) return Results.NotFound("Kullanıcı bulunamadı.");

    var ogunler = await db.OgunKayitlari
        .Include(o => o.Besin)
        .Where(o => o.KullaniciId == kullaniciId && o.Tarih.Date == gun)
        .ToListAsync();

    var aktiviteler = await db.AktiviteVeSuKayitlari
        .Where(a => a.KullaniciId == kullaniciId && a.Tarih.Date == gun)
        .ToListAsync();

    if (!AktiviteProfili.Gecerli(kullanici.GunlukHareket, kullanici.EgzersizSikligi)) { kullanici.GunlukKaloriHedefi = 0; kullanici.GunlukProteinHedefi = 0; kullanici.GunlukKarbonhidratHedefi = 0; kullanici.GunlukYagHedefi = 0; kullanici.GunlukLifHedefi = 0; }
    var ozet = new GunlukOzetDto
    {
        Kullanici = kullanici,
        Tarih = gun,
        AlinanKalori = Math.Round(ogunler.Sum(o => o.ToplamKalori), 1),
        ToplamProtein = Math.Round(ogunler.Sum(o => (o.Besin?.Protein100g ?? 0) * o.Gramaj / 100.0), 1),
        ToplamKarbonhidrat = Math.Round(ogunler.Sum(o => (o.Besin?.Karbonhidrat100g ?? 0) * o.Gramaj / 100.0), 1),
        ToplamYag = Math.Round(ogunler.Sum(o => (o.Besin?.Yag100g ?? 0) * o.Gramaj / 100.0), 1),
        ToplamLif = Math.Round(ogunler.Sum(o => (o.Besin?.Lif100g ?? 0) * o.Gramaj / 100.0), 1),
        EksikLifKaydi = ogunler.Count(o => o.Besin?.Lif100g == null),
        IcilenSuMl = aktiviteler.Sum(a => a.IcilenSuMl),
        YakilanKalori = Math.Round(aktiviteler.Sum(a => a.YakilanKaloriHesapla()), 1),
        ToplamAdim = aktiviteler.Where(a => a.AdimSayisi.HasValue).OrderByDescending(a => a.Id).FirstOrDefault()?.AdimSayisi,
        ToplamEgzersizDakika = aktiviteler.Sum(a => a.SureDakika),
        AktiviteKayitlari = aktiviteler.OrderByDescending(a => a.Id).ToList(),
        Ogunler = ogunler
    };

    return Results.Ok(ozet);
});

// 3. BESİNLER & MANUEL ÖĞÜN / SU / EGZERSİZ
app.MapGet("/api/besinler", async (ApiDbContext db) => await db.Besinler.OrderBy(b => b.Ad).ToListAsync());

// Web ve mobil uyumlu arayüzden, etiketteki bilinen değerlerle besin ekleme.
app.MapPost("/api/besinler", async (YeniBesinDto istek, ApiDbContext db) =>
{
    var ad = istek.Ad?.Trim();
    var kategori = istek.Kategori?.Trim();
    if (string.IsNullOrWhiteSpace(ad) || ad.Length > 100 || string.IsNullOrWhiteSpace(kategori) || kategori.Length > 60)
        return Results.BadRequest("Besin adı ve kategori gereklidir.");
    if (!GecerliBesinDegeri(istek.Kalori100g, 1000) || !GecerliBesinDegeri(istek.Protein100g, 100) ||
        !GecerliBesinDegeri(istek.Karbonhidrat100g, 100) || !GecerliBesinDegeri(istek.Yag100g, 100) ||
        (istek.Lif100g.HasValue && !GecerliBesinDegeri(istek.Lif100g, 100)))
        return Results.BadRequest("100 gram için geçerli besin değerleri giriniz; bilinmeyen lif boş bırakılabilir.");

    var adlar = await db.Besinler.Select(b => b.Ad).ToListAsync();
    var karsilastirici = StringComparer.Create(System.Globalization.CultureInfo.GetCultureInfo("tr-TR"), true);
    if (adlar.Any(x => karsilastirici.Equals(x.Trim(), ad)))
        return Results.BadRequest("Bu adla kayıtlı bir besin zaten var. Katalogdan seçiniz.");

    var besin = new Besin
    {
        Ad = ad, Kategori = kategori,
        Kalori100g = istek.Kalori100g.GetValueOrDefault(),
        Protein100g = istek.Protein100g.GetValueOrDefault(),
        Karbonhidrat100g = istek.Karbonhidrat100g.GetValueOrDefault(),
        Yag100g = istek.Yag100g.GetValueOrDefault(), Lif100g = istek.Lif100g
    };
    db.Besinler.Add(besin);
    await db.SaveChangesAsync();
    return Results.Ok(besin);
});


app.MapPost("/api/ogunler", async (OgunKaydi kayit, ApiDbContext db) =>
{
    var besin = await db.Besinler.FindAsync(kayit.BesinId);
    if (besin == null || !await db.Kullanicilar.AnyAsync(k => k.Id == kayit.KullaniciId) || !double.IsFinite(kayit.Gramaj) || kayit.Gramaj <= 0 || kayit.Gramaj > 5000) return Results.BadRequest("Geçersiz öğün.");
    kayit.ToplamKalori = Math.Round((besin.Kalori100g * kayit.Gramaj) / 100.0, 1);

    kayit.Tarih = kayit.Tarih.Date;
    db.OgunKayitlari.Add(kayit);
    await db.SaveChangesAsync();
    return Results.Ok(kayit);
});

app.MapDelete("/api/ogunler/{id:int}", async (int id, ApiDbContext db) =>
{
    var kayit = await db.OgunKayitlari.FindAsync(id);
    if (kayit == null) return Results.NotFound();
    db.OgunKayitlari.Remove(kayit);
    await db.SaveChangesAsync();
    return Results.Ok();
});

app.MapGet("/api/aktivite-turleri", () => AktiviteHesaplayici.Turler);

app.MapPost("/api/aktivite", async (AktiviteIstegiDto istek, ApiDbContext db) =>
{
    var kullanici = await db.Kullanicilar.FindAsync(istek.KullaniciId);
    if (kullanici == null || istek.Tarih == default) return Results.BadRequest("Geçerli profil ve tarih seçiniz.");
    var gun = istek.Tarih.Date;
    double su = istek.IcilenSuMl ?? 0;
    int sure = istek.SureDakika ?? 0;
    if (!double.IsFinite(su) || su < 0 || su > 3000 || sure < 0 || sure > 300 ||
        (istek.AdimSayisi.HasValue && (istek.AdimSayisi.Value < 0 || istek.AdimSayisi.Value > 100000)))
        return Results.BadRequest("Geçersiz aktivite verisi.");
    var kayit = new AktiviteVeSuKaydi { KullaniciId = kullanici.Id, Tarih = gun, DakikaBasiKalori = 0 };
    if (istek.AdimSayisi is int adim)
    {
        if (su != 0 || sure != 0 || !string.IsNullOrWhiteSpace(istek.AktiviteKodu))
            return Results.BadRequest("Adım sayısını ayrı kaydediniz.");
        // Günlük toplam tekrar girildiğinde önceki toplamı değiştir, üstüne ekleme.
        var onceki = await db.AktiviteVeSuKayitlari.Where(a => a.KullaniciId == kullanici.Id && a.Tarih.Date == gun && a.AdimSayisi != null).OrderByDescending(a => a.Id).FirstOrDefaultAsync();
        if (onceki != null) { onceki.AdimSayisi = adim; await db.SaveChangesAsync(); return Results.Ok(onceki); }
        kayit.AdimSayisi = adim; kayit.EgzersizAdi = "Günlük adım";
    }
    else if (su > 0)
    {
        if (sure != 0 || !string.IsNullOrWhiteSpace(istek.AktiviteKodu)) return Results.BadRequest("Su kaydını ayrı yapınız.");
        kayit.IcilenSuMl = su;
    }
    else
    {
        if (sure < 1) return Results.BadRequest("Egzersiz süresi gereklidir.");
        var tanim = AktiviteHesaplayici.Bul(istek.AktiviteKodu);
        if (tanim == null) return Results.BadRequest("Aktivite türü ve yoğunluğunu seçiniz.");
        string? ozelAd = istek.EgzersizAdi?.Trim();
        if (tanim.Kod == "diger" && (string.IsNullOrWhiteSpace(ozelAd) || ozelAd.Length > 100))
            return Results.BadRequest("Diğer aktivitenin adını giriniz.");
        kayit.AktiviteKodu = tanim.Kod;
        kayit.EgzersizAdi = tanim.Kod == "diger" ? ozelAd! : tanim.Tur;
        kayit.Yogunluk = tanim.Yogunluk; kayit.SureDakika = sure; kayit.Met = tanim.Met;
        kayit.TahminiEnerjiKcal = AktiviteHesaplayici.EnerjiTahmini(tanim, kullanici.Yas, kullanici.KiloKg, sure);
    }
    db.AktiviteVeSuKayitlari.Add(kayit);
    await db.SaveChangesAsync();
    return Results.Ok(kayit);
});

app.MapDelete("/api/aktivite/{id:int}", async (int id, int kullaniciId, ApiDbContext db) =>
{
    var kayit = await db.AktiviteVeSuKayitlari.FirstOrDefaultAsync(a => a.Id == id && a.KullaniciId == kullaniciId);
    if (kayit == null) return Results.NotFound();
    db.AktiviteVeSuKayitlari.Remove(kayit);
    await db.SaveChangesAsync();
    return Results.Ok();
});

// 4. Metin analizi: sadece önizleme, kullanıcı onayı olmadan DB'ye yazılmaz.
app.MapPost("/api/ai/metin-analiz", async (MetinAnalizIstegiDto istek, ApiDbContext db, GeminiApiServisi ai, AiOnizlemeDeposu depo, CancellationToken ct) =>
{
    if (!await db.Kullanicilar.AnyAsync(k => k.Id == istek.KullaniciId, ct) || istek.Tarih == default || string.IsNullOrWhiteSpace(istek.Metin) || istek.Metin.Length > 1200)
        return Results.BadRequest("Geçerli örnek metin, profil ve tarih gerekli.");
    try { var sonuc = await ai.MetindenOgunAyristirAsync(istek.Metin, ct); return Results.Ok(new { analizId = depo.Ekle(istek.KullaniciId, istek.Tarih, "AI Metin", sonuc), sonuclar = sonuc }); }
    catch (GeminiApiHatasi ex) { return Results.Json(new { mesaj = ex.Message }, statusCode: ex.DurumKodu); }
});

// 5. Görsel analizi: boyut ve biçim kontrolü, önizleme.
app.MapPost("/api/ai/gorsel-analiz", async (GorselAnalizIstegiDto istek, ApiDbContext db, GeminiApiServisi ai, AiOnizlemeDeposu depo, CancellationToken ct) =>
{
    if (!await db.Kullanicilar.AnyAsync(k => k.Id == istek.KullaniciId, ct) || istek.Tarih == default || string.IsNullOrWhiteSpace(istek.Base64Gorsel) ||
        istek.Base64Gorsel.Length > 5_600_000 || istek.MimeType is not ("image/jpeg" or "image/png" or "image/webp")) return Results.BadRequest("Geçerli JPEG, PNG veya WebP örnek görseli gerekli (en fazla 4 MB).");
    byte[] bytes;
    try { bytes = Convert.FromBase64String(istek.Base64Gorsel); } catch (FormatException) { return Results.BadRequest("Geçersiz fotoğraf verisi."); }
    if (bytes.Length == 0 || bytes.Length > 4 * 1024 * 1024) return Results.BadRequest("Görsel boyutu geçersiz.");
    try { var sonuc = await ai.GorseldenOgunTaniAsync(istek.Base64Gorsel, istek.MimeType, ct); return Results.Ok(new { analizId = depo.Ekle(istek.KullaniciId, istek.Tarih, "AI Kamera", sonuc), sonuclar = sonuc }); }
    catch (GeminiApiHatasi ex) { return Results.Json(new { mesaj = ex.Message }, statusCode: ex.DurumKodu); }
});

// 6. Tarif asistanı, kişisel diyet veya kalori kotası önermez.
app.MapPost("/api/ai/tarif", async (TarifIstegiDto istek, GeminiApiServisi ai, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(istek.Malzemeler) || istek.Malzemeler.Length > 600) return Results.BadRequest("Malzemeleri giriniz.");
    string prompt = $"Genel yemek tarifi asistanısın. Malzemeler: {istek.Malzemeler}. Kalori sınırı veya kilo değiştirme önerisi vermeden pratik bir tarif yaz. Markdown işaretleri kullanma; başlık, malzemeler ve adımlar düz metin olsun.";
    try { return Results.Ok(new { yanit = await ai.DiyetisyenVeTarifAnaliziAsync(prompt, ct) }); }
    catch (GeminiApiHatasi ex) { return Results.Json(new { mesaj = ex.Message }, statusCode: ex.DurumKodu); }
});

// 7. Önizlemede seçilen öğünleri tek bir transaction içinde, yalnızca bir kez kaydet.
app.MapPost("/api/ai/onayla", async (AiOnayDto istek, ApiDbContext db, AiOnizlemeDeposu depo, CancellationToken ct) =>
{
    if (!await db.Kullanicilar.AnyAsync(k => k.Id == istek.KullaniciId, ct)) return Results.BadRequest("Profil bulunamadı.");
    var bekleyen = depo.Al(istek.AnalizId, istek.KullaniciId, istek.Tarih, istek.SeciliIndeksler);
    if (bekleyen == null) return Results.BadRequest("Önizleme süresi dolmuş, daha önce kaydedilmiş veya seçim geçersiz. Yeniden analiz edin.");
    try
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        await AiSonuclariniKaydet(db, bekleyen.KullaniciId, bekleyen.Tarih, bekleyen.Kategori, bekleyen.Sonuclar, ct);
        await tx.CommitAsync(ct);
        return Results.Ok(new { kaydedilen = bekleyen.Sonuclar.Count });
    }
    catch (DbUpdateException)
    { return Results.Json(new { mesaj = "Öğünler kaydedilemedi. İşlem geri alındı. Yeniden analiz edin." }, statusCode: 500); }
});

app.Run();

static async Task AiSonuclariniKaydet(ApiDbContext db, int kullaniciId, DateTime tarih, string kategori, List<AyristirilmisOgunDto> sonuclar, CancellationToken ct)
{
    var katalog = await db.Besinler.ToListAsync(ct);
    var comparer = StringComparer.Create(System.Globalization.CultureInfo.GetCultureInfo("tr-TR"), true);
    foreach (var item in sonuclar)
    {
        var besin = katalog.FirstOrDefault(b => comparer.Equals(b.Ad.Trim(), item.BesinAdi));
        if (besin == null)
        {
            double oran = 100.0 / item.Gramaj;
            besin = new Besin
            {
                Ad = item.BesinAdi, Kategori = kategori,
                Kalori100g = Math.Round(item.Kalori * oran, 1), Protein100g = Math.Round(item.Protein * oran, 1),
                Karbonhidrat100g = Math.Round(item.Karbonhidrat * oran, 1), Yag100g = Math.Round(item.Yag * oran, 1),
                Lif100g = LifReferansi.Bul(item.BesinAdi) ?? (item.Lif is double l ? Math.Round(l * oran, 1) : null)
            };
            db.Besinler.Add(besin); katalog.Add(besin);
        }
        db.OgunKayitlari.Add(new OgunKaydi
        {
            KullaniciId = kullaniciId, Besin = besin, OgunTipi = item.OgunTipi, Gramaj = item.Gramaj,
            ToplamKalori = Math.Round(besin.Kalori100g * item.Gramaj / 100, 1), Tarih = tarih
        });
    }
    await db.SaveChangesAsync(ct);
}

static bool GecerliBesinDegeri(double? deger, double ustSinir) =>
    deger is double v && double.IsFinite(v) && v >= 0 && v <= ustSinir;

record YeniBesinDto(string? Ad, string? Kategori, double? Kalori100g, double? Protein100g,
    double? Karbonhidrat100g, double? Yag100g, double? Lif100g);

record AktiviteIstegiDto(int KullaniciId, DateTime Tarih, double? IcilenSuMl, int? SureDakika,
    string? AktiviteKodu, int? AdimSayisi, string? EgzersizAdi);

record AiOnayDto(Guid AnalizId, int KullaniciId, DateTime Tarih, int[]? SeciliIndeksler);
