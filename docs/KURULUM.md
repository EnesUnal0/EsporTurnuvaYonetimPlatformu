# Kurulum ve ilk çalıştırma

## 1. Kodu kendi projenize alın

Terminalde proje klasöründe (`.slnx` dosyasının olduğu yer):

```
git checkout main
git pull
git checkout -b feature/turnuva-modulleri
```

Zip'in içindekileri bu klasörün üzerine çıkarın ve "dosyaları değiştir" deyin.
Sonra artık kullanılmayan 4 dosyayı silin (Solution Explorer'dan):

- `Views/Account/AccessDenied.cshtml.cs`
- `Views/Account/Login.cshtml.cs`
- `Views/Account/Register.cshtml.cs`
- `Views/Shared/_Layout.cshtml.css`

## 2. Derleyin

Visual Studio: **Build > Rebuild Solution**. Hata çıkarsa Error List'teki satırları kopyalayın.

## 3. Veritabanını güncelleyin

Package Manager Console:

```
Update-Database
```

`AddMatchRound` migration'ı `Matches` tablosuna `Round` (tur numarası) sütununu ekler.
Mevcut verileriniz silinmez.

## 4. Örnek veri (isteğe bağlı)

Projeye sağ tıklayıp **Manage User Secrets** deyin ve mevcut ayarların yanına ekleyin:

```json
"Demo:Password": "kendi-belirlediginiz-sifre"
```

Şifre en az 10 karakter olmalı; büyük harf, küçük harf, rakam ve özel karakter içermeli.
Admin hesabının önceden oluşmuş olması gerekir. Uygulama açılırken iki paket eklenir:

- **Temel paket** (hiç takım ve turnuva yoksa): 8 takım, 24 oyuncu, 2 turnuva
- **Ek paket** (daha önce eklenmediyse): 3 oyunda 24 takım, 40 oyuncuya tamamlanan hesaplar,
  8 turnuva (3 biten, 2 devam eden, 2 açık, 1 iptal), 7 duyuru ve oyun kapakları

Mevcut kayıtlarınız silinmez veya değişmez. Yalnızca görseli olmayan oyunlara kapak eklenir.
Tarihler eklendiği güne göre hesaplanır, sonradan admin panelinden değiştirilebilir.

- Oyuncular: `oyuncu1@demo.local` ... `oyuncu40@demo.local`
- Temel paketin kaptanları: 1, 4, 7, 10, 13, 16, 19, 22

Canlı sitede örnek veri isterseniz ayarın adı `Demo__Password` olur. Başka yerde kullanmadığınız
güçlü bir şifre seçin ve veriler eklendikten sonra ayarı silin.

**Dünyadan Maçlar sayfası için:** pandascore.co üzerinde ücretsiz hesap açın, panelden Access Token'ı kopyalayın:

```
dotnet user-secrets set "PandaScore:Token" 'ANAHTARINIZ'
```

Ayar girilmezse sayfa açılır ama maç yerine bir uyarı gösterir. Canlı sunucuda ayarın adı `PandaScore__Token` olur.

## 5. Deneyin

1. Admin ile girin, **Yönetim Paneli > Başvurular** ekranında bekleyen 2 başvuruyu onaylayın.
2. **Turnuvalar > Bahar Ligi Elemeleri > Yönet > Turnuvayı başlat** deyin. Çeyrek final maçları oluşur.
3. Maçların sonucunu girin. Tur bitince sonraki tur kendiliğinden oluşur.
4. Siteyi açıp ağacın ve sonuçların güncellendiğini görün (ister 6'nın kanıtı).
5. `oyuncu1@demo.local` ile girip `/Admin` adresini deneyin. "Erişim Engellendi" sayfası gelmelidir.

## 6. Yayınlama

1. .NET 10 ve MS SQL destekleyen bir hosting açın.
2. Hosting panelinde boş bir veritabanı oluşturun, bağlantı cümlesini alın.
3. Package Manager Console'da tabloları kurun: `Update-Database -Connection "bağlantı cümlesi"`
4. Visual Studio'da projeye sağ tıklayıp **Publish** deyin.
5. Sunucuda şu ayarları ortam değişkeni olarak girin (GitHub'a koymayın):
   `ConnectionStrings__DefaultConnection`, `Admin__Email`, `Admin__Password`
6. Görsel yükleme için `wwwroot/uploads` klasörüne yazma izni verin.

AdminLTE, DataTables ve SweetAlert internetten (CDN) yüklenir. Sunumda internet bağlantısı gerekir.
