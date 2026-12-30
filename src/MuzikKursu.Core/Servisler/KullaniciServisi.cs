using MuzikKursu.Core.Arayuzler;
using MuzikKursu.Core.Istisnalar;
using MuzikKursu.Core.Varliklar;

namespace MuzikKursu.Core.Servisler;

public class KullaniciServisi(IIsBirimiFabrikasi fabrika) : ServisTemel<Kullanici>(fabrika)
{
    protected override string VarlikAdi => "Kullanıcı";
    protected override IEnumerable<Kullanici> Sirala(IEnumerable<Kullanici> liste) => liste.OrderBy(k => k.KullaniciAdi);

    /// <summary>Program ilk kez açıldığında true döner; yönetici hesabı oluşturma ekranı gösterilir.</summary>
    public bool IlkKurulumGerekliMi()
    {
        using var birim = Fabrika.Olustur();
        return !birim.Depo<Kullanici>().VarMi(k => k.Rol == KullaniciRolu.Yonetici);
    }

    public Kullanici GirisYap(string kullaniciAdi, string parola)
    {
        var aranan = (kullaniciAdi ?? "").Trim().ToLowerInvariant();
        using var birim = Fabrika.Olustur();
        var kullanici = birim.Depo<Kullanici>().Listele(k => k.KullaniciAdi == aranan).FirstOrDefault();

        // Hangisinin yanlış olduğu bilerek söylenmez.
        if (kullanici is null || !kullanici.ParolaDogruMu(parola))
            throw new IsKuraliIstisnasi("Kullanıcı adı veya parola hatalı.");
        return kullanici;
    }

    protected override void KaydetmedenOnce(IIsBirimi birim, Kullanici varlik)
    {
        if (birim.Depo<Kullanici>().VarMi(k => k.KullaniciAdi == varlik.KullaniciAdi && k.Id != varlik.Id))
            throw new IsKuraliIstisnasi("Bu kullanıcı adı kullanılıyor.");
        if (varlik.Id != 0 && varlik.Rol != KullaniciRolu.Yonetici) SonYoneticiKorunsun(birim, varlik.Id);
    }

    protected override void SilmedenOnce(IIsBirimi birim, Kullanici varlik) => SonYoneticiKorunsun(birim, varlik.Id);

    private static void SonYoneticiKorunsun(IIsBirimi birim, int id)
    {
        if (!birim.Depo<Kullanici>().VarMi(k => k.Rol == KullaniciRolu.Yonetici && k.Id != id))
            throw new IsKuraliIstisnasi("Programda en az bir yönetici kalmalı.");
    }
}
