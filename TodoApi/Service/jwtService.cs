//Kódot innen szedtem és átirtam a kommentek az enyémek még ami angol is: https://zetcode.com/csharp/jwt/
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using TodoApi.Models;


namespace Service
{
    public static class jwtService
    {
        //CHANGE KEY AT LEAST 256 BITS (32 characters) but make it longer randomly generate it store it outside of the code
        public static SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("0123456789abcdef0123456789abcdef"))
            {
                KeyId = "hmac-key-1"
            };
        static JsonWebTokenHandler handler = new JsonWebTokenHandler();
        public static string CreateToken(UserItem user)
        {


            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = "https://fittrack.hu",
                Audience = "fittrack-api",
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("email", user.email), 
                    new Claim("name", user.username)
                }),
                IssuedAt = DateTime.UtcNow,//new DateTime(2026, 11, 15, 9, 0, 0, DateTimeKind.Utc),
                NotBefore = new DateTime(2026, 11, 15, 9, 0, 0, DateTimeKind.Utc),
                Expires = DateTime.UtcNow.AddDays(7),//new DateTime(2026, 12, 25, 10, 0, 0, DateTimeKind.Utc),
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            };
            string token = handler.CreateToken(descriptor);

            Console.WriteLine(token);
            Console.WriteLine(token.Length);

            return token;
        }

        public static  UserItem ValidateJWT(string token)
        {
        var parameters = new TokenValidationParameters
        {
            ValidIssuer = "https://fittrack.hu",
            ValidAudience = "fittrack-api",
            IssuerSigningKey = key,
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
            ClockSkew = TimeSpan.Zero
        };

        //string token = CreateToken(DateTime.UtcNow.AddHours(1));
        TokenValidationResult result =  handler.ValidateToken(token, parameters);
        UserItem user = new UserItem();
        user.Id=-1;
        if (!result.IsValid) return user;
        
        
        var identity = (ClaimsIdentity)result.ClaimsIdentity;
        user.Id=0;
        user.email = identity.FindFirst("email")?.Value;
        user.username = identity.FindFirst("name")?.Value;
        //Console.WriteLine(user);
        return user;
        Console.WriteLine($"valid: {result.IsValid}");
        Console.WriteLine("Exception: "+result.Exception);

 

        /*Console.WriteLine($"name: {identity.FindFirst("name")?.Value}");
        Console.WriteLine($"role: {identity.FindFirst("role")?.Value}");

        var jwt = new JsonWebToken(token);
        string payload = Encoding.UTF8.GetString(Base64UrlEncoder.DecodeBytes(jwt.EncodedPayload));
        string changed = payload.Replace("Alice", "Mallory");
        string[] parts = token.Split('.');
        string tampered = $"{parts[0]}.{Base64UrlEncoder.Encode(changed)}.{parts[2]}";

        var badSignature = await handler.ValidateTokenAsync(tampered, parameters);
        Console.WriteLine($"tampered: {badSignature.IsValid} {badSignature.Exception.GetType().Name}");

        var expired = await handler.ValidateTokenAsync(handler.CreateToken(DateTime.UtcNow.AddMinutes(-5).ToString()), parameters);
        Console.WriteLine($"expired: {expired.IsValid} {expired.Exception.GetType().Name}");

        var wrongAudience = await handler.ValidateTokenAsync(token, new TokenValidationParameters
        {
            ValidIssuer = "https://fittrack.hu",
            ValidAudience = "other-api",
            IssuerSigningKey = key,
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        });
        Console.WriteLine($"audience: {wrongAudience.IsValid} {wrongAudience.Exception.GetType().Name}");
        return result.IsValid;*/
        }

    }
}