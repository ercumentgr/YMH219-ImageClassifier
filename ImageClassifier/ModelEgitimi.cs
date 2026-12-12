using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using Microsoft.ML;

namespace ImageClassifier;

internal static class ModelEgitimi
{
    public static void Calistir(string projeDizini)
    {
        var rastgele = new Random(219);
        string ornekDizini = Path.Combine(projeDizini, "Examples");
        Directory.CreateDirectory(ornekDizini);
        var egitim = GorselleriHazirla(rastgele, 180);
        var test = GorselleriHazirla(rastgele, 40, ornekDizini);

        var ml = new MLContext(seed: 219);
        IDataView veri = ml.Data.LoadFromEnumerable(egitim);
        var hat = ml.Transforms.Conversion.MapValueToKey("Label")
            .Append(ml.MulticlassClassification.Trainers.SdcaMaximumEntropy())
            .Append(ml.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

        var model = hat.Fit(veri);
        var olcum = ml.MulticlassClassification.Evaluate(
            model.Transform(ml.Data.LoadFromEnumerable(test)));
        ml.Model.Save(model, veri.Schema, Path.Combine(projeDizini, "model.zip"));
        File.WriteAllText(Path.Combine(projeDizini, "egitim-sonucu.txt"),
            FormattableString.Invariant($"Eğitim: {egitim.Count} | Test: {test.Count} | CPU\nTest doğruluğu: {olcum.MicroAccuracy:P1}\n"));
    }

    private static List<GorselVerisi> GorselleriHazirla(Random rastgele, int adet, string? ornekDizini = null)
    {
        var veri = new List<GorselVerisi>();
        foreach (string etiket in new[] { "Daire", "Üçgen" })
        {
            for (int i = 0; i < adet; i++)
            {
                using var gorsel = new Bitmap(128, 128);
                using var cizim = Graphics.FromImage(gorsel);
                cizim.SmoothingMode = SmoothingMode.AntiAlias;
                int zemin = rastgele.Next(232, 256);
                cizim.Clear(Color.FromArgb(zemin, zemin, zemin));
                using var firca = new SolidBrush(Color.FromArgb(
                    rastgele.Next(15, 125), rastgele.Next(15, 125), rastgele.Next(15, 125)));
                int boyut = rastgele.Next(68, 102);
                int x = (128 - boyut) / 2 + rastgele.Next(-7, 8);
                int y = (128 - boyut) / 2 + rastgele.Next(-7, 8);
                if (etiket == "Daire")
                    cizim.FillEllipse(firca, x, y, boyut, boyut);
                else
                    cizim.FillPolygon(firca,
                        [new Point(x + boyut / 2, y), new Point(x + boyut, y + boyut), new Point(x, y + boyut)]);

                veri.Add(GorselVerisi.Hazirla(gorsel, etiket));
                if (i == 0 && ornekDizini is not null)
                    gorsel.Save(Path.Combine(ornekDizini, etiket == "Daire" ? "daire.png" : "ucgen.png"), ImageFormat.Png);
            }
        }

        return veri;
    }
}
