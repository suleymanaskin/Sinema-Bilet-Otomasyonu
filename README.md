# Sinema Bilet Otomasyon Sistemi

Bu proje, C# ve Windows Forms kullanılarak geliştirilmiş, 3 aşamalı (Wizard mimarisi) bir sinema bilet satış simülasyonudur. Kullanıcı deneyimi (UX) ve arka plan veri güvenliği ön planda tutularak tasarlanmıştır.

##  Projenin Amacı ve Mimari Yapısı
Sistem, kullanıcının adım adım ilerlediği ve hatalı giriş yapmasının tamamen engellendiği kontrollü bir akışa sahiptir. Formlar arası veri taşıma işlemi, geleneksel yöntemler yerine **Static Class (SiparisManager)** mimarisi kullanılarak merkezi bir bellek üzerinden yönetilmiştir.

## Öne Çıkan Özellikler

* **3 Aşamalı Wizard Akışı:** Film/Seans Seçimi ➔ Dinamik Koltuk Seçimi ➔ Güvenli Ödeme ve Fiş Yazdırma.
* **Dinamik Nesne Oluşturma:** Sinema salonu koltukları sürükle-bırak yöntemiyle değil, arka planda C# döngüleri ile dinamik ve algoritmik olarak ekrana çizdirilmiştir.
* **Katı Veri Doğrulama (Validation):** * Eksik ad-soyad, seçilmeyen koltuk veya boş bırakılan seans kontrolleri.
  * `MaskedTextBox` kullanılarak 16 haneli Kredi Kartı numarası ve CVV format zorunluluğu.
* **Simüle Edilmiş Ödeme Beklemesi:** `Timer` kullanılarak gerçeğe en yakın ödeme onay süreci simülasyonu.
* **Dinamik Fiş Oluşturma:** Seçilen tüm verilerin, kartın sadece son 4 hanesi gizlenerek (maskelenerek) bir ListBox üzerinde anlık olarak fişe dönüştürülmesi.

## 🛠️ Kullanılan Teknolojiler
* **Dil:** C# (Nesne Yönelimli Programlama - OOP)
* **Platform:** .NET Framework / Windows Forms App
* **IDE:** Visual Studio
## Geliştirici
* Süleyman Aşkın
