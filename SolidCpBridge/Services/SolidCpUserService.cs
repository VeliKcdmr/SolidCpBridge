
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
            // SolidCP bağlantı bilgilerini Web.config dosyasından okur.
            string username = ConfigurationManager.AppSettings["SolidCP.Username"];
            string password = ConfigurationManager.AppSettings["SolidCP.Password"];
            string apiUrl = ConfigurationManager.AppSettings["SolidCP.ApiUrl"];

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
                SolidCpUser user = new SolidCpUser();

                user.UserId = Convert.ToInt32(row["UserID"]);
                user.Username = Convert.ToString(row["Username"]);
                user.FirstName = Convert.ToString(row["FirstName"]);
                user.LastName = Convert.ToString(row["LastName"]);
                user.Email = Convert.ToString(row["Email"]);
                user.RoleId = Convert.ToInt32(row["RoleID"]);
                user.StatusId = Convert.ToInt32(row["StatusID"]);
                user.OwnerUsername = Convert.ToString(row["OwnerUsername"]);
                user.PackagesNumber = Convert.ToInt32(row["PackagesNumber"]);

                // Dönüştürülen kullanıcıyı listeye ekler.
                users.Add(user);
            }

            // SolidCP'den alınan kullanıcı listesini döndürür.
            return users;
        }
    }
}
