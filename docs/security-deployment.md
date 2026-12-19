# SolidCP Bridge güvenli kurulum

## Zorunlu IIS ortam değişkenleri

Bridge uygulama havuzunun okuyabildiği makine ortam değişkenlerini tanımlayın:

- `SOLIDCP_API_URL`: SolidCP Enterprise Server HTTPS SOAP adresi. HTTP adresleri uygulama tarafından reddedilir.
- `SOLIDCP_API_USERNAME`: SolidCP API hesabı. Mümkünse yalnızca gerekli okuma yetkilerine sahip ayrı bir hesap kullanın.
- `SOLIDCP_API_PASSWORD`: SolidCP API hesabının parolası.
- `SOLIDCP_BRIDGE_API_KEY`: Panel ile Bridge arasında paylaşılan uzun, rastgele gizli anahtar.

Bu değerleri Web.config, kaynak kodu, GitHub issue/PR veya log dosyalarına yazmayın. IIS ortam değişkenlerini değiştirdikten sonra uygulama havuzunu yeniden başlatın.

## API kimlik doğrulaması

Kullanıcı listesi uç noktası:

`GET /api/solidcp/users`

Her istekte `X-Bridge-Api-Key` başlığı zorunludur. Anahtar eksik, yanlış veya sunucuda tanımlı değilse erişim reddedilir.

## TLS gereksinimi

- Panel -> Bridge trafiğinde HTTPS kullanın.
- Bridge -> SolidCP Enterprise Server SOAP trafiğinde HTTPS kullanın.
- SolidCP sunucusunda geçerli ve güvenilen TLS sertifikası yapılandırılmalıdır. Sertifika doğrulamasını kapatmayın.
- Bu uygulama `SOLIDCP_API_URL` için HTTP adresini kabul etmez. SolidCP Enterprise Server üzerinde HTTPS henüz etkin değilse önce sunucu sertifikası ve HTTPS endpoint'i yapılandırılmalıdır.

## Eski açık parola

Daha önce Web.config içinde commit edilmiş SolidCP parolası ele geçirilmiş kabul edilmelidir. SolidCP tarafında hemen değiştirin. Dosyadan kaldırmak Git geçmişindeki eski commit'leri temizlemez. Geçmiş temizliği için koordineli `git-filter-repo`/BFG çalışması ve tüm klonların yeniden alınması gerekir. Parola döndürülmeden geçmiş temizliğini güvenlik önlemi olarak kabul etmeyin.

## IIS yayına alma kontrolü

1. SolidCP yönetici parolasını değiştirin ve mümkünse sınırlı yetkili API hesabı oluşturun.
2. SolidCP Enterprise Server üzerinde HTTPS endpoint'i ve güvenilen sertifikayı etkinleştirin.
3. Yukarıdaki dört ortam değişkenini IIS sunucusunda tanımlayın.
4. IIS uygulama havuzunu yeniden başlatın.
5. Panel'in `SolidCP:BridgeUrl` değerinin Bridge HTTPS adresini, `SolidCP:BridgeApiKey` değerinin de aynı paylaşılan anahtarı kullandığını doğrulayın.
6. API anahtarı olmadan isteğin 401, yanlış anahtarla 401, doğru anahtarla JSON yanıt verdiğini test edin.
7. SolidCP tarafında 50'den fazla kullanıcı varsa tüm sayfaların geldiğini doğrulayın.

## Sınırlamalar

- SolidCP SOAP sayfalama parametreleri mevcut proxy imzasındaki son iki parametre üzerinden başlangıç satırı ve sayfa boyutu olarak kullanılır. Gerçek Enterprise Server sürümünde 50'den fazla kullanıcıyla uçtan uca test edilmelidir.
- Bu proje .NET Framework 4.8 ve klasik ASP.NET Web API 2 kullandığı için CI derlemesi Windows/MSBuild ortamında yapılır.
- SolidCP DLL'leri `Libraries/` altında doğrudan referanslanır. DLL lisansları ve sürümleri ayrıca envantere alınmalıdır.
