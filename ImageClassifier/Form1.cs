using System.Runtime.InteropServices;
using Microsoft.ML;

namespace ImageClassifier;

public partial class Form1 : Form
{
    public Form1() => InitializeComponent();

    private void GorselSec()
    {
        using var secici = new OpenFileDialog
        {
            Filter = "Görüntüler|*.png;*.jpg;*.jpeg;*.bmp|Tüm dosyalar|*.*",
            CheckFileExists = true
        };
        if (secici.ShowDialog(this) != DialogResult.OK)
            return;

        tahmin.Text = "";
        guven.Text = "";
        durum.Text = "";
        goruntu.Image?.Dispose();
        goruntu.Image = null;

        try
        {
            using var dosya = Image.FromFile(secici.FileName);
            goruntu.Image = new Bitmap(dosya);
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException or ArgumentException or ExternalException or OutOfMemoryException)
        {
            durum.Text = "Görüntü açılamadı. Geçerli bir PNG, JPEG veya BMP dosyası seçin.";
            return;
        }

        string model = Path.Combine(AppContext.BaseDirectory, "model.zip");
        try
        {
            using var siniflandirici = new Siniflandirici(model);
            Tahmin sonuc = siniflandirici.TahminEt(goruntu.Image);
            tahmin.Text = sonuc.PredictedLabel;
            guven.Text = $"Model olasılığı  {sonuc.Score.Max():P1}";
            durum.Text = Path.GetFileName(secici.FileName);
        }
        catch (FileNotFoundException)
        {
            durum.Text = "Model dosyası bulunamadı. Projeyi model.zip ile tekrar derleyin.";
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException or FormatException)
        {
            durum.Text = "Model yüklenemedi veya tahmin tamamlanamadı.";
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        goruntu.Image?.Dispose();
        base.OnFormClosed(e);
    }
}
