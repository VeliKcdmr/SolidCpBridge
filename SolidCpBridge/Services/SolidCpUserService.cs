using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using SolidCP.EnterpriseServer;
using SolidCpBridge.Models;

namespace SolidCpBridge.Services
{
    // SolidCP kullanıcı bilgilerini SOAP üzerinden güvenli biçimde getirir.
    public class SolidCpUserService
    {
        // Tek sayfada istenen kullanıcı sayısı.
        private const int PageSize = 50;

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

            // SolidCP SOAP proxy'sini oluşturup güvenlik ayarlarını uygularız.
            esUsers proxy = new esUsers();
            EnterpriseServerProxyConfigurator configurator =
                new EnterpriseServerProxyConfigurator
                {
                    EnterpriseServerUrl = apiUrl,
                    Username = username,
                    Password = password
                };
            configurator.Configure(proxy);

            // Bağlantı hesabının kullanıcı ID değerini doğrularız.
            UserInfo adminUser = proxy.GetUserByUsername(username);
            if (adminUser == null)
            {
                throw new InvalidOperationException("SolidCP bağlantı hesabı bulunamadı.");
            }

            // Kullanıcıların tamamını sayfalar halinde toplarız.
            List<SolidCpUser> users = new List<SolidCpUser>();
            int startRow = 0;

            while (true)
            {
                // SolidCP API'sinden sıradaki kayıt aralığını isteriz.
                DataSet result = proxy.GetUsersPaged(
                    adminUser.UserId, null, null, 0, 0, "Username", startRow, PageSize);

                // Beklenen tablo yoksa mevcut sonuçları döndürürüz.
                if (result == null || result.Tables.Count < 2 || result.Tables[1] == null)
                {
                    break;
                }

                DataTable table = result.Tables[1];
                if (table.Rows.Count == 0)
                {
                    break;
                }

                // Her satırı null/DBNull dayanıklı şekilde modele dönüştürürüz.
                foreach (DataRow row in table.Rows)
                {
                    users.Add(new SolidCpUser
                    {
                        UserId = ReadInt(row, "UserID"),
                        Username = ReadString(row, "Username"),
                        FirstName = ReadString(row, "FirstName"),
                        LastName = ReadString(row, "LastName"),
                        Email = ReadString(row, "Email"),
                        RoleId = ReadInt(row, "RoleID"),
                        StatusId = ReadInt(row, "StatusID"),
                        OwnerUsername = ReadString(row, "OwnerUsername"),
                        PackagesNumber = ReadInt(row, "PackagesNumber")
                    });
                }

                // Son sayfa PageSize değerinden küçükse döngüyü bitiririz.
                if (table.Rows.Count < PageSize)
                {
                    break;
                }

                // Sonraki isteği bir sonraki kayıt aralığından başlatırız.
                startRow += PageSize;
            }

            return users;
        }

        // Ortam değişkeni tanımlıysa onu, değilse Web.config değerini kullanırız.
        private static string GetSetting(string environmentVariable, string appSetting)
        {
            string environmentValue = Environment.GetEnvironmentVariable(environmentVariable);
            return string.IsNullOrWhiteSpace(environmentValue)
                ? ConfigurationManager.AppSettings[appSetting]
                : environmentValue;
        }

        // Eksik veya DBNull metin alanlarını boş metne dönüştürürüz.
        private static string ReadString(DataRow row, string columnName)
        {
            if (row == null || row.Table == null ||
                !row.Table.Columns.Contains(columnName) || row.IsNull(columnName))
            {
                return string.Empty;
            }

            return Convert.ToString(row[columnName]) ?? string.Empty;
        }

        // Eksik, DBNull veya hatalı sayısal alanları sıfıra dönüştürürüz.
        private static int ReadInt(DataRow row, string columnName)
        {
            if (row == null || row.Table == null ||
                !row.Table.Columns.Contains(columnName) || row.IsNull(columnName))
            {
                return 0;
            }

            int value;
            return int.TryParse(Convert.ToString(row[columnName]), out value) ? value : 0;
        }
    }
}