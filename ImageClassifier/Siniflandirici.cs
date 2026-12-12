using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier;

internal sealed class GorselVerisi
{
    public string Label { get; set; } = "";
    [VectorType(256)]
    public float[] Features { get; set; } = [];

    public static GorselVerisi Hazirla(Image gorsel, string etiket = "")
    {
        using var kucuk = new Bitmap(16, 16);
        using (Graphics cizim = Graphics.FromImage(kucuk))
        {
            cizim.Clear(Color.White);
            cizim.DrawImage(gorsel, new Rectangle(0, 0, 16, 16));
        }

        var pikseller = new float[256];
        for (int y = 0; y < 16; y++)
        for (int x = 0; x < 16; x++)
        {
            Color piksel = kucuk.GetPixel(x, y);
            pikseller[y * 16 + x] = 1f - (piksel.R + piksel.G + piksel.B) / 765f;
        }

        return new GorselVerisi { Label = etiket, Features = pikseller };
    }
}

internal sealed class Tahmin
{
    public string PredictedLabel { get; set; } = "";
    public float[] Score { get; set; } = [];
}

internal sealed class Siniflandirici : IDisposable
{
    private readonly PredictionEngine<GorselVerisi, Tahmin> motor;

    public Siniflandirici(string modelYolu)
    {
        var ml = new MLContext();
        var model = ml.Model.Load(modelYolu, out _);
        motor = ml.Model.CreatePredictionEngine<GorselVerisi, Tahmin>(model);
    }

    public Tahmin TahminEt(Image gorsel) => motor.Predict(GorselVerisi.Hazirla(gorsel));
    public void Dispose() => motor.Dispose();
}
