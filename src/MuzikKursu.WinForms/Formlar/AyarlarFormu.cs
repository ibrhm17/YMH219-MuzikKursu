using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using MuzikKursu.Core.YapayZeka;
using MuzikKursu.WinForms.Altyapi;

namespace MuzikKursu.WinForms.Formlar;

public sealed class AyarlarFormu : DuzenlemeFormu
{
    private readonly Ayarlar _ayarlar;
    private readonly ImageComboBoxEdit _saglayici;
    private readonly TextEdit _anahtar, _geminiModeli, _ollamaAdresi, _ollamaModeli;

    public AyarlarFormu(Ayarlar ayarlar) : base("Yapay zeka ayarları", 560)
    {
        _ayarlar = ayarlar;
        _saglayici = new ImageComboBoxEdit();
        _saglayici.Properties.Items.Add(new ImageComboBoxItem("Google Gemini (internet)", YapayZekaSaglayicisi.Gemini, -1));
        _saglayici.Properties.Items.Add(new ImageComboBoxItem("Ollama (bu bilgisayar)", YapayZekaSaglayicisi.Ollama, -1));
        _saglayici.EditValue = ayarlar.Saglayici;
        Alan("Servis", _saglayici);

        _anahtar = Alan("Gemini API anahtarı", GirisFormu.ParolaKutusu());
        _anahtar.Properties.NullValuePrompt = ayarlar.GeminiAnahtari.Length > 0 ? "Kayıtlı (değiştirmek için yeni anahtar yazın)" : "aistudio.google.com adresinden alınır";
        _geminiModeli = Alan("Gemini modeli", new TextEdit { Text = ayarlar.GeminiModeli });
        _ollamaAdresi = Alan("Ollama adresi", new TextEdit { Text = ayarlar.OllamaAdresi });
        _ollamaModeli = Alan("Ollama modeli", new TextEdit { Text = ayarlar.OllamaModeli });
    }

    protected override void Kaydet()
    {
        _ayarlar.Saglayici = (YapayZekaSaglayicisi)_saglayici.EditValue;
        if (_anahtar.Text.Length > 0) _ayarlar.GeminiAnahtari = _anahtar.Text;
        _ayarlar.GeminiModeli = Dolu(_geminiModeli.Text, GeminiSohbetServisi.VarsayilanModel);
        _ayarlar.OllamaAdresi = Dolu(_ollamaAdresi.Text, OllamaSohbetServisi.VarsayilanAdres);
        _ayarlar.OllamaModeli = Dolu(_ollamaModeli.Text, OllamaSohbetServisi.VarsayilanModel);
        _ayarlar.Kaydet();
    }

    private static string Dolu(string metin, string varsayilan) => string.IsNullOrWhiteSpace(metin) ? varsayilan : metin.Trim();
}
