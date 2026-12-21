using Microsoft.EntityFrameworkCore;
using VitaCoreAI.API.Data;
using VitaCoreAI.API.Services;
using VitaCoreAI.Shared.DTOs;
using VitaCoreAI.Shared.Models;
using VitaCoreAI.Shared.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<ApiDbContext>(opt => opt.UseSqlite("Data Source=vitacore_cloud.db"));
builder.Services.AddHttpClient<GeminiApiServisi>();
builder.Services.AddSingleton<BeslenmeHesaplayici>();

builder.Services.AddCors(opt => opt.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApiDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();

// 1. KULLANICILAR
app.MapGet("/api/kullanicilar", async (ApiDbContext db) => await db.Kullanicilar.ToListAsync());

app.MapPost("/api/kullanicilar", async (Kullanici k, ApiDbContext db, BeslenmeHesaplayici hesaplayici) =>
{
    hesaplayici.TumHedefleriHesaplaVeAta(k);
    db.Kullanicilar.Add(k);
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

    var ozet = new GunlukOzetDto
    {
        Kullanici = kullanici,
        Tarih = gun,
        AlinanKalori = Math.Round(ogunler.Sum(o => o.ToplamKalori), 1),
        ToplamProtein = Math.Round(ogunler.Sum(o => (o.Besin?.Protein100g ?? 0) * o.Gramaj / 100.0), 1),
        ToplamKarbonhidrat = Math.Round(ogunler.Sum(o => (o.Besin?.Karbonhidrat100g ?? 0) * o.Gramaj / 100.0), 1),
        ToplamYag = Math.Round(ogunler.Sum(o => (o.Besin?.Yag100g ?? 0) * o.Gramaj / 100.0), 1),
        IcilenSuMl = aktiviteler.Sum(a => a.IcilenSuMl),
        YakilanKalori = Math.Round(aktiviteler.Sum(a => a.YakilanKaloriHesapla()), 1),
        Ogunler = ogunler
    };

    return Results.Ok(ozet);
});

// 3. BESİNLER & MANUEL ÖĞÜN / SU / EGZERSİZ
app.MapGet("/api/besinler", async (ApiDbContext db) => await db.Besinler.OrderBy(b => b.Ad).ToListAsync());

app.MapPost("/api/ogunler", async (OgunKaydi kayit, ApiDbContext db) =>
{
    var besin = await db.Besinler.FindAsync(kayit.BesinId);
    if (besin != null)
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

app.MapPost("/api/aktivite", async (AktiviteVeSuKaydi kayit, ApiDbContext db) =>
{
    kayit.Tarih = kayit.Tarih.Date;
    db.AktiviteVeSuKayitlari.Add(kayit);
    await db.SaveChangesAsync();
    return Results.Ok(kayit);
});

// 4. AI DOĞAL DİL ÖĞÜN ANALİZİ
app.MapPost("/api/ai/metin-analiz", async (MetinAnalizIstegiDto istek, ApiDbContext db, GeminiApiServisi ai) =>
{
    var sonuclar = await ai.MetindenOgunAyristirAsync(istek.Metin);
    await AiSonuclariniKaydet(db, istek.KullaniciId, istek.Tarih.Date, "AI Metin", sonuclar);
    return Results.Ok(sonuclar);
});

// 5. AI VISION FOTOĞRAF / KAMERA ANALİZİ
app.MapPost("/api/ai/gorsel-analiz", async (GorselAnalizIstegiDto istek, ApiDbContext db, GeminiApiServisi ai) =>
{
    var sonuclar = await ai.GorseldenOgunTaniAsync(istek.Base64Gorsel, istek.MimeType);
    await AiSonuclariniKaydet(db, istek.KullaniciId, istek.Tarih.Date, "AI Kamera", sonuclar);
    return Results.Ok(sonuclar);
});

// 6. AI TARİF & DİYETİSYEN ÖNERİSİ
app.MapPost("/api/ai/tarif", async (TarifIstegiDto istek, GeminiApiServisi ai) =>
{
    string prompt = $"Sen uzman bir Türk diyetisyensin. Kullanıcının kalan kalorisi: {istek.KalanKalori} kcal. Elindeki malzemeler: {istek.Malzemeler}. Bu malzemelerle kalan kalori sınırına uygun, pratik ve sağlıklı bir Türkçe yemek tarifi ve makro tahmini yaz.";
    string yanit = await ai.DiyetisyenVeTarifAnaliziAsync(prompt);
    return Results.Ok(new { yanit });
});

app.Run();

static async Task AiSonuclariniKaydet(ApiDbContext db, int kullaniciId, DateTime tarih, string kategori, List<AyristirilmisOgunDto> sonuclar)
{
    foreach (var item in sonuclar)
    {
        var besin = await db.Besinler.FirstOrDefaultAsync(b => b.Ad.ToLower() == item.BesinAdi.ToLower());
        if (besin == null)
        {
            double oran = item.Gramaj > 0 ? (100.0 / item.Gramaj) : 1.0;
            besin = new Besin
            {
                Ad = item.BesinAdi,
                Kategori = kategori,
                Kalori100g = Math.Round(item.Kalori * oran, 1),
                Protein100g = Math.Round(item.Protein * oran, 1),
                Karbonhidrat100g = Math.Round(item.Karbonhidrat * oran, 1),
                Yag100g = Math.Round(item.Yag * oran, 1)
            };
            db.Besinler.Add(besin);
            await db.SaveChangesAsync();
        }

        db.OgunKayitlari.Add(new OgunKaydi
        {
            KullaniciId = kullaniciId,
            BesinId = besin.Id,
            OgunTipi = item.OgunTipi,
            Gramaj = item.Gramaj,
            ToplamKalori = item.Kalori,
            Tarih = tarih
        });
    }
    await db.SaveChangesAsync();
}