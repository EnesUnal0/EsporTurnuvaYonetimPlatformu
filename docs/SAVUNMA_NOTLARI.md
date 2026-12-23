# Savunma notları

Sorular rastgele bir üyeye sorulacağı için bu dosyayı üçünüz de okuyun ve her maddeyi kodda açıp bulun.

## Projenin akışı

```
Tarayıcı -> Controller -> Service -> Repository -> EF Core -> SQL Server
                |
                +-> ViewModel -> View (Razor) -> HTML
```

- **Controller** isteği alır, Service'i çağırır, View veya JSON döner. İş kuralı içermez.
- **Service** iş kurallarını uygular (kontenjan, kaptan yetkisi, skor kontrolü).
- **Repository** veritabanına erişir. Tek bir generic sınıf bütün tablolara hizmet eder.
- **ViewModel** ekranın ihtiyaç duyduğu alanları taşır. Entity doğrudan forma verilmez; böylece kullanıcı formda olmayan bir alanı değiştiremez.

## Hangi ister nerede?

| No | İster | Kanıt için bakılacak yer |
|---|---|---|
| 1 | Proje raporu | Hazırlanacak |
| 2 | .NET 10 | `.csproj` içindeki `net10.0` |
| 3 | MS SQL ve Code First | `Data/ApplicationDbContext.cs`, `Migrations/`, SSMS'te tablolar |
| 4 | Uygulama çalışıyor | Ekran görüntüleri |
| 5 | Site yayında | Yayınlayınca adres |
| 6 | Admin değişikliği siteye yansıyor | Admin'de skor girin, turnuva sayfasını yenileyin |
| 7 | MVC | `Controllers/`, `Models/`, `ViewModels/`, `Views/` |
| 8 | İstenen özellikler | Oyun, takım, turnuva, başvuru, maç, duyuru ekranları |
| 9 | Html Helper | `Views/Tournaments/Index.cshtml` (`Html.DropDownListFor`, `Html.TextBoxFor`) |
| 10 | Custom Html Helper | `Helpers/HtmlHelperExtensions.cs` (`Html.StatusBadge`, `Html.DateText`) |
| 11 | Tag Helper | Bütün formlar (`asp-for`, `asp-action`, `asp-items`) |
| 12 | Custom Tag Helper | `TagHelpers/PagerTagHelper.cs`, `TagHelpers/TeamLogoTagHelper.cs` |
| 13 | Server side validation | ViewModel'lerdeki `[Required]`, `Validate()`, controller'da `ModelState.IsValid` |
| 14 | Client side validation | `_ValidationScriptsPartial` (jquery-validation) |
| 15 | Dependency Injection | `Program.cs` bölüm 3.1, sınıfların constructor'ları |
| 16 | Server side paging | `Helpers/QueryExtensions.cs` (`Skip`, `Take`), servislerdeki `GetTableAsync` |
| 17 | jQuery | `wwwroot/js/site.js`, `wwwroot/admin/js/admin.js` |
| 18 | DataTables | `wwwroot/admin/js/admin.js`, Admin'deki bütün listeler |
| 19 | SweetAlert | `wwwroot/js/site.js` (onay pencereleri ve bildirimler) |
| 20 | Admin teması | `Areas/Admin/Views/Shared/_AdminLayout.cshtml` (AdminLTE 4) |
| 21 | Area | `Areas/Admin/`, `Program.cs` bölüm 9 |
| 22 | Authentication | `Controllers/AccountController.cs`, `Program.cs` bölüm 2 |
| 23 | Authorization | `Areas/Admin/Controllers/AdminBaseController.cs`, `TeamsController.CanManageAsync` |
| 24 | ViewComponent | `ViewComponents/` (3 adet) ve `Views/Shared/Components/` |

## Sorulabilecek sorular

**Authentication ile Authorization farkı nedir?**
Authentication "kimsin?" sorusudur (giriş). Authorization "buna yetkin var mı?" sorusudur (`[Authorize(Roles = "Admin")]`).

**Menüdeki Admin bağlantısını gizlemek neden yetmez?**
Kullanıcı adresi elle yazabilir. Asıl kontrol controller üzerindedir. `AdminBaseController`'dan türeyen her controller otomatik korunur.

**Kullanıcı adres çubuğunda id değiştirip başkasının takımını düzenleyebilir mi?**
Hayır. Her işlemde `CanManageAsync` çalışır; kaptan veya Admin değilse `Forbid()` döner.

**Dependency Injection ne sağlıyor?**
Controller kullanacağı servisi `new` ile oluşturmaz, constructor'da arayüzünü ister. Nesneyi ASP.NET Core verir. `AddScoped`, her istek için bir nesne demektir.

**Server-side paging nasıl çalışıyor?**
`Skip` ve `Take` SQL'de `OFFSET ... FETCH` olur. 1000 kayıt olsa bile veritabanından yalnızca o sayfanın kayıtları gelir. DataTables'ta `serverSide: true` olduğu için arama ve sıralama da sunucuda yapılır.

