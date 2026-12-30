using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using MuzikKursu.WinForms.Altyapi;
using MuzikKursu.WinForms.Formlar;
using MuzikKursu.WinForms.Raporlar;

namespace MuzikKursu.WinForms.Moduller;

/// <summary>Ribbon'da yalnızca bu modül açıkken görünen düğme.</summary>
public record ModulIslemi(string Ad, string Simge, Action Calistir);

/// <summary>Ana penceredeki her ekranın atası.</summary>
public abstract class ModulTemel(Uygulama uygulama) : XtraUserControl
{
    protected Uygulama Uygulama { get; } = uygulama;

    public abstract string Baslik { get; }
    public virtual IEnumerable<ModulIslemi> EkIslemler => [];

    /// <summary>Veriyi veritabanından yeniden okur. Modüle her geçişte çağrılır.</summary>
    public abstract void Yenile();
}

/// <summary>Ekle, düzenle ve sil düğmelerinin çalıştığı modüller.</summary>
public interface IDuzenlenebilirModul
{
    bool Eklenebilir { get; }
    bool Duzenlenebilir { get; }
    bool Silinebilir { get; }
    void Ekle();
    void Duzenle();
    void Sil();
}

/// <summary>Excel ve PDF düğmelerinin çalıştığı modüller.</summary>
public interface IAktarilabilirModul
{
    void ExceleAktar();
    void PdfeAktar();
}

/// <summary>Izgarada gösterilen satır. Id, seçili kaydı servisten getirmek için kullanılır.</summary>
public interface ISatir
{
    int Id { get; }
}

/// <summary>
/// Izgaralı bütün liste ekranlarının ortak davranışı. Alt sınıf yalnızca sütunları, veriyi ve
/// hangi formun açılacağını söyler; arama, toplam satırı, Excel ve PDF buradan gelir.
/// </summary>
public abstract class ListeModulu<TSatir> : ModulTemel, IDuzenlenebilirModul, IAktarilabilirModul where TSatir : class, ISatir
{
    private readonly GridControl _izgara = new() { Dock = DockStyle.Fill };
    private bool _sutunlarKuruldu;

    protected ListeModulu(Uygulama uygulama) : base(uygulama)
    {
        Gorunum = new GridView(_izgara);
        _izgara.MainView = Gorunum;
        Gorunum.OptionsBehavior.Editable = false;
        Gorunum.OptionsBehavior.AutoPopulateColumns = false;
        Gorunum.OptionsView.ShowGroupPanel = false;
        Gorunum.OptionsView.ShowIndicator = false;
        Gorunum.OptionsView.EnableAppearanceEvenRow = true;
        Gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        Gorunum.OptionsFind.AlwaysVisible = true;
        Gorunum.OptionsFind.ShowFindButton = false; // yazdıkça süzer
        Gorunum.OptionsFind.FindNullPrompt = "Listede ara";
        Gorunum.FocusRectStyle = DrawFocusRectStyle.RowFocus;
        Gorunum.RowHeight = 28;
        Gorunum.DoubleClick += (_, _) => { if (Duzenlenebilir) Duzenle(); };
        Gorunum.RowCellStyle += (_, e) =>
        {
            if (Gorunum.GetRow(e.RowHandle) is TSatir satir && RenkSec(satir, e.Column.FieldName) is { } renk) e.Appearance.ForeColor = renk;
        };
        Controls.Add(_izgara);
    }

    protected GridView Gorunum { get; }
    protected TSatir? Secili => Gorunum.GetFocusedRow() as TSatir;

    protected abstract IReadOnlyList<SutunTanimi> Sutunlar { get; }
    protected abstract IReadOnlyList<TSatir> SatirlariGetir();
    protected virtual DuzenlemeFormu? FormAc(int? id) => null;
    protected virtual void KaydiSil(int id) { }
    protected virtual Color? RenkSec(TSatir satir, string alan) => null;

    public virtual bool Eklenebilir => true;
    public virtual bool Duzenlenebilir => true;
    public virtual bool Silinebilir => true;

    public override void Yenile()
    {
        if (!_sutunlarKuruldu) SutunlariKur();
        var seciliId = Secili?.Id;
        _izgara.DataSource = SatirlariGetir().ToList();
        if (seciliId is null) return;
        var satir = Gorunum.LocateByValue(nameof(ISatir.Id), seciliId.Value);
        if (satir >= 0) Gorunum.FocusedRowHandle = satir;
    }

    public void Ekle() => FormuGoster(null);

    public void Duzenle()
    {
        if (SeciliZorunlu() is { } satir) FormuGoster(satir.Id);
    }

    public void Sil()
    {
        if (SeciliZorunlu() is not { } satir || !Arayuz.Onay(this, "Seçili kayıt silinsin mi? Bu işlem geri alınamaz.")) return;
        Calistir(() => KaydiSil(satir.Id));
    }

    public void ExceleAktar() => Arayuz.DosyaKaydet(this, Baslik, "xlsx", yol => Gorunum.ExportToXlsx(yol));

    public void PdfeAktar() => Arayuz.DosyaKaydet(this, Baslik, "pdf", yol =>
    {
        using var rapor = RaporOlustur();
        rapor.ExportToPdf(yol);
    });

    internal ListeRaporu RaporOlustur() => new(Baslik, Sutunlar, SatirlariGetir().ToList());

    protected void Calistir(Action islem)
    {
        if (Arayuz.Dene(this, islem)) Yenile();
    }

    protected TSatir? SeciliZorunlu()
    {
        if (Secili is { } satir) return satir;
        Arayuz.Bilgi(this, "Önce listeden bir satır seçin.");
        return null;
    }

    protected void FormuGoster(int? id) => Arayuz.Dene(this, () =>
    {
        using var form = FormAc(id);
        if (form?.ShowDialog(this) == DialogResult.OK) Yenile();
    });

    private void SutunlariKur()
    {
        foreach (var tanim in Sutunlar)
        {
            var sutun = Gorunum.Columns.AddVisible(tanim.Alan, tanim.Baslik);
            sutun.Width = tanim.Genislik;
            if (tanim.Bicim is not null)
            {
                sutun.DisplayFormat.FormatType = tanim.Bicim.StartsWith('n') || tanim.Bicim.StartsWith('p') ? FormatType.Numeric : FormatType.DateTime;
                sutun.DisplayFormat.FormatString = tanim.Bicim;
            }
            if (!tanim.Toplam) continue;
            Gorunum.OptionsView.ShowFooter = true;
            sutun.Summary.Add(SummaryItemType.Sum, tanim.Alan, $"{{0:{tanim.Bicim ?? "n2"}}}");
        }
        _sutunlarKuruldu = true;
    }
}
