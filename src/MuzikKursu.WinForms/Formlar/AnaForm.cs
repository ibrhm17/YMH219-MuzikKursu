using DevExpress.XtraBars;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using MuzikKursu.Core.Varliklar;
using MuzikKursu.WinForms.Altyapi;
using MuzikKursu.WinForms.Moduller;

namespace MuzikKursu.WinForms.Formlar;

/// <summary>
/// Solda modül menüsü, üstte ribbon, ortada açık modül. Form modüllerin içini bilmez;
/// yalnızca ortak arayüzleri üzerinden düğmeleri açar, kapatır ve çağırır.
/// </summary>
public sealed class AnaForm : RibbonForm
{
    private readonly Uygulama _uygulama;
    private readonly RibbonControl _ribbon = new();
    private readonly RibbonPageGroup _ekGrup = new("Bu ekran");
    private readonly PanelControl _govde = new() { Dock = DockStyle.Fill, BorderStyle = BorderStyles.NoBorder };
    private readonly AccordionControl _menu = new() { Dock = DockStyle.Left, Width = 230 };
    private readonly BarStaticItem _durum = new();
    private readonly BarButtonItem _ekle, _duzenle, _sil, _excel, _pdf;
    private readonly Dictionary<Type, (AccordionControlElement Oge, Func<ModulTemel> Olustur)> _moduller = [];
    private readonly Dictionary<Type, ModulTemel> _acilanlar = [];
    private ModulTemel? _acik;

    public AnaForm(Uygulama uygulama)
    {
        _uygulama = uygulama;
        Text = Arayuz.ProgramAdi;
        IconOptions.SvgImage = Arayuz.Simge("logo");
        ClientSize = new Size(1360, 800);
        MinimumSize = new Size(1100, 650);
        StartPosition = FormStartPosition.CenterScreen;

        _ribbon.ApplicationButtonDropDownControl = null;
        _ribbon.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
        _ribbon.ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden;
        _ribbon.ShowDisplayOptionsMenuButton = DevExpress.Utils.DefaultBoolean.False;

        var sayfa = new RibbonPage("İşlemler");
        var kayitGrubu = new RibbonPageGroup("Kayıt");
        var aktarGrubu = new RibbonPageGroup("Dışa aktar");
        _ekle = Dugme(kayitGrubu, "Yeni", "ekle", () => (_acik as IDuzenlenebilirModul)?.Ekle(), Keys.Control | Keys.N);
        _duzenle = Dugme(kayitGrubu, "Düzenle", "duzenle", () => (_acik as IDuzenlenebilirModul)?.Duzenle(), Keys.F2);
        _sil = Dugme(kayitGrubu, "Sil", "sil", () => (_acik as IDuzenlenebilirModul)?.Sil());
        Dugme(kayitGrubu, "Yenile", "yenile", () => Arayuz.Dene(this, () => _acik?.Yenile()), Keys.F5);
        Dugme(kayitGrubu, "Hakkında", "kullanici", () => Arayuz.Bilgi(this, "Müzik Kursu Otomasyonu\nİbrahim Yıldırım"));
        Dugme(kayitGrubu, "Merhaba", "tamam", () => Arayuz.Bilgi(this, "Merhaba hocam!"));
        Dugme(kayitGrubu, "Ödemeler", "odeme", () => Ac(typeof(OdemeModulu)));
        Dugme(kayitGrubu, "Hızlı kayıt", "ogrenci", () => new OgrenciFormu(_uygulama, null).ShowDialog(this));
        Dugme(kayitGrubu, "Çıkış", "sil", () => Close());
        _pdf = Dugme(aktarGrubu, "PDF", "pdf", () => (_acik as IAktarilabilirModul)?.PdfeAktar());
        _excel = Dugme(aktarGrubu, "Excel", "excel", () => (_acik as IAktarilabilirModul)?.ExceleAktar());
        sayfa.Groups.AddRange([kayitGrubu, _ekGrup, aktarGrubu]);
        _ribbon.Pages.Add(sayfa);

        var durumCubugu = new RibbonStatusBar { Ribbon = _ribbon };
        _ribbon.Items.Add(_durum);
        durumCubugu.ItemLinks.Add(_durum);
        _durum.Caption = $"{uygulama.Oturum?.AdSoyad} ({uygulama.Oturum?.Rol.Metin()})";

        MenuyuKur();
        Controls.Add(_govde);
        Controls.Add(_menu);
        Controls.Add(durumCubugu);
        Controls.Add(_ribbon);
        Ribbon = _ribbon;
        StatusBar = durumCubugu;
    }