**DataTables hangi isteği atıyor?**
`GET /Admin/Games/List?draw=1&start=0&length=10&search=...` İstek `DataTableRequest` sınıfına bağlanır. Cevap JSON'dur: `draw`, `recordsTotal`, `recordsFiltered`, `data`.

**Silme düğmesine basınca ne oluyor?**
SweetAlert onay ister, onaylanınca jQuery `POST /Admin/Games/Delete/5` isteği atar. Controller `{ success, message }` JSON'u döner ve tablo yenilenir.

**Oyun silinince takımlara ne oluyor?**
Bağlı takım veya turnuva varsa oyun silinmez, pasif yapılır. Veritabanında da `DeleteBehavior.Restrict` tanımlıdır.

**Hem client hem server validation neden var?**
Client tarafı kullanıcıya hızlı geri bildirim verir ama kapatılabilir. Güvenlik için sunucu her zaman yeniden doğrular.

**Html Helper ile Tag Helper farkı nedir?**
İkisi de sunucuda HTML üretir. Html Helper C# metodudur (`@Html.TextBoxFor`), Tag Helper HTML etiketi gibi yazılır (`<input asp-for>`).

**ViewComponent ile Partial View farkı nedir?**
Partial yalnızca kendisine verilen modeli çizer. ViewComponent kendi verisini servisten çeker (örneğin menüdeki bekleyen başvuru sayısı).

**Turnuva ağacı nasıl oluşuyor?** (`Services/Implementations/MatchService.cs`)
Onaylı takımlar karıştırılır ve ikişer eşleşir. Takım sayısı 2, 4, 8, 16 gibi değilse bazı takımlar ilk turu maç yapmadan geçer (bay). Bir turdaki bütün maçlar bitince kazananlar yeniden eşleşir. Tek takım kalınca turnuva tamamlanır.

**Maçın kazananını kim belirliyor?**
Admin yalnızca skoru girer, kazananı kod hesaplar. Beraberlik kabul edilmez. Sonraki tur oluştuysa eski sonuç değiştirilemez.

**CSRF koruması nedir?**
Başka bir site, giriş yapmış kullanıcı adına form gönderemesin diye her formda gizli bir token bulunur. `BaseController` üzerindeki `[AutoValidateAntiforgeryToken]` bunu her POST'ta kontrol eder.

**Şifreler nasıl saklanıyor?**
Identity şifreyi hash'leyerek saklar. Admin şifresi ve bağlantı cümlesi kodda değil, User Secrets içindedir.

**Yüklenen dosya nasıl kontrol ediliyor?** (`Services/Implementations/FileService.cs`)
Boyut, uzantı ve dosyanın ilk baytları kontrol edilir. Dosyaya rastgele ad verilir.

**Açık ve koyu tema nasıl çalışıyor?** (`wwwroot/js/theme.js`, `wwwroot/css/brand.css`)
JavaScript, bilgisayarın temasını `prefers-color-scheme` ile okur ve `<html>` etiketine `data-bs-theme="light"` veya `"dark"` yazar. CSS'teki renkler değişkendir (`--surface`, `--ink` gibi), bu özelliğe göre değer değiştirir. Logo da SVG olduğu ve renklerini bu değişkenlerden aldığı için kendiliğinden değişir. Kullanıcı temayı elle seçerse tercih `localStorage` içinde saklanır.

**Dünyadan Maçlar sayfası veriyi nereden alıyor?** (`Services/Implementations/WorldMatchService.cs`)
PandaScore adlı dış servisin REST API'sinden. `HttpClient` ile GET isteği atılır, gelen JSON C# sınıflarına çevrilir. Sonuç birkaç dakika `IMemoryCache` içinde tutulur, böylece her ziyarette yeni istek gitmez. Bu maçlar veritabanımıza kaydedilmez. Servis çalışmazsa sayfa uyarı gösterir, sitenin geri kalanı etkilenmez.

**Arka plandaki kıvılcımlar nasıl çalışıyor?** (`wwwroot/js/sparks.js`)
JavaScript, sayfanın arkasındaki bir `<canvas>` üzerine baklava şekilleri çizer. `requestAnimationFrame` ile her karede kıvılcımları biraz yukarı taşır, yukarıdan çıkanın yerine aşağıda yenisini oluşturur. Renkler temadan okunur. Bilgisayarında hareketi kapatan kullanıcıda kıvılcımlar sabit durur.

## Ön rapordan farklar

Final raporunda bunları güncelleyin:

- `Players` ve `TeamPlayers` tabloları yok. Oyuncular kayıtlı kullanıcıdır (`AspNetUsers`), kadro `TeamMembers` tablosundadır.
- `TournamentApplications` tablosunun adı `TournamentEntries`.
- Takım sorumlusu ayrı bir rol değildir. Takımı kuran kullanıcı o takımın kaptanı olur.
- Fikstür otomatik oluşur (tek eleme). Çift eleme, lig usulü ve bireysel turnuva ekranları yapılmadı.
