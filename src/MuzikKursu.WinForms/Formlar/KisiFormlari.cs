using DevExpress.XtraEditors;
using MuzikKursu.Core.Varliklar;
using MuzikKursu.WinForms.Altyapi;

namespace MuzikKursu.WinForms.Formlar;

/// <summary>Öğrenci ve eğitmen formlarının ortak alanları.</summary>
public abstract class KisiFormu<T> : DuzenlemeFormu where T : Kisi
{
    private readonly TextEdit _ad, _soyad, _telefon, _eposta;
    private readonly CheckEdit _aktif;

    protected KisiFormu(string baslik, T kisi) : base(baslik, 500)
    {
        Kisi = kisi;
        _ad = Alan("Ad", new TextEdit { Text = kisi.Ad });
        _soyad = Alan("Soyad", new TextEdit { Text = kisi.Soyad });
        _telefon = Alan("Telefon", new TextEdit { Text = kisi.Telefon });
        _eposta = Alan("E-posta (isteğe bağlı)", new TextEdit { Text = kisi.Eposta ?? "" });
        _aktif = Alan(" ", Secenek("Aktif", kisi.Aktif));
    }

    protected T Kisi { get; }

    protected override void Kaydet()
    {
        (Kisi.Ad, Kisi.Soyad, Kisi.Telefon, Kisi.Eposta, Kisi.Aktif) = (_ad.Text, _soyad.Text, _telefon.Text, _eposta.Text, _aktif.Checked);
        AlanlariAktar();
        ServiseGonder();
    }

    protected abstract void AlanlariAktar();
    protected abstract void ServiseGonder();
}

public sealed class OgrenciFormu : KisiFormu<Ogrenci>
{
    private readonly Uygulama _uygulama;
    private readonly DateEdit _dogum;
    private readonly ImageComboBoxEdit _seviye;
    private readonly TextEdit _veliAdi, _veliTelefon;
    private readonly MemoEdit _notlar;

    public OgrenciFormu(Uygulama uygulama, int? id)
        : base(id is null ? "Yeni öğrenci" : "Öğrenciyi düzenle", id is { } no ? uygulama.Ogrenciler.Getir(no) : new Ogrenci())
    {
        _uygulama = uygulama;
        _dogum = Alan("Doğum tarihi", new DateEdit { DateTime = Kisi.DogumTarihi });
        _seviye = Alan("Seviye", EnumKutusu(Kisi.Seviye));
        _veliAdi = Alan("Veli adı (18 yaş altı)", new TextEdit { Text = Kisi.VeliAdi ?? "" });
        _veliTelefon = Alan("Veli telefonu (18 yaş altı)", new TextEdit { Text = Kisi.VeliTelefon });
        _notlar = Alan("Notlar", new MemoEdit { Text = Kisi.Notlar ?? "" });
    }

    protected override void AlanlariAktar()
    {
        Kisi.DogumTarihi = _dogum.DateTime.Date;
        Kisi.Seviye = (Seviye)_seviye.EditValue;
        Kisi.VeliAdi = string.IsNullOrWhiteSpace(_veliAdi.Text) ? null : _veliAdi.Text.Trim();
        Kisi.VeliTelefon = _veliTelefon.Text;
        Kisi.Notlar = string.IsNullOrWhiteSpace(_notlar.Text) ? null : _notlar.Text.Trim();
    }

    protected override void ServiseGonder() => _uygulama.Ogrenciler.Kaydet(Kisi);
}

public sealed class EgitmenFormu : KisiFormu<Egitmen>
{
    private readonly Uygulama _uygulama;
    private readonly LookUpEdit _brans;
    private readonly SpinEdit _ucret;
    private readonly DateEdit _baslama;

    public EgitmenFormu(Uygulama uygulama, int? id)
        : base(id is null ? "Yeni eğitmen" : "Eğitmeni düzenle", id is { } no ? uygulama.Egitmenler.Getir(no) : new Egitmen())
    {
        _uygulama = uygulama;
        _brans = Alan("Branş", ListeKutusu(uygulama.Enstrumanlar.Listele(), "Ad", Kisi.EnstrumanId, "Enstrüman seçin"));
        _ucret = Alan("Saatlik ücret (TL)", SayiKutusu(Kisi.SaatlikUcret, 0, 100_000, para: true));
        _baslama = Alan("İşe başlama", new DateEdit { DateTime = Kisi.IseBaslama });
    }

    protected override void AlanlariAktar() =>
        (Kisi.EnstrumanId, Kisi.SaatlikUcret, Kisi.IseBaslama) = (SeciliId(_brans), _ucret.Value, _baslama.DateTime.Date);

    protected override void ServiseGonder() => _uygulama.Egitmenler.Kaydet(Kisi);
}
