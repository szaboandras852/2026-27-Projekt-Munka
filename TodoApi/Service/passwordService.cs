//Kódot innen szedtem: https://www.c-sharpcorner.com/article/secure-password-hashing-and-verification-in-asp-net-core

using Microsoft.AspNetCore.Identity;

namespace Service
{
    public class PasswordService
    {
        private readonly PasswordHasher<object> _passwordHasher = new();

        /// <summary>
        /// Hashes a plain-text password using PBKDF2 with a unique random salt.
        /// </summary>
        public string HashPassword(string password)
        {
            // Pass null for the user object since we are managing hashes independently of EF Core Identity
            return _passwordHasher.HashPassword(null!, password);
        }

        /// <summary>
        /// Verifies a plain-text password against a stored secure hash.
        /// </summary>
        public bool VerifyPassword(string hashedPassword, string providedPassword)
        {
            var result = _passwordHasher.VerifyHashedPassword(null!, hashedPassword, providedPassword);
            
            // Returns Success or SuccessRehashNeeded (if the hashing algorithm parameters were upgraded)
            return result == PasswordVerificationResult.Success || 
                   result == PasswordVerificationResult.SuccessRehashNeeded;
        }
    }
}   