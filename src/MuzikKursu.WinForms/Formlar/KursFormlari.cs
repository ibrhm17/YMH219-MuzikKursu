using DevExpress.XtraEditors;
using MuzikKursu.Core.Varliklar;
using MuzikKursu.WinForms.Altyapi;

namespace MuzikKursu.WinForms.Formlar;

public sealed class EnstrumanFormu : DuzenlemeFormu
{
    private readonly Uygulama _uygulama;
    private readonly Enstruman _enstruman;
    private readonly TextEdit _ad;
    private readonly ImageComboBoxEdit _kategori;

    public EnstrumanFormu(Uygulama uygulama, int? id) : base(id is null ? "Yeni enstrüman" : "Enstrümanı düzenle", 420)
    {
        _uygulama = uygulama;
        _enstruman = id is { } no ? uygulama.Enstrumanlar.Getir(no) : new Enstruman();
        _ad = Alan("Ad", new TextEdit { Text = _enstruman.Ad });
        _kategori = Alan("Kategori", EnumKutusu(_enstruman.Kategori));
    }

    protected override void Kaydet()
    {
        (_enstruman.Ad, _enstruman.Kategori) = (_ad.Text, (EnstrumanKategorisi)_kategori.EditValue);
        _uygulama.Enstrumanlar.Kaydet(_enstruman);
    }
}

public sealed class DerslikFormu : DuzenlemeFormu
{
    private readonly Uygulama _uygulama;
    private readonly Derslik _derslik;
    private readonly TextEdit _ad;
    private readonly SpinEdit _kapasite;

    public DerslikFormu(Uygulama uygulama, int? id) : base(id is null ? "Yeni derslik" : "Dersliği düzenle", 420)
    {
        _uygulama = uygulama;
        _derslik = id is { } no ? uygulama.Derslikler.Getir(no) : new Derslik();
        _ad = Alan("Ad", new TextEdit { Text = _derslik.Ad });
        _kapasite = Alan("Kapasite", SayiKutusu(_derslik.Kapasite, 1, 100));
    }

    protected override void Kaydet()
    {
        (_derslik.Ad, _derslik.Kapasite) = (_ad.Text, (int)_kapasite.Value);
        _uygulama.Derslikler.Kaydet(_derslik);
    }
}

/// <summary>Kursun türü yalnızca eklerken seçilir; sonradan bireysel kurs grup kursuna çevrilemez.</summary>
public sealed class KursFormu : DuzenlemeFormu
{
    private readonly Uygulama _uygulama;
    private readonly Kurs? _mevcut;
    private readonly RadioGroup? _tur;
    private readonly TextEdit _ad;
    private readonly LookUpEdit _enstruman, _egitmen;
    private readonly ImageComboBoxEdit _seviye;
    private readonly SpinEdit _sure, _ucret, _kisi;
    private readonly CheckEdit _aktif;
    private readonly IReadOnlyList<Egitmen> _egitmenler;

    public KursFormu(Uygulama uygulama, int? id) : base(id is null ? "Yeni kurs" : "Kursu düzenle", 520)
    {
        _uygulama = uygulama;
        _mevcut = id is { } no ? uygulama.Kurslar.Getir(no) : null;
        Kurs ilk = _mevcut ?? new GrupKursu();
        _egitmenler = uygulama.Egitmenler.Listele();

        if (_mevcut is null)
        {
            _tur = new RadioGroup { SelectedIndex = 0 };
            _tur.Properties.Items.Add(new DevExpress.XtraEditors.Controls.RadioGroupItem(true, "Grup"));
            _tur.Properties.Items.Add(new DevExpress.XtraEditors.Controls.RadioGroupItem(false, "Bireysel"));
            _tur.EditValue = true;
            _tur.MaximumSize = new Size(0, 28);
            Alan("Tür", _tur);
        }
        _ad = Alan("Kurs adı", new TextEdit { Text = ilk.Ad });
        _enstruman = Alan("Enstrüman", ListeKutusu(uygulama.Enstrumanlar.Listele(), "Ad", ilk.EnstrumanId, "Enstrüman seçin"));
        _egitmen = Alan("Eğitmen", ListeKutusu(EgitmenleriSuz(ilk.EnstrumanId), "AdSoyad", ilk.EgitmenId, "Önce enstrüman seçin"));
        _seviye = Alan("Seviye", EnumKutusu(ilk.Seviye));
        _sure = Alan("Süre (ay)", SayiKutusu(ilk.SureAy, 1, 24));
        _ucret = Alan("Aylık ücret (TL)", SayiKutusu(ilk.AylikUcret, 0, 1_000_000, para: true));
        _kisi = Alan("En fazla kişi (grup)", SayiKutusu((ilk as GrupKursu)?.AzamiKisi ?? 1, 1, 30));
        _aktif = Alan(" ", Secenek("Yeni kayda açık", ilk.Aktif));

        _kisi.Enabled = ilk is GrupKursu;
        if (_tur is not null) _tur.EditValueChanged += (_, _) => _kisi.Enabled = GrupMu;
        _enstruman.EditValueChanged += (_, _) =>
        {
            _egitmen.EditValue = null;
            _egitmen.Properties.DataSource = EgitmenleriSuz(SeciliId(_enstruman));
        };
    }

    private bool GrupMu => _tur is null ? _mevcut is GrupKursu : _tur.EditValue is true;

    private List<Egitmen> EgitmenleriSuz(int enstrumanId) => [.. _egitmenler.Where(e => e.Aktif && e.EnstrumanId == enstrumanId)];

    protected override void Kaydet()
    {
        // Hatalı bir denemeden sonra tür değiştirilebilsin diye yeni kurs her seferinde baştan oluşturulur.
        var kurs = _mevcut ?? (GrupMu ? new GrupKursu() : new BireyselKurs());
        kurs.Ad = _ad.Text;
        kurs.EnstrumanId = SeciliId(_enstruman);
        kurs.EgitmenId = SeciliId(_egitmen);
        kurs.Seviye = (Seviye)_seviye.EditValue;
        kurs.SureAy = (int)_sure.Value;
        kurs.AylikUcret = _ucret.Value;
        kurs.Aktif = _aktif.Checked;
        if (kurs is GrupKursu grup) grup.AzamiKisi = (int)_kisi.Value;
        _uygulama.Kurslar.Kaydet(kurs);
    }
}
