using DevExpress.XtraEditors;
using MuzikKursu.Core.Istisnalar;
using MuzikKursu.Core.Varliklar;
using MuzikKursu.WinForms.Altyapi;

namespace MuzikKursu.WinForms.Formlar;

/// <summary>Öğrenciyi kursa kaydeder. Seçimler değiştikçe indirimi ve ücreti önceden gösterir.</summary>
public sealed class KayitFormu : DuzenlemeFormu
{
    private readonly Uygulama _uygulama;
    private readonly LookUpEdit _ogrenci, _kurs;
    private readonly DateEdit _baslangic;
    private readonly MemoEdit _ozet;

    public KayitFormu(Uygulama uygulama) : base("Kursa kayıt", 520)
    {
        _uygulama = uygulama;
        var acikKurslar = uygulama.Kurslar.Listele().Where(k => k.Aktif && k.BosYer > 0)
            .Select(k => new { k.Id, Ad = $"{k.Ad} ({k.TurAdi.ToLower()}, {k.BosYer} boş yer)" });

        _ogrenci = Alan("Öğrenci", ListeKutusu(uygulama.Ogrenciler.Listele().Where(o => o.Aktif), "AdSoyad", 0, "Öğrenci seçin"));
        _kurs = Alan("Kurs", ListeKutusu(acikKurslar, "Ad", 0, "Kurs seçin"));
        _baslangic = Alan("Başlangıç", new DateEdit { DateTime = DateTime.Today });
        _ozet = Alan("Ücret özeti", new MemoEdit { ReadOnly = true, TabStop = false });

        _ogrenci.EditValueChanged += (_, _) => OzetiYenile();
        _kurs.EditValueChanged += (_, _) => OzetiYenile();
        OzetiYenile();
    }

    internal void OrnekSec(int ogrenciId, int kursId) => (_ogrenci.EditValue, _kurs.EditValue) = (ogrenciId, kursId);

    protected override void Kaydet()
    {
        SecimleriDenetle();
        _uygulama.Kayitlar.KayitYap(SeciliId(_ogrenci), SeciliId(_kurs), _baslangic.DateTime);
    }

    private void OzetiYenile()
    {
        if (SeciliId(_ogrenci) == 0 || SeciliId(_kurs) == 0)
        {
            _ozet.Text = "Öğrenci ve kurs seçilince ücret burada görünür.";
            return;
        }
        try
        {
            var kayit = _uygulama.Kayitlar.OnIzle(SeciliId(_ogrenci), SeciliId(_kurs), _baslangic.DateTime);
            var indirim = kayit.IndirimOrani > 0 ? $"{kayit.IndirimAciklamasi} (%{kayit.IndirimOrani * 100:N0})" : "Yok";
            _ozet.Text = $"İndirim: {indirim}\r\nToplam ücret: {kayit.ToplamUcret:N2} TL\r\nTaksit: {kayit.SureAy} x {kayit.AylikTaksit:N2} TL";
        }
        catch (MuzikKursuIstisnasi hata) { _ozet.Text = hata.Message; }
    }

    private void SecimleriDenetle()
    {
        if (SeciliId(_ogrenci) == 0) throw new DogrulamaIstisnasi("Öğrenci seçilmeli.");
        if (SeciliId(_kurs) == 0) throw new DogrulamaIstisnasi("Kurs seçilmeli.");
    }
}

public sealed class OdemeFormu : DuzenlemeFormu
{
    private readonly Uygulama _uygulama;
    private readonly LookUpEdit _kayit;
    private readonly SpinEdit _tutar;
    private readonly DateEdit _tarih;
    private readonly ImageComboBoxEdit _yontem;
    private readonly TextEdit _aciklama;
    private readonly Dictionary<int, Kayit> _borclular;

    public OdemeFormu(Uygulama uygulama, int kayitId = 0) : base("Ödeme al", 540)
    {
        _uygulama = uygulama;
        _borclular = uygulama.Kayitlar.Listele().Where(k => k.KalanBorc > 0).ToDictionary(k => k.Id);
        var liste = _borclular.Values
            .Select(k => new { k.Id, Ad = $"{k.Ogrenci!.AdSoyad}, {k.Kurs!.Ad} (kalan {k.KalanBorc:N2} TL)" })
            .OrderBy(k => k.Ad);

        _kayit = Alan("Öğrenci ve kurs", ListeKutusu(liste, "Ad", _borclular.ContainsKey(kayitId) ? kayitId : 0, "Borcu olan kaydı seçin"));
        _tutar = Alan("Tutar (TL)", SayiKutusu(0, 0, 10_000_000, para: true));
        _tarih = Alan("Tarih", new DateEdit { DateTime = DateTime.Today });
        _yontem = Alan("Yöntem", EnumKutusu(OdemeYontemi.Nakit));
        _aciklama = Alan("Açıklama", new TextEdit());

        _kayit.EditValueChanged += (_, _) => TutariOner();
        TutariOner();
    }

    protected override void Kaydet() => _uygulama.Odemeler.Kaydet(new Odeme
    {
        KayitId = SeciliId(_kayit), Tutar = _tutar.Value, Tarih = _tarih.DateTime.Date,
        Yontem = (OdemeYontemi)_yontem.EditValue,
        Aciklama = string.IsNullOrWhiteSpace(_aciklama.Text) ? null : _aciklama.Text.Trim()
    });

    /// <summary>Bir taksit tutarını önerir; kalan borç daha azsa kalanı önerir.</summary>
    private void TutariOner()
    {
        if (_borclular.TryGetValue(SeciliId(_kayit), out var kayit))
            _tutar.Value = Math.Min(kayit.AylikTaksit, kayit.KalanBorc);
    }
}
