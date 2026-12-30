using DevExpress.XtraScheduler;
using MuzikKursu.Core.Varliklar;
using MuzikKursu.WinForms.Altyapi;
using MuzikKursu.WinForms.Formlar;

namespace MuzikKursu.WinForms.Moduller;

/// <summary>Haftalık ders programı. Çift tıklamak dersi açar, boş saate çift tıklamak o saat için yeni ders başlatır.</summary>
public sealed class DersProgramiModulu : ModulTemel, IDuzenlenebilirModul
{
    private readonly SchedulerDataStorage _depo = new();
    private readonly SchedulerControl _takvim = new() { Dock = DockStyle.Fill };

    public DersProgramiModulu(Uygulama uygulama) : base(uygulama)
    {
        _depo.EnableReminders = false;
        var esleme = _depo.Appointments.Mappings;
        esleme.AppointmentId = nameof(Randevu.Id);
        esleme.Start = nameof(Randevu.Baslangic);
        esleme.End = nameof(Randevu.Bitis);
        esleme.Subject = nameof(Randevu.Baslik);
        esleme.Location = nameof(Randevu.Yer);
        esleme.Label = nameof(Randevu.Etiket);

        _takvim.DataStorage = _depo;
        _takvim.Views.FullWeekView.Enabled = true;
        _takvim.ActiveViewType = SchedulerViewType.FullWeek;
        _takvim.Views.FullWeekView.ShowWorkTimeOnly = false;
        _takvim.Views.FullWeekView.VisibleTime = new TimeOfDayInterval(TimeSpan.FromHours(9), Ders.Kapanis);
        _takvim.Views.FullWeekView.TimeScale = TimeSpan.FromHours(1);
        _takvim.Views.FullWeekView.ShowAllDayArea = false;
        _takvim.OptionsView.FirstDayOfWeek = FirstDayOfWeek.Monday;

        // Değişiklikler çakışma denetiminden geçsin diye yalnızca kendi formumuzdan yapılır.
        var izin = _takvim.OptionsCustomization;
        izin.AllowAppointmentDrag = izin.AllowAppointmentResize = izin.AllowAppointmentCopy = izin.AllowAppointmentDelete = UsedAppointmentType.None;
        izin.AllowInplaceEditor = UsedAppointmentType.None;
        _takvim.EditAppointmentFormShowing += (_, e) =>
        {
            e.Handled = true;
            if (e.Appointment.Id is int id) FormuGoster(id);
            else FormuGoster(null, e.Appointment.Start, e.Appointment.End);
        };
        _takvim.PopupMenuShowing += (_, e) => e.Menu.Items.Clear();
        Controls.Add(_takvim);
    }

    public override string Baslik => "Ders programı";
    public bool Eklenebilir => true;
    public bool Duzenlenebilir => true;
    public bool Silinebilir => true;

    public override IEnumerable<ModulIslemi> EkIslemler =>
    [
        new("Yoklama al", "tamam", YoklamaAl),
        new("Önceki hafta", "onceki", () => HaftayaGit(-7)),
        new("Bu hafta", "takvim", () => _takvim.Start = Pazartesi(DateTime.Today)),
        new("Sonraki hafta", "sonraki", () => HaftayaGit(7))
    ];

    private int? SeciliDersId => _takvim.SelectedAppointments.Count > 0 && _takvim.SelectedAppointments[0].Id is int id ? id : null;

    public override void Yenile()
    {
        var ilkAcilis = _depo.Appointments.DataSource is null;
        _depo.Appointments.DataSource = Uygulama.Dersler.Listele().Where(d => d.Durum != DersDurumu.Iptal)
            .Select(d => new Randevu(d)).ToList();
        if (ilkAcilis) _takvim.Start = Pazartesi(DateTime.Today);
    }

    public void Ekle()
    {
        var aralik = _takvim.SelectedInterval;
        var baslangic = aralik.Start.TimeOfDay >= Ders.Acilis ? aralik.Start : aralik.Start.Date + TimeSpan.FromHours(17);
        FormuGoster(null, baslangic, baslangic.AddHours(1));
    }

    public void Duzenle()
    {
        if (SeciliZorunlu() is { } id) FormuGoster(id);
    }

    public void Sil()
    {
        if (SeciliZorunlu() is not { } id || !Arayuz.Onay(this, "Seçili ders silinsin mi? Bu işlem geri alınamaz.")) return;
        if (Arayuz.Dene(this, () => Uygulama.Dersler.Sil(id))) Yenile();
    }

    private void YoklamaAl()
    {
        if (SeciliZorunlu() is not { } id) return;
        Arayuz.Dene(this, () =>
        {
            var baslik = _takvim.SelectedAppointments[0].Subject;
            using var form = new YoklamaFormu(Uygulama, id, baslik);
            if (form.ShowDialog(this) == DialogResult.OK) Yenile();
        });
    }

    private void FormuGoster(int? id, DateTime? baslangic = null, DateTime? bitis = null) => Arayuz.Dene(this, () =>
    {
        using var form = new DersFormu(Uygulama, id, baslangic, bitis);
        if (form.ShowDialog(this) == DialogResult.OK) Yenile();
    });

    private int? SeciliZorunlu()
    {
        if (SeciliDersId is { } id) return id;
        Arayuz.Bilgi(this, "Önce takvimden bir ders seçin.");
        return null;
    }

    private void HaftayaGit(int gun) => _takvim.Start = _takvim.Start.AddDays(gun);

    private static DateTime Pazartesi(DateTime gun) => gun.Date.AddDays(-(((int)gun.DayOfWeek + 6) % 7));

    /// <summary>Takvimin okuduğu düz nesne.</summary>
    public sealed class Randevu(Ders ders)
    {
        public int Id { get; set; } = ders.Id;
        public DateTime Baslangic { get; set; } = ders.Baslangic;
        public DateTime Bitis { get; set; } = ders.Bitis;
        public string Baslik { get; set; } = ders.Durum == DersDurumu.Yapildi ? $"{ders.Kurs!.Ad} (yapıldı)" : ders.Kurs!.Ad;
        public string Yer { get; set; } = $"{ders.Derslik!.Ad}, {ders.Kurs!.Egitmen!.AdSoyad}";
        public int Etiket { get; set; } = 1 + ders.KursId % 9;
    }
}
