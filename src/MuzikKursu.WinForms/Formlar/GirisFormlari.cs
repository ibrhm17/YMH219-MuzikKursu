using DevExpress.XtraEditors;
using MuzikKursu.Core.Istisnalar;
using MuzikKursu.Core.Varliklar;
using MuzikKursu.Data;
using MuzikKursu.WinForms.Altyapi;

namespace MuzikKursu.WinForms.Formlar;

public sealed class GirisFormu : DuzenlemeFormu
{
    private readonly Uygulama _uygulama;
    private readonly TextEdit _kullaniciAdi, _parola;

    public GirisFormu(Uygulama uygulama) : base("Giriş yap", 400)
    {
        _uygulama = uygulama;
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = true;
        KaydetMetni = "Giriş yap";
        _kullaniciAdi = Alan("Kullanıcı adı", new TextEdit());
        _parola = Alan("Parola", ParolaKutusu());
    }

    internal static TextEdit ParolaKutusu()
    {
        var kutu = new TextEdit();
        kutu.Properties.UseSystemPasswordChar = true;
        return kutu;
    }

    protected override void Kaydet() => _uygulama.Oturum = _uygulama.Kullanicilar.GirisYap(_kullaniciAdi.Text, _parola.Text);
}

/// <summary>Program ilk açıldığında yönetici hesabını oluşturur. Bu yüzden kodda varsayılan parola yoktur.</summary>
public sealed class IlkKurulumFormu : DuzenlemeFormu
{
    private readonly Uygulama _uygulama;
    private readonly TextEdit _adSoyad, _kullaniciAdi, _parola, _parolaTekrar;
    private readonly CheckEdit _ornekVeri;

    public IlkKurulumFormu(Uygulama uygulama) : base("İlk kurulum: yönetici hesabı", 460)
    {
        _uygulama = uygulama;
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = true;
        KaydetMetni = "Hesabı oluştur";
        _adSoyad = Alan("Ad soyad", new TextEdit());
        _kullaniciAdi = Alan("Kullanıcı adı", new TextEdit());
        _parola = Alan($"Parola (en az {Kullanici.EnKisaParola} karakter)", GirisFormu.ParolaKutusu());
        _parolaTekrar = Alan("Parola (tekrar)", GirisFormu.ParolaKutusu());
        _ornekVeri = Alan(" ", Secenek("Denemek için hayali örnek veri ekle", true));
    }

    protected override void Kaydet()
    {
        if (_parola.Text != _parolaTekrar.Text) throw new DogrulamaIstisnasi("Parolalar aynı değil.");
        var yonetici = new Kullanici { AdSoyad = _adSoyad.Text.Trim(), KullaniciAdi = _kullaniciAdi.Text, Rol = KullaniciRolu.Yonetici };
        yonetici.ParolaBelirle(_parola.Text);
        _uygulama.Kullanicilar.Kaydet(yonetici);
        if (_ornekVeri.Checked) OrnekVeri.Yukle(_uygulama.Veritabani, DateTime.Now);
        _uygulama.Oturum = yonetici;
    }
}

public sealed class KullaniciFormu : DuzenlemeFormu
{
    private readonly Uygulama _uygulama;
    private readonly Kullanici _kullanici;
    private readonly TextEdit _adSoyad, _kullaniciAdi, _parola;
    private readonly ImageComboBoxEdit _rol;

    public KullaniciFormu(Uygulama uygulama, int? id) : base(id is null ? "Yeni kullanıcı" : "Kullanıcıyı düzenle")
    {
        _uygulama = uygulama;
        _kullanici = id is { } no ? uygulama.Kullanicilar.Getir(no) : new Kullanici();
        _adSoyad = Alan("Ad soyad", new TextEdit { Text = _kullanici.AdSoyad });
        _kullaniciAdi = Alan("Kullanıcı adı", new TextEdit { Text = _kullanici.KullaniciAdi });
        _rol = Alan("Yetki", EnumKutusu(_kullanici.Rol));
        _parola = Alan(id is null ? "Parola" : "Yeni parola (boşsa değişmez)", GirisFormu.ParolaKutusu());
    }

    protected override void Kaydet()
    {
        _kullanici.AdSoyad = _adSoyad.Text.Trim();
        _kullanici.KullaniciAdi = _kullaniciAdi.Text;
        _kullanici.Rol = (KullaniciRolu)_rol.EditValue;
        if (_kullanici.Id == 0 || _parola.Text.Length > 0) _kullanici.ParolaBelirle(_parola.Text);
        _uygulama.Kullanicilar.Kaydet(_kullanici);
    }
}
