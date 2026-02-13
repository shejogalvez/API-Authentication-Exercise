using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace app;

public interface IJwtTokenGenerator
{
    string? GenerateToken(string username, string password);
    bool ValidateToken(string token);
}

public class JwtTokenGenerator : IJwtTokenGenerator
{
    readonly int JWT_EXPIRE_TIME_MINUTES = 5;
    readonly byte[] JWT_SECRET = Encoding.UTF8.GetBytes("jwt_super_ultra_secure_secret_key");
    public string? GenerateToken(string username, string password)
    {
        var handler = new JwtSecurityTokenHandler();
        var descriptor = new SecurityTokenDescriptor
        {
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(JWT_SECRET),
                SecurityAlgorithms.HmacSha256Signature
            ),
            Claims = new Dictionary<string, object>{
                {"username", username},
                {"password", password}
            },
            Expires = DateTime.UtcNow.AddMinutes(JWT_EXPIRE_TIME_MINUTES),

        };
        var token = handler.CreateJwtSecurityToken(descriptor);
        return handler.WriteToken(token);
    }

    public bool ValidateToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        try
        {
            handler.ValidateToken(token, new TokenValidationParameters
            {
                IssuerSigningKey = new SymmetricSecurityKey(JWT_SECRET),
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out _);
            return true;
        }
        catch
        {
            return false;
        }
    }
}