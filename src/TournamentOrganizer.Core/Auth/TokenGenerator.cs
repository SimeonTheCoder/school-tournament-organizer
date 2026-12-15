using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using TournamentOrganizer.Infrastructure.Data.Models;

namespace TournamentOrganizer.Core.Auth;

public class TokenGenerator : ITokenGenerator
{
    private readonly IConfiguration configuration;

    public TokenGenerator(IConfiguration configuration)
    {
        this.configuration = configuration;
    }

    public string Create(string id, string email, List<string> roles)
    {
        string issuer = this.configuration["JWT:Issuer"]!;
        string audience = this.configuration["JWT:Audience"]!;

        byte[] key = Encoding.UTF8.GetBytes(this.configuration["JWT:Key"]!);

        SymmetricSecurityKey symmetricSecurityKey = new(key);

        SigningCredentials credentials = new(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

        ClaimsIdentity claims = new ClaimsIdentity([
            new Claim(JwtRegisteredClaimNames.Sub, id),
            new Claim(JwtRegisteredClaimNames.Email, email),
        ]);

        Dictionary<string, object> body = new(){
            [ClaimTypes.Role] = string.Join(", ", roles)
        };

        SecurityTokenDescriptor descriptor = new()
        {
            Subject = claims,
            Claims = body,
            Expires = DateTime.UtcNow.AddMinutes(30),
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = credentials
        };

        JsonWebTokenHandler handler = new();
        string token = handler.CreateToken(descriptor);

        return token;
    }
}