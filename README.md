<p align="center">
  <img src="GuzellikMerkezi/amblem.png" alt="Işıltı Güzellik Merkezi amblemi" width="140">
</p>

# Işıltı Güzellik Merkezi

Güzellik merkezleri için müşteri, randevu ve taksit takibi yapan masaüstü uygulaması.

Fırat Üniversitesi Teknoloji Fakültesi Yazılım Mühendisliği Bölümü, **YMH219 – Nesne Tabanlı Programlama** dersi dönem projesidir.

## Neler yapabiliyor?

- **Müşteriler:** Müşteri ekleme, düzenleme, silme ve arama. Kayıtlı müşteriye yeni işlem satışı.
- **Randevu:** Günlük randevu listesi, geldi / gelmedi takibi, müşterinin kaçıncı seansa geldiği.
- **Ödemeler:** Taksitleri ay ay gösterir. Ödenen yeşil, eksik ödenen sarı, ödenmeyen turuncu görünür.
- **Hizmetler:** Merkezin verdiği hizmetler, seans sayıları ve fiyatları.
- **PDF çıktısı:** Seçilen müşterinin taksitlerini ve kalan borcunu gösteren ödeme özeti.
- **Yapay zekâ asistanı:**
  - "Ayşe Örnek yarın saat 3'te lazere gelecek" cümlesinden randevu hazırlar. Kaydetmeden önce kullanıcı onaylar.
  - Müşterinin seans ve ödeme durumunu birkaç cümleyle özetler.

## Kullanılan teknolojiler

| Teknoloji | Ne için? |
|---|---|
| C# / .NET 10, Windows Forms | Uygulamanın kendisi |
| DevExpress 26.2 (deneme sürümü) | Tablolar, form araçları ve PDF raporu |
| SQLite (`Microsoft.Data.Sqlite`) | Veritabanı |
| Ollama, `gemma3:4b` modeli | Yapay zekâ asistanı |
| Visual Studio 2026 | Geliştirme ortamı |

Yapay zekâ bilgisayarın kendisinde çalışır. API anahtarı istemez ve müşteri bilgilerini internete göndermez.

## Nasıl çalıştırılır?

1. Visual Studio 2026'yı **.NET masaüstü geliştirme** iş yüküyle kurun.
2. DevExpress 26.2'yi (deneme sürümü olabilir) **WinForms** ve **Reporting** ürünleriyle kurun.
3. Projeyi indirin:
   ```
   git clone https://github.com/Melikeee-hub/GuzellikMerkezi.git
   ```
4. `GuzellikMerkezi.slnx` dosyasını Visual Studio ile açıp **F5**'e basın.

Veritabanı için ayrı bir kurulum gerekmez. Uygulama ilk açılışta `guzellik_merkezi.sql` dosyasını çalıştırır, tabloları ve örnek kayıtları kendisi oluşturur.

**Yapay zekâ asistanı için (isteğe bağlı):** [Ollama](https://ollama.com)'yı kurup modeli indirin:

```
ollama pull gemma3:4b
```

Ollama kapalıysa sadece asistan çalışmaz, uygulamanın geri kalanı normal çalışır.

## Kodun yapısı

```
GuzellikMerkezi/
├── Modeller/     Musteri, Hizmet, Satis, Randevu, Odeme sınıfları ve kuralları
├── Veri/         Kayıtları veritabanına yazan depo sınıfları
├── YapayZeka/    Ollama bağlantısı ve asistan
├── Raporlar/     PDF ödeme özeti
├── *Ekrani.cs    Ekranlar
├── *Formu.cs     Ekleme ve düzenleme pencereleri
└── guzellik_merkezi.sql   Tablolar ve örnek kayıtlar
```

### Nesne tabanlı programlama nerede kullanıldı?

| Kavram | Örnek |
|---|---|
| Soyut sınıf | `Varlik`, `Depo<T>`, `ListeEkrani` |
| Kalıtım | `Musteri : Varlik`, `MusteriEkrani : ListeEkrani` |
| Kapsülleme | `Musteri.Telefon`: numara nasıl yazılırsa yazılsın tek biçimde saklanır |
| Çok biçimlilik | Her sınıf `HataBul()` metodunda kendi kurallarını denetler |
| Arayüz (interface) | `IDepo<T>`, `IYapayZeka` |
| Generic | `Depo<T>`, `IDepo<T>` |
| Hata yönetimi | `KuralHatasi` sınıfı ve `try/catch` |

### Veritabanı

Beş tablo vardır: `Musteriler`, `Hizmetler`, `Paketler` (satışlar), `Seanslar` (randevular) ve `Odemeler`. Her satış bir müşteriye ve bir hizmete, her randevu ve ödeme de bir satışa bağlıdır.

## Yapay zekâ kullanımı hakkında

Bu projenin geliştirilmesinde **Claude** (Anthropic) adlı yapay zekâ aracından yararlanıldı. Projenin konusu, uygulamada hangi özelliklerin olacağı, ekranların nasıl çalışacağı ve tasarım seçimleri geliştiriciye aittir. Her özellik geliştirici tarafından denenmiş ve geri bildirimle düzeltilmiştir.

## Notlar

- Uygulamadaki müşteriler örnektir, gerçek kişilere ait bilgi içermez.
- DevExpress'in deneme sürümü kullanıldığı için PDF çıktısının başında lisans uyarısı görünür.

## Geliştiren

[Melikeee-hub](https://github.com/Melikeee-hub)
