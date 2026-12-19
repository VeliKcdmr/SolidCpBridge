
namespace SolidCpBridge.Models
{
    // SolidCP'den alınan müşteri bilgilerini JSON olarak taşır.
    public class SolidCpUser
    {
        // SolidCP kullanıcı kimliği.
        public int UserId { get; set; }

        // Kullanıcı adı.
        public string Username { get; set; }

        // Kullanıcının adı.
        public string FirstName { get; set; }

        // Kullanıcının soyadı.
        public string LastName { get; set; }

        // E-posta adresi.
        public string Email { get; set; }

        // SolidCP rol kimliği.
        public int RoleId { get; set; }

        // SolidCP hesap durum kimliği.
        public int StatusId { get; set; }

        // Hesabın sahibi olan yönetici.
        public string OwnerUsername { get; set; }

        // Kullanıcının paket sayısı.
        public int PackagesNumber { get; set; }
    }
}
