using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballAI.Entity
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } 
        public string PasswordHash { get; set; } // BCrypt ile şifrelenmiş hali
        public string FullName { get; set; } // Kullanıcının adı soyadı
        public string Role { get; set; } // Admin, Scout vb. yetkilendirme için
    }
}
