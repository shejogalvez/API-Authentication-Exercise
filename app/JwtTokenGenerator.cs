using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace app;

public interface IJwtTokenGenerator
{
    string? GenerateToken(string username, string password);
    bool ValidateToken(string token);
}

public class JwtTokenGenerator(TokenValidationParameters validationParameters, IConfiguration configuration) : IJwtTokenGenerator
{
    readonly int JWT_EXPIRE_TIME_MINUTES = int.Parse(configuration["Jwt:ExpireTimeMinutes"]!);
    readonly byte[] JWT_SECRET = Encoding.UTF8.GetBytes(configuration["Jwt:Secret"]!);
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
            Issuer = configuration["Jwt:Issuer"],

        };
        var token = handler.CreateJwtSecurityToken(descriptor);
        return handler.WriteToken(token);
    }

    public bool ValidateToken(string token)
    {
        var handler = new JwtSecurityTokenHandler();
        try
        {
            handler.ValidateToken(token, validationParameters, out _);
            return true;
        }
        catch
        {
            return false;
        }
    }
}