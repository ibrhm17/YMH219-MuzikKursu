using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using MuzikKursu.Core.Varliklar;
using MuzikKursu.WinForms.Altyapi;

namespace MuzikKursu.WinForms.Formlar;

/// <summary>
/// Bütün ekleme ve düzenleme pencerelerinin atası. Alt formlar alanlarını ekler ve <see cref="Kaydet"/>
/// metodunu yazar; düğmeler, hata gösterimi ve pencere boyutu burada ortak çözülür.
/// </summary>
public abstract class DuzenlemeFormu : XtraForm
{
    private const int NotYuksekligi = 82;

    private readonly LayoutControl _yerlesim = new() { Dock = DockStyle.Fill, AllowCustomization = false };
    private readonly SimpleButton _kaydet = new() { Text = "Kaydet", Width = 110, Height = 32 };
    private readonly SimpleButton _vazgec = new() { Text = "Vazgeç", Width = 110, Height = 32, DialogResult = DialogResult.Cancel };
    private readonly PanelControl _altPanel;
    private int _alanSayisi;

    protected DuzenlemeFormu(string baslik, int genislik = 480)
    {
        Text = baslik;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = ShowInTaskbar = false;
        ClientSize = new Size(genislik, 200);

        // Genişlik baştan verilir; yoksa sağa yaslı düğmeler panel genişlerken pencerenin dışına kayar.
        _altPanel = new PanelControl { Dock = DockStyle.Bottom, Size = new Size(genislik, 52), BorderStyle = BorderStyles.NoBorder };
        _kaydet.Location = new Point(genislik - 240, 10);
        _vazgec.Location = new Point(genislik - 122, 10);
        _kaydet.Anchor = _vazgec.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _kaydet.Click += (_, _) => KaydetVeKapat();
        _altPanel.Controls.Add(_kaydet);
        _altPanel.Controls.Add(_vazgec);

        Controls.Add(_yerlesim);
        Controls.Add(_altPanel);
        AcceptButton = _kaydet;
        CancelButton = _vazgec;
    }

    protected string KaydetMetni { set => _kaydet.Text = value; }

    /// <summary>Alanları nesneye aktarıp servise gönderir. Fırlattığı hata pencerede gösterilir, pencere açık kalır.</summary>
    protected abstract void Kaydet();

    protected T Alan<T>(string baslik, T duzenleyici) where T : Control
    {
        duzenleyici.Name = $"alan{++_alanSayisi}";
        _yerlesim.Root.AddItem(baslik, duzenleyici).Name = $"oge{_alanSayisi}";
        if (duzenleyici is MemoEdit) duzenleyici.MinimumSize = duzenleyici.MaximumSize = new Size(0, NotYuksekligi);
        return duzenleyici;
    }

    protected static ImageComboBoxEdit EnumKutusu<TEnum>(TEnum secili) where TEnum : struct, Enum
    {
        var kutu = new ImageComboBoxEdit();
        foreach (var deger in Enum.GetValues<TEnum>())
            kutu.Properties.Items.Add(new ImageComboBoxItem(deger.Metin(), deger, -1));
        kutu.EditValue = secili;
        return kutu;
    }

    protected static LookUpEdit ListeKutusu<T>(IEnumerable<T> liste, string gorunen, int secili, string ipucu)
    {
        var kutu = new LookUpEdit();
        kutu.Properties.DataSource = liste.ToList();
        kutu.Properties.DisplayMember = gorunen;
        kutu.Properties.ValueMember = "Id";
        kutu.Properties.Columns.Add(new LookUpColumnInfo(gorunen, ""));
        kutu.Properties.ShowHeader = false;
        kutu.Properties.ShowFooter = false;
        kutu.Properties.NullText = ipucu;
        kutu.Properties.SearchMode = SearchMode.AutoSearch;
        if (secili > 0) kutu.EditValue = secili;
        return kutu;
    }

    protected static SpinEdit SayiKutusu(decimal deger, decimal enAz, decimal enCok, bool para = false)
    {
        var kutu = new SpinEdit();
        kutu.Properties.IsFloatValue = para;
        kutu.Properties.MinValue = enAz;
        kutu.Properties.MaxValue = enCok;
        kutu.Properties.Increment = para ? 100 : 1;
        if (para)
        {
            kutu.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            kutu.Properties.DisplayFormat.FormatString = "n2";
        }
        kutu.Value = Math.Clamp(deger, enAz, enCok);
        return kutu;
    }

    protected static CheckEdit Secenek(string metin, bool secili) => new() { Text = metin, Checked = secili };

    protected static int SeciliId(LookUpEdit kutu) => kutu.EditValue is int id ? id : 0;

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        _yerlesim.Root.AddItem(new EmptySpaceItem());
        ClientSize = new Size(ClientSize.Width, _yerlesim.Root.MinSize.Height + _altPanel.Height + 4);
        if (StartPosition == FormStartPosition.CenterScreen) CenterToScreen();
        else CenterToParent();
    }

    private void KaydetVeKapat()
    {
        if (!Arayuz.Dene(this, Kaydet)) return;
        DialogResult = DialogResult.OK;
    }
}
