# ATSProje09

C# Windows Forms ve SQLite ile hazırlanmış işe alım ve aday değerlendirme uygulaması. Adaylar açık pozisyonlara başvurabilir. Personel ise ilanda aranan becerilerle adayın becerilerini karşılaştırabilir, görüşme planlayabilir ve maaş teklifi gönderebilir.

![İlan ve başvuru ekranı](Onizleme/candidate.png)

## Çalıştırma

1. GitHub üzerinden **Code → Download ZIP** seçeneğiyle projeyi indirip tüm dosyaları ayıklayın.
2. 64 bit Windows üzerinde Visual Studio ile `ATSProje09.sln` dosyasını açın. Visual Studio'da .NET masaüstü geliştirme bileşenleri kurulu olmalıdır.
3. **F5** ile çalıştırın. Uygulama ilk açılışta SQLite veritabanını ve örnek ilanları oluşturur.

Proje .NET Framework 4.8 kullanır. Çevrimdışı derleme için gerekli başvuru dosyaları `Referanslar` klasöründe bulunur. Ayrı bir SQL sunucusu gerekmez.

## Demo hesapları

| Rol | Kullanıcı adı | Şifre |
|---|---|---|
| Aday | aday | 1234 |
| İkinci aday | aday2 | 1234 |
| Personel | personel | 4321 |

Bu hesaplar sınıf demosu içindir. Gerçek aday verileri kullanmayın.

## Örnek kullanım

1. Aday olarak **Yazılım Stajyeri** ilanına C# ve SQL becerileriyle başvurun.
2. **Çıkış yap** ile giriş ekranına dönüp personel olarak oturum açın. Uygulamayı kapatmadan rol değiştirin.
3. [Personel ekranında](Onizleme/staff.png) ortak becerileri inceleyin. Ön görüşme ve mülakat aşamalarından sonra teklif gönderin.
4. Aday hesabına dönüp [Başvurularım](Onizleme/track.png) ekranında sonucu görüntüleyin.

Her yeni uygulama açılışında başvuru listesi sıfırdan başlar. Önceki kayıtlar bilgisayarda `%LOCALAPPDATA%\OkulATS\Ats.db` dosyasında saklanır.

## Kod

- [Kullanici.cs](ATSProje09/Kullanici.cs) aday ve personel sınıflarını tanımlar.
- [PersonelForm.cs](ATSProje09/PersonelForm.cs) beceri eşleştirmesi ve mülakat akışını yönetir.
- [Veri.cs](ATSProje09/Veri.cs) SQLite bağlantısını ve sorguları yönetir.
- [Kurulum.sql](ATSProje09/Kurulum.sql) tabloları, başvuru görünümünü ve arşivleme işlemini tanımlar.

## Bağımlılıklar

- [System.Data.SQLite 1.0.119](https://www.nuget.org/packages/Stub.System.Data.SQLite.Core.NetFramework/1.0.119)
- [Microsoft.NETFramework.ReferenceAssemblies.net48 1.0.3](https://www.nuget.org/packages/Microsoft.NETFramework.ReferenceAssemblies.net48/1.0.3)
