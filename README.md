# YMH219 - İstemci-Sunucu Chat Uygulaması (TCP/IP)

## 1. Proje Adı ve Kısa Açıklama
**YMH219-ChatApp**, Nesne Tabanlı Programlama (YMH 219) dersi kapsamında `TcpListener`, `TcpClient` ve `async/await` kullanılarak geliştirilmiş çoklu istemci destekli TCP/IP sohbet uygulamasıdır. Tek bir başlatıcı arayüz üzerinden hem **Sunucu (Server)** hem de birden fazla **İstemci (Client)** penceresi açılarak yerel bilgisayarda (`127.0.0.1`) veya yerel ağda (LAN) anlık mesajlaşma yapılabilir.

## 2. Kullanılan Teknoloji / NuGet Paketleri
- **Dil:** C# 12
- **Platform:** .NET 8.0 (`net8.0-windows`)
- **Ağ ve Asenkron Yapı:** `System.Net.Sockets` (`TcpListener`, `TcpClient`), `StreamReader`/`StreamWriter`, `async/await`, `System.Text.Json`
- **Harici NuGet Paketi:** Gerekli değildir.

## 3. Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/<kullanici-adiniz>/YMH219-ChatApp.git
   ```
2. `YMH219-ChatApp.sln` dosyasını **Visual Studio 2022** ile açın ve **F5** ile çalıştırın.
3. Açılan başlatıcı pencereden önce **"Sunucu Penceresi Aç"** butonuna tıklayıp `5000` portunda **Sunucuyu Başlat** deyin.
4. Ardından 1 veya daha fazla kez **"İstemci Penceresi Aç"** butonuna tıklayıp kullanıcı adı girerek `127.0.0.1:5000` adresine bağlanın.

## 4. Uygulamanın Temel Özellikleri
- Aynı anda birden fazla istemciyi destekleyen çok kullanıcılı TCP sunucusu.
- Kullanıcı adı ile bağlanma (aynı adla bağlananlara otomatik benzersiz ek).
- Tüm mesajların zaman damgasıyla (`[HH:mm:ss]`) arayüzde gösterilmesi.
- Sunucu tarafında bağlı istemcilerin kullanıcı adı, IP:Port ve bağlantı saatlerinin canlı listelenmesi.
- **Bağlan**, **Mesaj Gönder** ve **Bağlantıyı Kes** işlemleri ile uygulama çökmeden bağlantı hata yönetimi.
- `/pm <kullanıcı_adı> <mesaj>` komutuyla **özel mesaj** desteği.
- Sunucu ve istemci sohbet geçmişini `.txt` dosyasına kaydetme.

## 5. Ekran Görüntüleri
> Projeyi çalıştırdıktan sonra sunucu ve istemci pencerelerinin en az 2 ekran görüntüsünü `screenshots/screenshot1.png` ve `screenshots/screenshot2.png` olarak kaydedin.

### Sunucu ve Bağlı İstemciler
![Sunucu Ekranı](screenshots/screenshot1.png)

### İstemciler Arası Anlık ve Özel Mesajlaşma
![İstemci Mesajlaşma Ekranı](screenshots/screenshot2.png)

## 6. Bilinen Sınırlamalar / Geliştirme Notları
- Yerel ağda farklı bilgisayarlardan bağlanırken Windows Güvenlik Duvarı'nda seçilen TCP portuna (varsayılan `5000`) izin verilmesi gerekebilir.
- Mesajlar JSON formatında satır bazlı TCP akışı üzerinden UTF-8 kodlamasıyla iletilir.

## 7. Öğrenci Bilgileri
- **Adı Soyadı:** Shuja Ahmad Tariq 
- **Öğrenci Numarası:** 240541608
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
