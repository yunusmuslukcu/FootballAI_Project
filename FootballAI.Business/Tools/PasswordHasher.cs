using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballAI.Business.Tools
{
    public class PasswordHasher
    {
        // Şifreyi tanınmaz hale getirir (Kayıt olurken kullanılır)
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        // Girilen şifre ile Hash'li hali eşleşiyor mu? (Giriş yaparken kullanılır)
        public static bool VerifyPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
    }
}
