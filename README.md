# KampusIstekArizaBildirimSistemi
C# ve Windows Forms ile geliştirilen Kampüs İstek ve Arıza Bildirim Sistemi.
# Kampüs İstek ve Arıza Bildirim Sistemi

C# ve Windows Forms kullanılarak geliştirilen Kampüs İstek ve Arıza Bildirim Sistemi, üniversite kampüslerinde karşılaşılan teknik arızaların ve öğrencilerin isteklerinin kolayca bildirilmesini, yönetilmesini ve takip edilmesini sağlayan bir masaüstü uygulamasıdır.

Uygulama; öğrenci, yönetici ve teknik servis olmak üzere üç farklı kullanıcı rolüne sahiptir. Her kullanıcı kendi yetkisine uygun işlemleri gerçekleştirebilir.

Proje, Nesne Yönelimli Programlama (OOP) prensipleri dikkate alınarak geliştirilmiştir. Veriler harici bir veritabanı kullanılmadan uygulama belleğinde tutulmaktadır.

## Özellikler

- **Kullanıcı Girişi:** Öğrenci, yönetici ve teknik servis kullanıcıları kendi hesaplarıyla sisteme giriş yapabilir.
- **Arıza Bildirimi:** Öğrenciler kampüs içerisinde karşılaştıkları teknik arızaları tür, konum ve açıklama bilgileriyle bildirebilir.
- **İstek Gönderme:** Öğrenciler kampüsle ilgili istek ve önerilerini sisteme iletebilir.
- **Bildirim Takibi:** Öğrenciler gönderdikleri arıza ve isteklerin durumlarını takip edebilir.
- **Yönetici Paneli:** Yönetici tüm bildirimleri görüntüleyebilir, arızaların önceliklerini belirleyebilir ve teknik personele atama yapabilir.
- **İstek Yönetimi:** Yönetici öğrenci isteklerini inceleyebilir, yanıtlayabilir ve durumlarını güncelleyebilir.
- **Teknik Servis Paneli:** Teknik personel kendisine atanan arızaları görüntüleyebilir, arıza durumlarını güncelleyebilir ve teknik not ekleyebilir.
- **Otomatik Öncelik Belirleme:** Benzer konum ve türdeki tamamlanmamış arızaların sayısına göre sistem tarafından öncelik belirlenebilir.

## Kullanılan Teknolojiler

- C#
- .NET 8
- Windows Forms
- Visual Studio 2022
- Nesne Yönelimli Programlama (OOP)

## Proje Yapısı

Proje iki ayrı katmandan oluşmaktadır:

```text
KampusIstekArizaBildirimSistemi/
│
├── KampusIstekArizaBildirimSistemi/
│   ├── Form1.cs
│   ├── Program.cs
│   ├── ogrenci_anaekran.cs
│   ├── ogrenci_arizabildir.cs
│   ├── ogrenci_istekgonder.cs
│   ├── ogrenci_bildirimlerim.cs
│   ├── yonetici_anaekran.cs
│   ├── yonetici_arizayonet.cs
│   ├── yonetici_istekyonet.cs
│   ├── yonetici_tumbildirimler.cs
│   ├── teknikservis_anaekran.cs
│   └── teknikservis_arizalarim.cs
│
├── Proje.KampusIstekArizaBildirimSistemi/
│   ├── IBildirim.cs
│   ├── Bildirim.cs
│   ├── Arizalar.cs
│   ├── İstekler.cs
│   ├── Kullanicilar.cs
│   ├── Ogrenci.cs
│   ├── Yonetici.cs
│   └── TeknikServis.cs
│
└── KampusIstekArizaBildirimSistemi.sln
```

## Uygulanan Nesne Yönelimli Programlama Prensipleri

| OOP Prensibi | Projedeki Kullanımı |
|---|---|
| Interface | `IBildirim` arayüzü bildirim sınıflarının uygulaması gereken ortak yapıyı tanımlar. |
| Soyut Sınıf (Abstract Class) | `Bildirim` ve `Kullanicilar` soyut sınıfları ortak özellikleri ve davranışları tanımlar. |
| Kalıtım (Inheritance) | `Arizalar` ve `İstekler`, `Bildirim` sınıfından; kullanıcı rolleri ise `Kullanicilar` sınıfından türetilmiştir. |
| Polimorfizm (Polymorphism) | Farklı bildirim türleri ortak `Bildirim` listesi üzerinden yönetilir. |
| Virtual / Override | Bildirim sınıfındaki sanal metotlar alt sınıflarda ihtiyaca göre yeniden tanımlanır. |
| Encapsulation (Kapsülleme) | Sınıfların özel alanları ve özellikleri aracılığıyla verilerin kontrolü sağlanır. |

## Kurulum ve Çalıştırma

### Gereksinimler

- Windows 10 veya Windows 11
- Visual Studio 2022
- .NET 8 SDK
- Visual Studio içerisinde .NET masaüstü geliştirme iş yükü

### Uygulamayı Çalıştırma

1. Projeyi GitHub üzerinden indirin veya ZIP olarak bilgisayarınıza alın.
2. ZIP dosyasını bir klasöre çıkartın.
3. `KampusIstekArizaBildirimSistemi.sln` dosyasını Visual Studio ile açın.
4. Windows Forms projesini başlangıç projesi olarak seçin.
5. `F5` tuşuna basarak uygulamayı çalıştırın.

## Veri Saklama

Bu projede harici bir veritabanı kullanılmamıştır. Kullanıcılar ve bildirimler uygulama çalıştığı sürece bellekte tutulmaktadır. Uygulama kapatıldığında oluşturulan bildirimler silinir.

## Proje Hakkında

Bu proje, Nesne Yönelimli Programlama dersi kapsamında C# kullanılarak eğitim amacıyla geliştirilmiştir.

