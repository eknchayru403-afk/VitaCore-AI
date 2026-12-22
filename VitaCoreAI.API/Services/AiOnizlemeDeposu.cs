using VitaCoreAI.Shared.DTOs;

namespace VitaCoreAI.API.Services;

public sealed record AiOnizleme(int KullaniciId, DateTime Tarih, string Kategori, DateTimeOffset Bitis, List<AyristirilmisOgunDto> Sonuclar);

// Local demo: memory-only pending confirmations, capped and expiring.
public sealed class AiOnizlemeDeposu
{
    private readonly object _kilit = new();
    private readonly Dictionary<Guid, AiOnizleme> _bekleyen = new();
    public Guid Ekle(int kullaniciId, DateTime tarih, string kategori, List<AyristirilmisOgunDto> sonuclar)
    {
        lock (_kilit)
        {
            Temizle();
            if (_bekleyen.Count >= 50) _bekleyen.Remove(_bekleyen.OrderBy(x => x.Value.Bitis).First().Key);
            var id = Guid.NewGuid();
            _bekleyen[id] = new(kullaniciId, tarih.Date, kategori, DateTimeOffset.UtcNow.AddMinutes(15), sonuclar);
            return id;
        }
    }
    public AiOnizleme? Al(Guid id, int kullaniciId, DateTime tarih, int[]? secili)
    {
        lock (_kilit)
        {
            Temizle();
            if (!_bekleyen.TryGetValue(id, out var result) || result.KullaniciId != kullaniciId || result.Tarih != tarih.Date ||
                secili == null || secili.Length == 0 || secili.Distinct().Count() != secili.Length || secili.Any(i => i < 0 || i >= result.Sonuclar.Count)) return null;
            _bekleyen.Remove(id); // Same token cannot create a second copy.
            return result with { Sonuclar = secili.Select(i => result.Sonuclar[i]).ToList() };
        }
    }
    private void Temizle()
    {
        foreach (var id in _bekleyen.Where(x => x.Value.Bitis <= DateTimeOffset.UtcNow).Select(x => x.Key).ToList()) _bekleyen.Remove(id);
    }
}
