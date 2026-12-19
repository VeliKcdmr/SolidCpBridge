using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using SolidCP.EnterpriseServer;
using SolidCpBridge.Models;

namespace SolidCpBridge.Services
{
    // SolidCP kullanıcı bilgilerini güvenli SOAP bağlantısı üzerinden getirir.
    public class SolidCpUserService
    {
        // SolidCP servisinden her seferinde en fazla bu sayıda kullanıcı alınır.
        private const int PageSize = 50;

        // Tekrarlanan/bozuk sayfalama yanıtlarının sonsuz döngüye dönüşmesini önler.
        private const int MaximumPages = 1000;

        public List<SolidCpUser> GetUsers()
        {
            // SolidCP bağlantı bilgilerini yalnızca sunucu ortam değişkenlerinden okuruz.
            string username = Environment.GetEnvironmentVariable("SOLIDCP_API_USERNAME");
            string password = Environment.GetEnvironmentVariable("SOLIDCP_API_PASSWORD");
            string apiUrl = Environment.GetEnvironmentVariable("SOLIDCP_API_URL");

            // Eksik yapılandırma varsa SOAP çağrısı yapmadan işlemi durdururuz.
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(apiUrl))
            {
                throw new ConfigurationErrorsException(
                    "SolidCP bağlantı ayarları sunucu ortam değişkenlerinde yapılandırılmamış."
                );
            }

            // SolidCP bağlantısının HTTPS kullanmasını zorunlu tutarız.
            Uri enterpriseServerUri;
            if (!Uri.TryCreate(apiUrl, UriKind.Absolute, out enterpriseServerUri) ||
                enterpriseServerUri.Scheme != Uri.UriSchemeHttps)
            {
                throw new ConfigurationErrorsException(
                    "SolidCP Enterprise Server adresi geçerli bir HTTPS adresi olmalıdır."
                );
            }

            // SolidCP kullanıcı servis proxy'sini oluştururuz.
            esUsers proxy = new esUsers();

            // SOAP bağlantısının kimlik doğrulama ayarlarını yapılandırırız.
            EnterpriseServerProxyConfigurator configurator =
                new EnterpriseServerProxyConfigurator();

            configurator.EnterpriseServerUrl = enterpriseServerUri.AbsoluteUri;
            configurator.Username = username;
            configurator.Password = password;

            // WSE güvenlik politikasını SOAP istemcisine uygularız.
            configurator.Configure(proxy);

            // Önce bağlantı hesabının gerçek kullanıcı ID değerini buluruz.
            UserInfo adminUser = proxy.GetUserByUsername(username);

            // Kimlik doğrulaması başarısızsa null referans hatası oluşturmadan dururuz.
            if (adminUser == null || adminUser.UserId <= 0)
            {
                throw new InvalidOperationException(
                    "SolidCP bağlantı hesabı doğrulanamadı veya kullanıcı kimliği alınamadı."
                );
            }

            // Tüm sayfalardaki kullanıcıları biriktirmek için liste oluştururuz.
            List<SolidCpUser> users = new List<SolidCpUser>();

            // Aynı kullanıcı birden fazla sayfada dönerse tekrar eklemeyiz.
            HashSet<int> seenUserIds = new HashSet<int>();

            // SolidCP API'si başlangıç satırı ve sayfa boyutu kabul eder.
            // Her sayfada yeni kayıt kalmayana kadar devam ederiz.
            int startRow = 0;

            for (int page = 0; page < MaximumPages; page++)
            {
                DataSet result = proxy.GetUsersPaged(
                    adminUser.UserId,
                    null,
                    null,
                    0,
                    0,
                    "Username",
                    startRow,
                    PageSize
                );

                // Beklenen kullanıcı tablosu yoksa döngüyü güvenli şekilde bitiririz.
                if (result == null || result.Tables.Count < 2)
                {
                    break;
                }

                DataTable table = result.Tables[1];

                // Boş sayfa, son sayfaya ulaşıldığını gösterir.
                if (table.Rows.Count == 0)
                {
                    break;
                }

                int addedOnPage = 0;

                // Her kullanıcı satırını DBNull dayanıklı yardımcı metotlarla modele dönüştürürüz.
                foreach (DataRow row in table.Rows)
                {
                    int userId = ReadInt(row, "UserID");

                    // Geçersiz veya yinelenen kullanıcı kimliklerini listeye almayız.
                    if (userId <= 0 || !seenUserIds.Add(userId))
                    {
                        continue;
                    }

                    SolidCpUser user = new SolidCpUser
                    {
                        UserId = userId,
                        Username = ReadString(row, "Username"),
                        FirstName = ReadString(row, "FirstName"),
                        LastName = ReadString(row, "LastName"),
                        Email = ReadString(row, "Email"),
                        RoleId = ReadInt(row, "RoleID"),
                        StatusId = ReadInt(row, "StatusID"),
                        OwnerUsername = ReadString(row, "OwnerUsername"),
                        PackagesNumber = ReadInt(row, "PackagesNumber")
                    };

                    users.Add(user);
                    addedOnPage++;
                }

                // API aynı sayfayı tekrar döndürüyorsa sonsuz döngüye girmeyiz.
                if (addedOnPage == 0)
                {
                    break;
                }

                // Dönen satır sayısı sayfa boyutundan azsa son sayfaya ulaşılmıştır.
                if (table.Rows.Count < PageSize)
                {
                    break;
                }

                // Sonraki çağrıda bir sonraki sayfadan devam ederiz.
                startRow += PageSize;
            }

            // SolidCP'den alınan tüm kullanıcıları döndürürüz.
            return users;
        }

        // Verilen sütunun değeri DBNull veya null ise boş metin döndürürüz.
        private static string ReadString(DataRow row, string columnName)
        {
            if (row == null ||
                !row.Table.Columns.Contains(columnName) ||
                row.IsNull(columnName))
            {
                return string.Empty;
            }

            return Convert.ToString(row[columnName]) ?? string.Empty;
        }

        // Verilen sütunun değeri DBNull veya sayısal değilse sıfır döndürürüz.
        private static int ReadInt(DataRow row, string columnName)
        {
            if (row == null ||
                !row.Table.Columns.Contains(columnName) ||
                row.IsNull(columnName))
            {
                return 0;
            }

            int value;
            return int.TryParse(Convert.ToString(row[columnName]), out value) ? value : 0;
        }
    }
}