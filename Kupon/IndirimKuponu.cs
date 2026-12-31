namespace Kupon;

/// <summary>Sepette kullanılan indirim kuponu.</summary>
public sealed class IndirimKuponu(DateOnly sonGun, int yuzde)
{
    /// <summary>Kupon son gününde de geçerlidir.</summary>
    public bool GecerliMi(DateOnly bugun) => bugun <= sonGun;

    /// <exception cref="InvalidOperationException">Kuponun süresi geçmiş.</exception>
    public decimal Uygula(decimal tutar, DateOnly bugun) => GecerliMi(bugun)
        ? tutar * (100 - yuzde) / 100
        : throw new InvalidOperationException("Kuponun süresi geçmiş.");
}
