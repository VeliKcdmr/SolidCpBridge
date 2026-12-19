# SolidCP Bridge güvenli kurulum

## Gerekli sunucu ortam değişkenleri

Bridge uygulamasının çalıştığı IIS sunucusunda aşağıdaki makine düzeyi ortam değişkenlerini tanımlayın:

- `SOLIDCP_API_URL`: SolidCP Enterprise Server SOAP adresi. Tanımlanmazsa Web.config içindeki `SolidCP.ApiUrl` kullanılır.
- `SOLIDCP_API_USERNAME`: SolidCP API kullanıcı adı. Tanımlanmazsa Web.config içindeki `SolidCP.Username` kullanılır.
- `SOLIDCP_API_PASSWORD`: SolidCP API parolası. Kaynak koduna veya Web.config dosyasına yazmayın.
- `SOLIDCP_BRIDGE_API_KEY`: Panelin Bridge'e gönderdiği uzun, rastgele ve gizli API anahtarı. Bu değer Web.config dosyasına eklenmemelidir.

Ortam değişkenlerini IIS uygulama havuzunun kimliği tarafından okunabilir olacak şekilde tanımlayın. Değişikliklerden sonra ilgili uygulama havuzunu yeniden başlatın.

## API kimlik doğrulaması

Kullanıcı listesi uç noktası:

`GET /api/solidcp/users`

Her istekte aşağıdaki HTTP başlığı zorunludur:

`X-Bridge-Api-Key: <SOLIDCP_BRIDGE_API_KEY ile aynı değer>`

Anahtar eksik veya hatalıysa servis `401 Unauthorized` döndürür. Anahtar sunucuda tanımlı değilse de tüm istekler reddedilir. SOAP veya yapılandırma hata ayrıntıları HTTP yanıtında gösterilmez.

Panel uygulamasındaki `SolidCP:BridgeUrl` ayarını Bridge'in HTTPS adresine yönlendirin ve `SolidCP:BridgeApiKey` değerini Panel sunucusunda güvenli yapılandırmada tutun. Panel bu anahtarı `X-Bridge-Api-Key` başlığıyla göndermelidir; bu Panel tarafı uyarlaması ayrı olarak tamamlanmalıdır.

## Güvenlik notları

- Daha önce Web.config içinde yer almış olan SolidCP parolası açığa çıkmış kabul edilmelidir. SolidCP üzerinde hemen değiştirin.
- Bu değişiklik parolayı güncel dosyadan kaldırır; Git geçmişindeki eski commit'lerden otomatik olarak silmez. Gerekirse geçmişi temizleyin ve tüm anahtarları/parolaları döndürün.
- Bridge ve Panel arasındaki trafiği HTTPS üzerinden veya güvenilir, izole bir özel ağda taşıyın. API anahtarını düz HTTP üzerinden genel ağa göndermeyin.
- API anahtarını Git deposuna, issue/PR yorumlarına veya loglara yazmayın.
- Üretim sunucusunda `SOLIDCP_BRIDGE_API_KEY` ve `SOLIDCP_API_PASSWORD` tanımlanmadan endpoint çalışmaz.
