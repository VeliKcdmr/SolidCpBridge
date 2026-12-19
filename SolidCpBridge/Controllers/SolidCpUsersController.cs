
using System;
using System.Collections.Generic;
using System.Net;
using System.Web;
using System.Web.Http;
using SolidCpBridge.Models;
using SolidCpBridge.Services;

namespace SolidCpBridge.Controllers
{
    // SolidCP kullanıcı listesini HTTP üzerinden sunar.
    [RoutePrefix("api/solidcp")]
    public class SolidCpUsersController : ApiController
    {
        // SolidCP kullanıcı servisinin örneğini oluşturur.
        private readonly SolidCpUserService _service =
            new SolidCpUserService();

        // GET: api/solidcp/users
        [HttpGet]
        [Route("users")]
        public IHttpActionResult GetUsers()
        {
            // İsteği gönderen bilgisayarın IP adresini alır.
            string clientIp = HttpContext.Current.Request.UserHostAddress;

            IPAddress address;

            // Güvenlik için şimdilik yalnızca yerel bilgisayara izin verir.
            if (string.IsNullOrWhiteSpace(clientIp) ||
                !IPAddress.TryParse(clientIp, out address) ||
                !IPAddress.IsLoopback(address))
            {
                return StatusCode(HttpStatusCode.Forbidden);
            }

            try
            {
                // SolidCP kullanıcı listesini getirir.
                List<SolidCpUser> users = _service.GetUsers();

                // Listeyi JSON yanıtı olarak döndürür.
                return Ok(users);
            }
            catch (Exception ex)
            {
                // Oluşan hatayı HTTP 500 yanıtıyla bildirir.
                return InternalServerError(ex);
            }
        }
    }
}
