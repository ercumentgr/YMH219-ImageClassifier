# YMH219-ImageClassifier · ML.NET Görüntü Sınıflandırma

YMH 219 için hazırlanan Windows Forms uygulaması, açık zemin üzerindeki tek bir şekli daire veya üçgen olarak sınıflandırır. Seçilen görüntüyü önizler ve tahmin edilen kategoriyle model olasılığını gösterir.

## Kullanılan teknolojiler

C#, .NET 9, Windows Forms, System.Drawing ve Microsoft.ML 4.0.2. Model, [ML.NET SDCA Maximum Entropy](https://learn.microsoft.com/en-us/dotnet/api/microsoft.ml.trainers.sdcamaximumentropymulticlasstrainer) algoritmasıyla eğitilir.

## Kurulum ve çalıştırma

Windows'ta .NET 9 SDK gerekir. Visual Studio 2022 17.12 veya üstünde **.NET masaüstü geliştirme** iş yüküyle çözümü açın ve F5 tuşuna basın. Terminalden depo kökünde:

```powershell
dotnet run --project ImageClassifier/ImageClassifier.csproj
```

**Görüntü seç** ile `ImageClassifier/Examples` klasöründeki örneklerden birini açın. Dağıtılan `model.zip` derleme sırasında çıktı klasörüne kopyalanır.

## Temel özellikler

- PNG, JPEG ve BMP görüntüsü seçme ve PictureBox ile önizleme.
- ML.NET ile iki sınıftan birini tahmin etme ve modelin olasılığını gösterme.
- Geçersiz görüntü, eksik model ve tahmin hatalarında arayüzde geri bildirim.

## Veri seti ve eğitim

`ModelEgitimi.cs`, sabit bir rastgelelik tohumu ile farklı boyut, konum ve renklerde 128 × 128 piksel etiketli şekiller üretir. Her kategoriden 180 eğitim ve 40 ayrı test görüntüsü kullanılır. CPU üzerinde eğitilen model, 16 × 16 gri ton özellikleriyle çalışır. Bu çalıştırmada 80 sentetik test görüntüsünün tamamı doğru sınıflandırıldı.

Depo kökünden yeniden eğitim:

```powershell
dotnet run --project ImageClassifier/ImageClassifier.csproj -- --egit (Resolve-Path ImageClassifier).Path
```

Bu komut modeli, değerlendirme özetini ve iki test örneğini yeniden üretir.

## Ekran görüntüleri

![Daire tahmini](docs/daire-tahmini.png)

![Üçgen tahmini](docs/ucgen-tahmini.png)

## Bilinen sınırlamalar ve geliştirme notları

Model, açık arka planda yaklaşık merkezde bulunan daireler ve ucu yukarı bakan üçgenlerle eğitilmiştir. Fotoğraflarda, farklı yönlerde veya birden çok şekil olduğunda güvenilir sonuç beklenmez. Gösterilen olasılık modelin iki eğitim sınıfı arasındaki dağılımıdır. Sentetik test sonucu yalnızca bu veri dağılımına aittir.

## Öğrenci

Ercüment Gür · 220542007
