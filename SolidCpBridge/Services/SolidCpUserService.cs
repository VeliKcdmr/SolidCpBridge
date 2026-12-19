using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using SolidCP.EnterpriseServer;
using SolidCpBridge.Models;

namespace SolidCpBridge.Services
{
    // SolidCP kullanıcı bilgilerini SOAP üzerinden getirir.
    public class SolidCpUserService
    {
        public List<SolidCpUser> GetUsers()
        {
            // Hassas bağlantı bilgilerini öncelikle sunucu ortam değişkenlerinden okuruz.
            string username = GetSetting("SOLIDCP_API_USERNAME", "SolidCP.Username");
            string password = GetSetting("SOLIDCP_API_PASSWORD", "SolidCP.Password");
            string apiUrl = GetSetting("SOLIDCP_API_URL", "SolidCP.ApiUrl");

            // Eksik yapılandırma varsa SOAP çağrısı yapmadan işlemi durdururuz.
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(apiUrl))
            {
                throw new ConfigurationErrorsException(
                    "SolidCP bağlantı ayarları sunucuda yapılandırılmamış."
                );
            }

            // Kullanıcı listesi için boş bir koleksiyon oluşturur.
            List<SolidCpUser> users = new List<SolidCpUser>();

            // SolidCP kullanıcı servisini oluşturur.
            esUsers proxy = new esUsers();

            // SOAP bağlantısının güvenlik ayarlarını yapılandırır.
            EnterpriseServerProxyConfigurator configurator =
                new EnterpriseServerProxyConfigurator();

            configurator.EnterpriseServerUrl = apiUrl;
            configurator.Username = username;
            configurator.Password = password;

            // WSE güvenlik politikasını SOAP istemcisine uygular.
            configurator.Configure(proxy);

            // Önce bağlantı hesabının gerçek kullanıcı ID değerini bulur.
            UserInfo adminUser = proxy.GetUserByUsername(username);

            if (adminUser == null)
            {
                throw new InvalidOperationException("SolidCP bağlantı hesabı bulunamadı.");
            }

            // Yönetici hesabının altındaki ilk 50 kullanıcıyı getirir.
            DataSet result = proxy.GetUsersPaged(
                adminUser.UserId,
                null,
                null,
                0,
                0,
                "Username",
                0,
                50
            );

            // Kullanıcı detaylarının bulunduğu tabloyu kontrol eder.
            if (result == null || result.Tables.Count < 2)
            {
                return users;
            }

            DataTable table = result.Tables[1];

            // Her kullanıcı satırını panel modeline dönüştürür.
            foreach (DataRow row in table.Rows)
            {
                SolidCpUser user = new SolidCpUser
                {
                    UserId = Convert.ToInt32(row["UserID"]),
                    Username = Convert.ToString(row["Username"]),
                    FirstName = Convert.ToString(row["FirstName"]),
                    LastName = Convert.ToString(row["LastName"]),
                    Email = Convert.ToString(row["Email"]),
                    RoleId = Convert.ToInt32(row["RoleID"]),
                    StatusId = Convert.ToInt32(row["StatusID"]),
                    OwnerUsername = Convert.ToString(row["OwnerUsername"]),
                    PackagesNumber = Convert.ToInt32(row["PackagesNumber"])
                };

                // Dönüştürülen kullanıcıyı listeye ekler.
                users.Add(user);
            }

            // SolidCP'den alınan kullanıcı listesini döndürür.
            return users;
        }

        // Ortam değişkeni tanımlıysa onu, değilse Web.config değerini kullanır.
        private static string GetSetting(string environmentVariable, string appSetting)
        {
            string environmentValue = Environment.GetEnvironmentVariable(environmentVariable);

            return string.IsNullOrWhiteSpace(environmentValue)
                ? ConfigurationManager.AppSettings[appSetting]
                : environmentValue;
        }
    }
}