    internal IReadOnlyCollection<Type> ModulTurleri => _moduller.Keys;
    internal ModulTemel? AcikModul => _acik;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (_acik is null) Ac(typeof(PanelModulu));
    }

    private void MenuyuKur()
    {
        var genel = Grup("Genel");
        Modul(genel, "Panel", "panel", () => new PanelModulu(_uygulama));
        Modul(genel, "Ders programı", "takvim", () => new DersProgramiModulu(_uygulama));
        Modul(genel, "Yapay zeka asistanı", "asistan", () => new AsistanModulu(_uygulama));

        var ogrenci = Grup("Öğrenci işleri");
        Modul(ogrenci, "Öğrenciler", "ogrenci", () => new OgrenciModulu(_uygulama));
        Modul(ogrenci, "Kurs kayıtları", "kayit", () => new KayitModulu(_uygulama));
        Modul(ogrenci, "Ödemeler", "odeme", () => new OdemeModulu(_uygulama));
        Modul(ogrenci, "Geciken taksitler", "geciken", () => new GecikenModulu(_uygulama));

        var tanimlar = Grup("Tanımlar");
        Modul(tanimlar, "Kurslar", "kurs", () => new KursModulu(_uygulama));
        Modul(tanimlar, "Eğitmenler", "egitmen", () => new EgitmenModulu(_uygulama));
        Modul(tanimlar, "Enstrümanlar", "enstruman", () => new EnstrumanModulu(_uygulama));
        Modul(tanimlar, "Derslikler", "derslik", () => new DerslikModulu(_uygulama));
        if (_uygulama.YoneticiMi) Modul(tanimlar, "Kullanıcılar", "kullanici", () => new KullaniciModulu(_uygulama));
        _menu.AllowItemSelection = true;
    }

    private AccordionControlElement Grup(string ad)
    {
        var grup = new AccordionControlElement(ElementStyle.Group) { Text = ad, Expanded = true };
        _menu.Elements.Add(grup);
        return grup;
    }

    private void Modul<T>(AccordionControlElement grup, string ad, string simge, Func<T> olustur) where T : ModulTemel
    {
        var oge = new AccordionControlElement(ElementStyle.Item) { Text = ad };
        oge.ImageOptions.SvgImage = Arayuz.Simge(simge);
        oge.ImageOptions.SvgImageSize = new Size(20, 20);
        oge.Click += (_, _) => Ac(typeof(T));
        grup.Elements.Add(oge);
        _moduller[typeof(T)] = (oge, olustur);
    }

    /// <summary>Modül ilk açılışta oluşturulur, sonraki geçişlerde aynı nesne verisi yenilenerek gösterilir.</summary>
    internal void Ac(Type tur) => Arayuz.Dene(this, () =>
    {
        var (oge, olustur) = _moduller[tur];
        if (!_acilanlar.TryGetValue(tur, out var modul))
        {
            modul = olustur();
            modul.Dock = DockStyle.Fill;
            _govde.Controls.Add(modul);
            _acilanlar[tur] = modul;
        }
        if (_acik is not null && _acik != modul) _acik.Visible = false;
        _acik = modul;
        modul.Visible = true;
        _menu.SelectedElement = oge;
        Text = $"{modul.Baslik} | {Arayuz.ProgramAdi}";
        DugmeleriAyarla(modul);
        modul.Yenile();
    });

    private void DugmeleriAyarla(ModulTemel modul)
    {
        var duzenlenebilir = modul as IDuzenlenebilirModul;
        _ekle.Enabled = duzenlenebilir?.Eklenebilir ?? false;
        _duzenle.Enabled = duzenlenebilir?.Duzenlenebilir ?? false;
        _sil.Enabled = duzenlenebilir?.Silinebilir ?? false;
        _pdf.Enabled = _excel.Enabled = modul is IAktarilabilirModul;

        foreach (var eski in _ekGrup.ItemLinks.Select(b => b.Item).ToList())
        {
            _ribbon.Items.Remove(eski);
            eski.Dispose();
        }
        foreach (var islem in modul.EkIslemler) Dugme(_ekGrup, islem.Ad, islem.Simge, islem.Calistir);
        _ekGrup.Visible = _ekGrup.ItemLinks.Count > 0;
    }

    private BarButtonItem Dugme(RibbonPageGroup grup, string ad, string simge, Action calistir, Keys kisayol = Keys.None)
    {
        var dugme = new BarButtonItem { Caption = ad, RibbonStyle = RibbonItemStyles.Large };
        dugme.ImageOptions.SvgImage = Arayuz.Simge(simge);
        if (kisayol != Keys.None) dugme.ItemShortcut = new BarShortcut(kisayol);
        dugme.ItemClick += (_, _) => calistir();
        _ribbon.Items.Add(dugme);
        grup.ItemLinks.Add(dugme);
        return dugme;
    }
}
