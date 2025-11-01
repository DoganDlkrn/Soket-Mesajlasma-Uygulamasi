# 💬 TCP Socket Chat Uygulaması - Soket Mesajlaşma

Modern Avalonia UI ile geliştirilmiş TCP Socket tabanlı gerçek zamanlı mesajlaşma uygulaması.

## 🚀 Özellikler

- ✅ **Modern GUI** (Avalonia UI)
- ✅ **TCP Socket** ile yerel ağ üzerinden mesajlaşma
- ✅ **Sunucu/İstemci** modları
- ✅ **Real-time** mesajlaşma
- ✅ **MVVM** mimarisi
- ✅ **ReactiveUI** ile reaktif programlama
- ✅ Clean Architecture (SOLID prensipleri)
- ✅ Dependency Injection

## 📋 Gereksinimler

- .NET 8.0 SDK
- macOS / Windows / Linux (Avalonia cross-platform)

## ⚙️ Kurulum

```bash
# Projeyi klonla
git clone <repository-url>
cd SoketMesajlasma

# Paketleri yükle
dotnet restore

# Build et
dotnet build
```

## ▶️ Çalıştırma

### 🖥️ Sunucu Olarak:

1. Uygulamayı çalıştır:
```bash
dotnet run
```

2. Arayüzde:
   - **Mod:** "Sunucu" seçili bırak
   - **Port:** 9000 (veya istediğin port)
   - **"Bağlan"** butonuna tıkla
   - İstemci bekleniyor...

### 📱 İstemci Olarak:

**YENİ BİR TERMINAL** aç ve:

1. Uygulamayı tekrar çalıştır:
```bash
cd SoketMesajlasma
dotnet run
```

2. Arayüzde:
   - **Mod:** "İstemci" seç (radio button)
   - **IP:** `localhost` (veya sunucunun IP'si)
   - **Port:** 9000
   - **"Bağlan"** butonuna tıkla

3. Artık mesajlaşabilirsin! 💬

## 🎯 Kullanım

- **Mesaj Yaz:** Alt kısımdaki textbox'a yaz
- **Gönder:** Enter tuşuna bas VEYA "Gönder" butonuna tıkla
- **Bağlantı Kes:** "Bağlantıyı Kes" butonuna tıkla
- **Çıkış:** Pencereyi kapat (X)

## 🏗️ Proje Yapısı

```
SoketMesajlasma/
├── Views/             # Avalonia UI XAML dosyaları
├── ViewModels/        # MVVM ViewModels
├── Models/            # Veri modelleri
├── Services/          # Servis implementasyonları
├── Interfaces/        # Interface tanımları
├── Converters/        # XAML data converters
├── App.axaml          # Ana uygulama tanımı
└── Program.cs         # Entry point
```

## 🔧 Yapılandırma

`appsettings.json` dosyasından network yapılandırması yapılabilir.

## 📦 Kullanılan Paketler

- `Avalonia` (v11.0.10)
- `Avalonia.Desktop` (v11.0.10)
- `Avalonia.Themes.Fluent` (v11.0.10)
- `Avalonia.ReactiveUI` (v11.0.10)
- `Microsoft.Extensions.Configuration.Json` (v8.0.0)
- `Microsoft.Extensions.DependencyInjection` (v8.0.0)
- `System.Reactive` (v6.0.0)

## 🎯 Teknolojiler

- **C# .NET 8.0**
- **Avalonia UI** (Cross-platform GUI)
- **ReactiveUI** (Reactive programming)
- **MVVM** (Model-View-ViewModel)
- **TCP Socket Programming**

## 🌐 Ağ Notları

- **Localhost:** Aynı bilgisayarda iki uygulama çalıştırmak için
- **Yerel Ağ:** Farklı bilgisayarlarda mesajlaşmak için sunucu bilgisayarın IP'sini kullan
- **Port:** Varsayılan 9000, firewall'da açık olmalı

## 📸 Ekran Görüntüleri

- Modern, temiz arayüz
- Gerçek zamanlı mesajlaşma
- Bağlantı durumu göstergesi
- Kullanıcı dostu tasarım

## 📄 Lisans

Eğitim amaçlıdır.
