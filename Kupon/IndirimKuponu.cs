namespace Kupon;

/// <summary>Sepette kullanılan indirim kuponu.</summary>
public sealed class IndirimKuponu(DateOnly sonGun, int yuzde)
{
    private bool _kullanildi;

    /// <summary>Kupon son gününde de geçerlidir.</summary>
    public bool GecerliMi(DateOnly bugun) => bugun <= sonGun;

    /// <exception cref="InvalidOperationException">Kuponun süresi geçmiş ya da kupon daha önce kullanılmış.</exception>
    public decimal Uygula(decimal tutar, DateOnly bugun)
    {
        if (!GecerliMi(bugun))
        {
            throw new InvalidOperationException("Kuponun süresi geçmiş.");
        }

        if (_kullanildi)
        {
            throw new InvalidOperationException("Kupon daha önce kullanılmış.");
        }

        _kullanildi = true;
        return tutar * (100 - yuzde) / 100;
    }
}
