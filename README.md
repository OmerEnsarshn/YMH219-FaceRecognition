# YMH219-FaceRecognition

Windows Forms ve OpenCvSharp kullanılarak hazırlanmış, yerel görüntü veya kamera akışı üzerinde yüz algılama ve etiketleme demonstrasyonu.

## Amaç

Bu proje; harici NuGet kütüphanesi kullanımı, kamera/görüntü işleme, `PictureBox` güncellemesi, sınıf/metot düzeni ve hata yönetimini göstermektedir. Uygulama yalnızca yerel ve gönüllü örnekler üzerinde ders demonstrasyonu amacıyla kullanılmalıdır.

## Kullanılan teknoloji / NuGet paketleri

- C#
- .NET 10 Windows Forms
- `OpenCvSharp4`
- `OpenCvSharp4.Extensions`
- `OpenCvSharp4.runtime.win`
- OpenCV Haar Cascade `haarcascade_frontalface_default.xml`

## Kurulum ve çalıştırma

1. `YMH219.FaceRecognition/YMH219.FaceRecognition.csproj` dosyasını Visual Studio ile açın.
2. NuGet bağımlılıklarının restore edilmesini bekleyin.
3. `Models/haarcascade_frontalface_default.xml` dosyasının proje içinde bulunduğunu kontrol edin.
4. Projeyi derleyip çalıştırın.
5. `Görüntü Seç` ile yerel bir görüntü açın veya `Kamerayı Başlat` düğmesine basın.
6. `Yerel etiket` listesinden `Gönüllü 1` ya da `Gönüllü 2` seçin. Algılanan yüzler seçilen etiketle işaretlenir.
7. Kamera akışını sonlandırmak için `Kamerayı Durdur` düğmesini kullanın.

## Temel özellikler

- Kamera görüntüsünü başlatma ve durdurma
- JPG, JPEG, PNG ve BMP görüntüsü seçme
- Haar Cascade ile yüz bölgesi algılama
- Algılanan yüzleri dikdörtgenle işaretleme
- İki yerel demo etiketiyle temel etiketleme: `Gönüllü 1` ve `Gönüllü 2`
- Algılanan yüz sayısını ve aktif işlemi arayüzde gösterme
- Kamera, model veya görüntü erişilemediğinde anlaşılır hata mesajı

## Ekran görüntüleri

![Görüntü seçme ve yüz algılama ekranı](docs/screenshots/image-detection.svg)

![Kamera durumu ekranı](docs/screenshots/camera-status.svg)

## Sınırlamalar / geliştirme notları

- Bu çalışma yüz algılama ve yerel etiketleme demonstrasyonudur; merkezi bir kişi veritabanı veya uzaktan kimlik takibi içermez.
- Etiketler, ders yönergesindeki temel yerel örnek gösterimini karşılamak için kullanıcı tarafından seçilir; gerçek kişi tanıma eğitimi yapılmaz.
- Kamera erişimi, Windows kamera izinlerine ve cihazın kullanılabilir olmasına bağlıdır.
- `haarcascade_frontalface_default.xml` modeli bulunamazsa uygulama kullanıcıya hata bildirir.

## Öğrenci bilgisi

- Ad-soyad: Ömer Ensar Şahin
- Öğrenci numarası: 250542022
