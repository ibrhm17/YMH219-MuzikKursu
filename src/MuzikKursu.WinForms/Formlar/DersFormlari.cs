using System.ComponentModel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using MuzikKursu.Core.Varliklar;
using MuzikKursu.WinForms.Altyapi;

namespace MuzikKursu.WinForms.Formlar;

public sealed class DersFormu : DuzenlemeFormu
{
    private readonly Uygulama _uygulama;
    private readonly Ders _ders;
    private readonly LookUpEdit _kurs, _derslik;
    private readonly DateEdit _gun;
    private readonly TimeEdit _baslangic, _bitis;
    private readonly ImageComboBoxEdit? _durum;
    private readonly SpinEdit? _hafta;
    private readonly TextEdit _konu;

    public DersFormu(Uygulama uygulama, int? id, DateTime? baslangic = null, DateTime? bitis = null)
        : base(id is null ? "Yeni ders" : "Dersi düzenle", 500)
    {
        _uygulama = uygulama;
        var varsayilan = baslangic ?? DateTime.Today.AddHours(17);
        _ders = id is { } no ? uygulama.Dersler.Getir(no) : new Ders { Baslangic = varsayilan, Bitis = bitis ?? varsayilan.AddHours(1) };

        _kurs = Alan("Kurs", ListeKutusu(uygulama.Kurslar.Listele().Where(k => k.Aktif || k.Id == _ders.KursId), "Ad", _ders.KursId, "Kurs seçin"));
        _derslik = Alan("Derslik", ListeKutusu(uygulama.Derslikler.Listele(), "Ad", _ders.DerslikId, "Derslik seçin"));
        _gun = Alan("Tarih", new DateEdit { DateTime = _ders.Baslangic.Date });
        _baslangic = Alan("Başlangıç saati", SaatKutusu(_ders.Baslangic));
        _bitis = Alan("Bitiş saati", SaatKutusu(_ders.Bitis));
        _konu = Alan("Konu", new TextEdit { Text = _ders.Konu ?? "" });
        if (id is null) _hafta = Alan("Kaç hafta tekrarlansın", SayiKutusu(1, 1, 52));
        else _durum = Alan("Durum", EnumKutusu(_ders.Durum));
    }

    protected override void Kaydet()
    {
        _ders.KursId = SeciliId(_kurs);
        _ders.DerslikId = SeciliId(_derslik);
        _ders.Baslangic = _gun.DateTime.Date + _baslangic.Time.TimeOfDay;
        _ders.Bitis = _gun.DateTime.Date + _bitis.Time.TimeOfDay;
        _ders.Konu = string.IsNullOrWhiteSpace(_konu.Text) ? null : _konu.Text.Trim();

        if (_hafta is not null)
        {
            _uygulama.Dersler.HaftalikPlanla(_ders, (int)_hafta.Value);
            return;
        }
        _ders.Durum = (DersDurumu)_durum!.EditValue;
        _uygulama.Dersler.Kaydet(_ders);
    }

    private static TimeEdit SaatKutusu(DateTime saat)
    {
        var kutu = new TimeEdit { Time = saat };
        kutu.Properties.Mask.EditMask = "HH:mm";
        kutu.Properties.Mask.UseMaskAsDisplayFormat = true;
        return kutu;
    }
}

/// <summary>Ders yoklaması ve öğrenci başına kısa gelişim notu.</summary>
public sealed class YoklamaFormu : XtraForm
{
    private readonly GridView _gorunum = new();

    public YoklamaFormu(Uygulama uygulama, int dersId, string baslik)
    {
        Text = $"Yoklama: {baslik}";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(680, 440);
        MinimizeBox = ShowInTaskbar = false;

        var satirlar = new BindingList<Satir>([.. uygulama.Dersler.YoklamaListesi(dersId).Select(y => new Satir(y))]);
        var izgara = new GridControl { Dock = DockStyle.Fill, MainView = _gorunum };
        izgara.ViewCollection.Add(_gorunum);
        _gorunum.GridControl = izgara;
        _gorunum.OptionsView.ShowGroupPanel = false;
        _gorunum.OptionsView.ShowIndicator = false;
        _gorunum.OptionsBehavior.AutoPopulateColumns = false;
        izgara.DataSource = satirlar;
        var ogrenci = _gorunum.Columns.AddVisible(nameof(Satir.Ogrenci), "Öğrenci");
        ogrenci.OptionsColumn.AllowEdit = false;
        ogrenci.Width = 200;
        _gorunum.Columns.AddVisible(nameof(Satir.Katildi), "Katıldı").Width = 70;
        _gorunum.Columns.AddVisible(nameof(Satir.GelisimNotu), "Gelişim notu").Width = 360;

        var altPanel = new PanelControl { Dock = DockStyle.Bottom, Size = new Size(680, 52), BorderStyle = BorderStyles.NoBorder };
        var herkes = new SimpleButton { Text = "Herkes geldi", Location = new Point(12, 10), Size = new Size(120, 32) };
        var kaydet = new SimpleButton { Text = "Yoklamayı kaydet", Size = new Size(150, 32), Location = new Point(518, 10), Anchor = AnchorStyles.Top | AnchorStyles.Right };
        herkes.Click += (_, _) =>
        {
            foreach (var satir in satirlar) satir.Katildi = true;
            _gorunum.RefreshData();
        };
        kaydet.Click += (_, _) =>
        {
            _gorunum.CloseEditor();
            _gorunum.UpdateCurrentRow();
            if (Arayuz.Dene(this, () => uygulama.Dersler.YoklamaKaydet(dersId, satirlar.Select(s => s.Yoklama)))) DialogResult = DialogResult.OK;
        };
        altPanel.Controls.Add(herkes);
        altPanel.Controls.Add(kaydet);
        Controls.Add(izgara);
        Controls.Add(altPanel);
    }

    private sealed class Satir(Yoklama yoklama)
    {
        internal Yoklama Yoklama { get; } = yoklama;
        public string Ogrenci => Yoklama.Ogrenci!.AdSoyad;
        public bool Katildi { get => Yoklama.Katildi; set => Yoklama.Katildi = value; }
        public string? GelisimNotu { get => Yoklama.GelisimNotu; set => Yoklama.GelisimNotu = string.IsNullOrWhiteSpace(value) ? null : value.Trim(); }
    }
}
