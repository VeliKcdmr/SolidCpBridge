using System.Web.Http;

namespace SolidCpBridge
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Yalnızca açıkça tanımlanmış attribute route'larına izin veririz.
            // api/values gibi şablondan kalan controller rotaları açılmaz.
            config.MapHttpAttributeRoutes();
        }
    }
}