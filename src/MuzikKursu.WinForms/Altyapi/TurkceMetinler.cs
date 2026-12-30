using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Localization;

namespace MuzikKursu.WinForms.Altyapi;

/// <summary>DevExpress mesaj kutusu ve düzenleyicilerinin İngilizce gelen metinleri.</summary>
internal sealed class TurkceMetinler : Localizer
{
    public override string GetLocalizedString(StringId id) => id switch
    {
        StringId.XtraMessageBoxYesButtonText => "Evet",
        StringId.XtraMessageBoxNoButtonText => "Hayır",
        StringId.XtraMessageBoxOkButtonText => "Tamam",
        StringId.XtraMessageBoxCancelButtonText => "Vazgeç",
        StringId.DateEditToday => "Bugün",
        StringId.DateEditClear => "Temizle",
        _ => base.GetLocalizedString(id)
    };

    public static void Etkinlestir()
    {
        Active = new TurkceMetinler();
        GridLocalizer.Active = new TurkceIzgaraMetinleri();
    }
}

internal sealed class TurkceIzgaraMetinleri : GridLocalizer
{
    public override string GetLocalizedString(GridStringId id) => id switch
    {
        GridStringId.MenuColumnSortAscending => "Artan sırala",
        GridStringId.MenuColumnSortDescending => "Azalan sırala",
        GridStringId.MenuColumnClearSorting => "Sıralamayı kaldır",
        GridStringId.MenuColumnBestFit => "Sütunu sığdır",
        GridStringId.MenuColumnBestFitAllColumns => "Bütün sütunları sığdır",
        GridStringId.MenuColumnGroup => "Bu sütuna göre grupla",
        GridStringId.MenuColumnFilterEditor => "Filtre düzenle",
        _ => base.GetLocalizedString(id)
    };
}
