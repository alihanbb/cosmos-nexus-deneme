using Xunit;

namespace Kupon.Tests;

public sealed class IndirimKuponuTests
{
    private static readonly DateOnly SonGun = new(2027, 1, 31);

    private readonly IndirimKuponu _kupon = new(SonGun, yuzde: 20);

    [Fact, Trait("AC", "AC-1")]
    public void Son_gununde_indirim_uygulanir() => Assert.Equal(80m, _kupon.Uygula(100m, SonGun));

    [Fact, Trait("AC", "AC-2")]
    public void Suresi_gecince_reddedilir() =>
        Assert.Throws<InvalidOperationException>(() => _kupon.Uygula(100m, SonGun.AddDays(1)));

    [Fact, Trait("AC", "AC-3")]
    public void Ikinci_kez_kullanilamaz()
    {
        _kupon.Uygula(100m, SonGun);

        Assert.Throws<InvalidOperationException>(() => _kupon.Uygula(50m, SonGun));
    }
}
