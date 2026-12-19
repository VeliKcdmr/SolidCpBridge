using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web.Http;
using SolidCpBridge.Models;
using SolidCpBridge.Services;

namespace SolidCpBridge.Controllers
{
    // SolidCP kullanıcı listesini yalnızca güvenilir panel istemcilerine sunar.
    [RoutePrefix("api/solidcp")]
    public class SolidCpUsersController : ApiController
    {
        // SolidCP kullanıcı servisinin örneğini oluşturur.
        private readonly SolidCpUserService _service = new SolidCpUserService();

        // GET: api/solidcp/users
        [HttpGet]
        [Route("users")]
        public IHttpActionResult GetUsers()
        {
            // API anahtarını yalnızca sunucu ortam değişkeninden okuruz.
            string expectedApiKey = Environment.GetEnvironmentVariable("SOLIDCP_BRIDGE_API_KEY");

            // İstemcinin gönderdiği API anahtarını HTTP başlığından alırız.
            IEnumerable<string> headerValues;
            string providedApiKey = Request.Headers.TryGetValues("X-Bridge-Api-Key", out headerValues)
                ? headerValues.FirstOrDefault()
                : null;

            // Anahtar tanımlanmamışsa veya eşleşmiyorsa varsayılan olarak erişimi reddederiz.
            if (string.IsNullOrWhiteSpace(expectedApiKey) ||
                !IsApiKeyValid(expectedApiKey, providedApiKey))
            {
                // Kimlik doğrulama başarısızlıklarını anahtar değerlerini yazmadan kaydederiz.
                Trace.TraceWarning("SolidCP Bridge isteği geçersiz veya eksik API anahtarı nedeniyle reddedildi.");
                return Unauthorized();
            }

            try
            {
                // SolidCP kullanıcı listesini getirir.
                List<SolidCpUser> users = _service.GetUsers();

                // Listeyi JSON yanıtı olarak döndürür.
                return Ok(users);
            }
            catch (Exception exception)
            {
                // Hata türünü kaydederiz; hassas SOAP ayrıntılarını ve kimlik bilgilerini loglamayız.
                Trace.TraceError(
                    "SolidCP kullanıcı listesi alınamadı. Hata türü: {0}",
                    exception.GetType().FullName
                );

                // SOAP, sunucu veya yapılandırma ayrıntılarını istemciye sızdırmayız.
                return Content(
                    HttpStatusCode.InternalServerError,
                    new { message = "SolidCP kullanıcı listesi şu anda alınamıyor." }
                );
            }
        }

        // API anahtarlarını sabit zamanlı karşılaştırarak süre ölçümüne dayalı sızıntı riskini azaltır.
        private static bool IsApiKeyValid(string expected, string provided)
        {
            if (string.IsNullOrEmpty(expected) || string.IsNullOrEmpty(provided))
            {
                return false;
            }

            byte[] expectedBytes = Encoding.UTF8.GetBytes(expected);
            byte[] providedBytes = Encoding.UTF8.GetBytes(provided);

            // Uzunluk farkını da karşılaştırmaya dahil ederiz.
            int difference = expectedBytes.Length ^ providedBytes.Length;
            int maxLength = Math.Max(expectedBytes.Length, providedBytes.Length);

            // Her iki dizinin tüm baytlarını karşılaştırırız.
            for (int index = 0; index < maxLength; index++)
            {
                byte expectedByte = index < expectedBytes.Length ? expectedBytes[index] : (byte)0;
                byte providedByte = index < providedBytes.Length ? providedBytes[index] : (byte)0;
                difference |= expectedByte ^ providedByte;
            }

            return difference == 0;
        }
    }
}