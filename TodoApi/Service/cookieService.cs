//Kódot innen szedtem: https://www.c-sharpcorner.com/article/secure-password-hashing-and-verification-in-asp-net-core

using System.Security.Cryptography;

namespace Service
{
    public class CookieService
    {
        

        public static string CreateCookieValue()
        {
            byte[] bytes = RandomNumberGenerator.GetBytes(32); // 256 bits
            return Convert.ToBase64String(bytes)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');
        }

    }
}   