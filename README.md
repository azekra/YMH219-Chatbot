# 🤖 YMH219 - Chatbot

**Nesne Tabanlı Programlama (YMH 219)** dersi kapsamında **C#** ve **.NET 10 Windows Forms** kullanılarak geliştirilen, bulut tabanlı **Google Gemini API** (LLM) ile bağlantı kurarak kullanıcıyla sohbet edebilen masaüstü uygulamasıdır.

Bu proje, `HttpClient` ile HTTP POST isteği gönderme ve JSON gövdesi hazırlama, asenkron programlama (`async`/`await`) ile arayüzü (UI) dondurmadan çalışma, `System.Text.Json` ile JSON serileştirme/çözümleme, konuşma geçmişini bir koleksiyonla tutarak bağlamı (context) koruma, sohbet mantığını ayrı bir servis sınıfında (`ChatServisi`) kapsülleme ve hata yönetimi kavramlarını uygulamalı olarak göstermek amacıyla geliştirilmiştir.

---

## 📸 Ekran Görüntüleri

### Ana Ekran
![](images/homesc.png)

### Model Seç
![](images/model.png)

---

## 🛠️ Kullanılan Teknolojiler ve NuGet Paketleri

* **Programlama Dili:** C#
* **Platform & Framework:** .NET 10 / Windows Forms (WinForms)
* **Dil Modeli (LLM) Servisi:** Bulut tabanlı **Google Gemini API** (API anahtarı gerektirir)
* **Ağ İletişimi (HTTP):** `System.Net.Http` (`HttpClient` ile JSON gövdeli POST istekleri)
* **JSON İşlemleri:** `System.Text.Json` (İstek gövdesini serileştirme ve API yanıtını çözümleme)
* **Asenkron Programlama:** `async` / `await` yapısı
* **Bağlam Yönetimi:** Konuşma geçmişinin koleksiyon (`List<...>`) yapısı ile tutulması
* **Geliştirme Ortamı (IDE):** Visual Studio 2026
* **Sürüm Kontrolü:** Git & GitHub
* **NuGet Paketleri:** Harici bir NuGet paketi kullanılmamıştır. Proje tamamen standart .NET 10 ve Windows Forms kütüphaneleri ile geliştirilmiştir.

---

## 🚀 Kurulum ve Çalıştırma Adımları

Projeyi yerel bilgisayarınızda çalıştırmak için aşağıdaki adımları izleyebilirsiniz:

1. **Gereksinimler:** Bilgisayarınızda **Windows 10/11** işletim sistemi, **.NET 10 SDK**, **Visual Studio 2026** (veya uyumlu bir sürüm), aktif bir **internet bağlantısı** ve geçerli bir **Gemini API anahtarı** bulunmalıdır.
2. **Depoyu Klonlayın:**
   ```bash
   git clone [https://github.com/azekra/YMH219-Chatbot.git](https://github.com/azekra/YMH219-Chatbot.git)
   ```
3. **API Anahtarını Yapılandırın:**
   Kendi **Google Gemini API** anahtarınızı kaynak koda gömmeden, projenin kullandığı yerel yapılandırma dosyasına veya ortam değişkenine (environment variable) tanımlayın. Yerel anahtar dosyası `.gitignore` ile sürüm kontrolü dışında tutulmalıdır.
4. **Projeyi Açın:**
   İndirdiğiniz klasör içerisindeki `.sln` veya `.slnx` çözüm dosyasını **Visual Studio** ile açın.
5. **Derleyin ve Çalıştırın:**
   Üst menüden **Başlat (Start)** butonuna tıklayın veya klavyeden `F5` tuşuna basarak uygulamayı başlatın.

---

## ✨ Uygulamanın Temel Özellikleri

* **Anlık Sohbet Arayüzü:** Kullanıcı mesaj yazıp gönderebilir ve Gemini modelinden gelen yanıtlar doğrudan arayüz üzerinde görüntülenir.
* **Bağlam Koruma (Konuşma Geçmişi):** Önceki mesajlar bir koleksiyon içerisinde tutularak her API isteğinde modele iletilir; böylece bot konuşmanın bağlamını koruyabilir.
* **Asenkron ve Akıcı Çalışma:** Tüm HTTP POST istekleri `async`/`await` ile arka planda yürütülür; yanıt beklenirken kullanıcı arayüzü donmaz.
* **Nesne Tabanlı Servis Mimarisi:** API bağlantısı, JSON hazırlama/çözümleme ve geçmiş yönetimi arayüz kodundan ayrılarak `ChatServisi` sınıfında kapsüllenmiştir.
* **Hata Yönetimi:** İnternet bağlantısı kesintisi, geçersiz/eksik API anahtarı veya servis erişim sorunlarında uygulama çökmeden kullanıcıya anlaşılır hata mesajları gösterir.

### 🧱 Proje Yapısı

| Dosya | Açıklama |
|---|---|
| `Program.cs` | Uygulamanın başlangıç noktasıdır. |
| `Form1.cs` | Sohbet arayüzü kontrollerini, kullanıcı etkileşimlerini ve mesaj görüntülemeyi yönetir. |
| `ChatServisi.cs` | `HttpClient` ile Gemini API POST isteklerini, JSON serileştirme/çözümleme işlemlerini ve konuşma geçmişini yönetir. |

---

## 📝 Bilinen Sınırlamalar ve Geliştirme Notları

* **İnternet ve API Bağımlılığı:** Uygulama bulut tabanlı **Google Gemini API** kullandığı için aktif internet bağlantısı ve geçerli bir API anahtarı gerektirir. API kullanım kotaları ve istek hız limitleri (rate limit) uygulanabilir.
* **API Anahtarı Güvenliği:** Gemini API anahtarı kesinlikle kaynak koda sabit olarak (hardcoded) yazılmamalı ve GitHub deposuna yüklenmemelidir; yerel ortam değişkenlerinde veya `.gitignore` ile hariç tutulan yerel yapılandırma dosyalarında saklanmalıdır.
* **Platform Bağımlılığı:** Windows Forms kullanıldığı için uygulama yalnızca Windows işletim sisteminde çalışmaktadır.
* **Etik ve Yasal Kullanım:** Uygulama yalnızca yasal ve eğitsel amaçlarla geliştirilmiştir; zararlı veya istismar amaçlı içerik üretimi için kullanılmamalıdır.
* **Gelecek Geliştirmeler:** İlerleyen sürümlerde bota sistem talimatı/rolü (System Prompt) tanımlama, sohbet geçmişini dosyaya kaydetme/okuma, farklı Gemini modellerini seçebilme ve geçmişi temizleme komutu özellikleri eklenebilir.
* **Depo Notları:** Derleme çıktıları ve Visual Studio geçici dosyaları (`bin/`, `obj/`, `.vs/`) `.gitignore` dosyası aracılığıyla sürüm kontrolü dışında tutulmaktadır.

---

## 👨‍💻 Geliştirici Bilgileri

* **Ad Soyad:** [Enes Zukra]
* **Öğrenci Numarası:** [250541616]
